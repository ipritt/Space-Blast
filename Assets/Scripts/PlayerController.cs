using UnityEngine;

[System.Serializable]
public class Boundary
{
	public float xMin, xMax, zMin, zMax;
}

public class PlayerController : MonoBehaviour
{
    [SerializeField] bool hasGunsBonus;
    [SerializeField] bool hasFireRateBonus;
    [SerializeField] bool hasShieldBonus;
    [SerializeField] int baseShipHealth;
    [SerializeField] int currentShipHealth;
    [SerializeField] int baseShieldHealth;
    [SerializeField] int currentShieldHealth;
    [SerializeField] int bonusWaveMultiplier;
    [SerializeField] float speed;
    [SerializeField] float tilt;
    [SerializeField] float baseFireRate = 0.25f;
    [SerializeField] float bonusFireRate = 0.185f;
    [SerializeField] float bonusShotSpread;
    [SerializeField] Boundary boundary;
    [SerializeField] GameObject shot;
    [SerializeField] GameObject shield;
    [SerializeField] Transform shotSpawn;
    [SerializeField] Transform shotSpawnLeft;
    [SerializeField] Transform shotSpawnRight;

    private float fireRate;
    private float nextFire;
    private AudioSource audioSource;
    private GameController gameController;
    private Rigidbody rigidBody;

    public bool HasGunsBonus
    {
        get
        {
            return this.hasGunsBonus;
        }
        set
        {
            this.hasGunsBonus = value;
        }
    }
    public bool HasFireRateBonus
    {
        get
        {
            return this.hasFireRateBonus;
        }
        set
        {
            this.hasFireRateBonus = value;
        }
    }
    public bool HasShieldBonus
    {
        get
        {
            return this.hasShieldBonus;
        }
        set
        {
            this.hasShieldBonus = value;
        }
    }

    public int CurrentShipHealth 
    { 
        get
        { 
            return this.currentShipHealth;
        } 
        set
        { 
            this.currentShipHealth = value;
        } 
    }

    void Start()
    {
        gameController = FindFirstObjectByType<GameController>();
        audioSource = GetComponent<AudioSource>();
        rigidBody = GetComponent<Rigidbody>();
        fireRate = baseFireRate;
        CurrentShipHealth = baseShipHealth;
        ClearBonuses();
    }

    void Update()
    {
        Shoot();
    }

    void FixedUpdate()
    {
        Move();
    }

    public void DamageShip()
    {
        if (HasShieldBonus)
        {
            currentShieldHealth -= 10;
            if (currentShieldHealth <= 0)
            {
                RemoveShield();
            }
        }
        else
        {
            CurrentShipHealth -= 10;
        }
    }

    public void ApplyBonus(string bonusType)
    {

        switch (bonusType)
        {
            case "Extra Guns Pickup(Clone)":
                HasGunsBonus = true;
                break;
            case "Fire Rate Pickup(Clone)":
                IncreaseFireRate();
                break;
            case "Shield Pickup(Clone)":
                ApplyShield();
                break;
        }
    }

    public void ClearBonuses()
    {
        gameController.HasBonusThisLevel = false;
        HasGunsBonus = false;
        DecreaseFireRate();
        RemoveShield();
    }

    void Shoot()
    {
        if ((Input.GetButton("Fire1") || Input.GetKey(KeyCode.Space)) && Time.time > nextFire)
        {
            nextFire = Time.time + fireRate;
            Instantiate(shot, shotSpawn.position, shotSpawn.rotation);
            if (HasGunsBonus == true) FireBonusGuns();
            audioSource.Play();
        }
    }

    void IncreaseFireRate()
    {
        HasFireRateBonus = true;
        fireRate = bonusFireRate;
    }

    void DecreaseFireRate()
    {
        HasFireRateBonus = false;
        fireRate = baseFireRate;
    }

    void ApplyShield()
    {
        HasShieldBonus = true;
        currentShieldHealth = baseShieldHealth;
        shield.SetActive(true);
    }

    void RemoveShield()
    {
        shield.SetActive(false);
        HasShieldBonus = false;
        currentShieldHealth = 0;
    }

    void FireBonusGuns()
    {
        // The left and right shots' z rotations have to be opposite of the ship's tilt or they just fly off the screen.
        Instantiate(shot, shotSpawnLeft.position, Quaternion.Euler(0f, -bonusShotSpread, rigidBody.linearVelocity.x * tilt));
        Instantiate(shot, shotSpawnRight.position, Quaternion.Euler(0f, bonusShotSpread, rigidBody.linearVelocity.x * tilt));
    }

    void Move()
    {
        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(moveHorizontal, 0f, moveVertical);
        rigidBody.linearVelocity = movement * speed;

        rigidBody.position = new Vector3
        (
            Mathf.Clamp(rigidBody.position.x, boundary.xMin, boundary.xMax),
            0.0f,
            Mathf.Clamp(rigidBody.position.z, boundary.zMin, boundary.zMax)
        );

        //  Tilt
        rigidBody.rotation = Quaternion.Euler(0f, 0f, rigidBody.linearVelocity.x * -tilt);
    }
}
