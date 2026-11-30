using NUnit.Framework;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;

public class PlayerAttackAudio : MonoBehaviour
{
    private struct EnemyInfo
    {
        public int health;
        public int maxHealth;
        public int block;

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
    PlayerHand2D hand;

    // Lists
    private List<CombatEnemy> enemies = new List<CombatEnemy>();
    private Dictionary<CombatEnemy, EnemyInfo> prevEnemyInfo = new Dictionary<CombatEnemy, EnemyInfo>( );
    private Dictionary<CombatEnemy, EnemyInfo> newEnemyInfo = new Dictionary<CombatEnemy, EnemyInfo>();

    // Used for determining when a change has occurred
    private int cardsInHand;
    private int prevCardsInHand;
    private BattleState previousState; 

    void OnEnable()
    {
        battleManager = UnityEngine.Object.FindAnyObjectByType<BattleManager>();
        stateManager = UnityEngine.Object.FindAnyObjectByType<BattleStateManager>();
        hand = UnityEngine.Object.FindAnyObjectByType<PlayerHand2D>();
        CombatEnemy.OnEnemyDefeated += RemoveEnemy;

        cardsInHand = hand.GetCardsInHand().Count;
        previousState = stateManager.GetCurrentState();
    }

    void Update()
    {
        // Sets up newEnemyInfo list when BattleState changes from Setup to PlayerTurn
        if (stateManager.GetCurrentState( ) == BattleState.PlayerTurn &&
            previousState == BattleState.Setup)
        {
            CombatEnemy[] enemyList = GetComponentsInChildren<CombatEnemy>();
            enemies.AddRange(enemyList);
            newEnemyInfo.Clear();

            // Initializes the list
            for (int i = 0; i < enemies.Count; i++)
            {
                newEnemyInfo.Add(enemies[i], new EnemyInfo(enemies[i].GetCurrentHealth(), enemies[i].maxHealth, enemies[i].GetCurrentBlock()));
            }
        }

        previousState = stateManager.GetCurrentState();

        prevCardsInHand = cardsInHand;
        cardsInHand = hand.GetCardsInHand().Count;

        if ( prevCardsInHand > cardsInHand ) // A card has been dropped
        {
            PotentialAttackCardPlayed( );
            CardHasBeenPlayed( );
        }
    }

    private void PotentialAttackCardPlayed( )
    {
        if (stateManager.GetCurrentState() != BattleState.PlayerTurn) return;

        prevEnemyInfo.Clear(); // Clears old info
        // For each enemy, adds associated information to a container from before the card was placed
        foreach (KeyValuePair<CombatEnemy, EnemyInfo> p in newEnemyInfo)
        {
            prevEnemyInfo.Add(p.Key, new EnemyInfo(p.Value.health, p.Value.maxHealth, p.Value.block));
        }

        // Resets the list of enemies to what is currently there
        enemies.Clear();
        CombatEnemy[] enemyList = GetComponentsInChildren<CombatEnemy>();
        enemies.AddRange(enemyList);

        newEnemyInfo.Clear(); // Clears old info
        // For each enemy, adds the current associated information
        for (int i = 0; i < enemies.Count; i++)
        {
            newEnemyInfo.Add(enemies[i], new EnemyInfo(enemies[i].GetCurrentHealth(), enemies[i].maxHealth, enemies[i].GetCurrentBlock()));
        }

        if (enemies.Count == 0) return; // No enemies present

        foreach (KeyValuePair<CombatEnemy, EnemyInfo> p in newEnemyInfo)
        {
            if (prevEnemyInfo.ContainsKey(p.Key))
            {
                // Enemy has lost health
                if (prevEnemyInfo[p.Key].health > newEnemyInfo[p.Key].health)
                {
                    attackAudio.Play();
                    break;
                }
                // Enemy block has decreased
                else if (prevEnemyInfo[p.Key].block > newEnemyInfo[p.Key].block)
                {
                    attackAudio.Play();
                    break;
                }
            }
        }
    }

    private void CardHasBeenPlayed( )
    {
        if (stateManager.GetCurrentState() != BattleState.PlayerTurn) return;

        cardPlacementAudio.Play();
    }
}
