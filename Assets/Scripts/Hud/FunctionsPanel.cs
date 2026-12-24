using System;
using System.Collections.Generic;
using Assets.src.g;
using Hud;
using UnityEngine;

public partial class Panel
{
    private enum FunctionsPage
    {
        Root,
        Social,
        Account,
        Settings,
        Graphics,
        Flag,
        Zone,
        Friends,
        Enemies,
        Count
    }

    private enum FunctionRowKind
    {
        Back,
        Navigate,
        Toggle,
        Choice,
        Account,
        AccountAction,
        AccountLink,
        Flag,
        Zone,
        SocialPlayer,
        Destructive
    }

    private struct FunctionRow
    {
        internal FunctionRowKind Kind;
        internal string Label;
        internal string Value;
        internal bool Checked;
        internal Action OnClick;
        internal RememberedAccountFlow.Profile Profile;
        internal int IconId;
        internal int ZoneStatus;
        internal string ZoneRank1;
        internal string ZoneRank2;
        internal InfoItem SocialInfo;
    }

    private struct FunctionSection
    {
        internal string Title;
        internal int RowCount;
        internal Rect TitleBounds;
    }

    private const int FunctionsRowHeight = 24;
    private const int FunctionsAccountHeight = 34;
    private const int FunctionsAccountOptionsWidth = 28;
    private const int FunctionsFlagRowGap = 2;
    private const int FunctionsFlagRowHeight = 24;
    private const int FunctionsFlagTextGap = 6;
    private const int FunctionsZoneBadgeWidth = 34;
    private static readonly int[] FunctionsZoneColors = { 43520, 14743570, 14155776 };
    private const int FunctionsRowGap = 4;
    private const int FunctionsTitleHeight = 14;
    private const int FunctionsSectionGap = 6;
    private const int FunctionsRowInset = 8;
    private const int ConfirmFunctionsAccountDeletion = 170392;
    private const int ConfirmFunctionsFlagChange = 170393;
    private const string FunctionsSocialLabel = "Bạn bè và kẻ thù";

    private FunctionsPage functionsPage = FunctionsPage.Root;
    private readonly List<FunctionSection> functionsSections = new List<FunctionSection>(6);
    private readonly List<FunctionRow> functionsRows = new List<FunctionRow>(20);
    private readonly List<Rect> functionsRowRects = new List<Rect>(20);
    private Rect functionsViewport;
    private Rect functionsBackBounds;
    private readonly int[] functionsPageScroll = new int[(int)FunctionsPage.Count];
    private readonly int[] functionsPageFocus = new int[(int)FunctionsPage.Count];
    private bool functionsSocialList;
    private long functionsLayoutFrame = -1;
    private long functionsLayoutMetrics = -1;
    private int functionsScroll, functionsScrollMax;
    private int functionsSelected = -1;
    private int functionsPressedRow = -1;
    private bool functionsPressedOptions;
    private RememberedAccountFlow.Profile functionsPressedProfile;
    private int functionsDragAnchorY, functionsDragAnchorScroll;
    private bool functionsPressInViewport, functionsPressOutside;
    private bool functionsDragging;

    internal bool FunctionsPanelActive => InventoryFrameActive && currentTabIndex == 6;
    internal bool FunctionsZonePageActive => FunctionsPanelActive && functionsPage == FunctionsPage.Zone;
    internal bool AcceptsFunctionsInput => FunctionsPanelActive && InventoryFrame.Visible && !isClose && cmtoX <= 0
        && (chatTField == null || !chatTField.isShow) && !InfoDlg.isShow && (tabIcon == null || !tabIcon.isShow);

    private void ResetFunctionsPanel(FunctionsPage page = FunctionsPage.Root)
    {
        Array.Clear(functionsPageScroll, 0, functionsPageScroll.Length);
        for (int i = 0; i < functionsPageFocus.Length; i++) functionsPageFocus[i] = -1;
        ShowFunctionsPage(page, false);
    }

    private void OpenFunctionsPage(FunctionsPage page)
    {
        functionsPageScroll[(int)functionsPage] = functionsScroll;
        functionsPageFocus[(int)functionsPage] = functionsSelected;
        ShowFunctionsPage(page, false);
    }

    private void OpenFunctionsSubPage(FunctionsPage page)
    {
        functionsSocialList = false;
        // Hotkeys can open a subpage before the main panel has allocated its per-tab state.
        if (!isShow || type != 0 || currentTabName != mainTabName)
        {
            type = 0;
            setType(0);
        }
        currentTabIndex = lastTabIndex[type] = 6;
        cmx = cmtoX = 0;
        SyncInventoryFrame();
        OpenFunctionsPage(page);
        HudLayout.Invalidate();
    }

    private void OpenFunctionsFlagPage() => OpenFunctionsSubPage(FunctionsPage.Flag);
    private void OpenFunctionsZonePage() => OpenFunctionsSubPage(FunctionsPage.Zone);
    private void OpenFunctionsFriendsPage() => OpenFunctionsSubPage(FunctionsPage.Friends);
    private void OpenFunctionsEnemiesPage() => OpenFunctionsSubPage(FunctionsPage.Enemies);

    private void ShowFunctionsPage(FunctionsPage page, bool restore)
    {
        functionsPage = page;
        functionsSocialList = false;
        cp = null;
        charInfo = null;
        functionsScroll = restore ? functionsPageScroll[(int)page] : 0;
        functionsPressedRow = -1;
        functionsPressedOptions = false;
        functionsPressedProfile = null;
        functionsPressInViewport = functionsPressOutside = false;
        functionsDragging = false;
        functionsLayoutFrame = -1;
        RebuildFunctionsLayout();
        functionsSelected = restore ? functionsPageFocus[(int)page]
            : (Main.isPC || !GameCanvas.isTouch) && functionsRows.Count > 0 ? 0 : -1;
    }

