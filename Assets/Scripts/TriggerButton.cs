using System;
using UnityEngine;

public class TriggerButton : MonoBehaviour
{
    public event Action<Cube> Touched;

    private void OnMouseDown()
    {
        Touched?.Invoke(gameObject.GetComponent<Cube>());
    }
}
