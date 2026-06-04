using UnityEngine;

public class Cube : MonoBehaviour
{
    public Vector3 Scale { get; private set; }
    public int ChanceOfSeparation { get; private set; }

    public void Start()
    {
        GetComponent<Renderer>().material.color = Random.ColorHSV();
    }

    public void SetScale(Vector3 scale)
    {
        Scale = scale;
        gameObject.transform.localScale = Scale;
    }

    public void SetChanceOfSeparation(int chanceOfSeparation)
    {
        ChanceOfSeparation = chanceOfSeparation;
    }

    public void DestroyCube()
    {
        Destroy(gameObject);
    }
}