using UnityEngine;

public class StateMachine // Classe que será a referência para o state atual
{
    public EntityState currentState { get; private set; } // public para leitura e private para alteração
    public bool canChangeState;
    
    public void Initialize(EntityState startState) // Método para inicializar um novo state
    {
        canChangeState = true;
        currentState = startState;
        currentState.Enter();
    }
    
    public void ChangeState(EntityState newState)
    {
        if (!canChangeState)
            return;
        
        currentState.Exit();
        currentState = newState;
        currentState.Enter();
    }

    public void UpdateActiveState()
    {
        currentState.Update();
    }
    
    public void SwitchOffStateMachine() => canChangeState = false;
    
}
