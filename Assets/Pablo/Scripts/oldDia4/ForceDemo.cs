using UnityEngine;

public class ForceDemo : MonoBehaviour
{
    public float forceAmount = 10f;
    public float torqueAmount = 5f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("Este objeto no tiene Rigidbody.");
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            // Aplicar fuerza hacia adelante
            rb.AddForce(transform.forward * forceAmount, ForceMode.Impulse);
            Debug.Log("Fuerza aplicada");
        }
        if (Input.GetKeyDown(KeyCode.T))
        {
            // Aplicar torque para rotar
            rb.AddTorque(transform.up * torqueAmount, ForceMode.Impulse);
            Debug.Log("Torque aplicado");
        }
    }
}
