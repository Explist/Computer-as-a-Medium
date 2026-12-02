using TMPro;
using UnityEngine;
using System.Collections;
public class Dialogue : MonoBehaviour
{
    // components
    public DialogueBox dialogueBox;
    
    // values
    public DialogueStruct dialogue;
    [Tooltip("The text of this line of dialogue")]
    public string[] text =
    {
        "Hey Fig! You lost or something?",
        "My compass? Think I dropped near the graveyard upstairs.",
        "I think maybe Wig got hers still, so we're good!"
    };
    [Tooltip("The speed at which letters appear. Default = 0.05")]
    public float talkSpeed = 0.05f;
    [Tooltip("The image that appears while this NPC is speaking. Aspect should be square.")]
    public Texture speechTex;

    void Awake()
    {
        // create struct based on saved information
        dialogue = new DialogueStruct(text, talkSpeed, speechTex);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // check if this was a true interaction
        if (other.CompareTag("Interact"))
        {
            // request start of dialogue
            dialogueBox.StartDialogue(dialogue);
        }
    }
}
