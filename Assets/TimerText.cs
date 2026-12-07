using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TimerText : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private Timer _timerText;

    public void OnEnable()
    {
        _timerText.ChangeTime += ChangeText;
    }

    public void OnDisable()
    {
        _timerText.ChangeTime -= ChangeText;
    }

    public void ChangeText(float timerText)
    {
        _text.text = timerText.ToString();
    }


}
