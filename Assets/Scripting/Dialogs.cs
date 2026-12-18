using UnityEngine;
using TMPro;
using System.Collections;

[System.Serializable]
public class DialogueLine
{
    public string speaker;

    [TextArea(2, 5)]
    public string message;

    public bool isPlayer;
}

public class Dialogs : MonoBehaviour
{
    [Header("References")]
    public TMP_Text dialogueText;
    public TMP_Text spacePrompt;
    public GameObject dialoguePanel;

    public Instruction instruction;
    public Player player;
    public Bus bus;
    public Interaction seatInteraction;
    public global::Camera cameraLook;
    public Dream dream;

    [Header("Dialogue Settings")]
    public Color playerColor = Color.yellow;
    public Color otherColor = Color.white;

    public float startDelay = 5f;
    public float typingSpeed = 0.025f;

    public bool skipIntro = false;

    [Header("Camera Settings")]
    public Transform lookTarget;
    public float headTiltDuration = 2f;

    [Header("Slow Motion Settings")]
    public float slowMotionScale = 0.3f;
    public float slowMotionDuration = 2f;

    private bool dialogueActive;
    private bool spacePressed;
    private bool isTyping;
    private bool conductorStarted;

    private GameObject currentLookTarget;

    [Header("Intro Dialogue")]
    public DialogueLine[] introDialogue =
    {
        new DialogueLine
        {
            speaker = "Pallavi",
            message = "Finally, after a long time, I got some days off from the office.",
            isPlayer = true
        },
        new DialogueLine
        {
            speaker = "Pallavi",
            message = "I can't wait to see my mom, dad and everyone in my hometown.",
            isPlayer = true
        },
        new DialogueLine
        {
            speaker = "Pallavi",
            message = "It's getting kinda cold out here.\n\nI wonder why the bus didn't arrive till now.",
            isPlayer = true
        }
    };

    void Start()
    {
        HideDialogue();
        StartCoroutine(GameSequence());
    }

    void Update()
    {
        if (!dialogueActive)
            return;

        if (Input.GetKeyDown(KeyCode.Space))
            spacePressed = true;
    }

    IEnumerator GameSequence()
    {
        if (!skipIntro)
        {
            yield return new WaitForSeconds(startDelay);
            yield return PlaySequence(introDialogue);
        }

        player.canMove = true;

        instruction.ShowInstruction("Wait for the bus to arrive");

        bus.SpawnBus();

        yield return new WaitUntil(() => !bus.IsMoving);

        yield return ShowDialogue(
            "Conductor",
            "Madam, please take your seat. The bus is running late.",
            false
        );

        seatInteraction.ActivateSeat();

        instruction.ShowInstruction("Find your seat");
    }

    public void OnPlayerSat()
    {
        if (conductorStarted)
            return;

        conductorStarted = true;
        StartCoroutine(ConductorSequence());
    }

    IEnumerator ConductorSequence()
    {
        yield return ShowTimedDialogue(
            "Conductor",
            "Please make yourself comfortable, madam.",
            false,
            2f
        );

        yield return ShowTimedDialogue(
            "Conductor",
            "We will reach soon.",
            false,
            2f
        );

        yield return new WaitForSeconds(2f);

        bus.MoveToZ(2555f);

        yield return new WaitForSeconds(8f);

        yield return NextDialogueSequence();
    }

    IEnumerator PlaySequence(DialogueLine[] lines)
    {
        foreach (DialogueLine line in lines)
        {
            yield return ShowDialogue(
                line.speaker,
                line.message,
                line.isPlayer
            );
        }

        HideDialogue();
    }

