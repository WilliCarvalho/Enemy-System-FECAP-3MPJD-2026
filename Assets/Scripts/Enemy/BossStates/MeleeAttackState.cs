using UnityEngine;

public class MeleeAttackState : BaseState
{
    private BossEnemy boss;
    private static GameObject GameObjectRef;
    public override void OnStart(GameObject gameObject)
    {
        GameObjectRef = gameObject;
        gameObject.GetComponent<Renderer>().material.color = Color.yellow;
        boss = gameObject.GetComponent<BossEnemy>();
    }

    public override void OnTick()
    {
        Vector3 PlayerPosition = Object.FindFirstObjectByType<PlayerBehaviour>().transform.position;
        FollowPlayer(PlayerPosition);
    }
    
    protected void FollowPlayer(Vector3 playerPosition)
    {
        Vector3 correctedPosition = new Vector3(playerPosition.x, boss.transform.position.y, playerPosition.z);
        boss.transform.position = Vector3.MoveTowards(boss.transform.position,
            correctedPosition,
            boss.GetMoveSpeed() * Time.deltaTime);
    }

    public override void OnEnd()
    {
        Debug.Log("End Melee Attack State");
    }
}
