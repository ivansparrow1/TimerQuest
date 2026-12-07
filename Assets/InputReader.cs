using System.Collections;
using System;
using UnityEngine;

public class InputReader : MonoBehaviour
{
    private readonly int _onOrTurnOffClick = 0;
    public event Action Click;

    public void Update()
    {
     OnOrTurnOff();
    }

    private void OnOrTurnOff()
    {
        if(Input.GetMouseButtonDown(_onOrTurnOffClick))
        {
            Click?.Invoke();
        }
    }
}
