using UnityEngine;

public class VehicleSeat : MonoBehaviour
{
    public float driveSpeed = 12f;
    public float turnRate = 75f;
    Transform driver;
    bool occupied;

    void Update()
    {
        if (!occupied || !driver) return;
        float throttle = Input.GetAxis("Vertical");
        float steering = Input.GetAxis("Horizontal");
        transform.Translate(Vector3.forward * throttle * driveSpeed * Time.deltaTime, Space.Self);
        transform.Rotate(Vector3.up, steering * turnRate * Time.deltaTime);
        driver.position = transform.position + Vector3.up * 1.1f;
    }

    public void Enter(Transform player)
    {
        if (occupied || !player) return;
        driver = player;
        occupied = true;
        player.gameObject.SetActive(false);
    }

    public void Exit()
    {
        if (!occupied || !driver) return;
        driver.gameObject.SetActive(true);
        driver.position = transform.position + transform.right * 2f + Vector3.up;
        occupied = false;
        driver = null;
    }
}
