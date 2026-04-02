using UnityEngine;

public class BossEnemy : BaseEnemy
{
    [SerializeField] private AreaTrigger bossTrigger;
    private StateMachine StateMachine;

    private void Awake()
    {
        //bossTrigger.OnPlayerEnterArea += () => { StateMachine.TransitionTo<MeleeAttackState>(); };
        bossTrigger.OnPlayerEnterArea += StartCombat;
    }

    private void Start()
    {
        StateMachine = new StateMachine(this.gameObject);
        StateMachine.TransitionTo<IdleState>();
    }

    private void Update()
    {
        StateMachine.OnTick();
        if (health <= 3)
        {
            StateMachine.TransitionTo<RangedAttackState>();
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        TakeDamage(1);
    }

    protected override void Attack(){}
    
    protected override void CheckPlayerInRange(){}
    
    private void StartCombat() => StateMachine.TransitionTo<MeleeAttackState>();
}