    private bool HandleFunctionsBack()
    {
        if (functionsPage == FunctionsPage.Root) return false;
        FunctionsPage parent = functionsPage == FunctionsPage.Graphics ? FunctionsPage.Settings
            : (functionsPage == FunctionsPage.Friends || functionsPage == FunctionsPage.Enemies) ? FunctionsPage.Social
            : FunctionsPage.Root;
        ShowFunctionsPage(parent, true);
        return true;
    }

    private void RebuildFunctionsLayout()
    {
        long frame = HudLayout.FrameId;
        long metrics = InventoryFrame.MetricsVersion;
        if (frame == functionsLayoutFrame && metrics == functionsLayoutMetrics) return;
        functionsLayoutFrame = frame;
        functionsLayoutMetrics = metrics;

        functionsSections.Clear();
        functionsRows.Clear();
        functionsRowRects.Clear();

        Rect root = HudLayout.GetRect(InventoryFrame.Root);
        Rect tabs = HudLayout.GetRect(InventoryFrame.Tabs);
        Rect money = HudLayout.GetRect(InventoryFrame.Money);
        float contentTop = tabs.yMax + InventoryFrame.Padding;
        float inset = InventoryFrame.FrameInset + InventoryFrame.Padding;
        float left = root.x + inset;
        float width = Mathf.Max(0, root.width - 2 * inset);

        switch (functionsPage)
        {
            case FunctionsPage.Root:
                BuildFunctionsRootRows();
                break;
            case FunctionsPage.Social:
                BuildFunctionsSocialRows();
                break;
            case FunctionsPage.Account:
                BuildFunctionsAccountRows();
                break;
            case FunctionsPage.Settings:
                BuildFunctionsSettingsRows();
                break;
            case FunctionsPage.Graphics:
                BuildFunctionsGraphicsRows();
                break;
            case FunctionsPage.Flag:
                BuildFunctionsFlagRows();
                break;
            case FunctionsPage.Zone:
                BuildFunctionsZoneRows();
                break;
            case FunctionsPage.Friends:
                BuildFunctionsSocialPlayerRows(mResources.friend, vFriend, isEnemy: false);
                break;
            case FunctionsPage.Enemies:
                BuildFunctionsSocialPlayerRows(mResources.enemy, vEnemy, isEnemy: true);
                break;
        }

        bool hasBack = functionsPage != FunctionsPage.Root;
        functionsBackBounds = hasBack ? new Rect(left, contentTop, width, FunctionsRowHeight) : new Rect();
        float top = hasBack ? functionsBackBounds.yMax + FunctionsSectionGap : contentTop;
        functionsViewport = new Rect(left, top, width, Mathf.Max(0, money.y - InventoryFrame.Padding - top));
        if (hasBack) functionsRowRects.Add(functionsBackBounds);

        float y = functionsViewport.y;

        for (int s = 0; s < functionsSections.Count; s++)
        {
            FunctionSection section = functionsSections[s];
            if (s > 0) y += FunctionsSectionGap;

            if (!string.IsNullOrEmpty(section.Title))
            {
                section.TitleBounds = new Rect(left + FunctionsRowInset, y,
                    Mathf.Max(0, width - 2 * FunctionsRowInset), FunctionsTitleHeight);
                functionsSections[s] = section;
                y += FunctionsTitleHeight;
            }

            for (int r = 0; r < section.RowCount; r++)
            {
                if (r > 0) y += (functionsPage == FunctionsPage.Flag || functionsPage == FunctionsPage.Zone
                    || functionsPage == FunctionsPage.Friends || functionsPage == FunctionsPage.Enemies)
                    ? FunctionsFlagRowGap : FunctionsRowGap;
                FunctionRow rowData = functionsRows[functionsRowRects.Count];
                int rowHeight = rowData.Kind == FunctionRowKind.Account
                    ? FunctionsAccountHeight
                    : rowData.Kind == FunctionRowKind.SocialPlayer
                        ? Mathf.CeilToInt(InventoryFrame.BagSize) + 6
                        : rowData.Kind == FunctionRowKind.Flag
                            ? FunctionsFlagRowHeight
                            : FunctionsRowHeight;
                functionsRowRects.Add(new Rect(left, y, width, rowHeight));
                y += rowHeight;
            }
        }

        float totalHeight = y - functionsViewport.y;
        functionsScrollMax = Mathf.Max(0, Mathf.CeilToInt(totalHeight - functionsViewport.height));
        functionsScroll = Mathf.Clamp(functionsScroll, 0, functionsScrollMax);
    }

    private void BeginFunctionSection(string title)
    {
        functionsSections.Add(new FunctionSection
        {
            Title = title,
            RowCount = 0
        });
    }

    private void AddFunctionRow(FunctionRow row)
    {
        functionsRows.Add(row);
        int last = functionsSections.Count - 1;
        FunctionSection sec = functionsSections[last];
        sec.RowCount++;
        functionsSections[last] = sec;
    }

    private void BuildFunctionsRootRows()
    {
        BeginFunctionSection(null);
        AddFunctionNav(mResources.change_zone, () =>
        {
            if (Char.myCharz().statusMe == 14)
            {
                GameCanvas.startOKDlg(mResources.can_not_do_when_die);
            }
            else
            {
                Service.gI().openUIZone();
            }
        });
        AddFunctionNav(mResources.option, () => OpenFunctionsPage(FunctionsPage.Settings));

        AddFunctionNav(mResources.change_flag, () =>
        {
            Service.gI().getFlag(0, -1);
            InfoDlg.showWait();
        });
        AddFunctionNav(mResources.quayso, () => Service.gI().openMenu(54));

        AddFunctionNav(FunctionsSocialLabel, () => OpenFunctionsPage(FunctionsPage.Social));
        AddFunctionNav(RememberedAccountFlow.MenuLabel, () => OpenFunctionsPage(FunctionsPage.Account));
    }

    private void BuildFunctionsSocialRows()
    {
        AddFunctionBack(FunctionsSocialLabel);

        BeginFunctionSection(null);
        AddFunctionNav(mResources.friend, () => OpenFunctionsSocialList(AccountAction.Friends));
        AddFunctionNav(mResources.enemy, () => OpenFunctionsSocialList(AccountAction.Enemies));
    }

