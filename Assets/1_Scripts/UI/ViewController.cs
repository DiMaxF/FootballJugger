using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ViewController : MonoBehaviour
{
    [SerializeField] protected View[] viewPrefabs;
    [SerializeField] protected Transform layout;
    [SerializeField] protected GameData gameData;

    public void UpdateViews<T>(List<T> data)
    {
        foreach (Transform t in layout)
        {
            Destroy(t.gameObject);
        }

        if (viewPrefabs.Length == 0) return;
        List<View> instantiatedViews = new List<View>();
        if (viewPrefabs.Length > 1)
        {
            int existingPrefabIndex;
            for (existingPrefabIndex = 0; existingPrefabIndex < viewPrefabs.Length - 1 && existingPrefabIndex < data.Count; existingPrefabIndex++)
            {
                View view = viewPrefabs[existingPrefabIndex];
                view.Init(data[existingPrefabIndex]);
                view.UpdateUI();
                ExtraInit(view, data[existingPrefabIndex]);

            }

            for (int i = existingPrefabIndex; i < data.Count; i++)
            {
                View view = Instantiate(viewPrefabs[viewPrefabs.Length - 1], layout);
                view.Init(data[i]);
                view.UpdateUI();
                ExtraInit(view, data[i]);
                instantiatedViews.Add(view);
            }
        }
        else
        {
            for (int i = 0; i < data.Count; i++)
            {
                View view = Instantiate(viewPrefabs[0], layout);
                view.Init(data[i]);
                view.UpdateUI();
                ExtraInit(view, data[i]);
                instantiatedViews.Add(view);
            }
        }
        //StartCoroutine(AnimateViewsAfterLayout(instantiatedViews));

    }



    public abstract void ExtraInit<TView, TData>(TView view, TData data);
}
