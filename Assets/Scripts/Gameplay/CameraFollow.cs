using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float smoothSpeed = 10f;
    [SerializeField] private float verticalOffset = 2f;

    private void LateUpdate()
    {
        if (target == null) return;

        if (target.position.y + verticalOffset > transform.position.y)
        {
            Vector3 targetPosition = new Vector3(transform.position.x, target.position.y + verticalOffset, transform.position.z);
            transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);
        }
    }
}