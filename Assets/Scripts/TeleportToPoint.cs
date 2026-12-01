using UnityEngine;

public class TeleportToPoint : Interactive
{
    [Header("Teleport Settings")]
    public GameObject teleportPoint;
    private Vector3 pointPosition;

    [Header("Player References")]
    public Transform player;
    public Transform playerCamera;
    void Update()
    {
        // Get the coordinates of the teleport point
        pointPosition = teleportPoint.transform.position;
    }

    public new void Interact()
    {
        RaycastHit hit = CameraInteract.GetLatestHit();
        
        //Transform player = CameraInteract.GetPlayerTransform();
        //Transform cameraTransform = Camera.main.transform;

        // teleport the player
        player.position = pointPosition;

        // teleportPoints forward direction
        Vector3 targetDirection = teleportPoint.transform.forward;

        // Keep rotation horizontal
        targetDirection.y = 0f;
        targetDirection.Normalize();

        // Get current player forward direction
        Vector3 currentDirection = player.forward;
        currentDirection.y = 0f;
        currentDirection.Normalize();

        // Calculate rotation difference
        float rotationDifference = Vector3.SignedAngle(
            currentDirection,
            targetDirection,
            Vector3.up
        );

        //player.rotation = teleportPoint.transform.rotation;
        // Rotate player around camera position
        player.RotateAround(playerCamera.position, Vector3.up, rotationDifference);
    }
}


