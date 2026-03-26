using UnityEngine;

public class AlienSpawner : MonoBehaviour
{
    public Alien alienPrefab;
    public float trajectoryVariance = 15.0f;
    public float spawnRate = 2.0f;
    public float spawnDistance = 15.0f;
    public int spawnAmount = 1;

    public void StartSpawning(float difficulty)
    {
        if (alienPrefab != null)
        {
            InvokeRepeating(nameof(Spawn), 1f, spawnRate / difficulty); // Sửa thành Spawn và dùng spawnRate
        }
        else
        {
            Debug.LogError("alienPrefab not assigned in AlienSpawner!");
        }
    }

    private void Spawn()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameStarted)
        {
            for (int i = 0; i < this.spawnAmount; i++)
            {
                Vector3 spawnDirection = Random.insideUnitCircle.normalized * this.spawnDistance;
                Vector3 spawnPoint = this.transform.position + spawnDirection;
                float variance = Random.Range(-this.trajectoryVariance, this.trajectoryVariance);
                Quaternion rotation = Quaternion.AngleAxis(variance, Vector3.forward);

                Alien alien = Instantiate(this.alienPrefab, spawnPoint, rotation);
                alien.size = Random.Range(alien.minSize, alien.maxSize);
                alien.SetTrajectory(rotation * -spawnDirection); // Đảm bảo di chuyển
            }
        }
    }
}