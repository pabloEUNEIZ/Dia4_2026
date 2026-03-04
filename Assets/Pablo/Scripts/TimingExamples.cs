using UnityEngine;
using System.Collections;

public class TimingExamples : MonoBehaviour
{
    // Guardamos la referencia para poder parar esta coroutine en concreto.
    private Coroutine _pollCoroutine;

    private void Start()
    {
        // 1) COROUTINE: secuencia (espera -> acción -> espera -> acción)
        StartCoroutine(SequenceExample());


        // 3) INVOKE: llamada única diferida (por nombre de método)
        //Invoke(nameof(InvokeOnceExample), 2.0f);

        // 4) INVOKEREPEATING: repetición simple
        //InvokeRepeating(nameof(InvokeRepeatingExample), 1.0f, 1.0f);

        // (Opcional) cancelar cosas tras un tiempo para ver cómo se para
        //Invoke(nameof(StopExamples), 6.0f);
    }

    // -----------------------
    // 1) Coroutine: secuencia
    // -----------------------
    private IEnumerator SequenceExample()
    {
        Debug.Log("[Coroutine-Sequence] Step 1: wait 1s");
        yield return new WaitForSeconds(1.0f);

        Debug.Log("[Coroutine-Sequence] Step 2: do something");
        // ... tu lógica aquí ...

        Debug.Log("[Coroutine-Sequence] Step 3: wait until Space pressed");
        yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.Space));

        Debug.Log("[Coroutine-Sequence] Step 4: finished after Space");
    }


    // ---------------------------
    // 3) Invoke: una vez (delayed)
    // ---------------------------
    private void InvokeOnceExample()
    {
        Debug.Log("[Invoke-Once] Called once after delay");
        // ... tu lógica aquí ...
    }

    // ---------------------------------
    // 4) InvokeRepeating: repetición simple
    // ---------------------------------
    private void InvokeRepeatingExample()
    {
        Debug.Log("[Invoke-Repeating] Called repeatedly each interval");
        // ... tu lógica aquí ...
    }

    // -----------------------
    // Cancelación / limpieza
    // -----------------------
    private void StopExamples()
    {
        Debug.Log("[Stop] CancelInvoke + StopCoroutine");

        // Para Invoke/InvokeRepeating
        CancelInvoke(nameof(InvokeOnceExample));
        CancelInvoke(nameof(InvokeRepeatingExample));

        // Para coroutines (solo la que guardamos)
        if (_pollCoroutine != null)
        {
            StopCoroutine(_pollCoroutine);
            _pollCoroutine = null;
        }

        // Si quisieras parar TODAS las coroutines de este MonoBehaviour:
        // StopAllCoroutines();
    }

    private void OnDisable()
    {
        // Buena práctica: evita "timers" colgando si el GO se desactiva.
        CancelInvoke();
        if (_pollCoroutine != null)
        {
            StopCoroutine(_pollCoroutine);
            _pollCoroutine = null;
        }
    }
}