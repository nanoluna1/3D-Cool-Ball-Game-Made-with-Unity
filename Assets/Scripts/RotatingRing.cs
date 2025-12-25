using UnityEngine;

public class RotatingRing : MonoBehaviour
{
    [SerializeField]
    private float rotationSpeed = 45f;

    [SerializeField]
    private Vector3 rotationAxis = Vector3.up;

    [SerializeField]
    private bool useLocalSpace = true;

    private void Update()
    {
        float delta = rotationSpeed * Time.deltaTime;
        if (useLocalSpace)
        {
            transform.Rotate(rotationAxis, delta, Space.Self);
        }
        else
        {
            transform.Rotate(rotationAxis, delta, Space.World);
        }
    }
}
