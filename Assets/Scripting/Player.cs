using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class Player : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 3f;
    public float runspeed = 6f;

    [Header("Gravity")]
    public float gravity = -20f;

    [Header("Camera")]
    public Transform cameraHolder;
    public Transform povCamera;
    public global::Camera cameraLook;

    private CharacterController controller;
    private Vector3 velocity;

    public bool canMove = false;

    private bool cameraDetached;
    private Transform standingPoint;
    private Bus currentBus;

    public bool IsCameraDetached => cameraDetached;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (cameraDetached)
        {
            if (currentBus != null &&
                currentBus.HasReachedExitStop &&
                Input.GetKeyDown(KeyCode.Escape))
            {
                ReturnCamera();
            }

            return;
        }

        HandleMovement();
        HandleGravity();
    }

    void HandleMovement()
    {
        if (!canMove)
            return;

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 direction =
            transform.right * horizontal +
            transform.forward * vertical;

        direction = Vector3.ClampMagnitude(direction, 1f);

        float currentSpeed = Input.GetKey(KeyCode.LeftShift)
            ? runspeed
            : walkSpeed;

        controller.Move(direction * currentSpeed * Time.deltaTime);
    }

    void HandleGravity()
    {
        bool grounded = controller.isGrounded;

        if (grounded && velocity.y < 0)
            velocity.y = -2f;

        velocity.y += gravity * Time.deltaTime;

        controller.Move(velocity * Time.deltaTime);
    }

    public void MoveCameraToPoint(Transform point, Transform standPoint, Bus bus)
    {
        if (cameraDetached || point == null || standPoint == null || bus == null)
            return;

        cameraDetached = true;
        canMove = false;

        standingPoint = standPoint;
        currentBus = bus;

        if (cameraLook != null)
        {
            cameraLook.ResetLook();
            cameraLook.SetLookEnabled(false);
        }

        Quaternion desiredRotation =
            point.rotation *
            Quaternion.Inverse(cameraHolder.localRotation * povCamera.localRotation);

        Vector3 desiredPosition =
            point.position -
            desiredRotation * (
                cameraHolder.localPosition +
                cameraHolder.localRotation * povCamera.localPosition
            );

        controller.enabled = false;

        transform.SetParent(bus.transform, true);
        transform.SetPositionAndRotation(desiredPosition, desiredRotation);
    }

    public void ReturnCamera()
    {
        if (!cameraDetached || standingPoint == null)
            return;

        transform.SetPositionAndRotation(
            standingPoint.position,
            standingPoint.rotation
        );

        cameraDetached = false;

        controller.enabled = true;

        velocity = Vector3.zero;
        canMove = true;

        if (cameraLook != null)
        {
            cameraLook.ResetLook();
            cameraLook.SetLookEnabled(true);
        }

        standingPoint = null;
        currentBus = null;
    }
}


