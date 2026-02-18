using UnityEngine;

public class UIRootController : MonoBehaviour
{
    public static UIRootController Instance;

    private bool isOpen = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Ä¬ÈÏ¹Ø±Õ
        gameObject.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            ToggleUI();
        }
    }

    public void ToggleUI()
    {
        isOpen = !isOpen;
        gameObject.SetActive(isOpen);
    }

    public void ForceClose()
    {
        isOpen = false;
        gameObject.SetActive(false);
    }
}
