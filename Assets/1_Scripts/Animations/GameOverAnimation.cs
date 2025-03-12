using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameOverAnimation : Animation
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
        Transform chel = transform.Find("Chel");
        Transform totalHits = transform.Find("TotalHits");

        if (panel == null || chel == null || totalHits == null)
        {
            Debug.LogError("One or more animation targets not found!");
            return;
        }

        Vector3 panelTarget = panel.localPosition;
        Vector3 chelTarget = chel.localPosition;
        Vector3 totalHitsTarget = totalHits.localPosition;

        panel.localPosition = panelTarget + Vector3.down * 500f;
        totalHits.localPosition = totalHitsTarget + Vector3.down * 500f; 
        chel.localPosition = chelTarget + Vector3.down * 500f + Vector3.right * 500f; 

        panel.DOKill();
        chel.DOKill();
        totalHits.DOKill();

        AnimatePanelAndHits(panel, panelTarget);
        AnimatePanelAndHits(totalHits, totalHitsTarget, 0.2f);

        AnimateChel(chel, chelTarget);
    }
    private void AnimatePanelAndHits(Transform target, Vector3 targetPos, float delay = 0)
    {
        Sequence sequence = DOTween.Sequence();
        sequence.Append(target.DOLocalMove(targetPos + Vector3.up * 50f, 0.5f) 
            .SetEase(Ease.OutQuad))
            .Append(target.DOLocalMove(targetPos - Vector3.up * 20f, 0.2f) 
                .SetEase(Ease.InQuad))
            .Append(target.DOLocalMove(targetPos, 0.1f) 
                .SetEase(Ease.OutQuad))
            .SetUpdate(true).SetDelay(delay); 
    }

    private void AnimateChel(Transform target, Vector3 targetPos)
    {
        target.DOLocalMove(targetPos, 0.7f)
            .SetEase(Ease.InOutCubic) 
            .SetUpdate(true); 

        target.DOLocalRotate(new Vector3(0, 0, 10f), 0.3f)
            .SetEase(Ease.OutQuad)
            .SetLoops(2, LoopType.Yoyo)
            .SetUpdate(true);
    }

}
