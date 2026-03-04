using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TeclasGenerales : MonoBehaviour {

	public GameObject CamG;
	public GameObject Cam1st;
	public GameObject Luz;
	// Use this for initialization
	void Start () {
		
	}
	
	void Update() {

		if (Input.GetKeyDown(KeyCode.C)) {
			CamG.SetActive (!CamG.activeSelf);
			Cam1st.SetActive (!Cam1st.activeSelf);
		}
		else if (Input.GetKeyDown(KeyCode.L)) {
			Luz.SetActive (!Luz.activeSelf);
		}
	}

}
