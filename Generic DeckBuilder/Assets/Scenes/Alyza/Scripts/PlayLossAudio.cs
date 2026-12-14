using UnityEngine;

/// <summary>
/// <c>PlayLossAudio</c> plays an audioclip when a player dies.
/// </summary>
/// <remarks>
/// An audiosource must be manually attached to this script in the inspector.
/// Additionally, the monobehavior must be placed on the player character game object.
/// </remarks>
public class PlayLossAudio : MonoBehaviour
{
    private PlayerStats playerStatsComponent; // PlayerStats script reference for current gameobject
    public AudioSource audioSource;          // The audio source on the game object

    /// <summary>
    /// <c>Start</c> gets PlayerStats component reference and adds a listener to OnDeath.
    /// </summary>
    void Start( )
    {
        playerStatsComponent = GetComponent<PlayerStats>();
        playerStatsComponent.OnDeath += CombatIsLost;
    }

    /// <summary>
    /// <c>OnDisable</c> removes the added listener to OnDeath.
    /// </summary>
    private void OnDisable( )
    {
        // Removes CombatIsLost as a listener to OnDeath
        playerStatsComponent.OnDeath -= CombatIsLost;
    }

    /// <summary>
    /// <c>CombatIsLost</c> plays the attached audiosource when the player's health reaches zero.
    /// </summary>
    private void CombatIsLost( )
    {
        audioSource.Play( );
    }

}
