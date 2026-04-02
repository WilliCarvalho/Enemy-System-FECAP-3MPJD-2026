using System;
using UnityEngine;

public abstract class BaseEnemy : MonoBehaviour
{
    [SerializeField] protected int health;
    [SerializeField] protected int strength;
    [SerializeField] protected float moveSpeed;
    [SerializeField] protected float detectRange;

    protected void TakeDamage(int damage)
    {
        health -= damage;
        Debug.Log("Current health: " + health);
        CheckHealth();
    }

    private void CheckHealth()
    {
        if (health <= 0)
        {
            HandleDeath();
        }
    }

    private void HandleDeath()
    {
        print("ENEMY IS DEAD!!!");
        Destroy(gameObject);
    }
    
    protected void FollowPlayer(Vector3 playerPosition)
    {
        transform.position = Vector3.MoveTowards(transform.position,
            playerPosition,
            moveSpeed * Time.deltaTime);
    }

    public float GetDetectRange() => detectRange;
    public float GetMoveSpeed() => moveSpeed;

    protected abstract void Attack();
    protected abstract void CheckPlayerInRange();

    private void OnDrawGizmosSelected()
    {
        Vector3 playerPosition = FindFirstObjectByType<PlayerBehaviour>().transform.position;
        float distance = Mathf.Abs(Vector3.Distance(transform.position, playerPosition));
        if (distance <= detectRange)
        {
            Gizmos.color = Color.red;
        }
        else
        {
            Gizmos.color = Color.green;
        }
        Gizmos.DrawWireSphere(transform.position, detectRange);
    }
}
