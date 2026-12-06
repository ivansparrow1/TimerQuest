using System.Collections;
using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    [SerializeField] private float _timePause = 0.5f;
    [SerializeField] private float _timer = 0f;
    [SerializeField] private TextMeshProUGUI _text;

    private readonly int _onOrTurnOffClick = 0;
    private Coroutine  _resultTimer;

    private void Update()
    {
        OnOrTurnOff();
    }

    private void OnOrTurnOff()
    {
        if(Input.GetMouseButtonDown(_onOrTurnOffClick))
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
    }
    public IEnumerator Secundamer()
    {
        WaitForSeconds waitTimer = new WaitForSeconds(_timePause);

        while (enabled)
        {
             yield return waitTimer;
             float timerPlus = 1f;
             _timer += timerPlus;
             _text.text = _timer.ToString();
             Debug.Log("Добавил 1 секунду за время 0.5 сек"); 
        }
    }
}
