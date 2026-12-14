using System.Collections.Generic;
using UnityEngine;

public class ScaleGUI
{
	public static bool scaleScreen;

	public static float WIDTH;

	public static float HEIGHT;

	private static List<Matrix4x4> stack = new List<Matrix4x4>();
	private static Rect windowSafeArea;
	private static float nextInsetsRead;
	private static int insetWidth, insetHeight;
	private static bool insetFullscreen;
	private static bool insetWarningLogged;
	private static int hudInsetsFrame = -1;
	// Device Simulator exposes Screen.safeArea in the Editor, without Android JNI.
	private static bool UseSafeArea => Application.platform == RuntimePlatform.Android || Application.isEditor;

	public static Rect Viewport => new Rect(0, 0, Screen.width, Screen.height);

	// Keep the render viewport full-size and pass only the edge padding to HUD layout.
	internal static void UpdateHudInsets()
	{
		if (hudInsetsFrame == Time.frameCount || !UseSafeArea || !Hud.HudLayout.IsMobileLayout) return;
		hudInsetsFrame = Time.frameCount;
		Rect screen = Viewport;
		if (screen.width <= 0) return;
		if (!Application.isEditor && (Time.realtimeSinceStartup >= nextInsetsRead
			|| insetWidth != Screen.width || insetHeight != Screen.height || insetFullscreen != Screen.fullScreen))
			ReadWindowInsets();
		Rect safe = FitViewport(screen, Screen.safeArea, Application.isEditor ? screen : windowSafeArea);
		float logicalPerPixel = GameCanvas.w / screen.width;
		Hud.HudLayout.SetControlInsets(Mathf.Ceil(safe.xMin * logicalPerPixel),
			Mathf.Ceil((screen.width - safe.xMax) * logicalPerPixel));
	}

	internal static Rect FitViewport(Rect screen, Rect unitySafeArea, Rect nativeSafeArea)
	{
		if (unitySafeArea.width <= 0 || unitySafeArea.height <= 0) unitySafeArea = screen;
		if (nativeSafeArea.width <= 0 || nativeSafeArea.height <= 0) nativeSafeArea = screen;
		float left = Mathf.Max(0, Mathf.Max(unitySafeArea.xMin, nativeSafeArea.xMin));
		float bottom = Mathf.Max(0, Mathf.Max(unitySafeArea.yMin, nativeSafeArea.yMin));
		float right = Mathf.Min(screen.width, Mathf.Min(unitySafeArea.xMax, nativeSafeArea.xMax));
		float top = Mathf.Min(screen.height, Mathf.Min(unitySafeArea.yMax, nativeSafeArea.yMax));
		if (right <= left || top <= bottom) return screen;
		// Reserve the same space on both landscape edges when a cutout is only on one side.
		float side = Mathf.Max(left, screen.width - right);
		if (screen.width > screen.height && side * 2 < screen.width)
		{
			left = side;
			right = screen.width - side;
		}
		return new Rect(left, screen.height - top, right - left, top - bottom);
	}

