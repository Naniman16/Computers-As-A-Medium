using UnityEngine;
using System.Collections;
public class SpawnEnemyExtra : MonoBehaviour
{
    public GameObject enemyextraPrefab;
    public float spawnRangeX;
    public float spawnRangeY;
    public bool isSpawning = true;
    // Start is called once before the first execution of Update after the
    //MonoBehaviour is created
void Start()
    {
        StartCoroutine(SpawnEnemyExtraNow());
    }
    // Update is called once per frame
    void Update()
    {
    }
    IEnumerator SpawnEnemyExtraNow()
    {
        while (isSpawning == true)
        {
            Spawn();
            yield return new WaitForSeconds(3f);
        }
    }
    void Spawn()
    {
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        float randomY = Random.Range(-spawnRangeY, spawnRangeY);
        Vector3 spawnPosition = transform.position + new Vector3(randomX, randomY,
        0f);
        Destroy(Instantiate(enemyextraPrefab, spawnPosition, Quaternion.identity), 5f);
    }
}