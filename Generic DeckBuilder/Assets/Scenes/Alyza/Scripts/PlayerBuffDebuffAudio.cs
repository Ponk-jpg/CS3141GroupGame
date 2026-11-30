using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerBuffDebuffAudio : MonoBehaviour
{
    public AudioSource audioSource; // Plays the buff and debuff audio clips
    public AudioClip buffClip;
    public AudioClip debuffClip;
    private StatusController playerStatController;
    private Dictionary<StatusType, int> prevPlayerStatuses = new Dictionary<StatusType, int>();
    private Dictionary<StatusType, int> newPlayerStatuses = new Dictionary<StatusType, int>();

    void OnEnable()
    {
        playerStatController = GetComponent<StatusController>();
        StatusController.OnAnyStatusChanged += CheckStatuses;
    }

    void OnDisable()
    {
        StatusController.OnAnyStatusChanged -= CheckStatuses;
    }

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
