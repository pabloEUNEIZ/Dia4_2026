using System.Collections;
using UnityEngine;

public class LerpSlerpDemoPrimitives : MonoBehaviour
{
    [Header("Configuración del Cubo")]
    public Vector3 cubeStartPos = new Vector3(-5, 0, 0);
    public Vector3 cubeEndPos = new Vector3(5, 0, 0);
    public float moveDuration = 2f;
    private GameObject cubeInstance;

    [Header("Configuración de la Esfera")]
    public Vector3 sphereStartEuler = new Vector3(0, 0, 0);
    public Vector3 sphereEndEuler = new Vector3(0, 180, 0);
    public float rotationDuration = 2f;
    private GameObject sphereInstance;

    private void Update()
    {
        // Instanciar primitivas si aún no han sido creadas (tecla I)
        if (Input.GetKeyDown(KeyCode.I))
        {
            if (cubeInstance == null)
            {
                cubeInstance = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cubeInstance.transform.position = cubeStartPos;
            }
            if (sphereInstance == null)
            {
                sphereInstance = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                sphereInstance.transform.position = new Vector3(0, 0, 0);
                sphereInstance.transform.rotation = Quaternion.Euler(sphereStartEuler);
            }
        }

        // Iniciar interpolación de movimiento (Lerp) para el cubo (tecla M)
        if (Input.GetKeyDown(KeyCode.M) && cubeInstance != null)
        {
            StopCoroutine("MoveCube");
            StartCoroutine(MoveCube());
        }

        // Iniciar interpolación de rotación (Slerp) para la esfera (tecla R)
        if (Input.GetKeyDown(KeyCode.R) && sphereInstance != null)
        {
            StopCoroutine("RotateSphere");
            StartCoroutine(RotateSphere());
        }
    }

    IEnumerator MoveCube()
    {
        float timer = 0f;
        Vector3 initialPos = cubeStartPos;
        while (timer < moveDuration)
        {
            // Interpolar la posición del cubo usando Lerp
            cubeInstance.transform.position = Vector3.Lerp(initialPos, cubeEndPos, timer / moveDuration);
            timer += Time.deltaTime;
            yield return null;
        }
        cubeInstance.transform.position = cubeEndPos;
    }

    IEnumerator RotateSphere()
    {
        float timer = 0f;
        Quaternion initialRot = Quaternion.Euler(sphereStartEuler);
        Quaternion targetRot = Quaternion.Euler(sphereEndEuler);
        while (timer < rotationDuration)
        {
            // Interpolar la rotación de la esfera usando Slerp
            sphereInstance.transform.rotation = Quaternion.Slerp(initialRot, targetRot, timer / rotationDuration);
            timer += Time.deltaTime;
            yield return null;
        }
        sphereInstance.transform.rotation = targetRot;
    }
}
