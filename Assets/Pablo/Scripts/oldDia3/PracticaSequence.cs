using System.Collections;
using UnityEngine;

public class PracticaSequence : MonoBehaviour
{
    [Header("Configuración de Posiciones")]
    public Vector3 startPosition = new Vector3(-5, 0, 0);
    public Vector3 endPosition = new Vector3(5, 0, 0);

    [Header("Duraciones")]
    public float moveDuration = 2f;
    public float rotationDuration = 1f;
    public float waitDuration = 1f;

    private GameObject cubeInstance;
    private Quaternion initialRotation;
    private bool sequenceRunning = false;

    private void Update()
    {
        // Al presionar la tecla E se inicia la secuencia
        if (Input.GetKeyDown(KeyCode.E))
        {
            // Instanciar el cubo primitivo si aún no existe
            if (cubeInstance == null)
            {
                cubeInstance = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cubeInstance.transform.position = startPosition;
                cubeInstance.transform.rotation = Quaternion.identity;
                initialRotation = cubeInstance.transform.rotation;
            }

            // Si no hay una secuencia en curso, la iniciamos
            if (!sequenceRunning)
            {
                StopAllCoroutines();
                StartCoroutine(ExecuteSequence());
            }
        }
    }

    IEnumerator ExecuteSequence()
    {
        sequenceRunning = true;

        // 1. Mover el cubo desde la posición A a la posición B
        yield return StartCoroutine(MoveCube(cubeInstance, startPosition, endPosition, moveDuration));

        // 2. Esperar 1 segundo
        yield return new WaitForSeconds(waitDuration);

        // 3. Rotar el cubo 90° alrededor del eje Y
        Quaternion targetRotation = Quaternion.Euler(0, 90, 0);
        yield return StartCoroutine(RotateCube(cubeInstance, cubeInstance.transform.rotation, targetRotation, rotationDuration));

        // 4. Esperar 1 segundo
        yield return new WaitForSeconds(waitDuration);

        // 5. Volver a la posición y rotación inicial
        yield return StartCoroutine(MoveCube(cubeInstance, endPosition, startPosition, moveDuration));
        yield return StartCoroutine(RotateCube(cubeInstance, cubeInstance.transform.rotation, initialRotation, rotationDuration));

        sequenceRunning = false;
    }

    IEnumerator MoveCube(GameObject obj, Vector3 from, Vector3 to, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            obj.transform.position = Vector3.Lerp(from, to, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null; // Espera al siguiente frame. Evitar que el bucle while se ejecute a toda velocidad en un solo instante
            //Sin esa línea, el while intentaría terminar la animación completa en millonésimas de segundo, congelando el juego hasta acabar
        }
        obj.transform.position = to;
    }

    IEnumerator RotateCube(GameObject obj, Quaternion from, Quaternion to, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            obj.transform.rotation = Quaternion.Slerp(from, to, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        obj.transform.rotation = to;
    }
}
