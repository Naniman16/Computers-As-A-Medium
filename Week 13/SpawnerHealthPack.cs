using UnityEngine;
using System.Collections;

public class Spawner : MonoBehaviour
{
    public GameObject HealthPrefab;
    public float spawnRangeX;
    public float spawnRangeY;

    public bool isSpawning = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnHealthPackNow());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator SpawnHealthPackNow()
    {
        while(isSpawning == true)
        {
            Spawn();
            yield return new WaitForSeconds(3f);
        }
    }

    void Spawn()
    {
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        float randomY = Random.Range(-spawnRangeY, spawnRangeY);

        Vector3 spawnPosition = transform.position + new Vector3(randomX, randomY, 0f);

        Destroy(Instantiate(HealthPrefab, spawnPosition, Quaternion.identity), 5f);
    }
}
