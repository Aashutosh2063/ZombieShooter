using UnityEngine;

public class ZombieSpawner : MonoBehaviour
{
    public GameObject zombiePrefab;

    public float spawnInterval = 2f;

    public float spawnRadius = 20f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnZombie();
            timer = 0f; // Reset the timer
        }
    }

    void SpawnZombie()
    {
        if (zombiePrefab == null)
        {
            Debug.LogWarning("Assign a Zombie Prefab to the ZombieSpawner component!");
            return;
        }

        Vector2 randomCircle = Random.insideUnitCircle.normalized * spawnRadius;

        Vector3 spawnPosition = new Vector3(randomCircle.x, 2f, randomCircle.y) + transform.position;

        Instantiate(zombiePrefab, spawnPosition, Quaternion.identity);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);
    }
}