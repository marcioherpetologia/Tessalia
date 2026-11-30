using System;
using UnityEngine;

public class EntityHealth : MonoBehaviour
{
    private Entity entity;
    private EntityVFX entityVFX;
    
    [SerializeField] protected float maxHP = 100;
    [SerializeField] protected bool isDead;
    
    [Header("Knockback Details")]
    [SerializeField] private Vector2 knockbackPower = new Vector2(1.5f, 2.5f);
    [SerializeField] private float knockbackDuration = .2f;

    protected virtual void Awake()
    {
        entity = GetComponent<Entity>();
        entityVFX = GetComponent<EntityVFX>();
    }

    public virtual void TakeDamage(float damage,Transform damageDealer) //dealer = fornecedor do ataque, ou seja, quem está atacando
    {
        if (isDead)
            return;
        
        Vector2 knockback = CalculateKnockback(damageDealer);
        entity?.ReceiveKnockback(knockbackPower, knockbackDuration);
        
        entityVFX?.PlayOnDamageVFX();
        ReduceHP(damage);
    }

    protected void ReduceHP(float damage)
    {
        
        maxHP -= damage;

        if (maxHP < 0)
            Die();
    }

    private void Die()
    {
        isDead = true;
    }

    private Vector2 CalculateKnockback(Transform damageDealer)
    {
        int direction = transform.position.x > damageDealer.position.x ? 1 : -1;
        Vector2 knockback = knockbackPower;
        knockback.x *= direction;
        return knockback;
    }
}
    
