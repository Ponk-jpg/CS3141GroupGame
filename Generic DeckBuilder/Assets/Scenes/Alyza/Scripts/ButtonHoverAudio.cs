using UnityEngine;
using UnityEngine.Audio;

/// <summary>
/// <c>ButtonHoverAudio</c> holds implementation for button hovering SFX.
/// </summary>
/// <remarks>
/// Must be placed on a gameobject with a singular AudioSource.
/// </remarks>
public class ButtonHoverAudio : MonoBehaviour
{
    public AudioSource audioSource; // AudioSource holding the audioclip for button hovering

    /// <summary>
    /// Gets the audiosource component from the game object
    /// </summary>
    void Start()
    {
        if (audioSource == null) audioSource = GetComponent<AudioSource>( );
    }
    
    /// <summary>
    /// Plays the class's audiosource
    /// </summary>
    private void ButtonIsHoveredOver()
    {
        audioSource.Play();
    }
}