    IEnumerator ShowDialogue(string speaker, string message, bool isPlayer)
    {
        dialogueActive = true;
        spacePressed = false;

        dialoguePanel.SetActive(true);
        dialogueText.gameObject.SetActive(true);
        spacePrompt.gameObject.SetActive(true);

        dialogueText.text = isPlayer
            ? message
            : speaker + " : " + message;

        dialogueText.color = isPlayer ? playerColor : otherColor;
        dialogueText.maxVisibleCharacters = 0;

        isTyping = true;

        for (int i = 0; i < dialogueText.text.Length; i++)
        {
            dialogueText.maxVisibleCharacters = i + 1;
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;

        yield return new WaitUntil(() => spacePressed);

        dialogueActive = false;
        HideDialogue();
    }

    public IEnumerator ShowTimedDialogue(
        string speaker,
        string message,
        bool isPlayer,
        float duration)
    {
        dialogueActive = false;
        spacePressed = false;

        dialoguePanel.SetActive(true);
        dialogueText.gameObject.SetActive(true);
        spacePrompt.gameObject.SetActive(false);

        dialogueText.text = isPlayer
            ? message
            : speaker + " : " + message;

        dialogueText.color = isPlayer ? playerColor : otherColor;
        dialogueText.maxVisibleCharacters = 0;

        for (int i = 0; i < dialogueText.text.Length; i++)
        {
            dialogueText.maxVisibleCharacters = i + 1;
            yield return new WaitForSeconds(typingSpeed);
        }

        yield return new WaitForSeconds(duration);

        HideDialogue();
    }

    IEnumerator NextDialogueSequence()
    {
        yield return ShowDialogue(
            "Old Lady",
            "Are you going home?",
            false
        );

        yield return ShowDialogue(
            "Old Lady",
            "Looks like you're desperate to go there.",
            false
        );

        yield return ShowDialogue(
            "Pallavi",
            "Yeah... i'm going back to my village after 5 years",
            true
        );

        yield return ShowDialogue(
            "Old Lady",
            "Will you be willing to do anything to reach there?",
            false
        );

        yield return ShowDialogue(
            "Pallavi",
            "What do you mean?",
            true
        );

        yield return ShowDialogue(
            "Old Lady",
            "Hey bus driver, why did you turn left here?",
            false
        );

        yield return ShowDialogue(
            "Driver",
            "This is a shortcut mam.",
            false
        );

        yield return ShowDialogue(
            "Pallavi",
            "[Whatever...]",
            true
        );

        yield return ShowDialogue(
            "Pallavi",
            "[The forest looks beautiful]",
            true
        );

        cameraLook.SetLookEnabled(false);

        Transform target = SpawnLookTarget(true);

        yield return cameraLook.TiltTowards(target, headTiltDuration);

        cameraLook.SetLookEnabled(true);

        Time.timeScale = slowMotionScale;

        yield return new WaitForSecondsRealtime(slowMotionDuration);

        Time.timeScale = 1f;

        cameraLook.SetLookEnabled(true);

        yield return ShowDialogue(
            "Pallavi",
            "What...?\nDid you see that?",
            true
        );

        yield return ShowDialogue(
            "Old Lady",
            "No... there was nothing",
            false
        );

        yield return ShowDialogue(
            "Old Lady",
            "I think you need some sleep",
            false
        );

        yield return ShowDialogue(
            "Pallavi",
            "yeah, i guess...",
            true
        );

        HideDialogue();

        cameraLook.SetLookEnabled(false);

        if (currentLookTarget != null)
        {
            Destroy(currentLookTarget);
            currentLookTarget = null;
        }

        dream.StartDreamTransition();
    }

    public void HideDialogue()
    {
        dialogueActive = false;
        isTyping = false;

        dialoguePanel.SetActive(false);
        dialogueText.gameObject.SetActive(false);
        spacePrompt.gameObject.SetActive(false);
    }

    Transform SpawnLookTarget(bool visible)
    {
        if (currentLookTarget != null)
            Destroy(currentLookTarget);

        currentLookTarget = GameObject.CreatePrimitive(PrimitiveType.Sphere);

        currentLookTarget.name = "CameraLookTarget";

        currentLookTarget.transform.position =
            bus.transform.position +
            bus.transform.right * 3f +
            bus.transform.forward * 5f;

        currentLookTarget.transform.localScale = Vector3.one * 0.5f;

        if (!visible)
        {
            Renderer rend = currentLookTarget.GetComponent<Renderer>();
            rend.enabled = false;

            Collider col = currentLookTarget.GetComponent<Collider>();
            Destroy(col);
        }

        return currentLookTarget.transform;
    }
}





