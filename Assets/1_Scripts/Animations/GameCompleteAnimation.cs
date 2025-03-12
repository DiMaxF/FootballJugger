using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameCompleteAnimation : Animation
{
    private void OnEnable()
    {
        Animate("");
    }
    public override void Animate<T>(T param)
    {
        var canvasGroup = gameObject.GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0;
        canvasGroup.DOFade(1, 0.5f).SetUpdate(true);
        Transform panel = transform.Find("Panel");
        Transform titleTransform = transform.Find("Title");
        if (titleTransform == null)
        {
            Debug.LogError("Title transform not found!");
            return;
        }
        Transform starsTransform = titleTransform.Find("Stars");
        if (starsTransform == null)
        {
            Debug.LogError("Stars transform not found!");
            return;
        }
        Vector3 panelTarget = panel.localPosition;

        panel.localPosition = panelTarget + Vector3.down * 500f;
        panel.DOLocalMove(panelTarget, 0.5f)
       .SetEase(Ease.OutBack)
       .SetUpdate(true);

        int starCount = starsTransform.childCount;
        for (int i = 0; i < starCount; i++)
        {
            Transform star = starsTransform.GetChild(i);

            Vector3 initialPosition = star.localPosition;

            star.localPosition = initialPosition + Vector3.down * 100f; 
            star.GetComponent<Image>().color = new Color(1, 1, 1, 0);

            Sequence starSequence = DOTween.Sequence();
            starSequence.SetUpdate(true);
            starSequence.AppendInterval(i * 0.2f);

            starSequence.Append(
                star.DOLocalMove(initialPosition, 0.5f)
                    .SetEase(Ease.OutBack)
            );
            starSequence.Join(
                star.GetComponent<Image>().DOFade(1f, 0.5f)
                    .SetEase(Ease.InOutQuad)
            );
        }
    }

}
