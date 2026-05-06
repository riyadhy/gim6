using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawner Settings")]
    [SerializeField] private GameObject[] enemyPrefabs;    
    [SerializeField] private float spawnInterval = 2f;     
    [SerializeField] private bool canSpawn = true;         

    [Header("Spawn Area")]
    [SerializeField] private Vector2 spawnAreaMin = new Vector2(-8f, -4f);  
    [SerializeField] private Vector2 spawnAreaMax = new Vector2(8f, 4f);    

    [Header("Optional: Prevent Overlap")]
    [SerializeField] private float spawnRadius = 0.5f;    
    [SerializeField] private LayerMask obstacleLayer;       

    private void Start()
    {
        if (canSpawn)
        {
            StartCoroutine(SpawnRoutine());
        }
    }

    private IEnumerator SpawnRoutine()
    {
        while (canSpawn)
        {
            // Tunggu sesuai interval
            yield return new WaitForSeconds(spawnInterval);

            // Coba spawn
            TrySpawnEnemy();
        }
    }

    private void TrySpawnEnemy()
    {
        // Cari posisi spawn yang valid (tidak bertabrakan)
        Vector2 spawnPosition = GetValidSpawnPosition();

        // Pilih enemy random dari array
        GameObject enemyToSpawn = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];

        // Spawn enemy
        Instantiate(enemyToSpawn, spawnPosition, Quaternion.identity);

        Debug.Log($"Enemy spawned at: {spawnPosition}");
    }

    private Vector2 GetValidSpawnPosition()
    {
        int maxAttempts = 10;
        Vector2 randomPosition;

        for (int i = 0; i < maxAttempts; i++)
        {
            // Random posisi dalam area spawn
            float randomX = Random.Range(spawnAreaMin.x, spawnAreaMax.x);
            float randomY = Random.Range(spawnAreaMin.y, spawnAreaMax.y);
            randomPosition = new Vector2(randomX, randomY);

            // Cek apakah ada collider di posisi ini
            Collider2D hit = Physics2D.OverlapCircle(randomPosition, spawnRadius, obstacleLayer);

            if (hit == null)
            {
                // Posisi aman, tidak ada obstacle
                return randomPosition;
            }
        }

        // Jika gagal dapat posisi aman, return posisi spawner saja
        Debug.LogWarning("Could not find clear spawn position, using fallback");
        return transform.position;
    }

    // Method untuk mengaktifkan/menonaktifkan spawner dari script lain
    public void SetCanSpawn(bool state)
    {
        canSpawn = state;

        if (!canSpawn)
        {
            StopAllCoroutines();
        }
        else
        {
            StartCoroutine(SpawnRoutine());
        }
    }

    // Visualisasi area spawn di Scene View (hanya untuk editor)
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Vector2 center = (spawnAreaMin + spawnAreaMax) / 2;
        Vector2 size = new Vector2(spawnAreaMax.x - spawnAreaMin.x, spawnAreaMax.y - spawnAreaMin.y);
        Gizmos.DrawWireCube(center, size);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);
    }
}