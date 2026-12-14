using System;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

[System.Serializable]
public class Dialogue
{
    public List<DialogueLine> dialogueLines = new List<DialogueLine>();
}

[System.Serializable]
public class DialogueLine
{
    public DialogueCharacter character;
    [TextArea(2, 10)] public String line;
}

[System.Serializable]
public class DialogueCharacter
{
    public Sprite icon;
    public String name;
}

public class DialogueTrigger : MonoBehaviour
{
    public Dialogue dialogue;   

    public void TriggerDialogue()
    {
        DialogueManager.Instance.StartDialogue(dialogue);
    }
}
