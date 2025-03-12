using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Challenge", menuName = "Scriptable Objects/Challenge")]
public class Challenge : ScriptableObject
{
    public bool done
    {
        get => PlayerPrefs.GetInt($"{name}-{type}-{target}") == 1;
        set => PlayerPrefs.SetInt($"{name}-{type}-{target}", value ? 1 : 0);
    }

    public ChallengeType type;
    public int target;
}


public enum ChallengeType
{
    Hit,
    Combo
}