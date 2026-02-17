using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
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
    [SerializeField] public int currentPlayerLocation = 0; // 玩家真实位置（保存值）
    public float moveDuration = 0.5f;

    [Header("Scene Mapping (index -> scene name)")]
    public List<string> sceneNames = new List<string>();

    private bool isLoadingScene = false; // 防止重复触发加载

    private int currentSelection = 0; // 当前导航位置（临时值）
    private int totalButtons;
    private Coroutine moveCoroutine;

    void Start()
    {
        totalButtons = mapButtons.Count;

        // 初始化：显示玩家真实位置
        if (totalButtons > 0)
        {
            // 导航位置初始化为玩家真实位置
            currentSelection = currentPlayerLocation;
            UpdateUIStates(false); // 初始化不需要动画
        }

        // 为每个按钮添加点击事件
        for (int i = 0; i < totalButtons; i++)
        {
            int index = i;
            mapButtons[i].button.onClick.AddListener(() => OnButtonClicked(index));
        }
    }

    void OnEnable()
    {
        // 每次重新打开页面时，重置到玩家真实位置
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

    // 导航到指定位置（预览）
    private void NavigateTo(int selectionIndex)
    {
        currentSelection = selectionIndex;
        UpdateUIStates(true); // 导航时有动画
    }

    // 更新UI状态
    private void UpdateUIStates(bool withAnimation)
    {
        // 更新按钮高亮和文字颜色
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

        // 更新Location位置（同时移动）
        UpdateLocationPosition(withAnimation);
    }

    // 按钮点击或确认选择
    private void OnButtonClicked(int index)
    {
        if (isLoadingScene) return;

        // 如果点击的是当前真实位置 -> 什么都不做（按你的要求）
        if (index == currentPlayerLocation)
        {
            Debug.Log($"已经在当前位置（index={index}），不执行场景切换。");
            return;
        }

        // 如果配置了对应场景名，则准备切换场景
        if (sceneNames != null && index >= 0 && index < sceneNames.Count && !string.IsNullOrEmpty(sceneNames[index]))
        {
            string targetScene = sceneNames[index];
            Debug.Log($"准备切换场景：index={index} -> {targetScene}");

            // 立即更新玩家真实位置（这样 currentPlayerLocation 会跟随变化）
            ChangePlayerLocation(index);
            // 可选：立即保存
            PlayerPrefs.SetInt("PlayerLocation", currentPlayerLocation);
            PlayerPrefs.Save();

            // 再进行异步加载
            StartCoroutine(LoadSceneAsyncRoutine(targetScene));
        }
        else
        {
            Debug.LogWarning($"sceneNames 未配置或索引越界 (index={index})，仅更新玩家位置。");
            ChangePlayerLocation(index);
        }
    }


    private IEnumerator LoadSceneAsyncRoutine(string sceneName)
    {
        if (isLoadingScene) yield break;
        isLoadingScene = true;

        // 可选：显示一个 loading UI（如果你有的话）
        // if (loadingPanel != null) loadingPanel.SetActive(true);

        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        // 默认不允许自动切换 active，如果你需要可以 op.allowSceneActivation = true 控制
        while (!op.isDone)
        {
            // 可选：更新进度 UI
            // if (loadingSlider != null) loadingSlider.value = op.progress;
            yield return null;
        }

        // 切换完成后（如果要在切换场景前保存位置可以在这里保存）
        // PlayerPrefs.SetInt("PlayerLocation", currentPlayerLocation);
        isLoadingScene = false;
    }

    // 改变玩家真实位置
    private void ChangePlayerLocation(int newLocation)
    {
        currentPlayerLocation = newLocation;
        currentSelection = newLocation; // 同步导航位置

        Debug.Log("玩家移动到: " + mapButtons[newLocation].button.name);

        // 这里可以添加场景切换逻辑
        // SceneManager.LoadScene(...);

        // 可以在这里保存玩家位置
        // PlayerPrefs.SetInt("PlayerLocation", currentPlayerLocation);
    }

    // 进入地点
    private void EnterLocation(int locationIndex)
    {
        // 执行进入该地点的逻辑
        // 例如：打开商店界面、触发事件等
    }

    // 从外部设置玩家位置（游戏逻辑调用）
    public void SetPlayerLocation(int locationIndex)
    {
        if (locationIndex >= 0 && locationIndex < totalButtons)
        {
            currentPlayerLocation = locationIndex;
            currentSelection = locationIndex;
            UpdateUIStates(false);
        }
    }

    // 获取当前玩家真实位置
    public int GetPlayerLocation()
    {
        return currentPlayerLocation;
    }

    // 更新Location位置
    private void UpdateLocationPosition(bool withAnimation)
    {
        if (locationIcon == null || mapButtons[currentSelection].locationTarget == null)
            return;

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

    // 平移动画协程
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

    // 供鼠标悬停使用
    public void SetSelected(int index)
    {
        if (index >= 0 && index < totalButtons)
        {
            NavigateTo(index);
        }
    }
}