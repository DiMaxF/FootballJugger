using UnityEditor;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static GameObject PlayAudio(AudioClip clip, Audio.Type type = Audio.Type.Sound)
    {
        if (!clip) return null;
        var aObj = new GameObject { name = clip.name };
        var audio = aObj.AddComponent<AudioSource>();
        audio.clip = clip;
        audio.Play();
        audio.loop = type == Audio.Type.Music;
        audio.volume = Audio.GetValue(type) ? 1 : 0;
        if (type != Audio.Type.Music) Destroy(aObj, clip.length);
        return aObj;
    }

}

public static class Audio
{
    public enum Type
    {
        Sound,
        Music
    }

    public static void SetValue(Type type, bool value)
    {
        PlayerPrefs.SetInt(type.ToString(), value ? 1 : 0);
    }

    public static bool GetValue(Type type)
    {
        return PlayerPrefs.GetInt(type.ToString(), 1) == 1;
    }

}