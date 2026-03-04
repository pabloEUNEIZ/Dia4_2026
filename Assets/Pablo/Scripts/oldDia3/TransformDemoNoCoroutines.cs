using UnityEngine;

public class TransformDemoNoCoroutines : MonoBehaviour
{
    // Instancia del cubo
    private GameObject cubeInstance;
    
    // Parámetros para transformaciones inmediatas
    public float translateDistance = 2f;
    public float rotateAngle = 45f;
    
    // Parámetros para interpolación de posición (Lerp)
    public Vector3 lerpStartPos = new Vector3(-3, 0, 0);
    public Vector3 lerpEndPos = new Vector3(3, 0, 0);
    public float lerpDuration = 2f;
    private bool isLerping = false;
    private float lerpTimer = 0f;
    
    // Parámetros para interpolación de rotación (Slerp)
    public Vector3 slerpStartEuler = new Vector3(0, 0, 0);
    public Vector3 slerpEndEuler = new Vector3(0, 180, 0);
    public float slerpDuration = 2f;
    private bool isSlerping = false;
    private float slerpTimer = 0f;
    
    void Update()
    {
        // Instanciar el cubo primitivo al presionar la tecla I
        if (Input.GetKeyDown(KeyCode.I))
        {
            if (cubeInstance == null)
            {
                cubeInstance = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cubeInstance.transform.position = Vector3.zero;
                Debug.Log("Cubo instanciado.");
            }
            else
            {
                Debug.Log("El cubo ya existe.");
            }
        }
        
        // Translate inmediato: mover el cubo hacia la derecha al presionar T
        if (Input.GetKeyDown(KeyCode.T) && cubeInstance != null)
        {
            cubeInstance.transform.Translate(Vector3.right * translateDistance);
            Debug.Log("Translate: moviendo el cubo.");
        }
        
        // Rotate inmediato: rotar el cubo en el eje Y al presionar R
        if (Input.GetKeyDown(KeyCode.R) && cubeInstance != null)
        {
            cubeInstance.transform.Rotate(Vector3.up * rotateAngle);
            Debug.Log("Rotate: rotando el cubo.");
        }
        
        // Iniciar interpolación de posición (Lerp) al presionar L
        if (Input.GetKeyDown(KeyCode.L) && cubeInstance != null && !isLerping)
        {
            // Establecer la posición inicial
            cubeInstance.transform.position = lerpStartPos;
            isLerping = true;
            lerpTimer = 0f;
            Debug.Log("Iniciando Lerp (movimiento suave).");
        }
        
        // Iniciar interpolación de rotación (Slerp) al presionar S
        if (Input.GetKeyDown(KeyCode.S) && cubeInstance != null && !isSlerping)
        {
            // Establecer la rotación inicial
            cubeInstance.transform.rotation = Quaternion.Euler(slerpStartEuler);
            isSlerping = true;
            slerpTimer = 0f;
            Debug.Log("Iniciando Slerp (rotación suave).");
        }
        
        // Actualizar Lerp: mover el cubo de forma suave
        if (isLerping && cubeInstance != null)
        {
            lerpTimer += Time.deltaTime;
            float t = lerpTimer / lerpDuration;
            t = Mathf.Clamp01(t); // Asegura que t no supere 1
            cubeInstance.transform.position = Vector3.Lerp(lerpStartPos, lerpEndPos, t);
            
            if (t >= 1f)
            {
                isLerping = false;
                Debug.Log("Lerp completado.");
            }
        }
        
        // Actualizar Slerp: rotar el cubo de forma suave
        if (isSlerping && cubeInstance != null)
        {
            slerpTimer += Time.deltaTime;
            float t = slerpTimer / slerpDuration;
            t = Mathf.Clamp01(t);
            Quaternion startRot = Quaternion.Euler(slerpStartEuler);
            Quaternion endRot = Quaternion.Euler(slerpEndEuler);
            cubeInstance.transform.rotation = Quaternion.Slerp(startRot, endRot, t);
            
            if (t >= 1f)
            {
                isSlerping = false;
                Debug.Log("Slerp completado.");
            }
        }
    }
}
