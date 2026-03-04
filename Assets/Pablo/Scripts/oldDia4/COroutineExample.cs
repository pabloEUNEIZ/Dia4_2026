using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class COroutineExample : MonoBehaviour
{
    public float suavizado = 1f;
    public Transform target;


    void Start ()
    {
        MyCoroutine(target);
        //StartCoroutine(MyCoroutine(target));
        Debug.Log("Despues");
    }


    void MyCoroutine (Transform target)
    {
         Debug.Log("Inicio");
        while(Vector3.Distance(transform.position, target.position) > 0.05f)
        {
            transform.position = Vector3.Lerp(transform.position, target.position, suavizado * Time.deltaTime);
            Debug.Log("Inicio2");
            //yield return null;
            Debug.Log("Inicio3");
        }

        print("Reached the target.");

        //yield return new WaitForSeconds(3f);

        print("MyCoroutine is now finished.");
    }

    
}