    private void OpenFunctionsSocialList(AccountAction action)
    {
        functionsSocialList = true;
        ActivateAccountAction(action);
    }

    private void BuildFunctionsAccountRows()
    {
        AddFunctionBack(RememberedAccountFlow.MenuLabel);

        if (RememberedAccountFlow.Accounts.Count > 0)
        {
            BeginFunctionSection("Tài khoản đã lưu");
            foreach (RememberedAccountFlow.Profile profile in RememberedAccountFlow.Accounts)
            {
                bool current = RememberedAccountFlow.IsCurrent(profile);
                string status = current ? "Đang chơi" : profile.RequiresLogin ? "Đăng nhập lại" : null;
                AddFunctionRow(new FunctionRow
                {
                    Kind = FunctionRowKind.Account,
                    Label = profile.Character,
                    Value = status == null ? profile.Server : profile.Server + " · " + status,
                    Checked = current,
                    OnClick = () => RememberedAccountFlow.Select(profile),
                    Profile = profile
                });
            }
        }

        BeginFunctionSection(null);
        AddFunctionRow(new FunctionRow
        {
            Kind = FunctionRowKind.AccountAction,
            Label = "Thêm tài khoản",
            Value = RememberedAccountFlow.AddStatus,
            OnClick = RememberedAccountFlow.Add
        });
        if (RememberedAccountFlow.CanRememberCurrent)
            AddFunctionRow(new FunctionRow { Kind = FunctionRowKind.AccountLink, Label = "Nhớ tài khoản này", OnClick = RememberedAccountFlow.RememberCurrent });
        if (GuestCredentials.IsPermanent)
            AddFunctionNav(RememberedAccountFlow.ManualLoginLabel, RememberedAccountFlow.OpenManualLogin);
        else
            AddFunctionRow(new FunctionRow { Kind = FunctionRowKind.AccountLink, Label = GuestCredentials.AccountMenuLabel, OnClick = EmailLinkFlow.Open });
        if (GameCanvas.loginScr != null && GameCanvas.loginScr.isLogin2
            && Char.myCharz().taskMaint != null
            && Char.myCharz().taskMaint.taskId >= 2
            && GameMidlet.HasAccountWebPage(GameMidlet.RegistrationUrl))
        {
            AddFunctionNav("Đăng ký trên web", () => SoundMn.gI().backToRegister());
        }
        if (SoundMn.IsDelAcc)
        {
            BeginFunctionSection(null);
            AddFunctionRow(new FunctionRow
            {
                Kind = FunctionRowKind.Destructive,
                Label = mResources.delacc,
                OnClick = AskToDeleteFunctionsAccount
            });
        }
    }

    private void AskToDeleteFunctionsAccount()
    {
        GameCanvas.startYesNoDlg(
            "Bạn có chắc muốn gửi yêu cầu xóa tài khoản?",
            new Command(mResources.YES, this, ConfirmFunctionsAccountDeletion, null),
            new Command(mResources.NO, this, 4005, null));
    }

    private void BuildFunctionsSettingsRows()
    {
        AddFunctionBack(mResources.option);

        BeginFunctionSection(null);
        AddFunctionToggle("Âm thanh", GameCanvas.isPlaySound, () => SoundMn.gI().soundToolOption());
        AddFunctionNav("Đồ họa", () => OpenFunctionsPage(FunctionsPage.Graphics), value: GraphicsSettings.CurrentPresetLabel);

        bool hasMobileAnalog = !Main.isPC && GameCanvas.isTouch;
        bool hasPcHudLabels = !HudLayout.IsMobileLayout;
        if (hasMobileAnalog || hasPcHudLabels)
        {
            BeginFunctionSection("Điều khiển");
            if (hasMobileAnalog)
            {
                AddFunctionToggle("Bàn phím ảo", GameScr.isAnalog != 0, () => SoundMn.gI().analogToolOption());
            }
            if (hasPcHudLabels)
            {
                AddFunctionToggle("Nhãn phím HUD PC", CombatPcHud.ShowKeyLabels, () => CombatPcHud.ToggleKeyLabels());
            }
        }

    }

    private void BuildFunctionsGraphicsRows()
    {
        AddFunctionBack("Đồ họa");

        GraphicsPreset? preset = GraphicsSettings.CurrentPreset;
        BeginFunctionSection("Mức đồ họa");
        AddFunctionChoice("Cao", preset == GraphicsPreset.High, () => GraphicsSettings.ApplyPreset(GraphicsPreset.High));
        AddFunctionChoice("Trung bình", preset == GraphicsPreset.Medium, () => GraphicsSettings.ApplyPreset(GraphicsPreset.Medium));
        AddFunctionChoice("Thấp", preset == GraphicsPreset.Low, () => GraphicsSettings.ApplyPreset(GraphicsPreset.Low));

        BeginFunctionSection("Hiệu ứng");
        AddFunctionToggle("Hào quang đặc biệt", Char.isPaintAura, () => SoundMn.gI().AuraToolOption());
        AddFunctionToggle("Hào quang sức mạnh", Char.isPaintAura2, () => SoundMn.gI().AuraToolOption2());
        AddFunctionToggle("Lớp nền phụ", GraphicsSettings.SecondaryBackground, () => GraphicsSettings.ToggleSecondaryBackground());
        AddFunctionToggle("Hiệu ứng kỹ năng", GraphicsSettings.SkillEffects, () => GraphicsSettings.ToggleSkillEffects());

        BeginFunctionSection("Hiệu năng");
        AddFunctionToggle("Giới hạn 30 FPS", GraphicsSettings.FpsCap, () => GraphicsSettings.ToggleFpsCap());
        if (Main.isPC)
        {
            BeginFunctionSection("Cửa sổ");
            AddFunctionNav("Kích thước", () =>
            {
                GameCanvas.startYesNoDlg(
                    "Đổi kích thước màn hình? Game sẽ thoát. Hãy mở lại để áp dụng cấu hình mới.",
                    new Command(mResources.YES, this, 170391, null),
                    new Command(mResources.NO, this, 4005, null));
            }, value: Main.main?.UsesCompactWindow == true ? "Nhỏ" : "Lớn");
        }
    }

