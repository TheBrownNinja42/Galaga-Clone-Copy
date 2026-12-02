using Unity.VisualScripting;
using UnityEngine;

public class SplitterMini : Enemy
{
    [SerializeField] private float speedMult = 1.5f;
    [SerializeField] private float fireDelay = 0.5f;   // seconds between shots

    private Vector2 moveDirection = Vector2.down;
    private float shootTimer = 0f;

    private bool HasShot = false;

    // Called by the Splitter: sets which way this mini flies and starts it moving
    public void Launch(Vector2 direction)
    {
        moveDirection = direction.normalized;
        shootTimer = fireDelay;   // start "full" so the first shot fires immediately

        StartDive();   // ← CHANGE THIS to however Enemy starts a dive (see below)
    }

    // Keeps flying in its direction and shoots while moving
    protected override void DiveMove()
    {
        Move(moveDirection, speedMult);
        ShootTimer();
    }

    // Counts up every frame and fires a bullet every fireDelay seconds
    private void ShootTimer()
    {
        if (HasShot) return;
        
        shootTimer += Time.deltaTime;

        if (shootTimer >= fireDelay)
        {
            FireAtPlayer();
            shootTimer = 0f;
            HasShot = true;
        }
    }

    // Fires one bullet at the player
    private void FireAtPlayer()
    {
        // Don't shoot if the player has been destroyed
        if (GameManager.Instance.GetPlayer() == null) return;

        weapon.Shoot(transform.position, DirectionToPlayer());
    }

    // Minis only shoot through their own timer, so Enemy's normal shooting is turned off
    public override void Shoot()
    {
        
    }
}
