using UnityEngine;

public class ImpulseAndTorque : MonoBehaviour
{
    public float jumpImpulse = 5f;
    public float torqueForce = 5f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Al presionar la tecla espacio, aplicar un impulso hacia arriba
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(Vector3.up * jumpImpulse, ForceMode.Impulse);
        }
        
        // Al presionar la tecla R, aplicar torque para rotar
        if (Input.GetKeyDown(KeyCode.R))
        {
            rb.AddTorque(Vector3.up * torqueForce, ForceMode.Impulse); 
        }
    }
}