    private void BuildFunctionsFlagRows()
    {
        AddFunctionBack(mResources.change_flag);

        BeginFunctionSection(null);
        sbyte currentFlag = Char.myCharz().cFlag;
        for (int i = 0; i < vFlag.size(); i++)
        {
            Item item = (Item)vFlag.elementAt(i);
            if (item?.template == null) continue;
            int flagIndex = i;
            bool active = flagIndex > 0 && currentFlag == flagIndex;
            int iconId = item.itemOption != null && item.itemOption.Length >= 1 ? item.template.iconID : -1;
            string flagName = item.template.name ?? string.Empty;
            string description = null;
            ItemOption option = item.itemOption?.Length > 0 ? item.itemOption[0] : null;
            if (option?.optionTemplate != null && option.optionTemplate.id != 102 && option.optionTemplate.id != 107)
            {
                description = option.getOptionString();
            }
            AddFunctionRow(new FunctionRow
            {
                Kind = FunctionRowKind.Flag,
                Label = flagName,
                Value = active ? "Đang dùng" : null,
                Checked = active,
                IconId = iconId,
                OnClick = () => AskToChangeFunctionsFlag(flagIndex, flagName, description)
            });
        }
    }

    private void AskToChangeFunctionsFlag(int flagIndex, string flagName, string description)
    {
        string info;
        if (!string.IsNullOrEmpty(description))
        {
            info = string.IsNullOrEmpty(flagName) ? description : flagName + "\n" + description;
        }
        else
        {
            info = string.IsNullOrEmpty(flagName)
                ? mResources.change_flag + "?"
                : "Bạn có muốn " + flagName.ToLower() + "?";
        }
        GameCanvas.startYesNoDlg(
            info,
            new Command("Đổi cờ", this, ConfirmFunctionsFlagChange, flagIndex),
            new Command("Từ chối", this, 4005, null));
    }

    private void BuildFunctionsZoneRows()
    {
        AddFunctionBack(mResources.select_zone);

        BeginFunctionSection(null);
        GameScr scr = GameScr.gI();
        int[] zones = scr?.zones;
        int[] pts = scr?.pts;
        if (zones == null || pts == null) return;
        int count = Mathf.Min(zones.Length, pts.Length);
        for (int i = 0; i < count; i++)
        {
            int zoneIndex = i;
            int zoneId = zones[i];
            int status = Mathf.Clamp(pts[i], 0, FunctionsZoneColors.Length - 1);
            string occupancy = zoneId != -1 && scr.numPlayer != null && scr.maxPlayer != null
                && i < scr.numPlayer.Length && i < scr.maxPlayer.Length
                ? scr.numPlayer[i] + "/" + scr.maxPlayer[i]
                : string.Empty;
            string rank1 = scr.rankName1 != null && i < scr.rankName1.Length && scr.rankName1[i] != null
                ? scr.rankName1[i] + "(Top " + scr.rank1[i] + ")"
                : null;
            string rank2 = rank1 != null && scr.rankName2 != null && i < scr.rankName2.Length
                ? scr.rankName2[i] + "(Top " + scr.rank2[i] + ")"
                : null;
            AddFunctionRow(new FunctionRow
            {
                Kind = FunctionRowKind.Zone,
                Label = zoneId != -1 ? zoneId.ToString() : string.Empty,
                Value = occupancy,
                Checked = zoneId != -1 && zoneId == TileMap.zoneID,
                IconId = zoneId,
                ZoneStatus = status,
                ZoneRank1 = rank1,
                ZoneRank2 = rank2,
                OnClick = () => SelectFunctionsZone(zoneIndex)
            });
        }
    }

    private void SelectFunctionsZone(int zoneIndex)
    {
        if (Char.myCharz().cHP > 0 && Char.myCharz().statusMe != 14)
        {
            InfoDlg.showWait();
            Service.gI().requestChangeZone(zoneIndex, -1);
        }
        hideNow();
    }

    private void BuildFunctionsSocialPlayerRows(string title, MyVector list, bool isEnemy)
    {
        AddFunctionBack(title);

        BeginFunctionSection(null);
        if (list == null) return;
        for (int i = 0; i < list.size(); i++)
        {
            InfoItem info = (InfoItem)list.elementAt(i);
            if (info?.charInfo == null) continue;
            int index = i;
            InfoItem captured = info;
            int headIcon = info.charInfo.headICON;
            if (headIcon == -1 && GameScr.parts != null && info.charInfo.head >= 0 && info.charInfo.head < GameScr.parts.Length)
            {
                Part part = GameScr.parts[info.charInfo.head];
                if (part?.pi != null && part.pi.Length > 0)
                {
                    headIcon = part.pi[Char.CharInfo[0][0][0]].id;
                }
            }
            AddFunctionRow(new FunctionRow
            {
                Kind = FunctionRowKind.SocialPlayer,
                Label = info.charInfo.cName ?? string.Empty,
                Value = info.s ?? string.Empty,
                Checked = info.isOnline,
                IconId = headIcon,
                SocialInfo = captured,
                OnClick = () => SelectFunctionsSocialPlayer(index, captured, isEnemy)
            });
        }
    }

    private void SelectFunctionsSocialPlayer(int index, InfoItem info, bool isEnemy)
    {
        if (info == null) return;
        currInfoItem = index;
        MyVector actions = new MyVector();
        if (isEnemy)
        {
            actions.addElement(new Command(mResources.REVENGE, this, 10000, info));
            actions.addElement(new Command(mResources.DELETE, this, 10001, info));
        }
        else
        {
            actions.addElement(new Command(mResources.CHAT, this, 8001, info));
            actions.addElement(new Command(mResources.DELETE, this, 8002, info));
            actions.addElement(new Command(mResources.den, this, 8004, info));
        }
        int rowIndex = index + 1;
        int menuY = rowIndex >= 0 && rowIndex < functionsRowRects.Count
            ? Mathf.RoundToInt(functionsRowRects[rowIndex].yMax - functionsScroll)
            : (int)functionsViewport.y;
        GameCanvas.menu.startAt(actions, X, Mathf.Clamp(menuY, (int)functionsViewport.y, (int)functionsViewport.yMax));
        addFriend(info);
    }

