using UnityEngine;

public class Chest : MonoBehaviour, IDamageable
{
    private Rigidbody2D rb => GetComponent<Rigidbody2D>();
    private Animator anim => GetComponentInChildren<Animator>();
    private EntityVFX vfx => GetComponent<EntityVFX>();
    
    [Header("Open Details")]
    [SerializeField] private Vector2 knockback;
    
    public void TakeDamage(float damage, Transform damageDealer) // Obrigatório por contrato de interface
    {
        anim.SetBool("chestOpen", true);
        vfx.PlayOnDamageVFX();
        rb.linearVelocity = knockback;
        rb.angularVelocity = Random.Range(-200f,  200f);
    }
}
