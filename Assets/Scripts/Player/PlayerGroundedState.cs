using UnityEngine;

public class PlayerGroundedState : PlayerState // Esta classe será uma combinação de todos os estados de solo, ex. Idle e Jump
{
    public PlayerGroundedState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Update()
    {
        base.Update();
        
        if(rb.linearVelocity.y < 0 && !player.groundDetected)
            stateMachine.ChangeState(player.fallState);
        
        if (input.Player.Jump.WasPressedThisFrame()) 
            stateMachine.ChangeState(player.jumpState);
        
        if(input.Player.Attack.WasPressedThisFrame())
            stateMachine.ChangeState(player.basicAttackState);
        
        if(input.Player.CounterAttack.WasPressedThisFrame())
            stateMachine.ChangeState(player.counterAttackState);
            
    }
}
