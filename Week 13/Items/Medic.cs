using UnityEngine;

public class Medic : MonoBehaviour
{
    public PlayerHealth playerHealth;

    public int healAmount = 10;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // give health
            if (playerHealth.Heal(healAmount)) Destroy(gameObject);

            /*
            if (playerHealth.health <= 90)
                playerHealth.health += 10;
            else if (playerHealth.health < 100 && playerHealth.health > 90)
                playerHealth.health = 100;
            else
                return;

            // delete the object
            Destroy(gameObject);
            */
        }
    }
}
