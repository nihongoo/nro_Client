using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

internal static class RememberedAccountVault
{
    private static bool? androidSupported;

    internal static bool Supported
    {
        get
        {
            if (Application.platform == RuntimePlatform.Android)
            {
                if (!androidSupported.HasValue)
                {
                    try
                    {
                        using (var vault = new AndroidJavaClass("com.nro.security.RememberedAccountVault"))
                            androidSupported = vault.CallStatic<bool>("supported");
                    }
                    catch (Exception) { androidSupported = false; }
                }
                return androidSupported.Value;
            }
            return Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.WindowsEditor
                || Application.platform == RuntimePlatform.IPhonePlayer;
        }
    }

    internal static string Read(string key)
    {
        if (Application.platform == RuntimePlatform.Android) return Android<string>("read", key);
#if UNITY_IOS && !UNITY_EDITOR
        IntPtr value = NroAccountRead(key);
        try { return Marshal.PtrToStringAnsi(value); }
        finally { if (value != IntPtr.Zero) NroAccountFree(value); }
#else
        string path = WindowsPath(key);
        return Supported && File.Exists(path) ? Encoding.ASCII.GetString(WindowsProtect(File.ReadAllBytes(path), false)) : null;
#endif
    }

    internal static void Write(string key, string token)
    {
        if (!Supported) throw new PlatformNotSupportedException();
        if (Application.platform == RuntimePlatform.Android)
        {
            if (!Android<bool>("write", key, token)) throw new IOException("Android account vault write failed.");
            return;
        }
#if UNITY_IOS && !UNITY_EDITOR
        if (NroAccountWrite(key, token) == 0) throw new IOException("iOS account vault write failed.");
#else
        WriteAtomic(WindowsPath(key), WindowsProtect(Encoding.ASCII.GetBytes(token), true));
#endif
    }

    internal static void Remove(string key)
    {
        if (!Supported) return;
        if (Application.platform == RuntimePlatform.Android)
        {
            if (!Android<bool>("remove", key)) throw new IOException("Android account vault removal failed.");
            return;
        }
#if UNITY_IOS && !UNITY_EDITOR
        if (NroAccountRemove(key) == 0) throw new IOException("iOS account vault removal failed.");
#else
        File.Delete(WindowsPath(key));
#endif
    }

    internal static void WriteAtomic(string path, byte[] bytes)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        string temporary = path + ".tmp";
        using (var stream = new FileStream(temporary, FileMode.Create, FileAccess.Write, FileShare.None))
        {
            stream.Write(bytes, 0, bytes.Length);
            stream.Flush(true);
        }
        if (File.Exists(path)) File.Replace(temporary, path, null);
        else File.Move(temporary, path);
    }

    private static string WindowsPath(string key) => Path.Combine(Application.persistentDataPath, "remembered-tokens", key);

    private static T Android<T>(string method, params string[] arguments)
    {
        using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        using (var context = player.GetStatic<AndroidJavaObject>("currentActivity"))
        using (var vault = new AndroidJavaClass("com.nro.security.RememberedAccountVault"))
        {
            var args = new object[arguments.Length + 1];
            args[0] = context;
            Array.Copy(arguments, 0, args, 1, arguments.Length);
            return vault.CallStatic<T>(method, args);
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Blob { internal int Size; internal IntPtr Bytes; }

    [DllImport("Crypt32.dll", SetLastError = true)]
    private static extern bool CryptProtectData(ref Blob input, IntPtr description, IntPtr entropy, IntPtr reserved,
        IntPtr prompt, int flags, out Blob output);
    [DllImport("Crypt32.dll", SetLastError = true)]
    private static extern bool CryptUnprotectData(ref Blob input, IntPtr description, IntPtr entropy, IntPtr reserved,
        IntPtr prompt, int flags, out Blob output);
    [DllImport("Kernel32.dll")]
    private static extern IntPtr LocalFree(IntPtr address);

    private static byte[] WindowsProtect(byte[] bytes, bool encrypt)
    {
        var input = new Blob { Size = bytes.Length, Bytes = Marshal.AllocHGlobal(bytes.Length) };
        Blob output = default;
        try
        {
            Marshal.Copy(bytes, 0, input.Bytes, bytes.Length);
            const int uiForbidden = 1;
            bool success = encrypt
                ? CryptProtectData(ref input, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, uiForbidden, out output)
                : CryptUnprotectData(ref input, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, uiForbidden, out output);
            if (!success) throw new IOException("Windows account vault access failed.");
            var result = new byte[output.Size];
            Marshal.Copy(output.Bytes, result, 0, result.Length);
            return result;
        }
        finally
        {
            Array.Clear(bytes, 0, bytes.Length);
            Marshal.FreeHGlobal(input.Bytes);
            if (output.Bytes != IntPtr.Zero) LocalFree(output.Bytes);
        }
    }

#if UNITY_IOS && !UNITY_EDITOR
    [DllImport("__Internal")] private static extern int NroAccountWrite(string key, string token);
    [DllImport("__Internal")] private static extern IntPtr NroAccountRead(string key);
    [DllImport("__Internal")] private static extern int NroAccountRemove(string key);
    [DllImport("__Internal")] private static extern void NroAccountFree(IntPtr value);
#endif
}
