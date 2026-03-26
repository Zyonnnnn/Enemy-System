using System;
using UnityEngine;

public class RangedEnemy : BaseEnemy
{
    [SerializeField] private float attackRange;
     
    protected override void Attack()
    {
        Debug.Log("etc e tal");
    }

    private void Update()
    {
        CheckPlayerInRange();
    }

    protected override void CheckPlayerInRange()
    {
        var playerPosition = FindFirstObjectByType<PlayerBehaviour>().transform.position;
        var distanceFromPlayer = Mathf.Abs( Vector3.Distance(playerPosition, transform.position));

        if (distanceFromPlayer <= attackRange)
        {
            Attack();
        }
        else if (distanceFromPlayer <= detectRange && distanceFromPlayer > attackRange)
        {
            FollowPlayer(playerPosition);
        }
    }
}
