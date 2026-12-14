using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

internal sealed class RememberedAccountFlow : IActionListener
{
    internal const sbyte CommandId = 60;
    internal const string MenuLabel = "Quản lý tài khoản";
    internal const string ManualLoginLabel = "Đăng nhập tài khoản khác";
    private const int SelectAction = 1, AddAction = 2, ManageAction = 3, RemoveAction = 4, ConfirmRemoveAction = 5, ManualAction = 6;
    private const int CancelRemoveAction = 7;
    private static readonly RememberedAccountFlow instance = new RememberedAccountFlow();
    private static readonly Dictionary<string, int> tlsPorts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
    private static readonly Dictionary<string, int> gamePorts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
    private static readonly Dictionary<string, string> tlsPins = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    private static Catalog catalog = new Catalog();
    private static Profile resume;
    private static string loginHost;
    private static int loginPort, issueRequest;
    private static bool rememberAfterLogin;
    private static bool managedLogin;
    private static bool authenticatedWithPassword;
    private static bool issuePending;
    private static long issueDeadline;
    private static long resumeDeadline;
    private static int currentAccount;
    private static bool initialized;

    [Serializable]
    private sealed class Catalog
    {
        public string DeviceId;
        public List<Profile> Accounts = new List<Profile>();
    }

    [Serializable]
    internal sealed class Profile
    {
        public int AccountId;
        public string Key, Host, Server, Character, Username;
        public int Port;
        public bool RequiresLogin;
        public string Label => Character + " · " + Server;
    }

    private static string CatalogPath => Path.Combine(Application.persistentDataPath, "remembered-accounts.json");
    internal static IReadOnlyList<Profile> Accounts => catalog.Accounts;
    internal static bool Available => RememberedAccountVault.Supported && tlsPorts.Count > 0;
    internal static bool IsResuming => resume != null;
    internal static bool UsesManagedLogin => managedLogin;
    internal static bool CanRememberCurrent => Available && Session_ME.IsRememberedAccountConnection
        && GuestCredentials.IsPermanent && authenticatedWithPassword && !IsCurrentSaved() && !issuePending;
    internal static string AddStatus
    {
        get
        {
            if (GuestCredentials.IsGuest) return "Cần liên kết";
            if (!RememberedAccountVault.Supported) return "Chưa hỗ trợ";
            GetAddRealm(out string host, out int port);
            return TlsPort(host, port) == 0 ? "Chưa bật" : null;
        }
    }

    internal static void Initialize()
    {
        if (initialized) return;
        initialized = true;
        TextAsset configured = Resources.Load<TextAsset>("RememberedAccountServers");
        if (configured != null)
        {
            foreach (string line in configured.text.Split('\n'))
            {
                string row = line.Trim();
                if (row.Length == 0 || row.StartsWith("#", StringComparison.Ordinal)) continue;
                string[] fields = row.Split(',');
                if (fields.Length != 3 && fields.Length != 4) continue;
                string host = fields[0].Trim();
                UriHostNameType hostType = Uri.CheckHostName(host);
                string pin = fields.Length == 4 ? fields[3].Trim() : null;
                if (hostType == UriHostNameType.Unknown
                    || (hostType != UriHostNameType.Dns && pin == null)
                    || (pin != null && !System.Text.RegularExpressions.Regex.IsMatch(pin, "\\A[0-9a-fA-F]{64}\\z"))
                    || !int.TryParse(fields[1], out int plain) || plain < 1 || plain > 65535
                    || !int.TryParse(fields[2], out int secure) || secure < 1 || secure > 65535) continue;
                string realm = Realm(host, plain);
                if (tlsPorts.TryGetValue(realm, out int previousSecure)) gamePorts.Remove(Realm(host, previousSecure));
                tlsPorts[realm] = secure;
                gamePorts[Realm(host, secure)] = plain;
                if (pin == null) tlsPins.Remove(realm);
                else tlsPins[realm] = pin;
            }
        }

        try
        {
            if (File.Exists(CatalogPath))
            {
                Catalog saved = JsonUtility.FromJson<Catalog>(File.ReadAllText(CatalogPath));
                if (saved != null && string.IsNullOrEmpty(saved.DeviceId) == false
                    && Guid.TryParseExact(saved.DeviceId, "N", out _) && saved.Accounts != null)
                {
                    saved.Accounts.RemoveAll(p => p == null || p.AccountId <= 0 || !Guid.TryParseExact(p.Key, "N", out _)
                        || string.IsNullOrWhiteSpace(p.Host) || string.IsNullOrWhiteSpace(p.Character) || p.Port < 1 || p.Port > 65535);
                    catalog = saved;
                }
            }
        }
        catch (Exception)
        {
            // Saved credentials are optional for the ordinary login path.
        }
        if (string.IsNullOrEmpty(catalog.DeviceId)) catalog.DeviceId = Guid.NewGuid().ToString("N");
    }

