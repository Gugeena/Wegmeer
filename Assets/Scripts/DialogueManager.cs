using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;
    public bool isSentenceFinished = false;
    public bool skip = false;

    //AQ KI WERIA MARA EMPTY ARIS, INCASE FUTURE PROJECTSHI AN RAME SAME SCRIPT DAGVWIRDEBA
    public Image characterIcon;

    public TextMeshProUGUI name;
    public TextMeshProUGUI dialogueArea;

    private Queue<DialogueLine> lines = new Queue<DialogueLine>();


    public bool isDialogueActive = false;
    public float typingSpeed = 0.2f;

    [SerializeField] private InputActionReference _interactionAction;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    private void Update()
    {
        if (_interactionAction.action.WasPressedThisFrame()) print("press press");
    }
    private void OnEnable()
    {
        print("runing");
        _interactionAction.action.Enable();
        _interactionAction.action.performed += OnInteract;
        print(_interactionAction.action.enabled);
    }

    private void OnDisable()
    {
        _interactionAction.action.performed -= OnInteract;
        _interactionAction.action.Disable();
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        print("aq var");
        if (!isDialogueActive) return;

        if (isSentenceFinished) DisplayNextDialogueLine();
        else skip = true;
    }

    public void StartDialogue(Dialogue dialogue)
    {
        isDialogueActive = true;

        lines.Clear();

        foreach (DialogueLine dialogueLine in dialogue.dialogueLines)
        {
            lines.Enqueue(dialogueLine);
        }

        DisplayNextDialogueLine();
    }

    public void DisplayNextDialogueLine()
    {
        if (lines.Count == 0)
        {
            EndDialogue();
            return;
        }

        DialogueLine currentLine = lines.Dequeue();

        //if (characterIcon.sprite != null && currentLine.character.icon != null ) characterIcon.sprite = currentLine.character.icon;
        name.text = currentLine.character.name;

        StopAllCoroutines();

        StartCoroutine(TypeSentence(currentLine));
    }

    IEnumerator TypeSentence(DialogueLine dialogueLine)
    {
        isSentenceFinished = false;
        dialogueArea.maxVisibleCharacters = 0;
        dialogueArea.text = dialogueLine.line;

        int currVisibleCharacters = 0;
        int fullCharacters = dialogueLine.line.Length;

        while (currVisibleCharacters < fullCharacters)
        {
            if (skip)
            {
                dialogueArea.maxVisibleCharacters = fullCharacters;
                skip = false;
                break;
            }
            dialogueArea.maxVisibleCharacters++;
            yield return new WaitForSeconds(typingSpeed);
            currVisibleCharacters++;
        }
        isSentenceFinished = true;
        //DisplayNextDialogueLine();
    }

    void EndDialogue()
    {
        isDialogueActive = false;
    }
}
