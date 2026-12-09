using System;
using UnityEngine;

public class EntityHealth : MonoBehaviour, IDamageable
{
    private Entity entity;
    private EntityVFX entityVFX;
    
    [SerializeField] protected float currentHP;
    [SerializeField] protected float maxHP = 100;
    [SerializeField] protected bool isDead;
    
    [Header("Knockback Details")]
    [SerializeField] private Vector2 knockbackPower = new Vector2(1.5f, 2.5f);
    [SerializeField] private Vector2 heavyKnockbackPower = new Vector2(5f, 5f);
    [SerializeField] private float knockbackDuration = .2f;
    [SerializeField] private float heavyKnockbackDuration = .5f;
    
    [Header("Heavy Damage Details")]
    [SerializeField] private float heavyDamageThreshold = .3f;

    protected virtual void Awake()
    {
        entity = GetComponent<Entity>();
        entityVFX = GetComponent<EntityVFX>();
        
        currentHP = maxHP;
    }

    public virtual void TakeDamage(float damage,Transform damageDealer) //dealer = fornecedor do ataque, ou seja, quem está atacando
    {
        if (isDead)
            return;
        
        Vector2 knockback = CalculateKnockback(damage, damageDealer);
        float duration = CalculateDuration(damage);
        
        entity?.ReceiveKnockback(knockback, duration);
        entityVFX?.PlayOnDamageVFX();
        ReduceHP(damage);
    }

    protected void ReduceHP(float damage)
    {
        
        currentHP -= damage;

        if (currentHP <= 0)
            Die();
    }

    private void Die()
    {
        isDead = true;
        entity.EntityDeath();
    }

    private Vector2 CalculateKnockback(float damage, Transform damageDealer)
    {
        int direction = transform.position.x > damageDealer.position.x ? 1 : -1;
        Vector2 knockback = IsHeavyDamage(damage) ? heavyKnockbackPower : knockbackPower;
        knockback.x = knockback.x * direction;
        return knockback;
    }
    
    private float CalculateDuration(float damage) => IsHeavyDamage(damage) ? heavyKnockbackDuration : knockbackDuration;

    private bool IsHeavyDamage(float damage) => damage / maxHP > heavyDamageThreshold; //queremos que o dano seja uma porcentagem do valor máximo, caso essa porcentagem seja maior que o threshold, resultará true

}
    
