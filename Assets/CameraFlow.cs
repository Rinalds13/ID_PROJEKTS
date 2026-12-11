using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public Collider2D ground;
    public float smoothSpeed = 5f;
    public float visibleFloor = 1f;

    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
    }

    void LateUpdate()
    {
        float x = Mathf.Lerp(
            transform.position.x,
            player.position.x,
            smoothSpeed * Time.deltaTime
        );

        float y = ground.bounds.max.y
            + cam.orthographicSize
            - visibleFloor;

        transform.position = new Vector3(
            x, y, transform.position.z
        );
    }
}