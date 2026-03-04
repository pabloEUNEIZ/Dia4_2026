using UnityEngine;


public class ForceModeSimple : MonoBehaviour
{
    public Rigidbody rb;
    public float push = 10f;

    void Start() { rb = GetComponent<Rigidbody>(); }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
            rb.AddForce(Vector3.forward * push, ForceMode.Force);

        if (Input.GetKeyDown(KeyCode.Alpha2))
            rb.AddForce(Vector3.forward * push, ForceMode.Acceleration);

        if (Input.GetKeyDown(KeyCode.Alpha3))
            rb.AddForce(Vector3.forward * push, ForceMode.Impulse);

        if (Input.GetKeyDown(KeyCode.Alpha4))
            rb.AddForce(Vector3.forward * push, ForceMode.VelocityChange);
    }
}