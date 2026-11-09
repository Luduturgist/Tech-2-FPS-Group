using Mono.Cecil;
using TMPro;
using UnityEngine;

public class PlayerFire : FiringObject
{
    [SerializeField] int maxAmmo = 5;
    [SerializeField] float fireInterval = 0.5f;
    [SerializeField] float lookingWhileFiringMult = 0.8f;

    [Header("Reference")]
    public InputReader reader;
    [SerializeField] PlayerMovement movement;
    [SerializeField] TMP_Text ammoText;
    [SerializeField] PlayerCat heldCat;

    int ammoCount;
    float fireTimer = 0;
    bool triggerHeld = false;
    bool hasAmmo { get { return maxAmmo <= 0 || ammoCount > 0; } }

    const string LookMultKey = "FireMult";

    protected override void Start()
    {
        base.Start();
        ammoCount = maxAmmo;
        UpdateUI();
    }

    private void OnEnable()
    {
        reader.FireEvent += TriggerFire;
    }

    private void Update()
    {
        ProcessFire();
    }

    void ProcessFire()
    {
        if (!hasAmmo) return;

        if (fireTimer > 0)
        {
            fireTimer -= Time.deltaTime;
            if (fireTimer <= 0)
            {
                fireTimer = 0;
                if (triggerHeld)
                {
                    Fire();
                }
            }
        }
    }

    private void OnDisable()
    {
        reader.FireEvent -= TriggerFire;
    }

    public void TriggerFire(bool pressed)
    {
        triggerHeld = pressed;

        if (hasAmmo)
        {
            if (pressed)
            {
                movement.lookMultipliers[LookMultKey] = lookingWhileFiringMult;
            }
            else
            {
                movement.lookMultipliers[LookMultKey] = 1;
            }
        }
        
        if (pressed && hasAmmo && fireTimer == 0)
        {
            Fire();
        }
    }

    public void UpdateUI()
    {
        if (ammoText != null)
        {
            ammoText.text = ammoCount.ToString();
        }
    }

    void Fire()
    {
        if (heldCat.holdingCat)
        {
            heldCat.DropCat();
        }
        

        ammoCount--;
        if (ammoCount == 0)
        {
            movement.lookMultipliers[LookMultKey] = 1;
        }
        UpdateUI();
        ObjectFire();
        fireTimer = fireInterval;
    }
}
