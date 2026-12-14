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
    public BattleStateManager stateManager;

    /// <summary>
    /// Gets BattleStateManager reference from outside object.
    /// </summary>
    void OnEnable( )
    {
        stateManager = UnityEngine.Object.FindAnyObjectByType<BattleStateManager>();
    }

    /// <summary>
    /// <c>CardIsHoveredOver</c> plays the card hover audioclip when the pointer enters the card prefab.
    /// </summary>
    public void CardIsHoveredOver( )
    {
        if (hoverAudio == null) // Checks if AudioSource has been attached
        {
            Debug.Log("Attempted to play sound without attached source!");
            return;
        } else if ( stateManager == null  ) // checks if BattleStateManager was found
        {
            Debug.Log("BattleStateManager could not be found in scene!");
            return;
        }

        // cannot be hovering over a card in hand
        if ( stateManager.GetCurrentState() != BattleState.PlayerTurn ) return;

        hoverAudio.Play( );
    }

}
