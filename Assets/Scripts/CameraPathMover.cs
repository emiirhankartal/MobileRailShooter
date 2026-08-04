using UnityEngine;

public class CameraPathMover : MonoBehaviour
{
    [SerializeField] private Transform[] points;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotateSpeed = 4f;
    [SerializeField] private float reachDistance = 0.2f;

    private int currentPointIndex = 0;

    private void Update()
    {
        if (points == null || points.Length == 0)
            return;

        if (currentPointIndex >= points.Length)
            return;

        Transform targetPoint = points[currentPointIndex];

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPoint.position,
            moveSpeed * Time.deltaTime
        );

        Vector3 direction = targetPoint.position - transform.position;
        direction.y = 0f; // Kameranın yukarı-aşağı saçma dönmesini engeller.

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotateSpeed * Time.deltaTime
            );
        }

        float distance = Vector3.Distance(transform.position, targetPoint.position);

        if (distance <= reachDistance)
        {
            currentPointIndex++;
        }
    }
}