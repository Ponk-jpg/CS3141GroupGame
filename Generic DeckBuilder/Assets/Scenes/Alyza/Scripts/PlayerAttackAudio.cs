using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// <c>PlayerAttackAudio</c> contains the implementation for playing player attack and card placement SFX.
/// </summary>
/// <remarks>
/// The audiosources of the behavior must be manually places in inspector.
/// </remarks>
public class PlayerAttackAudio : MonoBehaviour
{
    /// <summary>
    /// Struct <c>EnemyInfo</c> exists only within this <c>PlayerAttackAudio</c>
    /// and holds information about each enemy currently in combat for the purpose of
    /// comparing between previous and current states for each.
    /// </summary>
    private struct EnemyInfo
    {
        public int health;
        public int maxHealth;
        public int block;

        /// <summary>
        /// Sets the fields of the <c>EnemyInfo</c> struct.
        /// </summary>
        /// <param name="health">The current health of the enemy</param>
        /// <param name="maxHealth">The maximum health the enemy can have</param>
        /// <param name="block">The enemy's current block value</param>
        public EnemyInfo(int health, int maxHealth, int block)
        {
            this.health = health;
            this.maxHealth = maxHealth;
            this.block = block;
        }
    }

    // AudioSources, need to be set in inspector
    public AudioSource attackAudio;
    public AudioSource cardPlacementAudio;

    // References to other scripts
    public BattleManager battleManager;
    public BattleStateManager stateManager;
    public PlayerHand2D hand;
    public DeckManager deckManager;

    // Lists
    private List<CombatEnemy> enemies = new List<CombatEnemy>( );
    private Dictionary<CombatEnemy, EnemyInfo> prevEnemyInfo = new Dictionary<CombatEnemy, EnemyInfo>( );
    private Dictionary<CombatEnemy, EnemyInfo> newEnemyInfo = new Dictionary<CombatEnemy, EnemyInfo>( );

    // Used for determining when a change has occurred
    private int currDiscardCount = 0;
    private int prevDiscardCount = 0;
    private int currExhaustCount = 0;
    private int prevExhaustCount = 0;
    private BattleState previousState; 

    /// <summary>
    /// Gets component references from various places in the game and initializes fields.
    /// </summary>
    void OnEnable( )
    {
        battleManager = UnityEngine.Object.FindAnyObjectByType<BattleManager>( );
        stateManager = UnityEngine.Object.FindAnyObjectByType<BattleStateManager>( );
        hand = UnityEngine.Object.FindAnyObjectByType<PlayerHand2D>( );
        deckManager = UnityEngine.Object.FindAnyObjectByType<DeckManager>( );
        //CombatEnemy.OnEnemyDefeated += RemoveEnemy;

        previousState = stateManager.GetCurrentState( );
    }

    /// <summary>
    /// Sets up initial enemy list and checks conditions for playing card placement and attack SFX.
    /// </summary>
    void Update()
    {
        // Sets up newEnemyInfo list when BattleState changes from Setup to PlayerTurn
        if ( stateManager.GetCurrentState( ) == BattleState.PlayerTurn &&
            previousState == BattleState.Setup )
        {
            CombatEnemy[] enemyList = GetComponentsInChildren<CombatEnemy>( );
            enemies.AddRange( enemyList );
            newEnemyInfo.Clear( );

            // Initializes the list
            for ( int i = 0; i < enemies.Count; i++ )
            {
                newEnemyInfo.Add( enemies[i], new EnemyInfo( enemies[i].GetCurrentHealth( ), enemies[i].maxHealth, enemies[i].GetCurrentBlock( ) ) );
            }
        }

        previousState = stateManager.GetCurrentState( );

        prevDiscardCount = currDiscardCount;
        currDiscardCount = deckManager.GetDiscardPile( ).Count;
        prevExhaustCount = currExhaustCount;
        currExhaustCount = deckManager.GetExhaustPile( ).Count;

        if ( prevDiscardCount < currDiscardCount || prevExhaustCount < currExhaustCount )
        {
            PotentialAttackCardPlayed( );
            CardHasBeenPlayed( );
        }
    }

    /// <summary>
    /// Compares enemy stats from before and after card placement. If block or health has
    /// decreased, an attack card has been played and the SFX will sound.
    /// </summary>
    private void PotentialAttackCardPlayed( )
    {
        prevEnemyInfo.Clear( ); // Clears old info
        // For each enemy, adds associated information to a container from before the card was placed
        foreach ( KeyValuePair<CombatEnemy, EnemyInfo> p in newEnemyInfo )
        {
            prevEnemyInfo.Add( p.Key, new EnemyInfo( p.Value.health, p.Value.maxHealth, p.Value.block ) );
        }

        // Resets the list of enemies to what is currently there
        enemies.Clear( );
        CombatEnemy[] enemyList = GetComponentsInChildren<CombatEnemy>( );
        enemies.AddRange( enemyList );

        newEnemyInfo.Clear( ); // Clears old info
        // For each enemy, adds the current associated information
        for ( int i = 0; i < enemies.Count; i++ )
        {
            newEnemyInfo.Add( enemies[i], new EnemyInfo( enemies[i].GetCurrentHealth( ), enemies[i].maxHealth, enemies[i].GetCurrentBlock( ) ) );
        }

        // After new information obtained, checks whether it is the player's turn
        if ( stateManager.GetCurrentState( ) != BattleState.PlayerTurn
             && stateManager.GetCurrentState( ) != BattleState.Victory ) return; // attack card could not have been played

        if ( enemies.Count == 0 ) return; // No enemies present

        // checks for conditions under which the sound would play
        foreach ( KeyValuePair<CombatEnemy, EnemyInfo> p in newEnemyInfo )
        {
            if ( prevEnemyInfo.ContainsKey( p.Key ) )
            {
                // Enemy has lost health
                if ( prevEnemyInfo[p.Key].health > newEnemyInfo[p.Key].health )
                {
                    attackAudio.Play( );
                    break;
                }
                // Enemy block has decreased
                else if ( prevEnemyInfo[p.Key].block > newEnemyInfo[p.Key].block )
                {
                    attackAudio.Play( );
                    break;
                }
            }
        }
    }

    /// <summary>
    /// Plays the audio for card placement when called
    /// </summary>
    private void CardHasBeenPlayed( )
    {
        if ( stateManager.GetCurrentState() != BattleState.PlayerTurn && 
             stateManager.GetCurrentState( ) != BattleState.Victory ) return;

        cardPlacementAudio.Play( );
    }

}
