using UnityEngine;
using TMPro;

public class Interaction : MonoBehaviour
{
    [Header("Seat")]
    public Renderer[] seatRenderers;
    public Color activeColor = Color.blue;

    [Header("Camera")]
    public Transform cameraPoint;

    [Header("References")]
    public TMP_Text interactionPrompt;
    public Dialogs dialogueManager;

    private Player nearbyPlayer;
    private Player seatedPlayer;

    private bool activated;
    private bool occupied;

    public Transform standingPoint;

    public void ActivateSeat()
    {
        activated = true;

        foreach (Renderer rend in seatRenderers)
            rend.material.color = activeColor;
    }

    void OnTriggerEnter(Collider other)
    {
        Player p = other.GetComponentInParent<Player>();

        if (p != null)
            nearbyPlayer = p;
    }

    void OnTriggerExit(Collider other)
    {
        Player p = other.GetComponentInParent<Player>();

        if (p == nearbyPlayer)
        {
            nearbyPlayer = null;

            if (interactionPrompt != null)
                interactionPrompt.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        // Detect when ESC returns the camera to the player.
        if (occupied && seatedPlayer != null &&
            !seatedPlayer.IsCameraDetached)
        {
            occupied = false;
            seatedPlayer = null;
        }

        if (!activated || nearbyPlayer == null || occupied)
        {
            if (interactionPrompt != null)
                interactionPrompt.gameObject.SetActive(false);

            return;
        }

        if (interactionPrompt != null)
        {
            interactionPrompt.text = "E - Sit";
            interactionPrompt.gameObject.SetActive(true);
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            nearbyPlayer.MoveCameraToPoint(
                cameraPoint,
                standingPoint,
                dialogueManager.bus
            );

            seatedPlayer = nearbyPlayer;
            occupied = true;

            

            if (interactionPrompt != null)
                interactionPrompt.gameObject.SetActive(false);

            dialogueManager.OnPlayerSat();
        }
    }
}


