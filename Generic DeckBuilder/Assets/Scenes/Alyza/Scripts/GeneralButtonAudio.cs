using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GeneralButtonAudio : MonoBehaviour
{
    // Fields
    public AudioSource audioSource;

    public Button button1;
    public Button button2;
    public Button button3;
    public Button button4;
    public Button button5;



    // Methods
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        audioSource = GetComponent<AudioSource>( );

        if (button1 != null) button1.onClick.AddListener(ButtonClicked);
        if (button2 != null)  button2.onClick.AddListener(ButtonClicked);
        if (button3 != null)  button3.onClick.AddListener(ButtonClicked);
        if (button4 != null)  button4.onClick.AddListener(ButtonClicked);
        if (button5 != null)  button5.onClick.AddListener(ButtonClicked);

        
        
    }

    private void OnDisable( )
    {
        if (button1 != null) button1.onClick.RemoveListener(ButtonClicked);
        if (button2 != null) button2.onClick.RemoveListener(ButtonClicked);
        if (button3 != null) button3.onClick.RemoveListener(ButtonClicked);
        if (button4 != null) button4.onClick.RemoveListener(ButtonClicked);
        if (button5 != null) button5.onClick.RemoveListener(ButtonClicked);
    }

    private void ButtonClicked( )
    {
        audioSource.Play( );
    }
}