    private static string Realm(string host, int port) => host + ":" + port;
    internal static int GamePort(string host, int port)
    {
        string realm = Realm(host, port);
        return !tlsPorts.ContainsKey(realm) && gamePorts.TryGetValue(realm, out int plain) ? plain : port;
    }
    internal static int TlsPort(string host, int port) => tlsPorts.TryGetValue(Realm(host, port), out int result) ? result : 0;
    internal static string TlsPin(string host, int port) => tlsPins.TryGetValue(Realm(host, port), out string pin) ? pin : null;

    private static bool SameRealm(Profile profile, string host, int port) =>
        profile.Port == port && string.Equals(profile.Host, host, StringComparison.OrdinalIgnoreCase);

    internal static bool IsCurrent(Profile profile) => GuestCredentials.IsPermanent
        && Session_ME.IsRememberedAccountConnection
        && SameRealm(profile, Session_ME.RealmHost, Session_ME.RealmPort)
        && currentAccount == profile.AccountId;

    private static bool IsCurrentSaved() => catalog.Accounts.Exists(p => !p.RequiresLogin && IsCurrent(p));

    internal static void ResetSession()
    {
        resume = null;
        loginHost = null;
        loginPort = 0;
        rememberAfterLogin = managedLogin = issuePending = false;
        authenticatedWithPassword = false;
        currentAccount = 0;
    }

    internal static void OpenMenu()
    {
        if (LoginScr.isLoggingIn) return;
        var menu = new MyVector();
        foreach (Profile profile in catalog.Accounts)
            menu.addElement(new Command(profile.Label + (profile.RequiresLogin ? " (đăng nhập lại)" : ""),
                instance, SelectAction, profile));
        string status = AddStatus;
        menu.addElement(new Command(status == null ? "Thêm tài khoản" : "Thêm tài khoản (" + status + ")",
            instance, AddAction, null));
        if (catalog.Accounts.Count > 0) menu.addElement(new Command("Gỡ khỏi thiết bị", instance, ManageAction, null));
        menu.addElement(new Command(ManualLoginLabel, instance, ManualAction, null));
        GameCanvas.menu.startAt(menu, 0);
    }

    internal static bool TryPlaySavedAccount()
    {
        if (!Available || catalog.Accounts.Count == 0 || GuestCredentials.Preferred
            || !string.IsNullOrEmpty(Rms.loadRMSString("pass"))) return false;
        string username = Rms.loadRMSString("acc");
        if (string.IsNullOrEmpty(username))
        {
            OpenMenu();
            return true;
        }
        Profile saved = catalog.Accounts.Find(p => SameRealm(p, CustomServerAddress.Host, CustomServerAddress.Port)
            && string.Equals(p.Username, username, StringComparison.OrdinalIgnoreCase));
        if (saved == null) return false;
        Select(saved);
        return true;
    }

    internal static void OpenRemoveMenu()
    {
        var menu = new MyVector();
        foreach (Profile profile in catalog.Accounts)
            menu.addElement(new Command(profile.Label, instance, RemoveAction, profile));
        if (menu.size() > 0) GameCanvas.menu.startAt(menu, 0);
    }

    internal static void RequestProfileRemoval(Profile profile)
    {
        if (!catalog.Accounts.Contains(profile)) return;
        GameCanvas.startYesNoDlg("Gỡ " + profile.Label + " khỏi thiết bị này? Nhân vật vẫn được lưu trên máy chủ.",
            new Command("Gỡ", instance, ConfirmRemoveAction, profile),
            new Command(mResources.CANCEL, instance, CancelRemoveAction, null));
    }

