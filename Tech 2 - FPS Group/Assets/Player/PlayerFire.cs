using Mono.Cecil;
using TMPro;
using UnityEngine;

public class PlayerFire : FiringObject
{
    [SerializeField] int maxAmmo = 5;
    [SerializeField] TMP_Text ammoText;

    [Header("Reference")]
    public InputReader reader;
    int ammoCount;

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

    private void OnDisable()
    {
        reader.FireEvent -= TriggerFire;
    }

    public void TriggerFire()
    {
        if (ammoCount-- <= 0) return;

        UpdateUI();
        ObjectFire();
    }

    public void UpdateUI()
    {
        if (ammoText != null)
        {
            ammoText.text = ammoCount.ToString();
        }

    }
}
