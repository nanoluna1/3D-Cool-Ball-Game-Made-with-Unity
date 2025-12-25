using UnityEngine;

/// <summary>
/// Shrinks the ring every time a ball collides with it.
/// Attach this to the ring object that has the collider.
/// </summary>
public class RingShrinker : MonoBehaviour
{
    [SerializeField, Min(0.0f)]
    private float shrinkAmount = 0.05f;

    [SerializeField, Min(0.01f)]
    private float minScale = 0.2f;

    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.collider.TryGetComponent<BallController>(out _))
        {
            return;
        }

        // Assume uniform scaling; shrink evenly on all axes.
        float current = transform.localScale.x;
        float next = Mathf.Max(minScale, current - shrinkAmount);
        transform.localScale = new Vector3(next, next, next);
    }
}
