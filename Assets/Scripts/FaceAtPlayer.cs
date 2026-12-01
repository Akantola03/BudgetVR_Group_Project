using UnityEngine;

public class FaceAtPlayer : MonoBehaviour
{
    public Transform cameraTransform;

    // Update is called once per frame
    void Update()
    {
        transform.LookAt(cameraTransform);
    }
}
