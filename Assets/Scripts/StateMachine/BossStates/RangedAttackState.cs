using UnityEngine;

public class RangedAttackState : BaseState
{
    public override void OnStart(GameObject gameObject)
    {
        gameObject.GetComponent<Renderer>().material.color = Color.red;
    }

    public override void OnTick()
    {
        
    }

    public override void OnEnd()
    {
        
    }
}