    private void AddFunctionBack(string label)
        => functionsRows.Add(new FunctionRow { Kind = FunctionRowKind.Back, Label = label, OnClick = () => HandleFunctionsBack() });

    private void AddFunctionNav(string label, Action onClick, string value = null)
        => AddFunctionRow(new FunctionRow { Kind = FunctionRowKind.Navigate, Label = label, Value = value, OnClick = onClick });

    private void AddFunctionChoice(string label, bool isOn, Action onClick)
        => AddFunctionRow(new FunctionRow { Kind = FunctionRowKind.Choice, Label = label, Checked = isOn, OnClick = onClick });

    private void AddFunctionToggle(string label, bool isOn, Action onClick)
        => AddFunctionRow(new FunctionRow { Kind = FunctionRowKind.Toggle, Label = label, Checked = isOn, OnClick = onClick });

    private int HitTestFunctionRow(int px, int py)
    {
        Vector2 point = new Vector2(px, py);
        if (functionsBackBounds.Contains(point)) return 0;
        if (!functionsViewport.Contains(point))
            return -1;
        float contentY = py + functionsScroll;
        for (int i = functionsPage == FunctionsPage.Root ? 0 : 1; i < functionsRowRects.Count; i++)
        {
            if (functionsRowRects[i].Contains(new Vector2(px, contentY)))
                return i;
        }
        return -1;
    }

    private static Rect FunctionAccountOptionsBounds(Rect row)
    {
        float size = Mathf.Min(FunctionsAccountOptionsWidth, row.width / 3);
        return new Rect(row.xMax - size, row.y, size, row.height);
    }

    private bool HitsFunctionAccountOptions(int index, int px, int py)
    {
        return index >= 0 && functionsRows[index].Profile != null
            && FunctionAccountOptionsBounds(functionsRowRects[index]).Contains(new Vector2(px, py + functionsScroll));
    }

    private static void ActivateFunctionRow(FunctionRow row, bool options)
    {
        if (options && row.Profile != null)
            RememberedAccountFlow.RequestProfileRemoval(row.Profile);
        else
            row.OnClick?.Invoke();
    }

    private void MoveFunctionsSelection(int direction)
    {
        if (functionsRows.Count == 0) return;
        int count = functionsRows.Count;
        if (functionsSelected < 0 || functionsSelected >= count)
        {
            functionsSelected = direction >= 0 ? 0 : count - 1;
        }
        else
        {
            functionsSelected = (functionsSelected + direction + count) % count;
        }
        ScrollFunctionRowIntoView(functionsSelected);
    }

    private void ScrollFunctionRowIntoView(int index)
    {
        if (index < 0 || index >= functionsRowRects.Count) return;
        if (functionsRows[index].Kind == FunctionRowKind.Back) return;
        Rect r = functionsRowRects[index];
        float top = r.y - functionsViewport.y;
        float bottom = r.yMax - functionsViewport.y;
        if (top < functionsScroll)
            functionsScroll = Mathf.Clamp(Mathf.FloorToInt(top), 0, functionsScrollMax);
        else if (bottom > functionsScroll + functionsViewport.height)
            functionsScroll = Mathf.Clamp(Mathf.CeilToInt(bottom - functionsViewport.height), 0, functionsScrollMax);
    }

