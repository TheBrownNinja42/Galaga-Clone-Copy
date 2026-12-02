using UnityEngine;

public class Splitter : Enemy
{
    [Header("Dive")]
    [SerializeField] private float diveSpeedMult = 1.5f;
    [SerializeField] private float splitDelay = 1f;      // seconds into the dive before splitting

    [Header("Split")]
    [SerializeField] private SplitterMini miniPrefab;    // the small enemy to spawn
    [SerializeField] private float miniScale = 0.5f;     // minis are half the size
    [SerializeField] private float splitGap = 0.5f;      // how far apart the minis spawn

    private float splitTimer = 0f;

    // Dives down and to the right like the Butterfly, then splits after splitDelay seconds
    protected override void DiveMove()
    {
        Move(new Vector2(1f, -1f), diveSpeedMult);

        splitTimer += Time.deltaTime;

        if (splitTimer >= splitDelay)
        {
            Split();
        }
    }

    // Replaces this enemy with two minis flying in opposite directions (no points given)
    private void Split()
    {
        SpawnMini(-1f);   // left mini
        SpawnMini(1f);    // right mini

        GameManager.Instance.EnemyDestroyed(this);
        Destroy(gameObject);
    }

    // Spawns one mini to the left (-1) or right (1) and launches it that way
    private void SpawnMini(float side)
    {
        Vector3 spawnPos = transform.position + new Vector3(side * splitGap, 0f, 0f);

        SplitterMini mini = Instantiate(miniPrefab, spawnPos, Quaternion.identity);
        mini.transform.localScale = transform.localScale * miniScale;
        
        // (-1,-1) = down-left, (1,-1) = down-right
        mini.Launch(new Vector2(side, -1f));
    }
}
