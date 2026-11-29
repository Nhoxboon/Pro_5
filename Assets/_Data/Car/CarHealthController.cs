using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarHealthController : NhoxBehaviour, IDamageable
{
    [SerializeField] protected CarController car;
    [SerializeField] protected int maxHealth = 100;
    [SerializeField] protected int currentHealth;

    [Header("Explosion Settings")]
    [SerializeField] protected int explosionDamage = 350;
    [SerializeField] protected Transform explosionPoint;
    [SerializeField] protected float explosionRadius = 3f;
    [SerializeField] protected float explosionDelay = 3f;
    [SerializeField] protected float explosionForce = 7f;
    [SerializeField] protected float explosionUpwardsModifier = 2f;
    [Space]
    [SerializeField] protected ParticleSystem fireVfx;
    [SerializeField] protected ParticleSystem explosionVfx;

    protected bool isBroken;

    protected override void Start()
    {
        base.Start();
        currentHealth = maxHealth;
    }

    protected void Update()
    {
        if (fireVfx.gameObject.activeSelf)
            fireVfx.transform.rotation = Quaternion.identity;
    }

    protected override void LoadComponents()
    {
        base.LoadComponents();
        LoadCarCtrl();
        LoadExplosionPoint();
        LoadFireVFX();
        LoadExplosionVFX();
    }

    protected void LoadCarCtrl()
    {
        if(car != null) return;
        car = GetComponentInParent<CarController>();
        Debug.Log(transform.name + " :LoadCarCtrl", gameObject);
    }

    protected void LoadExplosionPoint()
    {
        if(explosionPoint != null) return;
        explosionPoint = transform.Find("ExplosionPoint");
        Debug.Log(transform.name + " :LoadExplosionPoint", gameObject);
    }

    protected void LoadFireVFX()
    {
        if(fireVfx != null) return;
        fireVfx = transform.Find("FireVFX").GetComponent<ParticleSystem>();
        Debug.Log(transform.name + " :LoadFireVFX", gameObject);
    }

    protected void LoadExplosionVFX()
    {
        if(explosionVfx != null) return;
        explosionVfx = transform.Find("ExplosionVFX").GetComponent<ParticleSystem>();
        Debug.Log(transform.name + " :LoadExplosionVFX", gameObject);
    }

    protected void ReduceHealth(int amount)
    {
        if(isBroken) return;
        currentHealth -= amount;
        if (currentHealth <= 0)
            BrakeTheCar();
    }

    protected void BrakeTheCar()
    {
        currentHealth = 0;
        isBroken = true;
        car.BrakeTheCar();

        fireVfx.gameObject.SetActive(true);
        StartCoroutine(ExplosionCoroutine(explosionDelay));
    }

    public void TakeDamage(int damage)
    {
        ReduceHealth(damage);
        car.NotifyHealthChanged(currentHealth, maxHealth);
    }

    public void BroadcastCurrentHealth() => car.NotifyHealthChanged(currentHealth, maxHealth);

    protected IEnumerator ExplosionCoroutine(float delay)
    {
        yield return new WaitForSeconds(delay);

        explosionVfx.gameObject.SetActive(true);
        car.Rb.constraints = RigidbodyConstraints.None;
        car.Rb.AddExplosionForce(explosionForce * car.Rb.mass, explosionPoint.position,
            explosionRadius, explosionUpwardsModifier, ForceMode.Impulse);
        Explode();
    }

    protected void Explode()
    {
        HashSet<Transform> uniqueEntities = new HashSet<Transform>();
        Collider[] cols = Physics.OverlapSphere(explosionPoint.position, explosionRadius);

        foreach (Collider hit in cols)
        {
            if (hit.TryGetComponent(out IDamageable damageable))
            {
                Transform rootEntity = hit.transform.root;
                if (!uniqueEntities.Add(rootEntity))
                    continue;
                damageable.TakeDamage(explosionDamage);
            }
            ApplyPhysicalForce(hit);
        }
    }

    protected void ApplyPhysicalForce(Collider hit)
    {
        if (hit.TryGetComponent(out Rigidbody rbd))
            rbd.AddExplosionForce(explosionForce, explosionPoint.position, explosionRadius, explosionUpwardsModifier,
                ForceMode.VelocityChange);
    }

    protected void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(explosionPoint.position, explosionRadius);
    }
}
