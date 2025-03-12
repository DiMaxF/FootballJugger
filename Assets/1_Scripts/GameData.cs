using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GameData", menuName = "Scriptable Objects/Game Data")]
public class GameData : ScriptableObject
{
    #region Challenges

    public List<Challenge> challenges;
    public int selectedChallengeId
    {
        get => PlayerPrefs.GetInt("SelectedChallengeId", -1);
        set => PlayerPrefs.SetInt("SelectedChallengeId", value);
    }

    public void SelectChallenge(Challenge challenge)
    {
        selectedChallengeId = challenges.FindIndex(el => el == challenge);
        Debug.Log($"selectedChallengeId {selectedChallengeId}");
        Debug.Log($"name {SelectedChallenge().name}");
    }

    public void SimpleMod() => selectedChallengeId = -1;

    public Challenge SelectedChallenge()
    {
        return selectedChallengeId > -1 ? challenges[selectedChallengeId] : null;
    }

    #endregion

    #region Balls

    public List<Ball> balls;

    public int selectedBallId
    {
        get => PlayerPrefs.GetInt("SelectedBallId");
        set => PlayerPrefs.SetInt("SelectedBallId", value);
    }

    public void SelectBall(Ball ball)
    {
        selectedBallId = balls.FindIndex(el => el == ball);
    }

    public Ball SelectedBall() => balls[selectedBallId];


    #endregion

    public int selectedGameMode
    {
        get => PlayerPrefs.GetInt("SelectedGameMode");
        set => PlayerPrefs.SetInt("SelectedGameMode", value);
    }

    public int record
    {
        get => PlayerPrefs.GetInt("Record");
        set => PlayerPrefs.SetInt("Record", value);
    }
}


public enum GameMods
{
    Challenges,
    Simple,
    VariousBalls
}