using System.Net.NetworkInformation;
using System.Threading;
using UnityEngine;

public class Main : MonoBehaviour
{
	public static Main main;

	public static mGraphics g;

	public static GameMidlet midlet;

	public static string res = "res";

	public static string mainThreadName;

	public static bool started;

	public static bool isIpod;

	public static bool isIphone4;

	public static bool isPC;

	public static bool isWindowsPhone;

	public static bool isIPhone;

	public static bool IphoneVersionApp;

	public static string IMEI;

	public static int versionIp;

	public static int numberQuit = 1;

	public static int typeClient = 4;

	public const sbyte PC_VERSION = 4;

	public const sbyte IP_APPSTORE = 5;

	public const sbyte WINDOWSPHONE = 6;

	private int level;

	internal bool UsesCompactWindow => level == 1;

	public const sbyte IP_JB = 3;

	private int count;

	private int up;

	private int upmax;

	private long timeup;

	private bool isRun;

	public static int waitTick;

	public static int f;

	public static bool isResume;

	public static bool isMiniApp = true;

	public static bool isQuitApp;

	private Vector2 lastMousePos = default(Vector2);
	private bool pointerInViewport;
    private int lastWheelInputFrame=-1, lastLegacyPointerFrame=-1;

	public static int a = 1;

	public static bool isCompactDevice = true;

    // Mobile defaults to 30 when targetFrameRate is left unset. Keep a 60 FPS render
    // target without changing FixedUpdate, timeScale or the existing desktop preference.
    public static int NormalTargetFrameRate
        => GraphicsSettings.FpsCap ? 30 : (Hud.HudLayout.IsMobileLayout ? 60 : 90);

