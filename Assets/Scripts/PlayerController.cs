using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float torqueRotForce = 0.1f;
    [SerializeField] float baseSpeed = 4f;
    [SerializeField] float boostSpeed = 6f;
    [SerializeField] ParticleSystem powerUpParticles;

    InputAction moveAction;
    Rigidbody2D playerRigidBody;
    SurfaceEffector2D surfaceEffector2D;
    Vector2 moveVector;
    ScoreManager scoreManager;
    public bool bControlPlayer = true;
    float totalRotation;
    float previousRotation;
    int activePowerUps;

    private void Awake() 
    {
        DontDestroyOnLoad(this.gameObject);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreManager = FindFirstObjectByType<ScoreManager>();
        moveAction = InputSystem.actions.FindAction("Move");
        playerRigidBody = GetComponent<Rigidbody2D>();
        surfaceEffector2D = FindFirstObjectByType<SurfaceEffector2D>();
        surfaceEffector2D.speed = baseSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        if (bControlPlayer)
        {
            RotatePlayer();
            BoostPlayer();   
            CalculateFlips();
        }
    }

    void RotatePlayer()
    {
        moveVector = moveAction.ReadValue<Vector2>();

        if (moveVector.x < 0) { playerRigidBody.AddTorque(torqueRotForce); }
        if (moveVector.x > 0) { playerRigidBody.AddTorque(-torqueRotForce); }
    }

    void BoostPlayer()
    {
        if (moveVector.y > 0) { surfaceEffector2D.speed = boostSpeed; }
        else { surfaceEffector2D.speed = baseSpeed; }
    }

    void CalculateFlips()
    {
        float currentRotation = transform.rotation.eulerAngles.z;

        totalRotation += Mathf.DeltaAngle(previousRotation, currentRotation);

        if (totalRotation > 360 || totalRotation < -360)
        {
            scoreManager.AddScore(100);
            totalRotation = 0;
        }

        previousRotation = currentRotation;
    
    }

    public void ActivatePowerUp(SO_PowerUp powerUp)
    {
        powerUpParticles.Play();
        activePowerUps++;
        if (powerUp.GetPowerUpType() == "Speed")
        {
            baseSpeed += powerUp.GetValueChange();
            boostSpeed += powerUp.GetValueChange();
        }
        else if (powerUp.GetPowerUpType() == "Torque")
        {
            torqueRotForce += powerUp.GetValueChange();
        }
    }

    public void DeactivatePowerUp(SO_PowerUp powerUp)
    {
        activePowerUps--;

        if (activePowerUps <= 0)
        {
            powerUpParticles.Stop();
        }

        if (powerUp.GetPowerUpType() == "Speed")
        {
            baseSpeed -= powerUp.GetValueChange();
            boostSpeed -= powerUp.GetValueChange();
        }
        else if (powerUp.GetPowerUpType() == "Torque")
        {
            torqueRotForce -= powerUp.GetValueChange();
        }
    }
}
