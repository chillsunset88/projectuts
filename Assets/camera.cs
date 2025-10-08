using UnityEngine;

public class camera : MonoBehaviour
{
    Transform posHero;
    public Vector3 offset;
    [SerializeField] float rotationSpeed = 120f;
    [SerializeField] float minPitch = -40f;
    [SerializeField] float maxPitch = 70f;
    float yaw;
    float pitch;
    float distance;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        posHero = GameObject.Find("hero").transform.Find("char_point_cam").transform;
        offset = new Vector3(posHero.localPosition.x, posHero.localPosition.y -0.5f, posHero.localPosition.z -3f);
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        distance = offset.magnitude;
        Vector3 normalizedOffset = offset.normalized;
        float clampedY = Mathf.Clamp(normalizedOffset.y, -1f, 1f);
        pitch = Mathf.Asin(clampedY) * Mathf.Rad2Deg;
        yaw = Mathf.Atan2(normalizedOffset.x, normalizedOffset.z) * Mathf.Rad2Deg;
    }

    // Update is called once per frame
    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        yaw += mouseX * rotationSpeed * Time.deltaTime;
        pitch -= mouseY * rotationSpeed * Time.deltaTime;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        float pitchRad = pitch * Mathf.Deg2Rad;
        float yawRad = yaw * Mathf.Deg2Rad;
        float cosPitch = Mathf.Cos(pitchRad);
        Vector3 direction = new Vector3(
            Mathf.Sin(yawRad) * cosPitch,
            Mathf.Sin(pitchRad),
            Mathf.Cos(yawRad) * cosPitch
        );

        offset = direction * distance;
        transform.position = posHero.position + offset;
        transform.LookAt(posHero.position);
    }
}
