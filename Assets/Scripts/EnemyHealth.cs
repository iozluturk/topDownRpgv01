using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    // Düþmanýn maksimum caný.
    [SerializeField] private int maxHealth = 3;

    // Güncel can.
    private int currentHealth;

    private void Awake()
    {
        // Oyun baþladýðýnda caný maksimum cana eþitliyoruz.
        currentHealth = maxHealth;
    }

    // Oyuncu hasar verdiðinde bu fonksiyon çaðrýlacak.
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        Debug.Log(gameObject.name + " kalan can: " + currentHealth);

        // Can sýfýr veya altýna düþtüyse öl.
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log(gameObject.name + " öldü!");

        Destroy(gameObject);
    }
}