    private bool UpdateFunctionsPanelInput()
    {
        RebuildFunctionsLayout();
        string hit = HudLayout.HitTest(new Vector2(GameCanvas.px, GameCanvas.py));
        Rect frame = HudLayout.GetRect(InventoryFrame.Root);

        if (GameCanvas.isPointerJustDown)
        {
            Vector2 origin = new Vector2(GameCanvas.pxLast, GameCanvas.pyLast);
            inventoryPressed = HudLayout.HitTest(origin);
            functionsPressInViewport = functionsViewport.Contains(origin);
            functionsPressOutside = !frame.Contains(origin);
            functionsDragAnchorY = GameCanvas.pyLast;
            functionsDragAnchorScroll = functionsScroll;
            functionsDragging = false;
            functionsPressedRow = HitTestFunctionRow(GameCanvas.pxLast, GameCanvas.pyLast);
            functionsPressedOptions = HitsFunctionAccountOptions(functionsPressedRow, GameCanvas.pxLast, GameCanvas.pyLast);
            functionsPressedProfile = functionsPressedRow >= 0 ? functionsRows[functionsPressedRow].Profile : null;
            if (functionsPressedRow >= 0)
            {
                functionsSelected = functionsPressedRow;
            }
            GameCanvas.isPointerJustDown = false;
        }

        if ((GameCanvas.isPointerDown || GameCanvas.isPointerJustRelease)
            && functionsPressInViewport)
        {
            int delta = GameCanvas.py - functionsDragAnchorY;
            if (Mathf.Abs(delta) > 4 || Mathf.Abs(GameCanvas.px - GameCanvas.pxLast) > 4)
            {
                functionsDragging = true;
                functionsPressedRow = -1;
            }
            if (functionsDragging)
            {
                functionsScroll = Mathf.Clamp(functionsDragAnchorScroll - delta, 0, functionsScrollMax);
            }
        }

        if (GameCanvas.isPointerJustRelease)
        {
            bool click = GameCanvas.isPointerClick && !functionsDragging;
            int releasedRow = HitTestFunctionRow(GameCanvas.px, GameCanvas.py);
            bool releasedOptions = HitsFunctionAccountOptions(releasedRow, GameCanvas.px, GameCanvas.py);
            string pressedHud = inventoryPressed;
            int pressedRow = functionsPressedRow;
            bool pressedOptions = functionsPressedOptions;
            RememberedAccountFlow.Profile pressedProfile = functionsPressedProfile;
            bool clickOutside = click && functionsPressOutside
                && !frame.Contains(new Vector2(GameCanvas.px, GameCanvas.py));
            inventoryPressed = null;
            functionsPressedRow = -1;
            functionsPressedOptions = false;
            functionsPressedProfile = null;
            functionsPressInViewport = functionsPressOutside = false;
            functionsDragging = false;

            if ((click && hit == InventoryFrame.Close && pressedHud == InventoryFrame.Close)
                || (clickOutside && GameCanvas.panel2 == null))
            {
                CloseInventoryFrame();
                GameCanvas.clearAllPointerEvent();
                return true;
            }
            if (click && hit != null && hit.StartsWith("inventory.tab.") && hit == pressedHud)
            {
                SelectInventoryFrameTab(InventoryFrameTabIds[int.Parse(hit.Substring("inventory.tab.".Length))]);
                GameCanvas.clearAllPointerEvent();
                return true;
            }
            if (click && releasedRow >= 0 && releasedRow == pressedRow && releasedOptions == pressedOptions
                && functionsRows[releasedRow].Profile == pressedProfile)
            {
                functionsSelected = releasedRow;
                functionsLayoutFrame = -1;
                ActivateFunctionRow(functionsRows[releasedRow], releasedOptions);
                GameCanvas.clearAllPointerEvent();
                return true;
            }
            GameCanvas.clearAllPointerEvent();
        }

        int previousTab = Main.isPC ? 23 : 4, nextTab = Main.isPC ? 24 : 6;
        if (GameCanvas.keyPressed[previousTab] || GameCanvas.keyPressed[nextTab])
        {
            int[] tabs = InventoryFrameTabIds;
            int index = Array.IndexOf(tabs, 6);
            int direction = GameCanvas.keyPressed[nextTab] ? 1 : -1;
            SelectInventoryFrameTab(tabs[(index + direction + tabs.Length) % tabs.Length]);
            GameCanvas.keyPressed[previousTab] = GameCanvas.keyPressed[nextTab] = false;
            return true;
        }

        if (GameCanvas.keyPressed[13])
        {
            GameCanvas.keyPressed[13] = false;
            if (!HandleFunctionsBack())
            {
                CloseInventoryFrame();
            }
            return true;
        }

        int up = Main.isPC ? 21 : 2, down = Main.isPC ? 22 : 8, fire = Main.isPC ? 25 : 5;
        if (GameCanvas.keyPressed[up] || GameCanvas.keyPressed[down])
        {
            MoveFunctionsSelection(GameCanvas.keyPressed[down] ? 1 : -1);
            GameCanvas.keyPressed[up] = GameCanvas.keyPressed[down] = false;
            return true;
        }

        if (GameCanvas.keyPressed[12] || GameCanvas.keyPressed[fire])
        {
            bool options = GameCanvas.keyPressed[12] && !GameCanvas.keyPressed[fire];
            GameCanvas.keyPressed[12] = GameCanvas.keyPressed[fire] = false;
            if (functionsSelected >= 0 && functionsSelected < functionsRows.Count)
            {
                functionsLayoutFrame = -1;
                ActivateFunctionRow(functionsRows[functionsSelected], options);
            }
            return true;
        }

        return true;
    }

    private bool ScrollFunctionsPanelMouse(int amount)
    {
        if (!FunctionsPanelActive) return false;
        GameCanvas.pXYScrollMouse = 0;
        if (!AcceptsFunctionsInput) return true;

        RebuildFunctionsLayout();
        if (functionsViewport.Contains(new Vector2(GameCanvas.pxMouse, GameCanvas.pyMouse)))
            functionsScroll = Mathf.Clamp(functionsScroll - amount * FunctionsRowHeight, 0, functionsScrollMax);
        return true;
    }

    private void PaintFunctionsPanel(mGraphics g)
    {
        RebuildFunctionsLayout();
        bool hasBack = functionsPage != FunctionsPage.Root;
        if (hasBack)
            PaintFunctionRow(g, functionsBackBounds, functionsBackBounds, functionsRows[0], functionsSelected == 0);

        mFont sectionFont = mFont.tahoma_7_grey;
        foreach (FunctionSection section in functionsSections)
        {
            if (string.IsNullOrEmpty(section.Title)) continue;
            Rect title = section.TitleBounds;
            title.y -= functionsScroll;
            PaintFunctionText(g, sectionFont, section.Title, title, functionsViewport);
        }

        for (int i = hasBack ? 1 : 0; i < functionsRows.Count; i++)
        {
            Rect row = functionsRowRects[i];
            row.y -= functionsScroll;
            if (row.Overlaps(functionsViewport))
                PaintFunctionRow(g, row, functionsViewport, functionsRows[i], i == functionsSelected);
        }

        if ((functionsPage == FunctionsPage.Friends || functionsPage == FunctionsPage.Enemies)
            && functionsRows.Count <= 1 && functionsViewport.height > 0)
        {
            string emptyText = functionsPage == FunctionsPage.Friends ? mResources.no_friend : mResources.no_enemy;
            PaintFunctionTextCentered(g, mFont.tahoma_7_green2, emptyText, functionsViewport, functionsViewport);
        }
    }

