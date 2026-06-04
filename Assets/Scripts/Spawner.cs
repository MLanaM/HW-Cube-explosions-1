using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject _cubePrefab;
    [SerializeField, Range(1, 10)] private int _minCubesCount;
    [SerializeField, Range(1, 10)] private int _maxCubesCountFromInspector;

    private List<GameObject> _сubesForSubscribe = new List<GameObject>();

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

        foreach (GameObject cube in _сubesForSubscribe)
        {
            TriggerButton triggerButton = cube.GetComponent<TriggerButton>();

            if (triggerButton != null)
                triggerButton.Touched -= SpawnCubes;
        }
    }

    public void SpawnCubes(GameObject cubeToDelete = null)
    {
        int chanceToSeparate = _maxChanceOfSeparation;
        int cubeChance = chanceToSeparate;

        Vector3 spawnPosition = Vector3.zero;
        Vector3 scale = new Vector3(1f, 1f, 1f);

        if (cubeToDelete != null)
        {
            int dividerOfChanceChanger = 2;
            float coefficientOfScaleChanger = 0.5f;

            spawnPosition = cubeToDelete.transform.position;

            scale = cubeToDelete.transform.lossyScale * coefficientOfScaleChanger;

            chanceToSeparate = cubeToDelete.GetComponent<Chancer>().ChanceOfSeparation;
            cubeChance = cubeToDelete.GetComponent<Chancer>().ChanceOfSeparation / dividerOfChanceChanger;
        }

        if (IsSeparatable(chanceToSeparate))
        {
            int cubeCount = GetRandonCount();
            List<GameObject> сubesForBange = new List<GameObject>();

            for (int i = 0; i < cubeCount; i++)
            {
                GameObject newCube = GetCube(spawnPosition, scale, cubeChance);

                if (newCube != null)
                {
                    _сubesForSubscribe.Add(newCube);

                    if (cubeToDelete != null)
                        сubesForBange.Add(newCube);
                }
            }

            if (сubesForBange.Any())
            {
                cubeToDelete.GetComponent<Banger>().SetCubes(сubesForBange);
                cubeToDelete.GetComponent<Banger>().Bang();
                сubesForBange.Clear();
            }
        }

        if (cubeToDelete != null)
            _сubesForSubscribe.Remove(cubeToDelete);
    }

    private GameObject GetCube(Vector3 spawnPosition, Vector3 scale, int chanceOfSeparation)
    {
        GameObject newCube = null;

        try
        {
            newCube = Instantiate(_cubePrefab, spawnPosition, Quaternion.identity);
            newCube.GetComponent<Scaler>().SetScale(scale);
            newCube.GetComponent<Chancer>().SetChanceOfSeparation(chanceOfSeparation);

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

    private int GetRandonCount() =>
        Random.Range(_minCubesCount, _maxCubesCount);

    private bool IsSeparatable(int cubeChance) =>
        cubeChance >= Random.Range(_minChanceOfSeparation, _maxChanceOfSeparation);
}