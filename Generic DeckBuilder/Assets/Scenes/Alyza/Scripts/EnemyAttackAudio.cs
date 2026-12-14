using UnityEngine;

/// <summary>
/// <c>EnemyAttackAudio</c> contains the implementation for playing enemy attack SFX.
/// </summary>
/// <remarks>
/// The audiosource of the behavior must be manually places in inspector.
/// </remarks>
public class EnemyAttackAudio : MonoBehaviour
{
    public AudioSource audioSource;
    public PlayerStats player;
    public BattleStateManager stateManager;

    private int previousHealth;
    private int previousMaxHealth;
    private int previousBlock;

    /// <summary>
    /// Fetches component references, sets necessary listeners, and otherwise initializes fields
    /// </summary>
    void Start()
    {
        // Gets PlayerStats reference
        player = GetComponent<PlayerStats>( );
        stateManager = UnityEngine.Object.FindAnyObjectByType<BattleStateManager>();

        // Adds EnemyMayHaveAttacked as a listener for when the player's health or block changes
        player.OnHealthChanged += EnemyMayHaveAttacked;
        player.OnBlockChanged += EnemyMayHaveAttacked;

        // Sets initial health and block
        previousHealth = player.GetCurrentHealth( );
        previousMaxHealth = player.maxHealth;
        previousBlock = player.GetCurrentBlock( );

    }

    /// <summary>
    /// Is called when the player's health changes. If the new health is lower than previously,
    /// then an enemy has attacked, and the associated sound will play.
    /// </summary>
    /// <param name="newHealth">The player's health after it has changed</param>
    /// <param name="newMaxHealth">The player's max health after player's health changed</param>
    public void EnemyMayHaveAttacked( int newHealth, int newMaxHealth )
    {
        // Checks if the BattleStateManager exists before trying to use it
        if ( stateManager  == null )
        {
            Debug.Log( "Place a BattleStateManager on EnemyAttackAudio before proceeding!" );
            return;
        }

        // Compares current health to previous health and checks whether it is the enemy's turn
        if ( previousHealth > newHealth && stateManager.GetCurrentState( ) == BattleState.EnemyTurn )
        {
            // Sound is played if health has decreased and it is the enemy's turn
            audioSource.Play( );
        }

        // Sets new health and max health for future comparison
        previousMaxHealth = newMaxHealth;
        previousHealth = newHealth;
    }

    /// <summary>
    /// Is called when the player's block changes. If the new block is lower than previously,
    /// then an enemy has attacked, and the associated sound will play.
    /// </summary>
    /// <param name="newBlock">The player's new block value after it has changed</param>
    public void EnemyMayHaveAttacked( int newBlock )
    {
        // Checks if the BattleStateManager exists before trying to use it
        if (stateManager == null)
        {
            Debug.Log("Place a BattleStateManager on EnemyAttackAudio before proceeding!");
            return;
        }

        // Compares current block to previous and checks whether it is the enemy's turn
        if (previousBlock > newBlock && stateManager.GetCurrentState() == BattleState.EnemyTurn)
        {
            // Sound plays if block has decreased during the enemy's turn
            audioSource.Play();
        }

        // Sets new block value for future comparison
        previousBlock = newBlock;
    }

}
