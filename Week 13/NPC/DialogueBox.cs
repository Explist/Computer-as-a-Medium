using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class DialogueBox : MonoBehaviour
{
    // components
    public GameObject dialogueBox;
    public TextMeshProUGUI dialogueText;
    public RawImage speakerImage;
    public PlayerController player;

    // values
    private string[] dialogue;
    private float talkSpeed = 0.05f;

    /// trackers
    private bool isActive = false;
    private bool isSpeaking = false;
    private bool isWaiting = false;
    private bool skipSentence = false;
    private int index = 0;


    private void Update()
    {
        // do not process input if not currently active
        if (isActive)
        {
            ContinueDialogue();
        }
    }

    /// <summary>
    /// Consumes keyboard input to check if player is pressing enter to continue to the next dialogue state
    /// </summary>
    void ContinueDialogue()
    {
        // check for correct key
        if (Keyboard.current.enterKey.wasPressedThisFrame)
        {
            // switch based on current progress
            if (isSpeaking)
            {
                // skip to the end of the sentence
                skipSentence = true;
            }
            else if (isWaiting)
            {
                // continue to the next text element if there is one
                isWaiting = false;

                if (index == dialogue.Length)
                {
                    // at the end of the current dialogue: end
                    dialogueText.text = "";
                    dialogueBox.SetActive(false);
                    isActive = false;
                    player.ToggleMovement(true);
                }
                else
                {
                    // continue to next line
                    StartCoroutine(ShowDialogue(index));
                }
            }
        }
    }

    /// <summary>
    /// Called by NPCs to begin a dialogue encounter
    /// </summary>
    /// <param name="dialogue">DialogueStruct - information about the incoming dialogue</param>
    public void StartDialogue(DialogueStruct dialogue)
    {
        // only have one dialogue active at a time
        if (isActive) return;

        // set up values for dialogue
        index = 0;
        isActive = true;
        this.dialogue = dialogue.text;
        talkSpeed = dialogue.talkSpeed > 0 ? dialogue.talkSpeed : 0.05f;
        speakerImage.texture = dialogue.speechTex;
        dialogueBox.SetActive(true);

        // begin dialogue
        StartCoroutine(ShowDialogue(index));
        player.ToggleMovement(false);
    }

    /// <summary>
    /// Coroutine to handle the letter-by-letter display of the currently active line
    /// </summary>
    /// <param name="i">int - current dialogue index</param>
    /// <returns>Nothing</returns>
    IEnumerator ShowDialogue(int i)
    {
        // clear text field
        dialogueText.text = "";

        // begin speaking
        isSpeaking = true;
        foreach (char c in dialogue[i])
        {
            // display the message
            if (skipSentence)
            {
                // skip to the end if required, then end loop
                skipSentence = false;
                dialogueText.text = dialogue[i];
                break;
            }
            else
            {
                // add the next letter
                dialogueText.text += c;
                yield return new WaitForSeconds(talkSpeed);
            }
        }

        // end this line of dialogue
        index++;
        isSpeaking = false;
        isWaiting = true;
    }
}
