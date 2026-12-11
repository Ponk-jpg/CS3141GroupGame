using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// <c>GeneralButtonAudio</c> plays the clicking sound for various attached buttons.
/// </summary>
/// <remarks>Buttons in the monobehavior must be manually placed in inspector.</remarks>
public class GeneralButtonAudio : MonoBehaviour
{
    public AudioSource audioSource; // The audiosource with the button click audioclip

    // References for up to 5 buttons
    public Button button1;
    public Button button2;
    public Button button3;
    public Button button4;
    public Button button5;
    public Button button6;

    /// <summary>
    /// <c>Start</c> gets the AudioSource component reference and adds an OnClick listener for each non-null button.
    /// </summary>
    void OnEnable()
    {
        audioSource = GetComponent<AudioSource>( );

        if (button1 != null) button1.onClick.AddListener(ButtonClicked);
        if (button2 != null)  button2.onClick.AddListener(ButtonClicked);
        if (button3 != null)  button3.onClick.AddListener(ButtonClicked);
        if (button4 != null)  button4.onClick.AddListener(ButtonClicked);
        if (button5 != null)  button5.onClick.AddListener(ButtonClicked);
        if (button6 != null) button6.onClick.AddListener(ButtonClicked);
    }

    /// <summary>
    /// <c>OnDisable</c> cleans up all listeners when the monobehavior is disabled.
    /// </summary>
    private void OnDisable( )
    {
        if (button1 != null) button1.onClick.RemoveListener(ButtonClicked);
        if (button2 != null) button2.onClick.RemoveListener(ButtonClicked);
        if (button3 != null) button3.onClick.RemoveListener(ButtonClicked);
        if (button4 != null) button4.onClick.RemoveListener(ButtonClicked);
        if (button5 != null) button5.onClick.RemoveListener(ButtonClicked);
        if (button6 != null) button6.onClick.RemoveListener(ButtonClicked);
    }

    /// <summary>
    /// <c>ButtonClicked</c> plays the audiosource of the class.
    /// </summary>
    private void ButtonClicked( )
    {
        audioSource.Play( );
    }
}
