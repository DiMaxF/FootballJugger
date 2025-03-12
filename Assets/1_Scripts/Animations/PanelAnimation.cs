using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PanelAnimation : Animation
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

        if (panel == null)
        {
            Debug.LogError("One or more animation targets not found!");
            return;
        }

        Vector3 panelTarget = panel.localPosition;

        panel.localPosition = panelTarget + Vector3.down * 500f;

        panel.DOKill();
        Sequence sequence = DOTween.Sequence();
        sequence.Append(panel.DOLocalMove(panelTarget + Vector3.up * 50f, 0.5f)
            .SetEase(Ease.OutQuad))
            .Append(panel.DOLocalMove(panelTarget - Vector3.up * 20f, 0.2f)
                .SetEase(Ease.InQuad))
            .Append(panel.DOLocalMove(panelTarget, 0.1f)
                .SetEase(Ease.OutQuad))
            .SetUpdate(true);

    }
}
