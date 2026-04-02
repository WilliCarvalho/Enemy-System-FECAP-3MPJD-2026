using UnityEngine;

public class IdleState : BaseState
{
    public override void OnStart(GameObject gameObject)
    {
        gameObject.GetComponent<Renderer>().material.color = Color.green;
    }

    public override void OnTick()
    {
        Debug.Log("IdleState OnTick");
    }

    public override void OnEnd()
    {
        Debug.Log("IdleState OnEnd");
    }
}
