using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float followSpeed = 5f;
    [SerializeField] private float lookAheadAmount = 2f;
    [SerializeField] private float verticalOffset = 1.5f;

    private Camera cam;

    private void Awake()
    {
        cam = Camera.main;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        // Get player's screen position
        Vector3 screenPos = cam.WorldToViewportPoint(target.position);

        float dynamicOffsetX = 0f;

        if (screenPos.x > 0.5f)
        {
            dynamicOffsetX = -lookAheadAmount;
        }
        else if (screenPos.x < 0.5f)
        {
            dynamicOffsetX = lookAheadAmount;
        }

        Vector3 desiredPosition = new Vector3(
            target.position.x + dynamicOffsetX,
            target.position.y + verticalOffset,
            transform.position.z
        );

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            followSpeed * Time.deltaTime
        );
    }
}
