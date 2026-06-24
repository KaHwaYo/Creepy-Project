using UnityEngine;

public sealed class LookAtPlayer : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private bool yAxisOnly = true;
    [SerializeField] private float rotationSpeed = 360f;
    [SerializeField] private Vector3 rotationOffset;

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        Vector3 targetPosition = target.position;

        if (yAxisOnly)
        {
            targetPosition.y = transform.position.y;
        }

        Vector3 direction = targetPosition - transform.position;
        if (direction.sqrMagnitude < 0.0001f)
        {
            return;
        }

        Quaternion targetRotation = Quaternion.LookRotation(direction.normalized);
        targetRotation *= Quaternion.Euler(rotationOffset);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }
}
