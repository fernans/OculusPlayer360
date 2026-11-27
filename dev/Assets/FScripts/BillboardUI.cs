using UnityEngine;
using System.Collections;

public class BillboardUI : MonoBehaviour {

	[RangeAttribute(0,1)]
	public float limiteVisible=0.5f;
	public float limiteDistancia=2f;
	public float tiempoEncadenado=5f;
	public bool lookat=true;

	CanvasGroup can;

	// Use this for initialization
	void Start () {
		can=gameObject.GetComponent<CanvasGroup>();
		if (can == null) {
			can=gameObject.AddComponent<CanvasGroup>();
		}
	}
	
	// Update is called once per frame
	void Update () {
		Camera cam=Camera.current;


		if (cam != null) {
			Vector3 vpos=cam.WorldToViewportPoint(gameObject.transform.position);
			float angle=Mathf.Abs(0.5f-vpos.x)*2;
			float distance=Vector3.Distance(cam.transform.position,gameObject.transform.position);
			float temp=(angle>limiteVisible || distance>limiteDistancia)?0:1;

			
			can.alpha=Mathf.Lerp(can.alpha, temp, tiempoEncadenado * Time.deltaTime);

			if (lookat) {
				transform.LookAt(cam.transform,cam.transform.up);
				transform.Rotate(transform.up, 180, Space.World);
			}
		}
	}
}
