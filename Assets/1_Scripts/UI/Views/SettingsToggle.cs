using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingsToggle : View
{
    [SerializeField] private Audio.Type type;
    [SerializeField] private Button on;
    [SerializeField] private Button off;

    private void Start()
    {
        Init("");
    }

    private void SetValue(bool value)
    {
        Audio.SetValue(type, value);
        if(type == Audio.Type.Music)
        {
            foreach (var s in FindObjectsOfType<AudioSource>()) s.volume = Audio.GetValue(type) ? 1 : 0;
        }
        UpdateUI();
    }


    public override void Init<T>(T data)
    {
        on.onClick.AddListener(() => SetValue(true));
        off.onClick.AddListener(() => SetValue(false));
        UpdateUI();
    }

    public override void UpdateUI()
    {
        on.transform.Find("Color").GetComponent<Image>().DOColor(Audio.GetValue(type) ? Color.red : Color.black, 0.25f).SetUpdate(true);
        off.transform.Find("Color").GetComponent<Image>().DOColor(!Audio.GetValue(type) ? Color.red : Color.black, 0.25f).SetUpdate(true);
    }
}
