using UnityEngine;
using System.Collections;

public class Billboard : MonoBehaviour {

	public Camera refCam;
	[RangeAttribute(0,1)]
	public float limiteVisible=0.5f;
	public float limiteDistancia=2f;
	public float tiempoEncadenado=5f;
	public bool lookat=true;
	// Use this for initialization
	void Start () {

	}
	
	// Update is called once per frame
	void Update () {
		// buscar camara actual
		Camera cam=refCam;
		if (Camera.current)
						cam = Camera.current;
				else if (Camera.allCamerasCount > 0)
						cam = Camera.allCameras [0];
		if (cam) {
				GameObject ob = this.gameObject;
				// // este metodo no va bien cuando estamos muy cerca. 
				//Vector3 viewPos = cam.WorldToViewportPoint (ob.transform.position);
				//viewPos=cam.WorldToScreenPoint(ob.transform.position);

				// orientacion de nuestro objeto respecto a la camara
				Vector3 targetDir = ob.transform.position - cam.transform.position;
				targetDir.y=0;	// ignorar altura
				float distance=targetDir.magnitude;
				// orientacion de la camara (hacia adonde mira)
				Vector3 forward = cam.transform.forward;
				forward.y=0;	// ignorar altura
				// angulo de vision
				float angle = Vector3.Angle(targetDir, forward);
				// angulo en canonico. 0=centro 1=en el borde (field of view)
				angle/=cam.fieldOfView; // (cam.fieldOfView*cam.aspect)
				// uso field vertical, deberiamos usar field horizontal
				// pero con oculus, el aspect es el doble del real
				
				Color temp = ob.GetComponent<Renderer>().material.color;
				//if (Mathf.Abs (0.5f - viewPos.x) * 2f > 0.5f) {
				temp.a=(angle>limiteVisible || distance>limiteDistancia)?0:1;
				ob.GetComponent<Renderer>().material.color = Color.Lerp (ob.GetComponent<Renderer>().material.color, temp, tiempoEncadenado * Time.deltaTime);

				if (lookat) {
					//transform.LookAt(ob.transform.position + cam.transform.rotation * Vector3.back,cam.transform.rotation * Vector3.up);
					transform.LookAt(cam.transform,cam.transform.up);
					//transform.LookAt(ob.transform.position + cam.transform.rotation * Vector3.back,cam.transform.rotation * Vector3.up);
				}
		}
	}
}
