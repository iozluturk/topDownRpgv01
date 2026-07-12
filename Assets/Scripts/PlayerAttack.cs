using UnityEngine;
using System.Collections;

public class PlayerAttack : MonoBehaviour
{
    // Saldýrý hasarý.
    [SerializeField] private int attackDamage = 1;

    // Ýki saldýrý arasýndaki bekleme süresi.
    [SerializeField] private float attackCooldown = 0.7f;

    // Hasarýn oluþacaðý zaman.
    [SerializeField] private float hitDelay = 0.3f;

    // Þu anda saldýrýyor mu?
    private bool isAttacking = false;
    // Saldýrýnýn merkez noktasý.
    [SerializeField] private Transform attackPoint;

    // Saldýrý yarýçapý.
    [SerializeField] private float attackRange = 0.5f;

    // Hangi layer'a vurabileceðimiz.
    [SerializeField] private LayerMask enemyLayer;

    // Karakterin animasyon scripti.
    private PlayerAnimation playerAnimation;

    private void Awake()
    {
        playerAnimation = GetComponent<PlayerAnimation>();
    }

    private void Update()
    {
        // Sol mouse tuþuna basýldýysa saldýr.
        if (Input.GetMouseButtonDown(0) && !isAttacking)
        {
            StartCoroutine(Attack());
        }

        // AttackPoint'i karakterin baktýðý yöne taþý.
        UpdateAttackPoint();
    }

    private IEnumerator Attack()
    {
        // Artýk saldýrýyoruz.
        isAttacking = true;

        // Hareketi durdur.
        GetComponent<PlayerMovement>().enabled = false;

        // Animasyonu oynat.
        playerAnimation.PlayAttackAnimation();

        // Kýlýç hedefe ulaþana kadar bekle.
        yield return new WaitForSeconds(hitDelay);

        // Düþmanlarý kontrol et.
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(
            attackPoint.position,
            attackRange,
            enemyLayer);

        foreach (Collider2D enemy in hitEnemies)
        {
            EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(attackDamage);
            }
        }

        // Animasyonun bitmesini bekle.
        yield return new WaitForSeconds(0.667f - hitDelay);

        // Hareket tekrar aktif.
        GetComponent<PlayerMovement>().enabled = true;

        // Cooldown bekle.
        yield return new WaitForSeconds(attackCooldown);

        isAttacking = false;
    }

    private void UpdateAttackPoint()
    {
        Vector2 direction = playerAnimation.GetFacingDirection();

        attackPoint.localPosition = direction * 0.5f;
    }

    // Scene ekranýnda saldýrý alanýný görmek için.
    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null)
            return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
