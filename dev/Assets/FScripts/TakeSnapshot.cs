using UnityEngine;
using System.Collections;

public class TakeSnapshot : MonoBehaviour {

	public Camera refCam=null;
	public KeyCode shoot=KeyCode.None;

	RenderTexture targetTexture=null;
	Texture2D	virtualPhoto=null;

	bool ownTexture=false;

	// Use this for initialization
	void Start () {
	}
	
	// Update is called once per frame
	void Update () {
		if (Input.GetKeyDown (shoot)) {
			if (refCam) {
				// guardar si la camara ya tenia targetTexture de antemano (camara Oculus nativa)
				ownTexture=(refCam.GetComponent<Camera>().targetTexture!=null);

				if (ownTexture) targetTexture=refCam.GetComponent<Camera>().targetTexture;	// utilizar la de camara
				else {
					if (targetTexture==null) {
						targetTexture=new RenderTexture(Screen.width,Screen.height,24);	// crear al vuelo
					}
					refCam.GetComponent<Camera>().targetTexture=targetTexture;	// utilizar propia
				}	

				// dibujar en nuestro target
				refCam.GetComponent<Camera>().Render();
				RenderTexture.active=targetTexture;	

				// crear textura2D
				if (virtualPhoto==null) {
						virtualPhoto = new Texture2D(targetTexture.width,targetTexture.height, TextureFormat.RGB24, false); // false, meaning no need for mipmaps
				}

				// capturar render en textura2D
				virtualPhoto.ReadPixels( new Rect(0, 0, targetTexture.width,targetTexture.height), 0, 0);

				// restaurar destinos de render y de camara
				RenderTexture.active = null; //devolver destino de render
				if (!ownTexture) refCam.GetComponent<Camera>().targetTexture=null;	// quitar renderTexture a la camara (si le pusimos el nuestro)

				// codificar textura como PNG
				byte[] bytes;
				bytes = virtualPhoto.EncodeToPNG();
				// guardar en archivo
				System.IO.File.WriteAllBytes("captura_"+System.DateTime.Now.ToString("yyyyMMdd_HHmmss")+".png", bytes );

				print ("FOTO CAPTURADA");
			}

		}
	}

}
