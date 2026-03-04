using UnityEngine;
using System.Collections;

public class CubeSCorutinas : MonoBehaviour
{
    [Header("Posiciones")]
    public Vector3 positionA = new Vector3(0, 0, 0);
    public Vector3 positionB = new Vector3(0, 0, 5);

    [Header("Tiempos de transición (segundos)")]
    public float moveDuration = 2f;
    public float rotateDuration = 2f;

    // Referencia al cubo instanciado
    private GameObject cube;

    // Posición y rotación iniciales (para restaurar al final)
    private Vector3 initialPosition;
    private Quaternion initialRotation;

    void Update()
    {
        // Al pulsar la tecla E se lanza la secuencia
        if (Input.GetKeyDown(KeyCode.E))
        {
            // Si el cubo no existe, crearlo y configurar su posición/rotación inicial
            if (cube == null)
            {
                cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cube.transform.position = positionA;
                cube.transform.rotation = Quaternion.identity;

                // Guardar la posición y rotación inicial
                initialPosition = positionA;
                initialRotation = Quaternion.identity;
            }

            // Iniciar la secuencia de movimientos y rotaciones
            StartCoroutine(SequenceRoutine());
            Debug.Log("el hilo sigue");
        }
    }

    /// <summary>
    /// Rutina principal que coordina la secuencia completa.
    /// </summary>
    private IEnumerator SequenceRoutine()
    {
        // 1) Mover el cubo de A a B
        yield return StartCoroutine(MoveObject(cube.transform, initialPosition, positionB, moveDuration));

        // 2) Esperar 1 segundo
        yield return new WaitForSeconds(1f);

        // 3) Rotar 90 grados alrededor de Y
        Quaternion targetRotation = Quaternion.Euler(0f, 90f, 0f);
        yield return StartCoroutine(RotateObject(cube.transform, initialRotation, targetRotation, rotateDuration));

        // 4) Esperar 1 segundo
        yield return new WaitForSeconds(1f);

        // 5) Regresar el cubo a su posición y rotación inicial
        yield return StartCoroutine(MoveObject(cube.transform, positionB, initialPosition, moveDuration));
        yield return StartCoroutine(RotateObject(cube.transform, targetRotation, initialRotation, rotateDuration));
    }

    /// <summary>
    /// Mueve un objeto de startPos a endPos en 'duration' segundos usando Lerp.
    /// </summary>
    private IEnumerator MoveObject(Transform obj, Vector3 startPos, Vector3 endPos, float duration)
    {
        float elapsedTime = 0f;
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / duration;
            obj.position = Vector3.Lerp(startPos, endPos, t);
            yield return null;
        }
    }

    /// <summary>
    /// Rota un objeto de startRot a endRot en 'duration' segundos usando Slerp.
    /// </summary>
    private IEnumerator RotateObject(Transform obj, Quaternion startRot, Quaternion endRot, float duration)
    {
        float elapsedTime = 0f;
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / duration;
            obj.rotation = Quaternion.Slerp(startRot, endRot, t);
            yield return null;
        }
    }
}
