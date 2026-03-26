using UnityEngine;

public class MeleeEnemy : BaseEnemy
{

    private void Update()
    {
        CheckPlayerInRange();
    }

    protected override void CheckPlayerInRange()
    {
        Vector3 PlayerPosition =
            FindFirstObjectByType<PlayerBehaviour>().transform.position;
        float distanceFromPlayer = 
            Mathf.Abs(Vector3.Distance(PlayerPosition, transform.position));
        if (distanceFromPlayer <= detectRange)
        {
            FollowPlayer(PlayerPosition);
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.tag == "Player")
        {
            Attack();
        }
    }

    protected override void Attack()
    {
        print("Attacking player!");
    }
}
