using UnityEngine;

public class PlatformSpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] platformPrefabs;
    [SerializeField] private Transform playerTransform;

    [Header("Bounds")]
    [SerializeField] private Transform leftBound;
    [SerializeField] private Transform rightBound;

    [Header("Settings")]
    [SerializeField] private float minY;
    [SerializeField] private float maxY;
    [SerializeField] private float startYOffset = 10f;

    [Header("Difficulty")]
    [Range(1f, 10f)]
    [SerializeField] private float bias = 2f;

    private float _nextSpawnY;

    private void Start()
    {
        _nextSpawnY = playerTransform.position.y + startYOffset;
    }

    private void Update()
    {
        if (playerTransform.position.y + 15f > _nextSpawnY)
        {
            SpawnPlatform();
        }
    }

    private void SpawnPlatform()
    {
        float t = Random.value;
        t = Mathf.Pow(t, 1f / bias);

        float currentStep = Mathf.Lerp(minY, maxY, t);
        _nextSpawnY += currentStep;

        float randomX = Random.Range(leftBound.position.x, rightBound.position.x);
        Vector3 spawnPosition = new Vector3(randomX, _nextSpawnY, 0f);

        int randomIndex = Random.Range(0, platformPrefabs.Length);
        Instantiate(platformPrefabs[randomIndex], spawnPosition, Quaternion.identity);
    }
}