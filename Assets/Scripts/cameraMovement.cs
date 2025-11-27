using UnityEngine;

public class cameraMovement : MonoBehaviour
{
    public Transform target;
    public float distance = 4f;
    public float height = 1.7f;
    public float mouseSensitivity = 3f;

    private float yaxis;
    private float xaxis;

    void Awake()
    {
        transform.rotation = Quaternion.Euler(30, 0, 0);
        yaxis = transform.eulerAngles.y;
        xaxis = transform.eulerAngles.x;
    }

    void LateUpdate()
    {
        if (target == null)
            return;
        if (Input.GetMouseButton(1))
        {
            yaxis += Input.GetAxis("Mouse X") * mouseSensitivity;
            xaxis -= Input.GetAxis("Mouse Y") * mouseSensitivity;
            xaxis = Mathf.Clamp(xaxis, -35f, 60f);
        }

        Quaternion rotation = Quaternion.Euler(xaxis, yaxis, 0);
        Vector3 offset = rotation * Vector3.forward * -distance + Vector3.up * height;
        transform.position = target.position + offset;

        // Karaktere bak
        transform.LookAt(target.position + Vector3.up * 1.5f);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() { }

    // Update is called once per frame
    void Update() { }
}
