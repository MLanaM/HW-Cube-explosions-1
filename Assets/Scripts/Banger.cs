using System.Collections.Generic;
using UnityEngine;

public class Banger : MonoBehaviour
{
    [SerializeField, Min(1)] private int _explositionForce;
    [SerializeField, Min(1)] private int _explositionRadius;

    private List<Rigidbody> _cubeRigidbodies = new List<Rigidbody>();
    private List<GameObject> _cubes;

    public void SetCubes(List<GameObject> cubes)
    {
        _cubes = new List<GameObject>(cubes);
    }

    public void Bang()
    {
        Vector3 positionOfBang = gameObject.transform.position;
        GetRigidbodies();

        foreach (Rigidbody rigidbody in _cubeRigidbodies)
            rigidbody.AddExplosionForce(_explositionForce, positionOfBang, _explositionRadius);

        _cubeRigidbodies.Clear();
    }

    private void GetRigidbodies()
    {
        foreach (GameObject cube in _cubes)
            _cubeRigidbodies.Add(cube.GetComponent<Rigidbody>());

        _cubes.Clear();
    }
}