    public void perform(int action, object value)
    {
        if (action == SelectAction && value is Profile selected) Select(selected);
        if (action == AddAction) Add();
        if (action == ManageAction) OpenRemoveMenu();
        if (action == ManualAction) OpenManualLogin();
        if (action == RemoveAction && value is Profile profile) RequestProfileRemoval(profile);
        if (action == CancelRemoveAction) GameCanvas.endDlg();
        if (action == ConfirmRemoveAction && value is Profile removed)
        {
            GameCanvas.endDlg();
            Remove(removed);
        }
    }

    internal static void OpenManualLogin()
    {
        if (CanLeaveAccount()) GameCanvas.instance.completeAccountSwitch();
    }

    private static void GetAddRealm(out string host, out int port)
    {
        if (GameCanvas.currentScreen is GameScr && Session_ME.RealmHost != null)
        {
            host = Session_ME.RealmHost;
            port = Session_ME.RealmPort;
            return;
        }

        host = GameMidlet.IP;
        port = GameMidlet.PORT;
        CustomServerAddress.Resolve(ref host, ref port);
        port = GamePort(host, port);
    }

    private static bool CanLeaveAccount()
    {
        if (GameCanvas.currentScreen is GameScr && !GuestCredentials.StatusKnown)
        {
            GameCanvas.startOKDlg("Tài khoản đang đồng bộ. Hãy thử lại sau.");
            return false;
        }
        if (GuestCredentials.DeletePending || GuestCredentials.IsGuest
            || (!GuestCredentials.IsPermanent && GuestCredentials.HasToken && GuestCredentials.Preferred))
        {
            GameCanvas.startOKDlg("Hãy liên kết email cho tài khoản khách trước khi chuyển tài khoản.");
            return false;
        }
        return !LoginScr.isLoggingIn && !issuePending;
    }

    internal static void Add()
    {
        if (!CanLeaveAccount()) return;
        if (!RememberedAccountVault.Supported)
        {
            GameCanvas.startOKDlg("Thiết bị này chưa hỗ trợ lưu phiên đăng nhập. Hãy chọn " + ManualLoginLabel + ".");
            return;
        }
        GetAddRealm(out string host, out int port);
        if (TlsPort(host, port) == 0)
        {
            GameCanvas.startOKDlg("Máy chủ này chưa bật đổi tài khoản bằng phiên đã lưu. Hãy chọn " + ManualLoginLabel + ".");
            return;
        }
        GameCanvas.menu.showMenu = false;
        GameCanvas.instance.completeAccountSwitch();
        loginHost = host;
        loginPort = port;
        managedLogin = true;
        rememberAfterLogin = true;
        GameCanvas.loginScr.prepareRememberedAccountEntry(string.Empty);
    }

    internal static void Select(Profile profile)
    {
        if (!catalog.Accounts.Contains(profile) || IsCurrent(profile) || !CanLeaveAccount()) return;
        if (!Available || TlsPort(profile.Host, profile.Port) == 0)
        {
            GameCanvas.startOKDlg("Máy chủ của tài khoản này chưa bật đăng nhập đã lưu.");
            return;
        }

        string token = ReadToken(profile);
        GameCanvas.menu.showMenu = false;
        GameCanvas.instance.completeAccountSwitch();
        SelectRealm(profile);
        loginHost = profile.Host;
        loginPort = profile.Port;
        managedLogin = true;
        if (string.IsNullOrEmpty(token) || profile.RequiresLogin)
        {
            rememberAfterLogin = true;
            GameCanvas.loginScr.prepareRememberedAccountEntry(profile.Username);
            return;
        }

        resume = profile;
        resumeDeadline = mSystem.currentTimeMillis() + 60000;
        GameCanvas.loginScr.prepareRememberedAccountEntry(profile.Username);
        GameCanvas.loginScr.startRememberedLogin();
    }

