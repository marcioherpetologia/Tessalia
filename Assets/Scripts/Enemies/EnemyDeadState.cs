using UnityEngine;

public class EnemyDeadState : EnemyState
{
    private Collider2D collider2D;
    
    public EnemyDeadState(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
        collider2D = enemy.GetComponent<Collider2D>();
    }

    public override void Enter()
    {
        anim.enabled = false;
        collider2D.enabled = false;
        
        rb.gravityScale = 5;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 15);
        
        stateMachine.SwitchOffStateMachine();
    }
}
