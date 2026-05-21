using UnityEngine;

public class Colorer : MonoBehaviour
{
    public void Start ()
    {
        GetComponent<Renderer>().material.color = Random.ColorHSV();
    }
}