	private static void ReadWindowInsets()
	{
		insetWidth = Screen.width;
		insetHeight = Screen.height;
		insetFullscreen = Screen.fullScreen;
		nextInsetsRead = Time.realtimeSinceStartup + 0.5f;
		windowSafeArea = new Rect(0, 0, insetWidth, insetHeight);
		try
		{
			int sdk;
			using (AndroidJavaClass version = new AndroidJavaClass("android.os.Build$VERSION"))
				sdk = version.GetStatic<int>("SDK_INT");
			if (sdk < 28) return;
			using (AndroidJavaClass unity = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
			using (AndroidJavaObject activity = unity.GetStatic<AndroidJavaObject>("currentActivity"))
			using (AndroidJavaObject window = activity.Call<AndroidJavaObject>("getWindow"))
			using (AndroidJavaObject decor = window.Call<AndroidJavaObject>("getDecorView"))
			{
				// When Unity already has a smaller Player window, safeArea is window-relative.
				// Applying full-window native insets there would reserve the same space twice.
				if (decor.Call<int>("getWidth") != insetWidth || decor.Call<int>("getHeight") != insetHeight) return;
				using (AndroidJavaObject rootInsets = decor.Call<AndroidJavaObject>("getRootWindowInsets"))
				{
					if (rootInsets == null) return;
					int left = 0, right = 0, top = 0, bottom = 0;
					using (AndroidJavaObject cutout = rootInsets.Call<AndroidJavaObject>("getDisplayCutout"))
					{
						if (cutout != null)
						{
							left = cutout.Call<int>("getSafeInsetLeft");
							right = cutout.Call<int>("getSafeInsetRight");
							top = cutout.Call<int>("getSafeInsetTop");
							bottom = cutout.Call<int>("getSafeInsetBottom");
						}
					}
					if (!insetFullscreen && sdk >= 30)
					{
						using (AndroidJavaClass type = new AndroidJavaClass("android.view.WindowInsets$Type"))
						using (AndroidJavaObject bars = rootInsets.Call<AndroidJavaObject>("getInsets", type.CallStatic<int>("systemBars")))
						{
							left = Mathf.Max(left, bars.Get<int>("left"));
							right = Mathf.Max(right, bars.Get<int>("right"));
							top = Mathf.Max(top, bars.Get<int>("top"));
							bottom = Mathf.Max(bottom, bars.Get<int>("bottom"));
						}
					}
					windowSafeArea = new Rect(left, bottom, insetWidth - left - right, insetHeight - top - bottom);
				}
			}
		}
		catch (System.Exception ex)
		{
			if (!insetWarningLogged) Debug.LogWarning("Android window insets unavailable; using Screen.safeArea (" + ex.GetType().Name + ").");
			insetWarningLogged = true;
		}
	}

	public static Vector2 MapToLogical(Vector2 point, Rect viewport, float logicalWidth, float logicalHeight)
	{
		return new Vector2((point.x - viewport.x) * logicalWidth / viewport.width,
			(point.y - viewport.y) * logicalHeight / viewport.height);
	}

	public static Vector2 ToGuiPoint(Vector2 point)
	{
		if (!UseSafeArea) return point;
		return MapToLogical(point, Viewport, WIDTH, HEIGHT);
	}

	public static void initScaleGUI()
	{
		Cout.println("Init Scale GUI: Screen.w=" + Screen.width + " Screen.h=" + Screen.height);
		WIDTH = Screen.width;
		HEIGHT = Screen.height;
		scaleScreen = false;
		if (Screen.width <= 1200)
		{
		}
	}

	public static void BeginGUI()
	{
		stack.Add(GUI.matrix);
		if (UseSafeArea)
		{
			Rect viewport = Viewport;
			GUI.matrix *= Matrix4x4.TRS(new Vector3(viewport.x, viewport.y, 0), Quaternion.identity,
				new Vector3(viewport.width / WIDTH, viewport.height / HEIGHT, 1));
			return;
		}
		if (scaleScreen)
		{
			Matrix4x4 matrix4x = default(Matrix4x4);
			float num = Screen.width;
			float num2 = Screen.height;
			float num3 = num / num2;
			float num4 = 1f;
			Vector3 zero = Vector3.zero;
			num4 = ((!(num3 < WIDTH / HEIGHT)) ? ((float)Screen.height / HEIGHT) : ((float)Screen.width / WIDTH));
			matrix4x.SetTRS(zero, Quaternion.identity, Vector3.one * num4);
			GUI.matrix *= matrix4x;
		}
	}

	public static void EndGUI()
	{
		if (stack.Count > 0)
		{
			GUI.matrix = stack[stack.Count - 1];
			stack.RemoveAt(stack.Count - 1);
		}
	}

	public static float scaleX(float x)
	{
		if (!scaleScreen)
		{
			return x;
		}
		x = x * WIDTH / (float)Screen.width;
		return x;
	}

	public static float scaleY(float y)
	{
		if (!scaleScreen)
		{
			return y;
		}
		y = y * HEIGHT / (float)Screen.height;
		return y;
	}
}
