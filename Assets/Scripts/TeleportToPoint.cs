using UnityEngine;

public class TeleportToPoint : Interactive
{
    public GameObject teleportPoint;
    private Vector3 pointPosition;
    //private Quaternion pointRotation;
    void Update()
    {
        // Get the coordinates of the teleport point
        pointPosition = teleportPoint.transform.position;
    }

    public new void Interact()
    {
        RaycastHit hit = CameraInteract.GetLatestHit();
        Transform player = CameraInteract.GetPlayerTransform();

        player.position = pointPosition;
        player.rotation = teleportPoint.transform.rotation;
    }
}


