using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class ChallengeView : View
{
    [SerializeField] private Text title;
    [SerializeField] private GameObject checkmark;
    [SerializeField] private Button button;
    Challenge challenge;
    public event Action<Challenge> OnClick;
    public override void Init<T>(T data)
    {
        if(data is Challenge challenge)
        {
            this.challenge = challenge;
            button.onClick.AddListener(() => OnClick?.Invoke(this.challenge));
        }
    }

    private string TypeFormat(string s)
    {
        return s.Aggregate("", (current, c) => current + (char.IsUpper(c) && current.Length > 0 ? " " : "") + c);
    }

    public override void UpdateUI()
    {
        title.text = $"{TypeFormat(challenge.type.ToString())} {challenge.target} times";
        checkmark.SetActive(challenge.done);
    }
}
