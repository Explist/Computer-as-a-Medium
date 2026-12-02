using UnityEngine;

public struct DialogueStruct
{
    public string[] text;
    public float talkSpeed;
    public Texture speechTex;

    /// <summary>
    /// Constructor: Makes a new dialogue struct with the appropriate information
    /// </summary>
    /// <param name="text">string[] - dialogue text</param>
    /// <param name="talkSpeed">float - speed at which letters appear</param>
    /// <param name="speechTex">Texture - what sprite to dispay while speaking</param>
    public DialogueStruct(string[] text, float talkSpeed, Texture speechTex)
    {
        this.text = text;
        this.talkSpeed = talkSpeed;
        this.speechTex = speechTex;
    }
}
