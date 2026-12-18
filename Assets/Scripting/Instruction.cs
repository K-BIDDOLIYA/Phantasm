using UnityEngine;
using TMPro;

public class Instruction : MonoBehaviour
{
    public TMP_Text instructionText;

    void Start()
    {
        HideInstruction();
    }

    public void ShowInstruction(string message)
    {
        instructionText.text = message;
        instructionText.gameObject.SetActive(true);
    }

    public void HideInstruction()
    {
        instructionText.gameObject.SetActive(false);
    }
}
