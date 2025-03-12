using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LeaderboardView : View
{
    [SerializeField] private Text count;
    [SerializeField] private Text value;
    [SerializeField] private Text username;
    LeaderboardViewData _data;
    public override void Init<T>(T data)
    {
        if(data is LeaderboardViewData values)
        {
            _data = values;
        }
    }

    public override void UpdateUI()
    {
        count.text = $"{_data.count}";
        value.text = $"{_data.value}";
        username.text = $"{_data.username}";
    }


}
