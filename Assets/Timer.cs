using System;
using System.Collections;
using UnityEngine;

public class Timer : MonoBehaviour
{
    [SerializeField] private float _timePause = 0.5f;
    [SerializeField] private float _timer = 0f;
    [SerializeField] private InputReader _inputReader;

    public event Action<float> ChangeTime;
    private Coroutine _resultTimer;

    public void OnEnable()
    {
        _inputReader.Click += StartClick;
    }

    public void OnDisable()
    {
        _inputReader.Click -= StartClick;
    }
    public void StartClick()
    {
        if(_resultTimer == null)
        {
            _resultTimer = StartCoroutine(Secundamer());
        }
        else
        {
            StopCoroutine(_resultTimer);
            _resultTimer = null;
        }
    }

    public IEnumerator Secundamer()
    {
        WaitForSeconds waitTimer = new WaitForSeconds(_timePause);

        while (enabled)
        {
             yield return waitTimer;
             float timerPlus = 1f;
             _timer += timerPlus;
             ChangeTime?.Invoke(_timer);
        }
    }         
}
