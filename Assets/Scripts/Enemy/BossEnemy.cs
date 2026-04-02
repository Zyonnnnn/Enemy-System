using System;
using Unity.VisualScripting;
using UnityEngine;

public class BossEnemy : BaseEnemy
{
    [SerializeField] private AreaTrigger bossTrigger;
    private StateMachine StateMachine;

    private void Awake()
    {
        // essa bomba bizarra ae é tipo um metodo so que uma linha so :P
        bossTrigger.OnPlayerEnterArea += () => { StateMachine.TransitionTo<MeleeAttackState>(); };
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
        
    }

    protected override void Attack()
    {
        
    }

    protected override void CheckPlayerInRange()
    {
        
    }
}
