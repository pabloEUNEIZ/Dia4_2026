using UnityEngine;

public class Colisiones : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter(Collision collision) {
        Debug.Log("Colision "+collision.gameObject.name);
    }

    void OnTriggerEnter(Collider other) {
        Debug.Log("Trigger  "+other.gameObject.name);
    }
}
