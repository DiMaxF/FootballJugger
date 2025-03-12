using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LeaderboardAnimation : Animation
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

        Transform pedestal1 = transform.Find("Pedestal1");
        Transform pedestal2 = transform.Find("Pedestal2");
        Transform pedestal3 = transform.Find("Pedestal3");
        Transform leaderboardView1 = transform.Find("LeaderboardView1");
        Transform leaderboardView2 = transform.Find("LeaderboardView2");
        Transform leaderboardView3 = transform.Find("LeaderboardView3");

        Transform[] pedestals = { pedestal1, pedestal2, pedestal3 };
        Transform[] leaderboardViews = { leaderboardView1, leaderboardView2, leaderboardView3 };

        for (int i = 0; i < pedestals.Length; i++)
        {
            Transform pedestal = pedestals[i];
            if (pedestal == null)
            {
                Debug.LogWarning($"Pedestal{i + 1} not found!");
                continue;
            }

            Vector3 targetPosition = pedestal.localPosition;
            pedestal.localPosition = targetPosition + Vector3.down * 500f;

            Sequence pedestalSequence = DOTween.Sequence();
            pedestalSequence.SetUpdate(true); 

            pedestalSequence.AppendInterval(i * 0.2f);

            pedestalSequence.Append(
                pedestal.DOLocalMove(targetPosition, 0.6f)
                    .SetEase(Ease.OutBack) 
            );

            pedestalSequence.Join(
                pedestal.DOLocalRotate(new Vector3(0, 0, 360), 0.6f, RotateMode.FastBeyond360)
                    .SetEase(Ease.OutQuad)
            );
        }

        for (int i = 0; i < leaderboardViews.Length; i++)
        {
            Transform leaderboardView = leaderboardViews[i];
            if (leaderboardView == null)
            {
                Debug.LogWarning($"LeaderboardView{i + 1} not found!");
                continue;
            }

            Vector3 targetPosition = leaderboardView.localPosition;
            leaderboardView.localPosition = targetPosition + Vector3.up * 300f;

            Sequence leaderboardSequence = DOTween.Sequence();
            leaderboardSequence.SetUpdate(true);

            leaderboardSequence.AppendInterval(i * 0.15f);

            leaderboardSequence.Append(
                leaderboardView.DOLocalMove(targetPosition, 0.5f)
                    .SetEase(Ease.InOutSine) 
            );

            leaderboardView.localScale = Vector3.zero;
            leaderboardSequence.Join(
                leaderboardView.DOScale(1f, 0.5f)
                    .SetEase(Ease.OutBack)
            );
        }
    }

}

