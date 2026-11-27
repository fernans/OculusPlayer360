using UnityEngine;
using System.Collections;

public class MaterialManager : MonoBehaviour {

	public GameObject[] elementos;
	public int[] matIndex;
	public Material[] materiales;
	public int initMaterial=0;
	public KeyCode nextKey;
	public KeyCode prevKey;

	private int currentIndex=0;

	// Use this for initialization
	void Start () {
		currentIndex = initMaterial;
		updateMaterial ();
	}
	
	// Update is called once per frame
	void Update () {
		if (Input.GetKeyDown (nextKey))
						updateNext ();
		if (Input.GetKeyDown (prevKey))
						updatePrev ();
	}

	private void updateNext() {
		currentIndex++;
		if (currentIndex >= materiales.Length)
						currentIndex = 0;
		updateMaterial ();
	}

	private void updatePrev() {
		currentIndex--;
		if (currentIndex < 0)
						currentIndex = materiales.Length - 1;
		updateMaterial ();
	}

	private void updateMaterial() {
		for (int i=0; i<elementos.Length; i++) {
			GameObject ob = elementos [i];
			int index = matIndex[i];
			//ob.renderer.material[index] = materiales [currentIndex];

			Material[] matlist=ob.GetComponent<Renderer>().materials;
			matlist[index] = materiales[currentIndex];
			ob.GetComponent<Renderer>().materials=matlist;
		}
	}

}
