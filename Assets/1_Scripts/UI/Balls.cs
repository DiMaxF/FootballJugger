using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Balls : ViewController
{
    [SerializeField] private UnityEvent onSelect;
    private void OnEnable()
    {
        UpdateViews(gameData.balls);
    }

    public override void ExtraInit<TView, TData>(TView view, TData data)
    {
        if (view is BallView ballView)
        {
            ballView.OnClick += SelectBall;
        }
    }

    private void SelectBall(Ball ball)
    {
        gameData.SelectBall(ball);
        UpdateViews(gameData.balls);
        onSelect?.Invoke();
    }
}
