using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public Vector3 offset = new Vector3(0f, 2.3f, -7f);
    public float smoothSpeed = 8f;
    void LateUpdate()
    {
        Vector3 desiredPosition = player.TransformPoint(offset);

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothSpeed * Time.deltaTime);

        transform.LookAt(player.position + Vector3.up * 1.5f);
    }
}