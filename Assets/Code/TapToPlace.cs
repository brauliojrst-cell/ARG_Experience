using UnityEngine;

public class TapToPlace : MonoBehaviour
{
    public GameObject objectToPlace;
    public Camera arCamera;
    public float distanceFromCamera = 5f;

    void Start()
    {
        if (arCamera == null)
        {
            arCamera = Camera.main;
        }

        PlaceInFrontOfCamera();
    }

    void PlaceInFrontOfCamera()
    {
        Vector3 placementPosition = arCamera.transform.position + arCamera.transform.forward * distanceFromCamera;
        objectToPlace.transform.position = placementPosition;
        objectToPlace.transform.rotation = Quaternion.LookRotation(-arCamera.transform.forward, Vector3.up);
        objectToPlace.SetActive(true);
    }
}