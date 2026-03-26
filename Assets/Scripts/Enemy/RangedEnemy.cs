using System;
using UnityEngine;

public class RangedEnemy : BaseEnemy
{
    [SerializeField] private float attackRange;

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
        if (distanceFromPlayer <= attackRange)
        {
            Attack();  
        }
        else if (distanceFromPlayer <= detectRange && 
                 distanceFromPlayer > attackRange)
        {
            FollowPlayer(PlayerPosition);
        }
    }
    
    protected override void Attack()
    {
        print("Attacking player from distance");
    }
}
