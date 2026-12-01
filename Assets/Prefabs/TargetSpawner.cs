using UnityEngine;
using System.Collections.Generic;

public class TargetSpawner : MonoBehaviour
{
    public GameObject targetPrefab;

    public float spawnInterval = 3f;
    public int maxTargets = 5;

    public float minX = -8f;
    public float maxX = 8f;

    public float minY = 1f;
    public float maxY = 3.5f;

    public float minZ = 3f;
    public float maxZ = 10f;

    private float timer = 0f;

    private List<GameObject> activeTargets =
        new List<GameObject>();

    void Start()
    {
        SpawnTarget();
    }

    void Update()
    {
        activeTargets.RemoveAll(target => target == null);

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            timer = 0f;

            if (activeTargets.Count < maxTargets)
            {
                SpawnTarget();
            }
        }
    }

    void SpawnTarget()
    {
        if (targetPrefab == null)
            return;

        Vector3 randomPosition = new Vector3(
            Random.Range(minX, maxX),
            Random.Range(minY, maxY),
            Random.Range(minZ, maxZ)
        );

        GameObject newTarget = Instantiate(
            targetPrefab,
            randomPosition,
            Quaternion.identity
        );

        activeTargets.Add(newTarget);
    }
}