    private static void PaintFunctionRow(mGraphics g, Rect rect, Rect viewport, FunctionRow row, bool focused)
    {
        if (row.Kind == FunctionRowKind.Account)
        {
            PaintFunctionAccountRow(g, rect, viewport, row, focused);
            return;
        }

        if (row.Kind == FunctionRowKind.AccountAction)
        {
            PaintFunctionAddAccount(g, rect, viewport, row, focused);
            return;
        }
        if (row.Kind == FunctionRowKind.Flag)
        {
            PaintFunctionFlagRow(g, rect, viewport, row, focused);
            return;
        }
        if (row.Kind == FunctionRowKind.Zone)
        {
            PaintFunctionZoneRow(g, rect, viewport, row, focused);
            return;
        }
        if (row.Kind == FunctionRowKind.SocialPlayer)
        {
            PaintFunctionSocialPlayerRow(g, rect, viewport, row, focused);
            return;
        }
        if (row.Kind != FunctionRowKind.AccountLink)
        {
            InventoryItemVisuals.PaintNativeTab(g, rect, viewport, focused);
        }

        mFont font = row.Kind == FunctionRowKind.Destructive ? mFont.tahoma_7_red
            : focused ? mFont.tahoma_7_green2 : mFont.tahoma_7_grey;
        if (row.Kind == FunctionRowKind.AccountLink && !focused) font = mFont.tahoma_7_blue;
        Rect labelBounds = new Rect(rect.x + FunctionsRowInset, rect.y, Mathf.Max(0, rect.width - 2 * FunctionsRowInset), rect.height);

        if (row.Kind == FunctionRowKind.Toggle)
        {
            InventoryFrame.Clip(g, InventoryFrame.Intersection(rect, viewport));
            GameCanvas.paintz.paintCheckPass(g, (int)labelBounds.xMax - 20, (int)rect.center.y - 9, row.Checked, focused);
            labelBounds.width = Mathf.Max(0, labelBounds.width - 24);
        }
        else
        {
            string detail = row.Kind == FunctionRowKind.Choice && row.Checked ? "Đang dùng" : row.Value;
            if (!string.IsNullOrEmpty(detail))
            {
                InventoryFrame.Clip(g, InventoryFrame.Intersection(rect, viewport));
                mFont valueFont = row.Kind == FunctionRowKind.Choice ? mFont.tahoma_7_green2 : font;
                valueFont.drawString(g, detail, (int)labelBounds.xMax, (int)rect.center.y - valueFont.getHeight() / 2, mFont.RIGHT);
                labelBounds.width = Mathf.Max(0, labelBounds.width - valueFont.getWidth(detail) - 4);
            }
        }

        string label = row.Kind == FunctionRowKind.Back ? "<  " + row.Label : row.Label;
        PaintFunctionText(g, font, label, labelBounds, viewport);
    }

    private static void PaintFunctionAddAccount(mGraphics g, Rect rect, Rect viewport, FunctionRow row, bool focused)
    {
        bool enabled = string.IsNullOrEmpty(row.Value);
        InventoryItemVisuals.PaintNativeButton(g, rect, enabled, focused && enabled, viewport);
        mFont font = enabled ? mFont.tahoma_7b_dark : mFont.tahoma_7_grey;
        Rect content = new Rect(rect.x + FunctionsRowInset, rect.y, Mathf.Max(0, rect.width - 2 * FunctionsRowInset), rect.height);
        if (!enabled)
        {
            float statusWidth = Mathf.Min(content.width / 3, font.getWidth(row.Value) + 3);
            PaintFunctionText(g, font, row.Value, new Rect(content.xMax - statusWidth, rect.y, statusWidth, rect.height), viewport);
            content.width = Mathf.Max(0, content.width - statusWidth - 4);
        }

        const int plusSize = 8, iconGap = 4;
        float textWidth = Mathf.Min(font.getWidth(row.Label) + 3, content.width - plusSize - iconGap);
        if (textWidth <= 0) return;
        float groupX = content.center.x - (plusSize + iconGap + textWidth) / 2;
        int x = Mathf.RoundToInt(groupX);
        int y = Mathf.RoundToInt(content.center.y);
        InventoryFrame.Clip(g, InventoryFrame.Intersection(content, viewport));
        g.setColor(InventoryFrame.Border);
        g.fillRect(x, y - 1, plusSize, 2);
        g.fillRect(x + 3, y - 4, 2, plusSize);
        PaintFunctionText(g, font, row.Label, new Rect(groupX + plusSize + iconGap, rect.y, textWidth, rect.height), viewport);
    }

    private static void PaintFunctionAccountRow(mGraphics g, Rect rect, Rect viewport, FunctionRow row, bool focused)
    {
        Rect clip = InventoryFrame.Intersection(rect, viewport);
        InventoryFrame.Clip(g, clip);
        InventoryFrame.PaintSection(g, rect, focused ? InventoryFrame.EquipmentBackground : InventoryFrame.PanelBackground);

        Rect options = FunctionAccountOptionsBounds(rect);
        float textX = rect.x + FunctionsRowInset;
        float textWidth = Mathf.Max(0, options.x - textX - 3);
        PaintFunctionText(g, mFont.tahoma_7b_dark, row.Label, new Rect(textX, rect.y + 1, textWidth, 17), viewport);
        mFont detail = row.Checked ? mFont.tahoma_7_green2 : mFont.tahoma_7_grey;
        PaintFunctionText(g, detail, row.Value, new Rect(textX, rect.y + 17, textWidth, 15), viewport);

        if (!options.Overlaps(viewport)) return;
        InventoryFrame.Clip(g, InventoryFrame.Intersection(options, viewport));
        g.drawImage(imgX, (int)options.center.x, (int)options.center.y, mGraphics.HCENTER | mGraphics.VCENTER);
    }

    private static void PaintFunctionFlagRow(mGraphics g, Rect rect, Rect viewport, FunctionRow row, bool focused)
    {
        Rect clip = InventoryFrame.Intersection(rect, viewport);
        if (clip.width <= 0 || clip.height <= 0) return;
        InventoryFrame.Clip(g, clip);
        InventoryFrame.PaintSection(g, rect, InventoryFrame.EquipmentBackground);

        Rect iconBox = new Rect(rect.x, rect.y, rect.height, rect.height);
        if (row.IconId >= 0)
        {
            InventoryItemVisuals.PaintSkillIcon(g, row.IconId, iconBox, viewport,
                selected: row.Checked || focused, nativeIcon: true);
        }

        float textX = iconBox.xMax + FunctionsFlagTextGap;
        float textWidth = Mathf.Max(0, rect.xMax - 6 - textX);
        float titleWidth = textWidth;
        if (!string.IsNullOrEmpty(row.Value))
        {
            float statusWidth = Mathf.Min(textWidth * 0.45f, mFont.tahoma_7_green2.getWidth(row.Value) + 4);
            Rect statusBounds = new Rect(textX + textWidth - statusWidth, rect.y, statusWidth, rect.height);
            PaintFunctionText(g, mFont.tahoma_7_green2, row.Value, statusBounds, viewport);
            titleWidth = Mathf.Max(0, textWidth - statusWidth - 4);
        }

        mFont titleFont = row.Checked || focused ? mFont.tahoma_7_green2 : mFont.tahoma_7b_dark;
        PaintFunctionText(g, titleFont, row.Label, new Rect(textX, rect.y, titleWidth, rect.height), viewport);
    }

