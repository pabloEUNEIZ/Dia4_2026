using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Seleccionar : MonoBehaviour {

	// Use this for initialization
	void Start () {
		Debug.Log("Hola");
	}
	
	// Update is called once per frame
	void Update () {
		
	}

	void OnMouseDown()
	{
		Debug.Log ("SeleccionarPinchado");
		GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
		sphere.transform.position = new Vector3(2, 2, 2);
		sphere.AddComponent<CambioEscena> ();
	}
}
