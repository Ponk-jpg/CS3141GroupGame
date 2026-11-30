using UnityEngine;

public class CardShuffleAudio : MonoBehaviour
{
    public AudioSource shuffleAudio;
    public DeckManager deckManager;
    public BattleStateManager battleStateManager;

    private int previousCardCount;
    private int currentCardCount;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        deckManager = UnityEngine.Object.FindAnyObjectByType<DeckManager>();
        battleStateManager = UnityEngine.Object.FindAnyObjectByType<BattleStateManager>();
        currentCardCount = deckManager.GetDrawPile().Count;
    }

    void Update( )
    {
        previousCardCount = currentCardCount;
        currentCardCount = deckManager.GetDrawPile().Count;

        if ( previousCardCount < currentCardCount )
        {
            shuffleAudio.Play();
        }
    }

}