    private static void PaintFunctionZoneRow(mGraphics g, Rect rect, Rect viewport, FunctionRow row, bool focused)
    {
        Rect clip = InventoryFrame.Intersection(rect, viewport);
        if (clip.width <= 0 || clip.height <= 0) return;
        InventoryFrame.Clip(g, clip);
        InventoryFrame.PaintSection(g, rect, focused ? InventoryFrame.Accent : InventoryFrame.EquipmentBackground);

        Rect badge = new Rect(rect.x, rect.y, FunctionsZoneBadgeWidth, rect.height);
        int badgeColor = FunctionsZoneColors[Mathf.Clamp(row.ZoneStatus, 0, FunctionsZoneColors.Length - 1)];
        InventoryFrame.Rounded(g, badge, badgeColor, 255, InventoryFrame.FrameBorder);

        if (row.IconId != -1)
        {
            mFont zoneFont = row.ZoneStatus != 1 ? mFont.tahoma_7_yellow : mFont.tahoma_7_grey;
            PaintFunctionTextCentered(g, zoneFont, row.Label, badge, viewport);

            float textX = badge.xMax + FunctionsFlagTextGap;
            float textWidth = Mathf.Max(0, rect.xMax - 5 - textX);
            PaintFunctionText(g, mFont.tahoma_7_green2, row.Value, new Rect(textX, rect.y, textWidth, rect.height), viewport);
        }

        if (!string.IsNullOrEmpty(row.ZoneRank1))
        {
            InventoryFrame.Clip(g, clip);
            mFont.tahoma_7_grey.drawString(g, row.ZoneRank1, (int)rect.xMax - 4, (int)rect.y + 1, mFont.RIGHT);
            if (!string.IsNullOrEmpty(row.ZoneRank2))
            {
                mFont.tahoma_7_grey.drawString(g, row.ZoneRank2, (int)rect.xMax - 4, (int)rect.y + 11, mFont.RIGHT);
            }
        }
    }

    private static void PaintFunctionSocialPlayerRow(mGraphics g, Rect rect, Rect viewport, FunctionRow row, bool focused)
    {
        Rect clip = InventoryFrame.Intersection(rect, viewport);
        if (clip.width <= 0 || clip.height <= 0) return;
        InventoryFrame.Clip(g, clip);
        InventoryFrame.PaintSection(g, rect, focused ? InventoryFrame.Accent : InventoryFrame.EquipmentBackground);

        float avatarSize = InventoryFrame.BagSize;
        Rect avatarBox = new Rect(rect.x + 3, rect.center.y - avatarSize / 2f, avatarSize, avatarSize);
        InventoryFrame.Rounded(g, avatarBox, InventoryFrame.SlotBackground, 255,
            row.Checked ? 0x00C86A : 0);
        if (row.IconId >= 0)
        {
            InventoryItemVisuals.PaintInventoryIcon(g, row.IconId, avatarBox, viewport);
        }

        float textX = avatarBox.xMax + FunctionsFlagTextGap;
        float textWidth = Mathf.Max(0, rect.xMax - 6 - textX);
        float textTop = rect.center.y - 14f;
        string status = row.Checked ? "Online" : "Offline";
        mFont statusFont = row.Checked ? mFont.tahoma_7_green2 : mFont.tahoma_7_grey;
        float statusWidth = Mathf.Min(textWidth * 0.4f, statusFont.getWidth(status) + 4);
        PaintFunctionText(g, statusFont, status, new Rect(textX + textWidth - statusWidth, textTop, statusWidth, 14), viewport);
        float nameWidth = Mathf.Max(0, textWidth - statusWidth - 4);

        mFont nameFont = row.Checked ? mFont.tahoma_7b_green : mFont.tahoma_7_grey;
        mFont infoFont = row.Checked ? mFont.tahoma_7_blue : mFont.tahoma_7_grey;
        PaintFunctionText(g, nameFont, row.Label, new Rect(textX, textTop, nameWidth, 14), viewport);
        PaintFunctionText(g, infoFont, row.Value, new Rect(textX, textTop + 14, textWidth, 14), viewport);
    }

    private static void PaintFunctionTextCentered(mGraphics g, mFont font, string text, Rect bounds, Rect viewport)
    {
        if (font.myFont == null)
        {
            Rect clip = InventoryFrame.Intersection(bounds, viewport);
            if (clip.width <= 0 || clip.height <= 0) return;
            InventoryFrame.Clip(g, clip);
            font.drawString(g, text, (int)bounds.center.x, (int)bounds.center.y - font.getHeight() / 2, mFont.CENTER);
            return;
        }

        Color32 color = font.color1;
        int ink = (color.r << 16) | (color.g << 8) | color.b;
        InventoryItemVisuals.PaintCompactText(g, font, text, bounds, viewport, ink, center: true);
    }

    private static void PaintFunctionText(mGraphics g, mFont font, string text, Rect bounds, Rect viewport)
    {
        if (font.myFont == null)
        {
            Rect clip = InventoryFrame.Intersection(bounds, viewport);
            if (clip.width <= 0 || clip.height <= 0) return;
            InventoryFrame.Clip(g, clip);
            font.drawString(g, text, (int)bounds.x, (int)bounds.center.y - font.getHeight() / 2, mFont.LEFT);
            return;
        }

        Color32 color = font.color1;
        int ink = (color.r << 16) | (color.g << 8) | color.b;
        InventoryItemVisuals.PaintCompactText(g, font, text, bounds, viewport, ink);
    }
}
