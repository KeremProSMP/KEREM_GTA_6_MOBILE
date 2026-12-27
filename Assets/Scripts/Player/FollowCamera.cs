using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0,4,-7);
    public float smooth = 8f;
    public float sensitivity = 2f;
    float yaw;
    float pitch = 15f;

    void LateUpdate()
    {
        if (!target) return;
        if (Input.GetMouseButton(0))
        {
            yaw += Input.GetAxis("Mouse X") * sensitivity * 4f;
            pitch -= Input.GetAxis("Mouse Y") * sensitivity * 3f;
            pitch = Mathf.Clamp(pitch, -10, 55);
        }
        Quaternion rot = Quaternion.Euler(pitch, yaw, 0);
        Vector3 desired = target.position + rot * offset;
        transform.position = Vector3.Lerp(transform.position, desired, smooth * Time.deltaTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(target.position + Vector3.up*1.3f - transform.position), smooth * Time.deltaTime);
    }
}
