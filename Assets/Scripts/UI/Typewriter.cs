using System.Collections;
using UnityEngine;
using TMPro;

public class Typewriter : MonoBehaviour
{
    public TMP_Text defaultTarget;   // 默认目标（Description 用）
    public float typingSpeed = 0.03f;

    private TMP_Text currentTarget;
    private Coroutine typingCoroutine;

    void Awake()
    {
        currentTarget = defaultTarget;
    }

    // 切换播放目标
    public void SetTarget(TMP_Text newTarget)
    {
        currentTarget = newTarget;
    }

    public void Play(string content)
    {
        if (currentTarget == null)
        {
            Debug.LogError("Typewriter: currentTarget is null");
            return;
        }

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(TypeRoutine(content));
    }

    IEnumerator TypeRoutine(string content)
    {
        currentTarget.text = "";

        foreach (char c in content)
        {
            currentTarget.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }
    }

    public void Stop()
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);
    }
}
