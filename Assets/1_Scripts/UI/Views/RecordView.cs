using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RecordView : View
{
    private int value;
    [SerializeField] private GameData data;
    [SerializeField] private Text text;
    private void OnEnable()
    {
        Init(data.record);
    }
    public override void Init<T>(T data)
    {
        if (data is int record)
        {
            value = record;
            UpdateUI();
        }
    }

    public override void UpdateUI()
    {
        text.text = value.ToString();
    }
}
