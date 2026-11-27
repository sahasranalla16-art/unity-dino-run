using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject[] obstaclePrefabs;
    public float minSpawnTime = 0.85f;
    public float maxSpawnTime = 2.8f;
    private float timer;
    private float nextSpawnTime;

    void Start()
    {
        SetNextSpawnTime();
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= nextSpawnTime)
        {
            SpawnObstacle();
            timer = 0f;
            SetNextSpawnTime();
        }
    }

    void SpawnObstacle()
    {
        int randomIndex = Random.Range(0, obstaclePrefabs.Length);
        Instantiate(obstaclePrefabs[randomIndex], transform.position, Quaternion.identity);
    }

    void SetNextSpawnTime()
    {
        float speedFactor = GameManager.instance.gameSpeed / 8f;

        // Pick a wide random delay between min and max
        float randomDelay = Random.Range(minSpawnTime, maxSpawnTime);

        // 25% chance to add an extra breather gap so patterns stay unpredictable
        if (Random.value < 0.25f)
        {
            randomDelay += Random.Range(0.5f, 1.2f);
        }

        // Clamp so even at high speed, cacti never spawn impossibly close together
        nextSpawnTime = Mathf.Max(0.65f, randomDelay / speedFactor);
    }
}