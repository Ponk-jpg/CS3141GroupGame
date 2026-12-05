using UnityEngine;
using UnityEngine.Audio;

/// <summary>
/// With outside event triggers, <c>CardHoverAudio</c> plays the associated hover audioclip.
/// </summary>
/// <remarks>
/// This class was made to be attached to a card prefab and have a manually attached AudioSource.
/// Said prefab needs an onPointerEnter event trigger that broadcasts "CardIsHoveredOver" as a message.
/// </remarks>
public class CardHoverAudio : MonoBehaviour
{
    public AudioSource hoverAudio; // The audiosource holding the card hover audioclip

    /// <summary>
    /// <c>CardIsHoveredOver</c> plays the card hover audioclip when the pointer enters the card prefab
    /// </summary>
    public void CardIsHoveredOver( )
    {
        if (hoverAudio == null) // Checks if AudioSource has been attached
        {
            Debug.Log("Attempted to play sound without attached source!");
            return;
        }

        hoverAudio.Play( );
    }

}
