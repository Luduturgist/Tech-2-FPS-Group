using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime;
using Unity.VisualScripting;
using UnityEngine;

public class Enemy_Bomber : EnemyFollow
{
    [SerializeField] float explosionDelay = 1.5f;
    [SerializeField] float explosionRadius = 3;
    [SerializeField] bool autoTarget = true;
    [SerializeField] LayerMask explosionMask;
    [SerializeField] ParticleSystem explosionVFX;
    [Space]
    [SerializeField] MeshRenderer indicator;
    [SerializeField] Material hostile;
    [SerializeField] Material friendly;

    float timer = -1;
    CombatTarget selfTarget;

    public static int overrides;
    static Action FriendlyReset;
    bool docile = false;
    Material[] mats;


    private void OnEnable()
    {
        SawTarget.AddListener(TriggerAggro);
        FriendlyReset += OverrideEvent;
    }

    private void OnDisable()
    {
        FriendlyReset -= OverrideEvent;
        SawTarget.RemoveListener(TriggerAggro);
    }

    private void Start()
    {
        selfTarget = GetComponent<CombatTarget>();
        if (autoTarget)
        {
            target = PlayerMovement.Instance.transform;
        }
    }

    public override void TriggerAggro()
    {
        if (aggro || docile) return;

        if (overrides > 0)
        {
            ActivateFriendly();
        }
        else
        {
            ActivateHostile();
        }
    }

    void ActivateFriendly(bool free = false)
    {
        target = null;
        ChangeMaterial(1, friendly);
        nav.SetDestination(transform.position);
        if (!free) overrides--;
        aggro = false;
        docile = true;
        animator.SetBool("Docile", true);
    }

    void OverrideEvent()
    {
        if (!aggro) return;

        ActivateFriendly(true);
    }

    void ActivateHostile()
    {
        ChangeMaterial(1, hostile);
        base.TriggerAggro();
    }

    protected override void ProcessAttack()
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;
            if (timer <= 0)
            {
                GetComponent<CombatTarget>().TakeDamage(int.MaxValue/2);
            }
        }
        else if (timer == -1)
        {
            timer = explosionDelay;
            target = transform;
            animator.SetBool("Chasing", false);
        }
    }

    void Explode()
    {
        timer = 0;

        //Debug.Log("boom");
        List<CombatTarget> targets = GetRigidbodiesInRadius();
        if (targets.Count > 0)
        {
            List<CombatTarget> checklist = new List<CombatTarget>();
            //Debug.Log("some");
            foreach(CombatTarget tar in targets)
            {
                if (!checklist.Contains(tar))
                {
                    checklist.Add(tar);
                    tar.TakeDamage(attackDamage);
                }
            }
        }

        explosionVFX.transform.parent = transform.parent;
        explosionVFX.Play();
        StartCoroutine(DelayDestroy(explosionVFX));
        gameObject.SetActive(false);
    }

    IEnumerator DelayDestroy(ParticleSystem part)
    {
        yield return new WaitWhile(() => part.IsAlive());
        Destroy(gameObject);
    }

    public List<CombatTarget> GetRigidbodiesInRadius()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, explosionRadius, explosionMask);
        
        List<CombatTarget> combatTargets = new List<CombatTarget>();

        foreach (Collider col in colliders)
        {
            CombatTarget ct;
            if (col.attachedRigidbody != null && col.attachedRigidbody.TryGetComponent<CombatTarget>(out ct) && ct != selfTarget)
            {
                combatTargets.Add(ct);
                //Debug.Log("found");
            }
        }

        return combatTargets;
    }

    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }

    override public void EnemyDeath()
    {
        Explode();
    }

    public static void FriendlyOverride()
    {
        overrides = 3;
        FriendlyReset?.Invoke();
    }

    void ChangeMaterial(int i, Material m)
    {
        Material[] mats = indicator.materials;
        mats[i] = m;
        indicator.materials = mats;
    }
}
