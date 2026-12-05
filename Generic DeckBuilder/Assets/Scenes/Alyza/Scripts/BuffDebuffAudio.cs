using JetBrains.Annotations;
using NUnit.Framework;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// <c>BuffDebuffAudio</c> is used to play a debuff or buff sound effect when
/// a status effect is applied to an enemy.
/// </summary>
/// <remarks>
/// This monobehavior must be placed on the EnemySpawnManager.
/// </remarks>
public class BuffDebuffAudio : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip buffClip;
    public AudioClip debuffClip;
    private List<StatusController> enemyStatusControllers = new List<StatusController>( );
    private List<Dictionary<StatusType, int>> prevEnemyStatusesNums = new List<Dictionary<StatusType, int>>();
    private List<Dictionary<StatusType, int>> newEnemyStatusesNums = new List<Dictionary<StatusType, int>>();

    /// <summary>
    /// Initializes the list of enemy StatusControllers and adds necessary listeners.
    /// </summary>
    void OnEnable( )
    {
        // Gets all StatusControllers from the spawn enemies and puts them in a list
        StatusController[] enemyList = GetComponentsInChildren<StatusController>();
        enemyStatusControllers.AddRange(enemyList);

        // Adds listeners
        StatusController.OnAnyStatusChanged += CheckStatuses;
        CombatEnemy.OnEnemyDefeated += RemoveDeadEnemy;
    }

    /// <summary>
    /// Cleans up listeners when EnemySpawnManager is disabled.
    /// </summary>
    void OnDisable( )
    {
        // Removes listeners
        StatusController.OnAnyStatusChanged -= CheckStatuses;
        CombatEnemy.OnEnemyDefeated -= RemoveDeadEnemy;
    }

    /// <summary>
    /// Compares previous enemy status effects to current. If a stack has increased or a new status effect has been applied,
    /// a debuff or buff SFX will play. The specific sound played depends on the status effect type.
    /// </summary>
    private void CheckStatuses()
    {
        prevEnemyStatusesNums.Clear(); // Clears old info
        // For each enemy, adds the StatusType and stack amount for each status effect that was present before OnAnyStatusChanged
        for (int i = 0; i < newEnemyStatusesNums.Count; i++)
        {
            prevEnemyStatusesNums.Add(new Dictionary<StatusType, int>()); // New keyvaluepair container for each enemy

            // Adds the StatusTypes and stacks
            foreach (KeyValuePair<StatusType, int> p in newEnemyStatusesNums[i])
            {
                prevEnemyStatusesNums[i].Add(p.Key, p.Value);
            }
        }

        // Resets the list of enemy StatusControllers to what is currently there
        StatusController[] enemyList = GetComponentsInChildren<StatusController>();
        enemyStatusControllers.Clear();
        enemyStatusControllers.AddRange(enemyList);

        newEnemyStatusesNums.Clear(); // Clears old info
        // For each enemy, adds the StatusType and stack amount for each status effect currently applied
        for (int i = 0; i < enemyStatusControllers.Count; i++)
        {
            newEnemyStatusesNums.Add(new Dictionary<StatusType, int>()); // New container for each enemy's stat effects
            // ActiveStatuses from the enemy's StatusController
            List<StatusController.ActiveStatus> newStatuses = new List<StatusController.ActiveStatus>();
            newStatuses.AddRange(enemyStatusControllers[i].GetActiveStatusesList());

            // Adds the StatusTypes and stacks
            for (int j = 0; j < newStatuses.Count; j++)
            {
                newEnemyStatusesNums[i].Add(newStatuses[j].data.type, newStatuses[j].stacks);
            }
        }

        if (enemyStatusControllers.Count == 0) return; // No enemies present

        // Enemies are present, but were not beforehand
        if (prevEnemyStatusesNums.Count == 0)
        {
            // Checks potential new status effects on the spawned enemies
            // Does nothing if there are no status effects
            for (int i = 0; i < newEnemyStatusesNums.Count; i++)
            {
                Dictionary<StatusType, int> newStatuses = new Dictionary<StatusType, int>();
                newStatuses.AddRange(newEnemyStatusesNums[i]);

                foreach (KeyValuePair<StatusType, int> p in newStatuses)
                {
                    PlayAccordingSound(p.Key);
                    break;
                }
            }

            return;
        }

        for (int i = 0; i < newEnemyStatusesNums.Count; i++) // For each enemy
        {
            // Gets the list of effect data as of now
            Dictionary<StatusType, int> newStatuses = new Dictionary<StatusType, int>();
            newStatuses.AddRange(newEnemyStatusesNums[i]);

            // Gets the list of effect data from before OnAnyStatusChanged
            Dictionary<StatusType, int> prevStatuses = new Dictionary<StatusType, int>();
            if (i < prevEnemyStatusesNums.Count) prevStatuses.AddRange(prevEnemyStatusesNums[i]);

            // Enemy has no statuses, or the change was a removal of a status
            if (newStatuses.Count == 0 || newStatuses.Count < prevStatuses.Count) continue;

            // At least one new status effect of a new type has been applied
            if (newStatuses.Count > prevStatuses.Count)
            {
                // Searches for a new status effect type
                foreach( KeyValuePair<StatusType, int> p in newStatuses )
                {
                    if (!prevStatuses.ContainsKey(p.Key))
                    {
                        PlayAccordingSound(p.Key);
                        break;
                    }
                }
            }
            // No new status effect type, but there may have been a change in stack amounts
            else if (newStatuses.Count == prevStatuses.Count)
            {
                // Searches for an increase in a stack amount
                foreach ( KeyValuePair<StatusType, int> p in newStatuses )
                {
                    // Special case?
                    if ( !prevStatuses.ContainsKey(p.Key) )
                    {
                        PlayAccordingSound(p.Key);
                    }
                    // Tests whether stack amount has increased
                    else if (newStatuses[p.Key] > prevStatuses[p.Key])
                    {
                        PlayAccordingSound(p.Key);
                        break;
                    }
                }
            }
        }
    }

    /// <summary>
    /// Removes an enemy from the lists when it dies. Specifically, reinitializes the lists
    /// without the enemy that has died.
    /// </summary>
    /// <param name="e">The enemy to remove</param>
    private void RemoveDeadEnemy(CombatEnemy e)
    {
        StatusController[] enemyList = GetComponentsInChildren<StatusController>();
        enemyStatusControllers.Clear();
        enemyStatusControllers.AddRange(enemyList);

        newEnemyStatusesNums.Clear(); // Clears old info
        // For each enemy, adds the StatusType and stack amount for each status effect currently applied
        for (int i = 0; i < enemyStatusControllers.Count; i++)
        {
            newEnemyStatusesNums.Add(new Dictionary<StatusType, int>()); // New container for each enemy's stat effects
            // ActiveStatuses from the enemy's StatusController
            List<StatusController.ActiveStatus> newStatuses = new List<StatusController.ActiveStatus>();
            newStatuses.AddRange(enemyStatusControllers[i].GetActiveStatusesList());

            // Adds the StatusTypes and stacks
            for (int j = 0; j < newStatuses.Count; j++)
            {
                newEnemyStatusesNums[i].Add(newStatuses[j].data.type, newStatuses[j].stacks);
            }
        }
    }

    /// <summary>
    /// Plays an audioclip based on the parameterized StatusType.
    /// </summary>
    /// <param name="type">The type of status effect to play an SFX for</param>
    private void PlayAccordingSound( StatusType type )
    {
        if (type == StatusType.Dexterity || type == StatusType.Strength) // Positive effects / buffs
        {
            audioSource.clip = buffClip;
            audioSource.Play();
        }
        else // Else, is a debuff
        {
            audioSource.clip = debuffClip;
            audioSource.Play();
        }
    }

}
