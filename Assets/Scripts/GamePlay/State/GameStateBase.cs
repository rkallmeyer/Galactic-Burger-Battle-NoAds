using UnityEngine;

public abstract class GameStateBase
{
    public abstract string Name { get; }
    public abstract void EnterState(GamePlay gamePlay);
    public abstract void UpdateState(GamePlay gamePlay);
}
