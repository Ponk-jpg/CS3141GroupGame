using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// <c>PlayerBuffDebuffAudio</c> is used to play a debuff or buff sound effect when
/// a status effect is applied to the player.
/// </summary>
/// <remarks>
/// This monobehavior must be placed on the player character game object.
/// </remarks>
public class PlayerBuffDebuffAudio : MonoBehaviour
{
    public AudioSource audioSource; // Plays the buff and debuff audio clips
    public AudioClip buffClip;
    public AudioClip debuffClip;
    private StatusController playerStatController;
    private Dictionary<StatusType, int> prevPlayerStatuses = new Dictionary<StatusType, int>();
    private Dictionary<StatusType, int> newPlayerStatuses = new Dictionary<StatusType, int>();

    /// <summary>
    /// Gets the player's StatusController and adds listener for when the player's status
    /// effects change.
    /// </summary>
    void OnEnable()
    {
        playerStatController = GetComponent<StatusController>();
        StatusController.OnAnyStatusChanged += CheckStatuses;
    }

    /// <summary>
    /// Cleans up listeners when player character is disabled.
    /// </summary>
    void OnDisable()
    {
        StatusController.OnAnyStatusChanged -= CheckStatuses;
    }

    /// <summary>
    /// Compares previous player status effects to current. If a stack has increased or a new status effect has been applied,
    /// a debuff or buff SFX will play. The specific sound played depends on the status effect type.
    /// </summary>
    private void CheckStatuses()
    {
        prevPlayerStatuses.Clear(); // Removes old information
        // Adds the status types and stacks of each ActiveStatus from before OnAnyStatusChanged
        foreach (KeyValuePair<StatusType, int> p in newPlayerStatuses)
        {
            prevPlayerStatuses.Add(p.Key, p.Value);
        }

        List<StatusController.ActiveStatus> statsToAdd = new List<StatusController.ActiveStatus>();
        statsToAdd.AddRange(playerStatController.GetActiveStatusesList());

        newPlayerStatuses.Clear(); // Removes old information
        // Adds the status types and stacks of each ActiveStatus now that OnAnyStatusChanged has been invoked
        for ( int i = 0; i < statsToAdd.Count; i++ )
        {
            newPlayerStatuses.Add(statsToAdd[i].data.type, statsToAdd[i].stacks);
        }

        if (newPlayerStatuses.Count == 0) return; // No current status effects

        // Player has no statuses, or the change was a status removal
        if (newPlayerStatuses.Count == 0 || newPlayerStatuses.Count < prevPlayerStatuses.Count) return;

        // Status effects have been added where there were none before
        if (prevPlayerStatuses.Count == 0)
        {
            foreach (KeyValuePair<StatusType, int> p in newPlayerStatuses)
            {
                PlayAccordingSound(p.Key);
                break;
            }

            return;
        }

        // At least one new effect of a new type has been added
        if (newPlayerStatuses.Count > prevPlayerStatuses.Count)
        {
            // Searches for the new effect type
            foreach (KeyValuePair<StatusType, int> p in newPlayerStatuses)
            {
                if (!prevPlayerStatuses.ContainsKey(p.Key))
                {
                    PlayAccordingSound(p.Key);
                    break;
                }
            }
        }
        // No new types, but an effect's stack may have changed
        else if (newPlayerStatuses.Count == prevPlayerStatuses.Count)
        {
            // Searches for a stack that has increased
            foreach (KeyValuePair<StatusType, int> p in newPlayerStatuses)
            {
                if (newPlayerStatuses[p.Key] > prevPlayerStatuses[p.Key])
                {
                    PlayAccordingSound(p.Key);
                    break;
                }
            }
        }
    }

    /// <summary>
    /// Plays an audioclip based on the parameterized StatusType.
    /// </summary>
    /// <param name="type">The type of status effect to play an SFX for</param>
    private void PlayAccordingSound(StatusType type)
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
