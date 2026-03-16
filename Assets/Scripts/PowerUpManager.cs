using UnityEngine;

public class PowerUpManager : MonoBehaviour
{
    [SerializeField] SO_PowerUp powerUp;
    PlayerController playerController;

    SpriteRenderer spriteRenderer;
    float timeLeft;

    void Start()
    {
        playerController = FindFirstObjectByType<PlayerController>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        timeLeft = powerUp.GetEffectDuration();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        int layerIndex = LayerMask.NameToLayer("Player");
        if (collision.gameObject.layer == layerIndex && spriteRenderer.enabled)
        {
            spriteRenderer.enabled = false;
            playerController.ActivatePowerUp(powerUp);
        }
    }

    void CountDownTimer()
    {
        if (!spriteRenderer.enabled)
        {
            if (timeLeft > 0)
            {
                timeLeft -= Time.deltaTime;    

                if (timeLeft <= 0)
                {
                    playerController.DeactivatePowerUp(powerUp);
                }
            }
            
        }
    }

    void Update()
    {
        CountDownTimer();
    }
}
