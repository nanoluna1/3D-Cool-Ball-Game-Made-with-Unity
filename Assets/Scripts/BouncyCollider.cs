using UnityEngine;

[RequireComponent(typeof(Collider))]
public class BouncyCollider : MonoBehaviour
{
    public enum BounceMode
    {
        Controlled,
        BouncyBall,
        NightmareReactor,
        Moonball
    }

    [SerializeField, Range(0f, 10f)]
    private float bounce = 1f;

    [SerializeField]
    private BounceMode mode = BounceMode.Controlled;

    private const float MaxOutgoingSpeed = 80f; // safety cap to avoid runaway velocities

    private void Awake()
    {
        Collider col = GetComponent<Collider>();
        if (col == null)
        {
            return;
        }

        // Simple, always-bouncy surface with minimal friction.
        PhysicMaterial mat = new PhysicMaterial("RuntimeBouncy-" + name)
        {
            bounciness = 1f,
            dynamicFriction = 0f,
            staticFriction = 0f,
            bounceCombine = PhysicMaterialCombine.Maximum,
            frictionCombine = PhysicMaterialCombine.Minimum
        };

        col.material = mat;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.contactCount == 0)
        {
            return;
        }

        Rigidbody otherRb = collision.rigidbody;
        if (otherRb == null)
        {
            return;
        }

        Vector3 normal = collision.GetContact(0).normal;
        Vector3 velocity = otherRb.velocity;

        float multiplier = GetBounceMultiplier(velocity.magnitude);
        Vector3 reflected = Vector3.Reflect(velocity, normal) * multiplier;

        float mag = reflected.magnitude;
        if (mag > MaxOutgoingSpeed)
        {
            reflected = reflected.normalized * MaxOutgoingSpeed;
        }

        otherRb.velocity = reflected;
    }

    private float GetBounceMultiplier(float impactSpeed)
    {
        // One slider controls boost, but each mode sets how aggressively it responds.
        float clampedBounce = Mathf.Clamp(bounce, 0f, 10f);

        switch (mode)
        {
            case BounceMode.Controlled:
                // Gentle scaling, good for predictable rebounds.
                return 1f + clampedBounce * 0.2f;
            case BounceMode.BouncyBall:
                // Arcade feel; noticeable but not wild.
                return 1.2f + clampedBounce * 0.35f;
            case BounceMode.NightmareReactor:
                // High energy; ramps faster with speed for chaos.
                float speedFactor = Mathf.Clamp01(impactSpeed / 10f);
                return 1.5f + clampedBounce * 0.6f * (0.5f + 0.5f * speedFactor);
            case BounceMode.Moonball:
                // Floaty, softer rebounds.
                return 0.8f + clampedBounce * 0.15f;
            default:
                return 1f + clampedBounce * 0.2f;
        }
    }
}
