using UnityEngine;

public class ForceMover : MonoBehaviour
{
    public float forceMagnitude = 10f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Leer la entrada del usuario
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        // Crear el vector de fuerza en función de la entrada
        Vector3 force = new Vector3(moveX, 0, moveZ) * forceMagnitude;

        // Aplicar la fuerza en FixedUpdate para mantener la consistencia física
        rb.AddForce(force, ForceMode.Force);
    }
}
