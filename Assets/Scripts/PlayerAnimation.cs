using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    // PlayerMovement scriptine eriþeceðiz.
    private PlayerMovement playerMovement;

    // Animator bileþenini tutacaðýz.
    private Animator animator;

    // Karakterin son baktýðý yönü saklayacaðýz.
    private Vector2 lastDirection = Vector2.down;

    private void Awake()
    {
        // Gerekli bileþenleri alýyoruz.
        playerMovement = GetComponent<PlayerMovement>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        // Hareket yönünü PlayerMovement scriptinden alýyoruz.
        Vector2 movement = playerMovement.GetMovement();

        // Karakter hareket ediyor mu?
        bool isMoving = movement != Vector2.zero;

        // Animator'a hareket bilgisini gönderiyoruz.
        animator.SetBool("IsMoving", isMoving);

        // Eðer karakter hareket ediyorsa son baktýðý yönü güncelliyoruz.
        if (isMoving)
        {
            // Yatay hareket daha baskýnsa sað veya solu seç.
            if (Mathf.Abs(movement.x) > Mathf.Abs(movement.y))
            {
                lastDirection = new Vector2(Mathf.Sign(movement.x), 0);
            }
            // Dikey hareket daha baskýnsa yukarý veya aþaðýyý seç.
            else
            {
                lastDirection = new Vector2(0, Mathf.Sign(movement.y));
            }
        }

        // Animator'a yön bilgisini gönderiyoruz.
        animator.SetFloat("MoveX", lastDirection.x);
        animator.SetFloat("MoveY", lastDirection.y);
    }
    // Karakterin son baktýðý yönü diðer scriptlerin kullanabilmesi için döndürüyoruz.
    public Vector2 GetFacingDirection()
    {
        return lastDirection;
    }
    public void PlayAttackAnimation()
    {
        animator.SetTrigger("Attack1");
    }
}