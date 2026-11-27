using UnityEngine;
using System.Collections;

public class ToggleOculus : MonoBehaviour {

	public OVRManager cameraRigManager=null;
	public Camera singleEyeCamera=null;
	public KeyCode toggleKey=KeyCode.None;

	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
		if (toggleKey!=KeyCode.None && cameraRigManager!=null && singleEyeCamera!=null) {
			if (Input.GetKeyDown(toggleKey)) {
				cameraRigManager.enabled=!cameraRigManager.enabled;
				singleEyeCamera.enabled=!cameraRigManager.enabled;
			}
		}
	}
}
