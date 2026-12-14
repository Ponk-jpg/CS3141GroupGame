using System.Runtime.Versioning;
using UnityEngine;

public class BackgroundChanger : MonoBehaviour
{
    [Header("Background UI reference")]
    public UnityEngine.UI.Image BG;


    // set current background to morning background
    public void SetToMorning()
    {

        BG.sprite = Resources.Load<Sprite>("MorningBackground");

    }

    // set current background to evening background
    public void SetToEvening()
    {

        BG.sprite = Resources.Load<Sprite>("EveningBackground");

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    
}
