using System;
using System.Collections.Generic;
using UnityEngine;

public class Banger : MonoBehaviour
{
    [SerializeField] private float _explosionForce = 200f;
    [SerializeField] private float _explosionRadius = 1f;

    public void Bang()
    {
        Vector3 positionOfBang = gameObject.transform.position;
        List<Rigidbody> _explodableObjects = new List<Rigidbody>(GetExplodableObjects());

        foreach (Rigidbody explodableObject in _explodableObjects)
            explodableObject.AddExplosionForce(_explosionForce, positionOfBang, _explosionRadius);
    }

    private List<Rigidbody> GetExplodableObjects()
    {
        List<Rigidbody> explodableObjects = new List<Rigidbody>();

        RecalculateForceAndRadius();

        Collider[] hits = Physics.OverlapSphere(gameObject.transform.position, _explosionRadius);

        foreach (Collider hit in hits)
            if (hit.attachedRigidbody != null)
                explodableObjects.Add(hit.attachedRigidbody);

        return explodableObjects;
    }

    private void RecalculateForceAndRadius()
    {
        float coefficient = Math.Max(GetComponent<Cube>().Scale.x, 0.00001f);

        _explosionForce = _explosionForce / coefficient;
        _explosionRadius = _explosionRadius / coefficient;
    }
}
