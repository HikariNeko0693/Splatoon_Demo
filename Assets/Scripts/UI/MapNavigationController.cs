using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MapNavigationController : MonoBehaviour
{
    [System.Serializable]
    public class MapButton
    {
        public Button button;
        public Image highlightImage;
        public TextMeshProUGUI labelWhite;
        public TextMeshProUGUI labelBlack;
        public Transform locationTarget;
    }

    [Header("UI Elements")]
    public List<MapButton> mapButtons = new List<MapButton>();
    public RectTransform locationIcon;

    [Header("Navigation Settings")]
    [SerializeField]
    public int currentPlayerLocation = 0;
    public float moveDuration = 0.5f;

    [Header("Scene Mapping (index -> scene name)")]
    public List<string> sceneNames = new List<string>();

    private int currentSelection = 0;
    private int totalButtons;
    private Coroutine moveCoroutine;

    void Start()
    {
        totalButtons = mapButtons.Count;
        if (totalButtons > 0)
        {
            currentSelection = currentPlayerLocation;
            UpdateUIStates(false);
        }

        for (int i = 0; i < totalButtons; i++)
        {
            int index = i;
            mapButtons[i].button.onClick.AddListener(() => OnButtonClicked(index));
        }
    }

    void OnEnable()
    {
        if (totalButtons > 0)
        {
            currentSelection = currentPlayerLocation;
            UpdateUIStates(false);
        }
    }

    void Update()
    {
        HandleKeyboardNavigation();
    }

    void HandleKeyboardNavigation()
    {
        if (totalButtons == 0) return;

        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
        {
            int newSelection = (currentSelection + 1) % totalButtons;
            NavigateTo(newSelection);
        }
        else if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
        {
            int newSelection = (currentSelection - 1 + totalButtons) % totalButtons;
            NavigateTo(newSelection);
        }

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
        {
            OnButtonClicked(currentSelection);
        }
    }

    private void NavigateTo(int selectionIndex)
    {
        currentSelection = selectionIndex;
        UpdateUIStates(true);
    }

    private void UpdateUIStates(bool withAnimation)
    {
        for (int i = 0; i < totalButtons; i++)
        {
            MapButton mb = mapButtons[i];
            bool isSelected = (i == currentSelection);

            if (mb.highlightImage != null)
                mb.highlightImage.gameObject.SetActive(isSelected);
            if (mb.labelWhite != null)
                mb.labelWhite.gameObject.SetActive(!isSelected);
            if (mb.labelBlack != null)
                mb.labelBlack.gameObject.SetActive(isSelected);
        }

        UpdateLocationPosition(withAnimation);
    }

    private void OnButtonClicked(int index)
    {
        if (index == currentPlayerLocation)
        {
            Debug.Log($"已经在当前位置（index={index}），不执行场景切换。");
            return;
        }

        if (sceneNames == null || index < 0 || index >= sceneNames.Count)
        {
            Debug.LogWarning("sceneNames 未正确配置。");
            return;
        }

        string targetScene = sceneNames[index];
        if (string.IsNullOrEmpty(targetScene))
        {
            Debug.LogWarning("目标场景名为空。");
            return;
        }

        Debug.Log($"准备切换场景：index={index} -> {targetScene}");
        ChangePlayerLocation(index);
        PlayerPrefs.SetInt("PlayerLocation", currentPlayerLocation);
        PlayerPrefs.Save();

        if (SceneLoader.Instance != null)
        {
            SceneLoader.Instance.SwitchScene(targetScene);
        }
        else
        {
            Debug.LogError("SceneLoader 不存在，无法切换场景！");
        }
    }

    private void ChangePlayerLocation(int newLocation)
    {
        currentPlayerLocation = newLocation;
        currentSelection = newLocation;
        Debug.Log("玩家移动到: " + mapButtons[newLocation].button.name);
    }

    public void SetPlayerLocation(int locationIndex)
    {
        if (locationIndex >= 0 && locationIndex < totalButtons)
        {
            currentPlayerLocation = locationIndex;
            currentSelection = locationIndex;
            UpdateUIStates(false);
        }
    }

    public int GetPlayerLocation()
    {
        return currentPlayerLocation;
    }

    private void UpdateLocationPosition(bool withAnimation)
    {
        if (locationIcon == null || mapButtons[currentSelection].locationTarget == null) return;

        if (withAnimation)
        {
            if (moveCoroutine != null)
                StopCoroutine(moveCoroutine);
            moveCoroutine = StartCoroutine(MoveToPosition(locationIcon, mapButtons[currentSelection].locationTarget.position, moveDuration));
        }
        else
        {
            locationIcon.position = mapButtons[currentSelection].locationTarget.position;
        }
    }

    private IEnumerator MoveToPosition(RectTransform transform, Vector3 targetPosition, float duration)
    {
        Vector3 startPosition = transform.position;
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;
            t = t * t * (3f - 2f * t);
            transform.position = Vector3.Lerp(startPosition, targetPosition, t);
            yield return null;
        }

        transform.position = targetPosition;
        moveCoroutine = null;
    }

    public void SetSelected(int index)
    {
        if (index >= 0 && index < totalButtons)
        {
            NavigateTo(index);
        }
    }
}