using System;
using UnityEngine;

public class TriggerButton : MonoBehaviour
{
    [SerializeField] private Destruction _destruction;

    public event Action<GameObject> Touched;

    private void OnMouseDown()
    {
        Touched?.Invoke(gameObject);
        _destruction.DestroyCube();
    }
}
