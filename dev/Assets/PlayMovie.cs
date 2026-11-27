using UnityEngine;
using System.Collections;

public class PlayMovie : MonoBehaviour {

	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
		if (Input.GetButtonDown("Fire1")) {
			MovieTexture text=((MovieTexture)(this.GetComponent<Renderer>().material.mainTexture));
			if (text.isPlaying)
				text.Pause();
			else
				text.Play();
		}
	}
}
