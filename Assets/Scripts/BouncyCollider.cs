using UnityEngine;

[RequireComponent(typeof(Collider))]
public class BouncyCollider : MonoBehaviour
{
    [SerializeField, Range(0f, 512f)]
    private float bounce = 1f;

    [SerializeField, Range(0f, 1f)]
    private float friction = 0f;

    [SerializeField]
    private PhysicMaterialCombine bounceCombine = PhysicMaterialCombine.Maximum;

    [SerializeField]
    private PhysicMaterialCombine frictionCombine = PhysicMaterialCombine.Minimum;

    [SerializeField, Tooltip("Optional cap to avoid runaway speeds (0 = uncapped).")]
    private float maxSpeed = 0f;

    private void Awake()
    {
        ApplyBounceToMaterial();
    }

    private void OnValidate()
    {
        ApplyBounceToMaterial();
    }

    private void ApplyBounceToMaterial()
    {
        Collider col = GetComponent<Collider>();
        if (col == null)
        {
            return;
        }

        PhysicMaterial mat = col.sharedMaterial;
        if (mat == null)
        {
            mat = new PhysicMaterial("RuntimeBouncy-" + name);
            col.sharedMaterial = mat;
            col.material = mat;
        }

        // Unity's PhysicMaterial bounciness is 0..1. Higher slider values are clamped.
        mat.bounciness = Mathf.Clamp01(bounce);
        mat.dynamicFriction = Mathf.Clamp01(friction);
        mat.staticFriction = Mathf.Clamp01(friction);
        mat.bounceCombine = bounceCombine;
        mat.frictionCombine = frictionCombine;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.contactCount == 0 || bounce <= 1f)
        {
            return; // let the PhysicMaterial handle normal cases
        }

        Rigidbody otherRb = collision.rigidbody;
        if (otherRb == null)
        {
            return;
        }

        Vector3 normal = collision.GetContact(0).normal;
        Vector3 velocity = otherRb.velocity;

        // Only amplify if the body is already moving away from the surface along the normal.
        float normalSpeed = Vector3.Dot(velocity, normal);
        if (normalSpeed > 0f)
        {
            float multiplier = Mathf.Max(1f, bounce);
            Vector3 tangent = velocity - normal * normalSpeed;
            Vector3 boosted = tangent + normal * normalSpeed * multiplier;

            if (maxSpeed > 0f)
            {
                float mag = boosted.magnitude;
                if (mag > maxSpeed)
                {
                    boosted = boosted.normalized * maxSpeed;
                }
            }

            otherRb.velocity = boosted;
        }
    }
}
