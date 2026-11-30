using System.Runtime.InteropServices;

public static class NativeShell
{
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] static extern void NativeShell_SaveScore(int score);
    [DllImport("__Internal")] static extern void NativeShell_Share(int score);
    [DllImport("__Internal")] static extern void NativeShell_Vibrate();
#endif

    public static void SaveScore(int score)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        NativeShell_SaveScore(score);
#endif
    }

    public static void Share(int score)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        NativeShell_Share(score);
#endif
    }

    public static void Vibrate()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        NativeShell_Vibrate();
#endif
    }
}
