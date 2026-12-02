using UnityEngine;
public class Kamikaze : Enemy
{
    [SerializeField] private int ExplosionDamage = 30;
    
    protected override void DiveMove()
    {
        if (IsPlayerClose())
        {
            Explode();
            return; //stops here, as the enemy is dead
        }
        
        //Else/Otherwise, it uses its dive move towards the player
        base.DiveMove();
    }

    private void Explode()
    {
        Player player = GameManager.Instance.GetPlayer();

        //Only damage the player if they still exist
        if (player != null)
        {
            player.TakeDamage(ExplosionDamage);
        }
        
        GameManager.Instance.EnemyDestroyed(this);
        Destroy(gameObject);
    }

    public override void Shoot()
    {
        
    }
}
