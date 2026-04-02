using UnityEngine;

public class MeleeAttackState : BaseState
{
    private BossEnemy boss;
    public override void OnStart(GameObject gameObject)
    
    {
        gameObject.GetComponent<Renderer>().material.color = Color.blue;
        boss = gameObject.GetComponent<BossEnemy>();
    }

    public override void OnTick()
    {
        //esse object é uma biblioteca (naquela brisa do mono q herda do coiso tal), dai nao precisa de stress :D
        var playerPosition = Object.FindFirstObjectByType<PlayerBehaviour>().transform.position;
        FollowPlayer(playerPosition);
    }

    private void FollowPlayer(Vector3 playerPosition)
    {
        Vector3 correctedPosition = new Vector3(playerPosition.x, boss.transform.position.y, playerPosition.z);
        boss.transform.position = Vector3.MoveTowards(boss.transform.position, correctedPosition, boss.GetMoveSpeed() * Time.deltaTime);
    }

    public override void OnEnd()
    {
        
    }
}