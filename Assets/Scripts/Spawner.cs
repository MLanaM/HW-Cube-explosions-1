using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private Cube _cubePrefab;
    [SerializeField, Range(1, 10)] private int _minCubesCount;
    [SerializeField, Range(1, 10)] private int _maxCubesCountFromInspector;

    private List<Cube> _сubesForSubscribe = new List<Cube>();

    private int _maxCubesCount => _maxCubesCountFromInspector + 1;
    private int _maxChanceOfSeparation = 100;
    private int _minChanceOfSeparation = 0;

    private void OnValidate()
    {
        if (_minCubesCount > _maxCubesCountFromInspector)
            _minCubesCount = _maxCubesCountFromInspector;
    }

    private void Awake()
    {
        SpawnCubes();
    }

    private void OnDisable()
    {
        _сubesForSubscribe.RemoveAll(cube => cube == null);

        foreach (Cube cube in _сubesForSubscribe)
        {
            TriggerButton triggerButton = cube.GetComponent<TriggerButton>();

            if (triggerButton != null)
                triggerButton.Touched -= SpawnCubes;
        }
    }

    public void SpawnCubes(Cube cubeToDelete = null)
    {
        bool hasCubeToDelete = cubeToDelete != null;

        int chanceToSeparate = _maxChanceOfSeparation;
        int cubeChance = chanceToSeparate;

        Vector3 spawnPosition = Vector3.zero;
        Vector3 scale = new Vector3(1f, 1f, 1f);

        if (hasCubeToDelete)
        {
            int dividerOfChanceChanger = 2;
            float coefficientOfScaleChanger = 0.5f;

            spawnPosition = cubeToDelete.transform.position;

            scale = cubeToDelete.transform.lossyScale * coefficientOfScaleChanger;

            chanceToSeparate = cubeToDelete.ChanceOfSeparation;
            cubeChance = cubeToDelete.ChanceOfSeparation / dividerOfChanceChanger;
        }

        if (IsSeparatable(chanceToSeparate))
        {
            int cubeCount = GetRandomCount();

            for (int i = 0; i < cubeCount; i++)
            {
                Cube newCube = GetCube(spawnPosition, scale, cubeChance);

                if (newCube != null)
                {
                    _сubesForSubscribe.Add(newCube);
                }
            }
        }
        else
        {
            if (hasCubeToDelete)
            {
                cubeToDelete.GetComponent<Banger>().Bang();
            }
        }

        if (hasCubeToDelete)
        {
            _сubesForSubscribe.Remove(cubeToDelete);
            cubeToDelete.DestroyCube();
        }
    }

    private Cube GetCube(Vector3 spawnPosition, Vector3 scale, int chanceOfSeparation)
    {
        Cube newCube = null;

        try
        {
            newCube = Instantiate(_cubePrefab, spawnPosition, Quaternion.identity);
            newCube.SetScale(scale);
            newCube.SetChanceOfSeparation(chanceOfSeparation);

            newCube.GetComponent<TriggerButton>().Touched += SpawnCubes;

        }
        catch (System.Exception exception)
        {
            if (newCube != null)
            {
                Debug.Log(exception);
                Destroy(newCube);
            }
        }

        return newCube;
    }

    private int GetRandomCount() =>
        Random.Range(_minCubesCount, _maxCubesCount);

    private bool IsSeparatable(int cubeChance) =>
        cubeChance >= Random.Range(_minChanceOfSeparation, _maxChanceOfSeparation);
}