using UnityEngine;

public class HoleTrigger : MonoBehaviour
{
    [SerializeField]
    private BallManager manager;

    private void OnTriggerEnter(Collider other)
    {
        BallController ball = other.GetComponent<BallController>();
        if (ball != null && manager != null)
        {
            manager.HandleBallScored(ball);
        }
    }

    private void Reset()
    {
        if (manager == null)
        {
            manager = FindObjectOfType<BallManager>();
        }
    }
}
