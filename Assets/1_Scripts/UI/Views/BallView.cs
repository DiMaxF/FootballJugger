using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BallView : View
{
    [SerializeField] private Image sprite;
    [SerializeField] private Button button;
    Ball ball;
    public event Action<Ball> OnClick;
    public override void Init<T>(T data)
    {
        if (data is Ball ball)
        {
            this.ball = ball;
            button.onClick.AddListener(() => OnClick?.Invoke(this.ball));
        }
    }

    public override void UpdateUI()
    {
        sprite.sprite = ball.sprite;
    }
}
