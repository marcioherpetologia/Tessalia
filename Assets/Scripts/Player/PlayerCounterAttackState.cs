using UnityEngine;

public class PlayerCounterAttackState : PlayerState
{
    public PlayerCounterAttackState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        stateTimer = 1;
    }

    public override void Update()
    {
        base.Update();
        
        if(stateTimer < 0)
            stateMachine.ChangeState(player.idleState);
    }
}
