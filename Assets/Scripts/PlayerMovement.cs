using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // Oyuncunun hareket hýzý.
    [SerializeField] private float moveSpeed = 5f;

    // Rigidbody2D bileþenini tutacak deðiþken.
    private Rigidbody2D rb;

    // Oyuncunun hareket yönünü tutacak deðiþken.
    private Vector2 movement;

    private void Awake()
    {
        // Rigidbody2D bileþenini alýyoruz.
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        // Klavyeden yatay (A-D veya Sol-Sað) giriþini alýyoruz.
        movement.x = Input.GetAxisRaw("Horizontal");

        // Klavyeden dikey (W-S veya Yukarý-Aþaðý) giriþini alýyoruz.
        movement.y = Input.GetAxisRaw("Vertical");

        // Çapraz giderken daha hýzlý olmamasý için vektörü normalize ediyoruz.
        movement = movement.normalized;
    }

    private void FixedUpdate()
    {
        // Rigidbody'yi kullanarak karakteri hareket ettiriyoruz.
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }

    // Diðer scriptlerin hareket yönünü okuyabilmesi için.
    public Vector2 GetMovement()
    {
        return movement;
    }
}