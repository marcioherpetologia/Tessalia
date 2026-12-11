using UnityEngine;

public abstract class PlayerState : EntityState
{
    protected Player player;
    protected PlayerInputSet input;

    public PlayerState(Player player, StateMachine stateMachine, string animBoolName) : base(stateMachine, animBoolName) // Construtor: método especial no qual será chamado quando criarmos instancias dessa classe
    {
        this.player = player;
        
        anim = player.anim;
        rb = player.rb;
        input = player.input;
    }

    public override void Update()
    {
        base.Update();
        
        if(input.Player.Dash.WasPressedThisFrame() && CanDash())
             stateMachine.ChangeState(player.dashState);
    }

    public override void UpdateAnimationParameters()
    {
        anim.SetFloat("yVelocity", rb.linearVelocity.y);
    }
  
    private bool CanDash()
    {
        if(player.wallDetected)
            return false;

        if (stateMachine.currentState == player.dashState)
            return false;
        
        return true;
    }
}
