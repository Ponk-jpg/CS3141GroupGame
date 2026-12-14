
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class RestStopController : MonoBehaviour
{
    public TMP_Text playerHealthText;
    public TMP_Text healPopupText;
    private bool hasHealed = false;

    private PlayerStats player;

    private void Start()
    {
        // Find the player's stats
        player = UnityEngine.Object.FindAnyObjectByType<PlayerStats>();

        // Display the player's current health
        UpdateHealthDisplay();

        healPopupText.gameObject.SetActive(false);
    }

    public void UpdateHealthDisplay()
    {
        if (player == null)
        {
            player = UnityEngine.Object.FindAnyObjectByType<PlayerStats>();
        }

        if (player == null || playerHealthText == null)
        {
            UnityEngine.Debug.LogError(
                "[REST STOP] Could not find player or health text!"
            );
            return;
        }

        playerHealthText.text =
            $"{player.GetCurrentHealth()} / {player.maxHealth} HP";
    }

    public void HealPlayer()
    {
        if (hasHealed)
        {
            healPopupText.gameObject.SetActive(true);
            return;
        }

        if (player == null)
        {
            player = UnityEngine.Object.FindAnyObjectByType<PlayerStats>();
        }

        if (player == null)
        {
            UnityEngine.Debug.LogError(
                "[REST STOP] Could not find PlayerStats!"
            );
            return;
        }

        // Restore 20 health
        player.Heal(20);

        // Update the health display
        UpdateHealthDisplay();

        // Prevent healing again
        hasHealed = true;
    }

    public void ContinueFromRestStop()
    {
        MapActGenerator mapEngine =
            UnityEngine.Object.FindAnyObjectByType<MapActGenerator>();

        if (mapEngine == null)
        {
            UnityEngine.Debug.LogError(
                "[REST STOP] Could not find MapActGenerator!"
            );
            return;
        }

        AsyncOperation unloadOperation =
            SceneManager.UnloadSceneAsync("RestStopCurrent");

        if (unloadOperation == null)
        {
            UnityEngine.Debug.LogError(
                "[REST STOP] Could not unload RestStop scene!"
            );
            return;
        }

        unloadOperation.completed += operation =>
        {
            mapEngine.AdvanceToNextFloor();
        };
    }

    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
