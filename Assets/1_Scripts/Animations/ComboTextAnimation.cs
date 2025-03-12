using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ComboTextAnimation : Animation
{
    public override void Animate<T>(T param)
    {
        var comboText = transform.Find("ComboText").GetComponent<Text>();
        var comboBackground = GetComponent<Image>();
        var xImage = transform.Find("X").GetComponent<Image>();
        comboText.text = param.ToString();
        comboBackground.color = new Color(1, 1, 1, 0); 
        xImage.color = new Color(1, 1, 1, 0); 
        xImage.rectTransform.anchoredPosition = new Vector2(-100f, -25); 

        Sequence backgroundSequence = DOTween.Sequence();
        backgroundSequence.Append(comboBackground.DOColor(Color.white, 0.3f)) 
                         .Join(comboBackground.transform.DOScale(1.2f, 0.3f).SetEase(Ease.OutBack)) 
                         .Append(comboBackground.transform.DOScale(1f, 0.2f).SetEase(Ease.InQuad))
                         .SetLoops(1);

        comboText.transform.localScale = Vector3.zero;
        comboText.DOColor(Color.white, 0.2f).From(Color.clear); 
        comboText.transform.DOScale(1.5f, 0.3f).SetEase(Ease.OutBounce); 

        Sequence xSequence = DOTween.Sequence();
        xSequence.Append(xImage.rectTransform.DOAnchorPosX(-50, 0.3f).SetEase(Ease.OutQuad)) 
                 .Join(xImage.DOColor(Color.white, 0.3f).From(Color.clear)) 
                 .Append(xImage.transform.DORotate(new Vector3(0, 0, 360), 0.4f, RotateMode.FastBeyond360).SetEase(Ease.InOutQuad))
                 .SetLoops(1);
        comboText.DOColor(Color.clear, 0.2f).SetDelay(0.8f);
        xImage.DOColor(Color.clear, 0.2f).SetDelay(0.8f);
        comboBackground.DOColor(Color.clear, 0.2f).SetDelay(0.8f);
        Destroy(gameObject, 1);
    }
}
