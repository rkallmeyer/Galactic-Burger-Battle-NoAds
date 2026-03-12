using UnityEngine;

public abstract class TutStateBase
{
    public abstract string Name { get; }
    public abstract void EnterState(Tutorial tutorial);
    public abstract void UpdateState(Tutorial tutorial);
    public abstract void NextStep(Tutorial tutorial);
}