    private static void SelectRealm(Profile profile)
    {
        GameMidlet.IP = profile.Host;
        GameMidlet.PORT = profile.Port;
        LoginScr.serverName = profile.Server;
        string[] hosts = ServerListScreen.address;
        if (hosts == null || ServerListScreen.port == null) return;
        int count = System.Math.Min(hosts.Length, ServerListScreen.port.Length);
        for (int i = 0; i < count; i++)
        {
            if (!SameRealm(profile, hosts[i], ServerListScreen.port[i])) continue;
            ServerListScreen.ipSelect = i;
            Rms.saveRMSInt("svselect", i);
            if (ServerListScreen.language != null && i < ServerListScreen.language.Length)
            {
                GameMidlet.LANGUAGE = ServerListScreen.language[i];
                if (GameMidlet.LANGUAGE != mResources.language)
                    mResources.loadLanguague((sbyte)GameMidlet.LANGUAGE);
            }
            break;
        }
    }

    internal static bool ConnectSelected()
    {
        if (loginHost == null || (!IsResuming && !rememberAfterLogin)) return false;
        Session_ME.gI().ConnectRealm(loginHost, loginPort, true);
        return true;
    }

    internal static bool SendSelectedToken()
    {
        if (resume == null || !Session_ME.IsRememberedAccountConnection
            || !SameRealm(resume, Session_ME.RealmHost, Session_ME.RealmPort)) return false;
        string token = ReadToken(resume);
        if (string.IsNullOrEmpty(token)) return false;
        Send(2, token, resume.AccountId);
        return true;
    }

    internal static void RememberCurrent()
    {
        if (!CanRememberCurrent) return;
        try
        {
            SaveCatalog();
            Send(0, null, unchecked(++issueRequest));
            issuePending = true;
            issueDeadline = mSystem.currentTimeMillis() + 10000;
        }
        catch (Exception)
        {
            GameCanvas.startOKDlg("Không lưu được danh sách tài khoản trên thiết bị.");
        }
    }

    internal static void Update()
    {
        if (issuePending && mSystem.currentTimeMillis() >= issueDeadline)
        {
            issuePending = false;
            GameCanvas.startOKDlg("Máy chủ chưa trả lời yêu cầu lưu tài khoản.");
        }
        if (resume != null && mSystem.currentTimeMillis() >= resumeDeadline)
        {
            LoginFailure();
            if (!LoginScr.failLoginAttempt("Hết thời gian chuyển tài khoản. Hãy thử lại."))
                GameCanvas.startOKDlg("Hết thời gian chuyển tài khoản. Hãy thử lại.");
        }
        if (rememberAfterLogin && !LoginScr.isLoggingIn && GuestCredentials.IsPermanent && GameCanvas.currentScreen == GameScr.instance
            && !Char.isLoadingMap && !string.IsNullOrEmpty(Char.myCharz().cName))
        {
            if (CanRememberCurrent) RememberCurrent();
            rememberAfterLogin = false;
        }
    }

    internal static void LoginFailure()
    {
        if (resume != null) rememberAfterLogin = true;
        resume = null;
    }

