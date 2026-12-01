using UnityEngine;
public class EnemyExtra : MonoBehaviour
{
    public int enemyextraHealth = 10;
    // Start is called once before the first execution of Update after the
    //MonoBehaviour is created
    void Start()
    {
    }
    // Update is called once per frame
    void Update()
    {
        Death();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Sword"))
        {
            enemyextraHealth -= 10;
        }
    }
    void Death()
    {
        if (enemyextraHealth <= 0)
        {
            Destroy(gameObject);
        }
    }
}
