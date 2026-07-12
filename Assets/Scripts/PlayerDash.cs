using UnityEngine;
using System.Collections;

public class PlayerDash : MonoBehaviour
{
    // Dash hýzý.
    [SerializeField] private float dashSpeed = 12f;

    // Dash'in süresi.
    [SerializeField] private float dashDuration = 0.15f;

    // Dash sýrasýnda hareket edilebilir mi?
    private bool isDashing = false;

    // Gerekli bileþenler.
    private Rigidbody2D rb;
    private PlayerMovement playerMovement;
    private PlayerAnimation playerAnimation;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerMovement = GetComponent<PlayerMovement>();
        playerAnimation = GetComponent<PlayerAnimation>();
    }

    private void Update()
    {
        // Space'e basýldýysa ve þu anda dash atmýyorsak.
        if (Input.GetKeyDown(KeyCode.Space) && !isDashing)
        {
            StartCoroutine(Dash());
        }
    }

    private IEnumerator Dash()
    {
        // Dash baþladý.
        isDashing = true;

        // Hareket scriptini geçici olarak kapatýyoruz.
        playerMovement.enabled = false;

        // Karakterin baktýðý yönü alýyoruz.
        Vector2 dashDirection = playerAnimation.GetFacingDirection();

        // Dash süresi boyunca karakteri hareket ettiriyoruz.
        float timer = 0f;

        while (timer < dashDuration)
        {
            rb.linearVelocity = dashDirection * dashSpeed;

            timer += Time.deltaTime;

            yield return null;
        }

        // Dash bitince karakteri durduruyoruz.
        rb.linearVelocity = Vector2.zero;

        // Hareket tekrar aktif.
        playerMovement.enabled = true;

        isDashing = false;
    }
}