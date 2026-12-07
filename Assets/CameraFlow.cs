using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public float smoothSpeed = 5f;
    public float yOffset = 2f;

    void LateUpdate()
    {
        Vector3 position = new Vector3(
            player.position.x,
            player.position.y + yOffset,
            transform.position.z
        );

        transform.position = Vector3.Lerp(
            transform.position,
            position,
            smoothSpeed * Time.deltaTime
        );
    }
}