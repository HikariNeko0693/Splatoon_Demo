using UnityEngine;
using TMPro;

public class LevelPortal : MonoBehaviour
{
    [Header("References")]
    public GameObject interactHintUI;
    public TextMeshProUGUI hintText;

    private bool canInteract = false;

    private void Start()
    {
        interactHintUI.SetActive(false);
    }

    private void Update()
    {
        if (canInteract && Input.GetKeyDown(KeyCode.E))
        {
            if (LevelManager.IsAllCompleted())
            {
                Debug.Log("[LevelPortal] All levels completed, resetting progress.");
                LevelManager.ResetProgress();
            }
            Debug.Log("[LevelPortal] Loading current level: " + LevelManager.GetCurrentLevelNumber());
            LevelManager.LoadCurrentLevel();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            canInteract = true;
            interactHintUI.SetActive(true);

            UpdateHintText();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            canInteract = false;
            interactHintUI.SetActive(false);
        }
    }

    private void UpdateHintText()
    {
        if (LevelManager.IsAllCompleted())
        {
            hintText.text = "All levels completed.\nPress E to Restart";
            LevelManager.ResetProgress(); // 回到 Level1
        }
        else
        {
            int level = LevelManager.GetCurrentLevelNumber();
            hintText.text = $"Enter Level {level}?\nPress E to Enter";
        }
    }
}
