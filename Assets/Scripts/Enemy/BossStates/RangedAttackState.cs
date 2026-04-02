using UnityEngine;

public class RangedAttackState : BaseState
{
    public override void OnStart(GameObject gameObject)
    {
        gameObject.GetComponent<Renderer>().material.color = Color.red;
    }

    public override void OnTick()
    {
        throw new System.NotImplementedException();
    }

    public override void OnEnd()
    {
        throw new System.NotImplementedException();
    }
}
