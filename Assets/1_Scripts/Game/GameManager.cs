using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Leaderboard leaderboard;
    [SerializeField] private BallController ballController;
    [SerializeField] private GameData gameData;
    [SerializeField] private View challengeView;
    [SerializeField] private Text scoreText;
    [SerializeField] private Animation bonusTextAnimation;
    [SerializeField] private Animation comboAnimationText;
    [SerializeField] private Text recordText;
    [SerializeField] private Text totalHitsText;
    [SerializeField] private ScreenController uiController;
    [Header("Audio")]
    [SerializeField] private AudioClip clickClip;
    [SerializeField] private AudioClip winClip;
    [SerializeField] private AudioClip gameOverClip;
    [SerializeField] private AudioClip loopClip;

    private int currentScore;
    private bool gameOver;
    private GameObject loop;

    private Challenge challenge;

    private void Start()
    {
        if (gameData.SelectedChallenge() != null)
        {
            challenge = gameData.SelectedChallenge();
        }
        scoreText.text = "0";
        loop = AudioManager.PlayAudio(loopClip, Audio.Type.Music);
    }

    public void AddScore(int pointsToAdd)
    {
        var startScore = currentScore;
        DOTween.To(() => startScore, x =>
        {
            currentScore = x;
            scoreText.text = currentScore.ToString();
        }, currentScore + pointsToAdd, 0.5f).SetEase(Ease.OutQuad);
        var cBonus = Instantiate(bonusTextAnimation, scoreText.transform.parent);
        cBonus.Animate(pointsToAdd);
        if (challenge != null && challenge.type == ChallengeType.Hit && currentScore >= challenge.target)
        {
            GameCompleted();
        }

    }

    public void ShowCombo(int combo)
    {
        var bonus = Instantiate(comboAnimationText, scoreText.transform.parent);
        bonus.Animate(combo);
        if (challenge != null && challenge.type == ChallengeType.Combo && combo >= challenge.target) GameCompleted();
    }



    public void ShowPause(bool value)
    {
        if (value)
        {
            Time.timeScale = 0;
            uiController.ShowOverlay("Pause");
            ballController.Enabled(false);
        }
        else
        {
            if(!gameOver) Time.timeScale = 1;
            uiController.Back();
            ballController.Enabled(true);
        }
        AudioManager.PlayAudio(clickClip);
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ShowSettings(bool value)
    {
        if (!uiController.isActive("Pause"))
        {
            ShowPause(value);
            uiController.Back();
        }
        if (value) uiController.ShowOverlay("Settings");
        else uiController.Back();
    }

    public void ShowBalls(bool value)
    {
        ShowPause(value);
        uiController.Back();
        if (value) uiController.ShowOverlay("Balls");
        else uiController.Back();
    }

    public void GameOver()
    {
        gameOver = true;
        ShowPause(true);
        uiController.HideAll();
        uiController.Show("GameOver");
        totalHitsText.text = $"{currentScore}";
        Destroy(loop);
        AudioManager.PlayAudio(gameOverClip);
        if(gameData.record < currentScore)
        {
            gameData.record = currentScore;
        }
        if (currentScore > 0) NativeShell.SaveScore(currentScore);
    }

    public void GameCompleted()
    {
        gameOver = true;
        ShowPause(true);
        uiController.HideAll();
        uiController.Show("GameCompleted");
        challenge.done = true;
        gameData.SelectedChallenge().done = true;
        challengeView.Init(challenge);
        challengeView.UpdateUI();
        Destroy(loop);
        AudioManager.PlayAudio(winClip);
        if (gameData.record < currentScore)
        {
            gameData.record = currentScore;
        }
        if (currentScore > 0) NativeShell.SaveScore(currentScore);
    }

    public void ShareScore() => NativeShell.Share(currentScore);
}