    public static void ApplyTargetFrameRate()
    {
        if (Mod.CuongLe.MainMod.toiUuCPU)
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 10;
            return;
        }
        if (GraphicsSettings.FpsCap || Hud.HudLayout.IsMobileLayout)
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = NormalTargetFrameRate;
        }
        else
        {
            Application.targetFrameRate = NormalTargetFrameRate;
        }
    }

	private void Start()
    {
        Time.timeScale = 2.6f;
        if (started)
		{
			return;
		}
		if (Thread.CurrentThread.Name != "Main")
		{
			Thread.CurrentThread.Name = "Main";
		}
		mainThreadName = Thread.CurrentThread.Name;
		if (Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer)
		{
			isPC = false;
			if (Application.platform == RuntimePlatform.IPhonePlayer)
			{
				IphoneVersionApp = true;
			}
		}
		else
		{
			isPC = true;
		}
		started = true;
        GraphicsSettings.Load();
		if (isPC)
		{
			level = Rms.loadRMSInt("levelScreenKN");
			if (level == 1)
			{
				Screen.SetResolution(720, 320, false);
			}
			else
			{
				Screen.SetResolution(1024, 600, false);
			}
		}
	}

	private void SetInit()
	{
		base.enabled = true;
	}

	private void OnHideUnity(bool isGameShown)
	{
		if (!isGameShown)
		{
			Time.timeScale = 0f;
		}
		else
		{
			Time.timeScale = 1f;
		}
	}

	private void OnGUI()
	{
		if (count >= 10)
		{
			checkInput();
			Session_ME.update();
			Session_ME2.update();
			if (Event.current.type == EventType.Repaint)
			{
				ScaleGUI.BeginGUI();
				try
				{
					GameMidlet.gameCanvas.paint(g);
                    Mod.CuongLe.MainMod.RecordRenderedFrame();
				}
				finally
				{
					g.reset();
					ScaleGUI.EndGUI();
				}
			}
		}
	}

	public void setsizeChange()
	{
		if (!isRun)
		{
			Screen.orientation = ScreenOrientation.AutoRotation;
			Application.runInBackground = true;
			base.useGUILayout = false;
			isCompactDevice = detectCompactDevice();
			if (main == null)
			{
				main = this;
			}
			isRun = true;
			ScaleGUI.initScaleGUI();
			if (isPC)
			{
				IMEI = SystemInfo.deviceUniqueIdentifier;
			}
			else
			{
				IMEI = GetMacAddress();
			}
			isPC = true;
			if (isPC)
			{
				Screen.fullScreen = Application.platform == RuntimePlatform.Android;
			}
			if (isWindowsPhone)
			{
				typeClient = 6;
			}
			if (isPC)
			{
				typeClient = 4;
			}
			if (IphoneVersionApp)
			{
				typeClient = 5;
			}
			if (iPhoneSettings.generation == iPhoneGeneration.iPodTouch4Gen)
			{
				isIpod = true;
			}
			if (iPhoneSettings.generation == iPhoneGeneration.iPhone4)
			{
				isIphone4 = true;
			}
			g = new mGraphics();
			midlet = new GameMidlet();
			TileMap.loadBg();
			Paint.loadbg();
			PopUp.loadBg();
			GameScr.loadBg();
			InfoMe.gI().loadCharId();
			Panel.loadBg();
			Menu.loadBg();
			Key.mapKeyPC();
			SoundMn.gI().loadSound(TileMap.mapID);
			g.CreateLineMaterial();
		}
	}

	public static void setBackupIcloud(string path)
	{
	}

	public string GetMacAddress()
	{
		string empty = string.Empty;
		NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
		for (int i = 0; i < allNetworkInterfaces.Length; i++)
		{
			PhysicalAddress physicalAddress = allNetworkInterfaces[i].GetPhysicalAddress();
			if (physicalAddress.ToString() != string.Empty)
			{
				return physicalAddress.ToString();
			}
		}
		return string.Empty;
	}

	public void doClearRMS()
	{
		if (isPC)
		{
			int num = Rms.loadRMSInt("lastZoomlevel");
			if (num != mGraphics.zoomLevel)
			{
				Rms.clearRMS();
				Rms.saveRMSInt("lastZoomlevel", mGraphics.zoomLevel);
				Rms.saveRMSInt("levelScreenKN", level);
			}
		}
	}

	public static void closeKeyBoard()
	{
		if (TouchScreenKeyboard.visible)
		{
			TField.kb.active = false;
			TField.kb = null;
		}
	}

	private void FixedUpdate()
	{
		Rms.update();
		count++;
		if (count >= 10)
		{
			if (up == 0)
			{
				timeup = mSystem.currentTimeMillis();
			}
			else if (mSystem.currentTimeMillis() - timeup > 1000)
			{
				upmax = up;
				up = 0;
				timeup = mSystem.currentTimeMillis();
			}
			up++;
			setsizeChange();
			ipKeyboard.update();
			GameMidlet.gameCanvas.update();
			Image.update();
			DataInputStream.update();
			SMS.update();
			Net.update();
			f++;
			if (f > 8)
			{
				f = 0;
			}
			if (!isPC)
			{
				int num = 1 / a;
			}
		}
	}

	private void Update()
	{
		MapNavigation.AdvancePlanning();
	}

    private bool HandleAccountKeyboard()
    {
        if (!isPC || !(GameCanvas.currentScreen is LoginScr
            || GameCanvas.currentScreen is Assets.src.g.ClientInput)) return false;

        Event keyEvent = Event.current;
        if (keyEvent.type == EventType.KeyDown) {
            if (string.IsNullOrEmpty(Input.compositionString)) {
                int code = 0;
                if (!keyEvent.control && !keyEvent.command && keyEvent.character >= ' ') {
                    // Unity may emit a physical KeyDown with no character, then a
                    // separate text event. Only committed text may insert a letter.
                    code = keyEvent.character;
                } else {
                    switch (keyEvent.keyCode) {
                        case KeyCode.Backspace: code = -8; break;
                        case KeyCode.Return:
                        case KeyCode.KeypadEnter: code = -5; break;
                        case KeyCode.Tab: code = -26; break;
                        case KeyCode.LeftArrow: code = 14; break;
                        case KeyCode.RightArrow: code = 15; break;
                        case KeyCode.UpArrow: code = -1; break;
                        case KeyCode.DownArrow: code = -2; break;
                        case KeyCode.F1: code = -21; break;
                        case KeyCode.F2: code = -22; break;
                    }
                }
                if (code != 0) GameMidlet.gameCanvas.keyPressedz(code);
            }
            keyEvent.Use();
        } else if (keyEvent.type == EventType.KeyUp) {
            int code = MyKeyMap.map(keyEvent.keyCode);
            if (code != 0) GameMidlet.gameCanvas.keyReleasedz(code);
            keyEvent.Use();
        }
        return true;
    }

	private void checkInput()
	{
		ScaleGUI.UpdateHudInsets();
		Vector2 rawPoint = new Vector2(Input.mousePosition.x, Screen.height - Input.mousePosition.y);
		Vector2 guiPoint = ScaleGUI.ToGuiPoint(rawPoint);
		int pointerX = (int)(guiPoint.x / mGraphics.zoomLevel);
		int pointerY = (int)(guiPoint.y / mGraphics.zoomLevel) + mGraphics.addYWhenOpenKeyBoard;
		bool mobileInput = Hud.MobileCombatPointers.Poll();
		bool combatInput = !mobileInput && Hud.CombatPcPointer.Poll(rawPoint,new Vector2(pointerX,pointerY));
        PollLegacyPointer(mobileInput,combatInput,rawPoint,guiPoint,pointerX,pointerY);
        // Text comes from the OS/IME character event, not the physical key map.
        if (isPC && GameCanvas.currentScreen == GameScr.instance && ChatTextField.gI().isShow && GameCanvas.currentDialog == null) {
            Input.imeCompositionMode = IMECompositionMode.On;
            if (Event.current.type == EventType.KeyDown) {
                ChatTextField chat = ChatTextField.gI();
                bool composing = !string.IsNullOrEmpty(Input.compositionString);
                if (!composing) {
                    if (Event.current.keyCode == KeyCode.Return || Event.current.keyCode == KeyCode.KeypadEnter) chat.perform(8000, null);
                    else if (Event.current.keyCode == KeyCode.Escape) chat.perform(8001, null);
                    else if (Event.current.keyCode == KeyCode.Backspace) chat.keyPressed(-8);
                    else if (Event.current.keyCode == KeyCode.LeftArrow) chat.keyPressed(14);
                    else if (Event.current.keyCode == KeyCode.RightArrow) chat.keyPressed(15);
                    else if ((Event.current.control || Event.current.command) && Event.current.keyCode == KeyCode.V) chat.InsertDesktopText(GUIUtility.systemCopyBuffer);
                    else if (!Event.current.control && !Event.current.command && Event.current.character >= ' ') chat.InsertDesktopText(Event.current.character.ToString());
                }
                Event.current.Use();
            }
            return;
        }
        Input.imeCompositionMode = IMECompositionMode.Auto;
        bool accountKeyboard = HandleAccountKeyboard();
        if (!accountKeyboard && Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Escape
            && GameCanvas.IsGameplayPanelActive && GameCanvas.panel.AcceptsFunctionsInput)
        {
            GameCanvas.keyPressed[13] = true;
            Event.current.Use();
        }
		if (!accountKeyboard && Input.anyKeyDown && Event.current.type == EventType.KeyDown)
		{
			int num = MyKeyMap.map(Event.current.keyCode);
			if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
			{
				switch (Event.current.keyCode)
				{
				case KeyCode.Alpha2:
					num = 64;
					break;
				case KeyCode.Minus:
					num = 95;
					break;
				}
			}
			if (num != 0)
			{
				GameMidlet.gameCanvas.keyPressedz(num);
			}
		}
		if (!accountKeyboard && Event.current.type == EventType.KeyUp)
		{
			int num2 = MyKeyMap.map(Event.current.keyCode);
			if (num2 != 0)
			{
				GameMidlet.gameCanvas.keyReleasedz(num2);
			}
		}
		if (isPC)
		{
			int x2 = (int)guiPoint.x / mGraphics.zoomLevel;
			int y2 = (int)guiPoint.y / mGraphics.zoomLevel;
            PollDesktopWheel(x2,y2);
		}
	}

    private void PollLegacyPointer(bool mobileInput,bool combatInput,Vector2 rawPoint,Vector2 guiPoint,int pointerX,int pointerY)
    {
        if(lastLegacyPointerFrame==Time.frameCount)return;
        lastLegacyPointerFrame=Time.frameCount;
		if (combatInput) pointerInViewport = false;
		if (!mobileInput && !combatInput && Input.GetMouseButtonDown(0))
		{
			pointerInViewport = ScaleGUI.Viewport.Contains(rawPoint);
			if (pointerInViewport) GameMidlet.gameCanvas.pointerPressed(pointerX, pointerY);
			lastMousePos = guiPoint / mGraphics.zoomLevel;
		}
		if (!mobileInput && !combatInput && Input.GetMouseButton(0) && pointerInViewport)
		{
			GameMidlet.gameCanvas.pointerDragged(pointerX, pointerY);
			lastMousePos = guiPoint / mGraphics.zoomLevel;
		}
		if (!mobileInput && !combatInput && Input.GetMouseButtonUp(0) && pointerInViewport)
		{
			lastMousePos = guiPoint / mGraphics.zoomLevel;
			GameMidlet.gameCanvas.pointerReleased(pointerX, pointerY);
			pointerInViewport = false;
		}
    }

    private void PollDesktopWheel(int x,int y)
    {
        GameMidlet.gameCanvas.pointerMouse(x,y);
        // OnGUI runs Layout/Repaint/input events in one Unity frame. Consume the axis once.
        if(lastWheelInputFrame==Time.frameCount)return;
        lastWheelInputFrame=Time.frameCount;
        GameMidlet.gameCanvas.scrollMouse((int)(Input.GetAxis("Mouse ScrollWheel")*10f));
    }

	private void OnApplicationQuit()
	{
		Hud.MapListsHud.FlushModePreference();
		Debug.LogWarning("APP QUIT");
		GameCanvas.bRun = false;
		Session_ME.gI().close();
		Session_ME2.gI().close();
		if (isPC)
		{
			Application.Quit();
		}
	}

	private void OnApplicationPause(bool paused)
	{
		if (paused) Hud.MapListsHud.FlushModePreference();
        if (!paused) Hud.BuffIconProtocol.RequestResync();
		if (paused && Hud.HudLayout.IsMobileLayout) Hud.MobileCombatPointers.Cancel();
		if (paused && !Hud.HudLayout.IsMobileLayout) { Hud.CombatPcPointer.Cancel(); Hud.TargetInfoHud.ClearShapes(); }
		isResume = false;
		if (paused)
		{
			if (GameCanvas.isWaiting())
			{
				isQuitApp = true;
			}
		}
		else
		{
			isResume = true;
		}
		if (TouchScreenKeyboard.visible)
		{
			TField.kb.active = false;
			TField.kb = null;
		}
		if (isQuitApp)
		{
			Application.Quit();
		}
	}

	public static void exit()
	{
		if (isPC)
		{
			main.OnApplicationQuit();
		}
		else
		{
			a = 0;
		}
	}

	public static bool detectCompactDevice()
	{
		if (iPhoneSettings.generation == iPhoneGeneration.iPhone || iPhoneSettings.generation == iPhoneGeneration.iPhone3G || iPhoneSettings.generation == iPhoneGeneration.iPodTouch1Gen || iPhoneSettings.generation == iPhoneGeneration.iPodTouch2Gen)
		{
			return false;
		}
		return true;
	}

	public static bool checkCanSendSMS()
	{
		if (iPhoneSettings.generation == iPhoneGeneration.iPhone3GS || iPhoneSettings.generation == iPhoneGeneration.iPhone4 || iPhoneSettings.generation > iPhoneGeneration.iPodTouch4Gen)
		{
			return true;
		}
		return false;
	}
}
