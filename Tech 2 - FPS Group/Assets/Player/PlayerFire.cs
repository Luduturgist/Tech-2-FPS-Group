using Mono.Cecil;
using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerFire : FiringObject
{
    [SerializeField] int maxAmmo = 5;
    [SerializeField] float minFireInterval = 0.5f;
    [SerializeField] float maxFireInterval = 0.5f;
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
    float doctoredFiringInterval { get { return Mathf.Lerp(minFireInterval, maxFireInterval, firingMult); } }
    [NonSerialized] public float firingMult = 0;

    const string LookMultKey = "FireMult";

    protected override void Start()
    {
        base.Start();
        ammoCount = maxAmmo;
        UpdateUI();
    }

    private void OnEnable()
    {
        reader.FireEvent += ToggleFiring;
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
                if (triggerHeld && hasAmmo)
                {
                    Fire();
                }
            }
        }
    }

    private void OnDisable()
    {
        reader.FireEvent -= ToggleFiring;
    }

    public void ToggleFiring(bool firing)
    {
        triggerHeld = firing;

        if (hasAmmo && firing)
        {
            movement.lookMultipliers[LookMultKey] = lookingWhileFiringMult;
            if (fireTimer == 0)
            {
                Fire();
            }
        }
        else
        {
            movement.lookMultipliers[LookMultKey] = 1;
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
        
        if (maxAmmo > 0)
        {
            ammoCount--;
            if (ammoCount == 0)
            {
                ToggleFiring(false);
            }
            UpdateUI();
        }

        ObjectFire();
        fireTimer = doctoredFiringInterval;
    }
}
