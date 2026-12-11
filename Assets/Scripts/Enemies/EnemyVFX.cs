using UnityEngine;

public class EnemyVFX : EntityVFX
{
    [Header("Counter Attack Window FX")]
    [SerializeField] private GameObject attackAlert;
    
    public void EnableAttackAlert(bool enable) => attackAlert.SetActive(enable);
}
