using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class BonusTextAnimation : Animation
{
    private Text text;

    public override void Animate<T>(T param)
    {
        text = GetComponent<Text>();
        text.text = $"+{param}";
        text.color = Color.white;

        Vector2 startPos = text.rectTransform.anchoredPosition + new Vector2(0, -50f);
        text.rectTransform.anchoredPosition = startPos;

        Sequence sequence = DOTween.Sequence();
        sequence.Append(text.rectTransform.DOAnchorPosY(startPos.y + 100f, 0.7f).SetEase(Ease.OutQuad))
                .Join(text.transform.DOScale(1.5f, 0.3f).SetEase(Ease.OutQuad).SetLoops(2, LoopType.Yoyo))
                .Join(text.DOColor(Color.clear, 0.7f).SetDelay(0.3f))
                .OnComplete(() =>
                {
                    Destroy(text.gameObject);
                });
    }
}
