using UnityEngine;

[ExecuteInEditMode]
public class CameraReplica : MonoBehaviour
{
    [SerializeField]
    GameObject OriginCamera;

    // Update is called once per frame
    void LateUpdate()
    {
        if (OriginCamera == null)
            return;
        this.gameObject.transform.position = OriginCamera.transform.position;
        this.gameObject.transform.eulerAngles = OriginCamera.transform.eulerAngles;
        
    }


}
