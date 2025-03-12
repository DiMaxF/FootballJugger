using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Challenges : ViewController
{
    private void OnEnable()
    {
        UpdateViews(gameData.challenges);
    }

    public override void ExtraInit<TView, TData>(TView view, TData data)
    {
        if(view is ChallengeView challengeView)
        {
            challengeView.OnClick += PlayChallenge;
        }
    }

    private void PlayChallenge(Challenge challenge)
    {
        gameData.SelectChallenge(challenge);
        SceneManager.LoadScene("Game");
    }
}
