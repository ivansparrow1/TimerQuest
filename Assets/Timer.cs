using System.Collections;
using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    [SerializeField] private float _timePause = 0.5f;
    [SerializeField] private float _timer = 0f;
    [SerializeField] private TextMeshProUGUI _text;

    private Coroutine  _resultTimer;

    private void Update()
    {
        MouseClick();
    }

    private void MouseClick()
    {
        if(Input.GetMouseButtonDown(0))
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
        while(true)
        {
             yield return new WaitForSeconds(_timePause);
             float timerPlus = 1f;
             _timer += timerPlus;
             _text.text = _timer.ToString();
             Debug.Log("Добавил 1 секунду за время 0.5 сек"); 
        }
      
    }
}
