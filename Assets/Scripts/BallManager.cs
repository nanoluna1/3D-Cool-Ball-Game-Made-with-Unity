using System.Collections.Generic;
using UnityEngine;

public class BallManager : MonoBehaviour
{
    [SerializeField]
    private GameObject ballPrefab;

    [SerializeField]
    private Transform spawnPoint;

    [SerializeField, Min(1)]
    private int startingBallCount = 1;

    [SerializeField, Min(1)]
    private int maxBallCount = 10;

    [SerializeField]
    private float spawnRadius = 0.25f;

    [SerializeField]
    private float spawnHeightOffset = 0.25f;

    private readonly List<BallController> _balls = new();

    private void Awake()
    {
        if (spawnPoint == null)
        {
            spawnPoint = transform;
        }
    }

    private void Start()
    {
        for (int i = 0; i < startingBallCount; i++)
        {
            SpawnBall();
        }
    }

    private void SpawnBall()
    {
        if (_balls.Count >= maxBallCount || ballPrefab == null)
        {
            return;
        }

        GameObject ballObj = Instantiate(ballPrefab, GetSpawnPosition(), Quaternion.identity);
        BallController ball = ballObj.GetComponent<BallController>();
        if (ball == null)
        {
            ball = ballObj.AddComponent<BallController>();
        }

        ball.Manager = this;
        _balls.Add(ball);
    }

    private Vector3 GetSpawnPosition()
    {
        Vector2 offset = Random.insideUnitCircle * spawnRadius;
        return spawnPoint.position + new Vector3(offset.x, spawnHeightOffset, offset.y);
    }

    public void HandleBallScored(BallController ball)
    {
        if (ball == null)
        {
            return;
        }

        ball.Respawn(GetSpawnPosition());

        if (_balls.Count < maxBallCount)
        {
            SpawnBall();
        }
    }
}
