using UnityEngine;
using System.Collections;

public class Camera : MonoBehaviour
{
    public Transform playerBody;
    public Transform cameraHolder;
    public Player player;

    public float sensitivity = 150f;
    public float minLookAngle = -85f;
    public float maxLookAngle = 85f;

    private float xRotation = 0f;
    private Quaternion baseCameraRotation = Quaternion.identity;

    private bool lookEnabled = true;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (lookEnabled)
            HandleMouseLook();
    }

    void HandleMouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") *
                       sensitivity * Time.deltaTime;

        float mouseY = Input.GetAxis("Mouse Y") *
                       sensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, minLookAngle, maxLookAngle);

        transform.localRotation = baseCameraRotation * Quaternion.Euler(xRotation, 0f, 0f);

        if (player != null && player.IsCameraDetached)
        {
            cameraHolder.Rotate(Vector3.up * mouseX, Space.World);
        }
        else
        {
            playerBody.Rotate(Vector3.up * mouseX);
        }
    }

    public void ResetLook()
    {
        xRotation = 0f;
        baseCameraRotation = Quaternion.identity;
        transform.localRotation = baseCameraRotation;
    }

    public void SetLookEnabled(bool enabled)
    {
        lookEnabled = enabled;
    }

    public IEnumerator TiltTowards(Transform target, float duration)
    {
        if (target == null || cameraHolder == null)
            yield break;

        Quaternion startRotation = transform.localRotation;

        Vector3 direction = target.position - transform.position;

        Quaternion targetWorldRotation =
            Quaternion.LookRotation(direction, Vector3.up);

        Quaternion targetLocalRotation =
            Quaternion.Inverse(cameraHolder.rotation) * targetWorldRotation;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsed / duration);

            transform.localRotation = Quaternion.Slerp(
                startRotation,
                targetLocalRotation,
                progress
            );

            yield return null;
        }

        baseCameraRotation = targetLocalRotation;
        xRotation = 0f;
        transform.localRotation = baseCameraRotation;
    }

}


