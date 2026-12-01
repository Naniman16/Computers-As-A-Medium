using JetBrains.Annotations;
using UnityEngine;

public class nospawning : MonoBehaviour
{
    public SpawnEnemyExtra enemySpawner;
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            enemySpawner.isSpawning = false;
        }
    }
}
