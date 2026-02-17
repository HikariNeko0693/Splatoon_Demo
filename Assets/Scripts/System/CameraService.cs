using System;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityTemplateProjects;

public class CameraService : MonoBehaviour
{
    public static CameraService Instance { get; private set; }
    public SimpleCameraController CurrentSimpleController { get; private set; }
    public ICameraControllable CurrentControllable { get; private set; }

    public event Action<SimpleCameraController> OnSimpleCameraAvailable;
    public event Action<ICameraControllable> OnControllableAvailable;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
            TryFindCameraInScene();
        }
        else Destroy(gameObject);
    }

    void OnDestroy() => SceneManager.sceneLoaded -= OnSceneLoaded;

    void OnSceneLoaded(Scene s, LoadSceneMode m) => TryFindCameraInScene();

    public void TryFindCameraInScene()
    {
        // 先找实现了 ICameraControllable 的任意组件
        var all = FindObjectsOfType<MonoBehaviour>();
        var controllable = all.OfType<ICameraControllable>().FirstOrDefault();
        if (controllable != null)
        {
            CurrentControllable = controllable;
            CurrentSimpleController = controllable as SimpleCameraController;
            Debug.Log("CameraService: Found ICameraControllable.");
            OnControllableAvailable?.Invoke(CurrentControllable);
            return;
        }

        // 回退：找 SimpleCameraController
        var simple = FindObjectOfType<SimpleCameraController>();
        if (simple != null)
        {
            CurrentSimpleController = simple;
            CurrentControllable = simple as ICameraControllable; // 可能为 null
            Debug.Log("CameraService: Found SimpleCameraController.");
            OnSimpleCameraAvailable?.Invoke(simple);
            if (CurrentControllable != null) OnControllableAvailable?.Invoke(CurrentControllable);
            return;
        }

        CurrentSimpleController = null;
        CurrentControllable = null;
        Debug.Log("CameraService: no camera found in scene.");
    }
}

