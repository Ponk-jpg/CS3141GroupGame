using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// <c>SingleButtonAudio</c> plays the clicking sound for an attached button.
/// </summary>
/// <remarks>Button and AudioSource in the monobehavior must be manually placed in inspector.</remarks>
public class SingleButtonAudio : MonoBehaviour
{
    public AudioSource audioSource; // The audiosource with the button click audioclip
    public Button button;           // The button that will play the sound when clicked

    /// <summary>
    /// <c>OnEnable</c> adds a listener to OnClick for the attached button.
    /// </summary>
    void OnEnable( )
    {
        button.onClick.AddListener( ButtonClicked );
    }

    /// <summary>
    /// <c>OnDisable</c> cleans up the listener for OnClick.
    /// </summary>
    private void OnDisable( )
    {
        button.onClick.RemoveListener( ButtonClicked );
    }

    /// <summary>
    /// <c>ButtonClicked</c> plays the audiosource of the class.
    /// </summary>
    private void ButtonClicked( )
    {
        // Attempt to get around the disabled audiosource bug
        audioSource.gameObject.SetActive( true );
        audioSource.enabled = true;

        audioSource.Play( );
    }
}
