using UnityEngine;

/// <summary>
/// <c>CardShuffleAudio</c> plays an audioclip when the discard pile is reshuffled into the draw pile.
/// </summary>
/// <remarks>AudioSource must be manually attached in the inspector.</remarks>
public class CardShuffleAudio : MonoBehaviour
{
    public AudioSource shuffleAudio;              // The audiosource that will play when cards are shuffled
    public DeckManager deckManager;               // The deck manager in the scene
    public BattleStateManager battleStateManager; // The BattleStateManager of the scene
    
    private int previousCardCount;                // The previous num of cards in the draw pile      
    private int currentCardCount;                 // The current num of cards in the draw pile


    /// <summary>
    /// Gets the component references from the scene and sets the initial card count.
    /// </summary>
    void Start()
    {
        deckManager = UnityEngine.Object.FindAnyObjectByType<DeckManager>();
        battleStateManager = UnityEngine.Object.FindAnyObjectByType<BattleStateManager>();
        currentCardCount = deckManager.GetDrawPile().Count;
    }

    /// <summary>
    /// Continuously checks conditions for playing the card shuffling sound and plays the clip if conditions are fulfilled
    /// </summary>
    void Update( )
    {
        // TODO: Currently plays anytime draw pile count increases, does not play if pile shuffles without the card count changing?
        // Fix: check whether it's the player's turn?
        // Gets new card counds
        previousCardCount = currentCardCount;
        currentCardCount = deckManager.GetDrawPile().Count;

        if ( battleStateManager.GetCurrentState( ) != BattleState.PlayerTurn && battleStateManager.GetCurrentState( ) != BattleState.Setup )
        {
            return;
        }

        // Compares current count to previous
        if ( previousCardCount < currentCardCount )
        {
            shuffleAudio.Play();
        }
    }

}
