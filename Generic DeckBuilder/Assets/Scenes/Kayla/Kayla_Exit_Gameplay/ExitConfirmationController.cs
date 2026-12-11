
using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitConfirmationController : MonoBehaviour
{
    // Reference to the popup panel that asks the player to confirm exiting
    public GameObject exitConfirmationPanel;

    // Displays the confirmation popup when the player clicks Exit to Main Menu
    public void ShowExitConfirmation()
    {
        exitConfirmationPanel.SetActive(true);
    }

    // Loads the Main Menu when the player confirms that they want to exit
    public void ConfirmExit()
    {
        SceneManager.LoadScene("MainMenu");
    }

    // Closes the popup and allows the player to continue gameplay
    public void CancelExit()
    {
        exitConfirmationPanel.SetActive(false);
    }
}
