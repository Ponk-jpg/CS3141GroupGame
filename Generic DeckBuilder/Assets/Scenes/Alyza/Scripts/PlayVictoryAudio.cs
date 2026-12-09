using UnityEngine;

/// <summary>
/// <c>PlayLossAudio</c> plays an audioclip all enemies have been defeated.
/// </summary>
/// <remarks>This monobehavior must be placed on the BattleManager game object.</remarks>
public class PlayVictoryAudio : MonoBehaviour
{
    public AudioSource audioSource;         // The AudioSource with the victory audioclip
    public BattleStateManager stateManager; // The stateManager of the scene
    public BattleManager battleManager;     // The battleManager of the scene

    private bool canPlay = true;

    /// <summary>
    /// <c>Start</c> gets component references and initializes.
    /// </summary>
    void Start()
    {
        if (audioSource == null) audioSource = GetComponent<AudioSource>( );
        if (battleManager == null) battleManager = GetComponent<BattleManager>( );
        stateManager = battleManager.stateManager;
        
    }

    /// <summary>
    /// <c>Update</c> continuously checks for conditions to play the victory audioclip.
    /// When conditions are fulfilled, the audioclip will play.
    /// </summary>
    void Update()
    {
        // No living enemies, stateManager is not null, and the sound has not already been played for this victory
        if ( battleManager.GetLivingEnemies( ).Count == 0 && stateManager != null  && canPlay == true )
        {
            audioSource.Play();
            canPlay = false; // Ensures sound only plays once
            DeckManager.OnPlayerTurnStateChanged += VictorySoundCanPlay; // Adds listener to turn state changes
        }
    }

    /// <summary>
    /// <c>VictorySoundCanPlay</c> sets canPlay to true whenever turn state changes to the player's turn.
    /// The method resets the audioSource's ability to play when the player's turn resets after victory.
    /// </summary>
    private void VictorySoundCanPlay( bool playerTurn )
    {
        canPlay = playerTurn;
        DeckManager.OnPlayerTurnStateChanged -= VictorySoundCanPlay; // Cleans up the listener
    }

}
