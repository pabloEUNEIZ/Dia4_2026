using UnityEngine;

public class Interpola : MonoBehaviour
{
    [Header("Movimiento Suavizado")]
    public Transform objectToMove;         // Objeto a mover
    public Vector3 startPos = new Vector3(0, 0, 0);  // Posición inicial
    public Vector3 endPos = new Vector3(10, 10, 10);   // Posición final
    public float moveDuration = 5f;        // Duración del movimiento en segundos
    private float moveTimer = 0f;          // Contador de tiempo para el movimiento

    [Header("Cambio Suavizado de Luz")]
    public Light myLight;                  // Luz a modificar
    public Color startColor = Color.red;   // Color inicial
    public Color endColor = Color.blue;    // Color final
    public float lightDuration = 5f;       // Duración del cambio de color en segundos
    private float lightTimer = 0f;         // Contador de tiempo para el cambio de color

    [Header("Rotación Suavizada con Slerp usando Euler Angles")]
    // Definimos la rotación en Euler Angles para mayor comodidad
    public Vector3 startEuler = new Vector3(0, 0, 0);    // Rotación inicial en Euler Angles
    public Vector3 endEuler = new Vector3(0, 180, 0);      // Rotación final en Euler Angles
    public float rotationDuration = 5f;    // Duración del cambio de rotación en segundos
    private float rotationTimer = 0f;      // Contador de tiempo para la rotación

    void Update()
    {
        // Movimiento suavizado:
        if (objectToMove != null)
        {
            //1 segundo por cada segundo de la vida real
            moveTimer += Time.deltaTime;
            
            float t = Mathf.Clamp01(moveTimer / moveDuration);
            objectToMove.position = Vector3.Lerp(startPos, endPos, t);
        }

        // Cambio de color suavizado para la luz:
        if (myLight != null)
        {
            lightTimer += Time.deltaTime;
            float tColor = Mathf.Clamp01(lightTimer / lightDuration);
            myLight.color = Color.Lerp(startColor, endColor, tColor);
        }

        // Rotación suavizada con Slerp utilizando Euler Angles:
        if (objectToMove != null)
        {
            rotationTimer += Time.deltaTime;
            float tRot = Mathf.Clamp01(rotationTimer / rotationDuration);
            // Convertimos los Euler Angles a Quaternion y aplicamos Slerp
            Quaternion startRot = Quaternion.Euler(startEuler);
            Quaternion endRot = Quaternion.Euler(endEuler);
            objectToMove.rotation = Quaternion.Slerp(startRot, endRot, tRot);
        }
    }
}
