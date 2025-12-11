using UnityEngine;

public class CameraFollowPlayer : MonoBehaviour
{
    public bool indoorMode = false;
    GameObject closeRangeCamera;
    GameObject target;
    void Start()
    {
        target = transform.parent.gameObject;
        closeRangeCamera = GameObject.Find("cameraIndoor"); 
        closeRangeCamera.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        transform.LookAt(target.transform.position);
        if (Input.GetKeyDown(KeyCode.C)) 
            indoorMode = !indoorMode;
        if (indoorMode) {
            closeRangeCamera.SetActive(true); 
        } 
        else { 
            if (closeRangeCamera.active) 
                closeRangeCamera.SetActive(false);
        }
        transform.LookAt(target.transform.position + Vector3.up);
    }
}
