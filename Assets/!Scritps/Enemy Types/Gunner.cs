using UnityEngine;

public class Gunner : Enemy
{
  [SerializeField] private float diveSpeedMult = 0.5f;
  [SerializeField] private float fireDelay = 0.2f;
  [SerializeField] private float maxSpread = 20f;
 
  [SerializeField] private int maxShots = 5;
  private int shotsFired = 0;
  
  
  private float shootTimer = 0f;
  private Vector2 GunnerdiveDirection;
  private bool hasDiveDirection = false;

  //Dives towards the player at Half Speed While Spraying bullets
  protected override void DiveMove()
  {
    DiveAtHalfSpeed();
    ShootTimer();
  }

  private void DiveAtHalfSpeed()
  {
    if (!hasDiveDirection)
    {
      GunnerdiveDirection = DirectionToPlayer();
      hasDiveDirection = true;
      shotsFired = 0;
      shootTimer = 0f;
    }
    
    Move(GunnerdiveDirection, diveSpeedMult);
  }

  private void ShootTimer()
  {
    // Already fired all 5 bullets, so stop shooting
    if (shotsFired >= maxShots) return;

    shootTimer += Time.deltaTime;

    if (shootTimer >= fireDelay)
    {
      SprayBullet();
      shotsFired++;
      shootTimer = 0f;
    }
  }
  
  private void SprayBullet()
  {
    // Don't shoot if the player has been destroyed
    if (GameManager.Instance.GetPlayer() == null) return;

    float angle = Random.Range(-maxSpread, maxSpread);
    Vector2 direction = Quaternion.Euler(0f, 0f, angle) * DirectionToPlayer();

    weapon.Shoot(transform.position, direction);
  }

  public override void Shoot()
  {
    
  }
}
