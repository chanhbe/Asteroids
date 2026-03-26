using UnityEngine;
using System.Collections;

public class GemSpawner : MonoBehaviour
{
    public GameObject[] gemPrefabs; // [0]: Flask, [1]: Bomb, [2]: Heart
    public float spawnInterval = 10f;
    private bool canSpawn = true;

    public IEnumerator GemSpawnCycle()
    {
        yield return new WaitForSeconds(10f); // Chờ sau khi bắt đầu game

        while (true)
        {
            if (canSpawn)
            {
                SpawnRandomGem();
                canSpawn = false;
            }

            yield return new WaitForSeconds(0.1f); // kiểm tra thường xuyên
        }
    }

    private void SpawnRandomGem()
    {
        int index = Random.Range(0, gemPrefabs.Length);
        if (gemPrefabs[index] == null)
        {
            Debug.LogWarning("Gem prefab at index " + index + " is null!");
            return;
        }

        Vector3 randomPos = new Vector3(Random.Range(-8f, 8f), Random.Range(-4f, 4f), 0);
        Instantiate(gemPrefabs[index], randomPos, Quaternion.identity);
    }



    public void NotifyGemCollected()
    {
        StartCoroutine(ResetSpawnFlagAfterDelay());
    }

    private IEnumerator ResetSpawnFlagAfterDelay()
    {
        yield return new WaitForSeconds(spawnInterval);
        canSpawn = true;
    }
}
