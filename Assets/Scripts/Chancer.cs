using UnityEngine;

public class Chancer : MonoBehaviour
{
    public int ChanceOfSeparation { get; private set; }

    public void SetChanceOfSeparation(int chanceOfSeparation)
    {
        ChanceOfSeparation = chanceOfSeparation;
    }
}