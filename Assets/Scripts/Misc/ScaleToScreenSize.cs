using UnityEngine;

public class ScaleToScreenSize : MonoBehaviour
{
    private Camera mainCamera;
    void Start()
    {
        mainCamera = GameObject.Find("Main Camera").GetComponent<Camera>();
        InvokeRepeating("OffsetUpdate",0,0.5f);
    }
    void OffsetUpdate()
    {
        float size = mainCamera.orthographicSize * 0.08f;
        transform.localScale = new Vector3(size,size,1);
    }
}