    internal static void Receive(myReader reader)
    {
        if (!Session_ME.IsRememberedAccountConnection) return;
        int action = reader.readByte();
        bool accepted = reader.readBool();
        string token = reader.readUTF();
        int accountId = reader.readInt();
        string name = reader.readUTF();
        string username = reader.readUTF();
        int requestId = reader.readInt();

        if (action == 1 && issuePending && requestId == issueRequest)
        {
            issuePending = false;
            if (!accepted)
            {
                GameCanvas.startOKDlg("Chưa lưu được tài khoản. Hãy thử đăng nhập bằng mật khẩu rồi lưu lại.");
                return;
            }
            var profile = catalog.Accounts.Find(p => p.AccountId == accountId && SameRealm(p, Session_ME.RealmHost, Session_ME.RealmPort))
                ?? new Profile { AccountId = accountId, Key = Guid.NewGuid().ToString("N"), Host = Session_ME.RealmHost, Port = Session_ME.RealmPort };
            profile.Character = name;
            profile.Username = username;
            profile.Server = LoginScr.serverName ?? profile.Host;
            SaveToken(profile, token);
        }
        else if (action == 3 && resume != null)
        {
            Profile profile = resume;
            resume = null;
            if (!accepted || accountId != profile.AccountId)
            {
                profile.RequiresLogin = true;
                try { SaveCatalog(); } catch (Exception) { }
                LoginScr.failLoginAttempt("Phiên đã lưu không còn hiệu lực. Hãy đăng nhập lại.");
                rememberAfterLogin = true;
                GameCanvas.loginScr.prepareRememberedAccountEntry(profile.Username);
                return;
            }
            profile.Character = name;
            profile.Username = username;
            SaveToken(profile, token);
        }
        else if (action == 5 && accepted)
        {
            currentAccount = accountId;
            authenticatedWithPassword = requestId == 1;
            int index = catalog.Accounts.FindIndex(p => p.AccountId == accountId && SameRealm(p, Session_ME.RealmHost, Session_ME.RealmPort));
            if (index >= 0 && authenticatedWithPassword && string.IsNullOrEmpty(ReadToken(catalog.Accounts[index])))
                catalog.Accounts[index].RequiresLogin = true;
            if (index > 0)
            {
                Profile current = catalog.Accounts[index];
                catalog.Accounts.RemoveAt(index);
                catalog.Accounts.Insert(0, current);
            }
        }
        else if (action == 6 && resume != null)
        {
            LoginScr.failLoginAttempt("Máy chủ chưa thể kiểm tra phiên đã lưu. Hãy thử lại.");
        }
    }

    private static void SaveToken(Profile profile, string token)
    {
        try
        {
            if (token.Length != 43 || profile.AccountId <= 0 || string.IsNullOrWhiteSpace(profile.Character))
                throw new IOException("Invalid remembered login reply.");
            RememberedAccountVault.Write(profile.Key, token);
            profile.RequiresLogin = false;
            catalog.Accounts.Remove(profile);
            catalog.Accounts.Insert(0, profile);
            currentAccount = profile.AccountId;
            SaveCatalog();
            ClearLegacyPassword(profile);
        }
        catch (Exception)
        {
            profile.RequiresLogin = true;
            GameCanvas.startOKDlg("Không lưu được phiên đăng nhập trên thiết bị. Lần sau hãy đăng nhập lại.");
        }
    }

    private static void ClearLegacyPassword(Profile profile)
    {
        if (string.Equals(Rms.loadRMSString("acc"), profile.Username, StringComparison.OrdinalIgnoreCase)
            && string.Equals(GameMidlet.IP, profile.Host, StringComparison.OrdinalIgnoreCase) && GameMidlet.PORT == profile.Port)
            Rms.saveRMSString("pass", string.Empty);
    }

    private static string ReadToken(Profile profile)
    {
        try { return RememberedAccountVault.Read(profile.Key); }
        catch (Exception) { return null; }
    }

    private static void Remove(Profile profile)
    {
        int index = catalog.Accounts.IndexOf(profile);
        if (index < 0) return;
        string token = ReadToken(profile);
        catalog.Accounts.RemoveAt(index);
        try
        {
            SaveCatalog();
            RememberedAccountVault.Remove(profile.Key);
            if (!string.IsNullOrEmpty(token) && Session_ME.IsRememberedAccountConnection
                && SameRealm(profile, Session_ME.RealmHost, Session_ME.RealmPort))
                Send(4, token);
        }
        catch (Exception)
        {
            catalog.Accounts.Insert(index, profile);
            try { SaveCatalog(); } catch (Exception) { }
            GameCanvas.startOKDlg("Chưa gỡ được tài khoản khỏi thiết bị. Hãy thử lại.");
        }
    }

    private static void Send(int action, string token, int argument = 0)
    {
        var message = new Message(CommandId);
        try
        {
            message.writer().writeByte(action);
            if (token != null) message.writer().writeUTF(token);
            message.writer().writeUTF(catalog.DeviceId);
            if (action == 0 || action == 2) message.writer().writeInt(argument);
            Session_ME.gI().sendMessage(message);
        }
        finally { message.cleanup(); }
    }

    private static void SaveCatalog() =>
        RememberedAccountVault.WriteAtomic(CatalogPath, Encoding.UTF8.GetBytes(JsonUtility.ToJson(catalog)));
}
