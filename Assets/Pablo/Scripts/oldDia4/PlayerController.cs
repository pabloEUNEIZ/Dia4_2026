using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public PlayerData playerData;
    private Rigidbody rb;
    void Start() {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate() {
        // Movimiento basado en entrada del usuario
        float moveInput = Input.GetAxis("Vertical");
        float rotationInput = Input.GetAxis("Horizontal");

        // Aplicar fuerza para el movimiento
        Vector3 force = transform.forward * moveInput * playerData.forceMultiplier;
        rb.AddForce(force, ForceMode.Force);

        // Aplicar torque para la rotación
        float torque = rotationInput * playerData.rotationSpeed;
        rb.AddTorque(transform.up * torque, ForceMode.Force);

        playerData.rotationSpeed = 20;
    }
}
