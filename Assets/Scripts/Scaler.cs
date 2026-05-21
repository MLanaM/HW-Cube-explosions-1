using UnityEngine;

public class Scaler : MonoBehaviour
{
    public Vector3 Scale { get; private set; }

    public void SetScale(Vector3 scale)
    {
        Scale = scale;
        gameObject.transform.localScale = Scale;
    }
}
