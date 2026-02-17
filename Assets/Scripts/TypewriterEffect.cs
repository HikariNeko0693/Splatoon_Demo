using System.Collections;
using UnityEngine;
using TMPro;


/* TypewriterEffect.Play(tmpText, "要显示的字符串", 0.03f, thisMonoBehaviour);
   TypewriterEffect.Stop(tmpText); // 如果需要立即停止并显示完整文本 */

public static class TypewriterEffect
{
    // 内部保存每个 TMP 的协程，便于停止
    private static readonly System.Collections.Generic.Dictionary<TMP_Text, Coroutine> running =
        new System.Collections.Generic.Dictionary<TMP_Text, Coroutine>();

    // 启动逐字播放，charDelay = 每个字符的间隔（秒）
    public static void Play(TMP_Text target, string fullText, float charDelay = 0.03f, MonoBehaviour runner = null)
    {
        if (target == null) return;
        // 如果 runner 为 null，尝试使用 target.gameObject 的 MonoBehaviour（没有则需要传 runner）
        if (runner == null)
        {
            // 尝试从 target 的 GameObject 找到任意 MonoBehaviour（通常会有）
            runner = target.GetComponent<MonoBehaviour>();
            if (runner == null)
            {
                Debug.LogWarning("TypewriterEffect: 需要提供 runner（MonoBehaviour）以启动协程，或让 TMP_Text 所在对象含有 MonoBehaviour。");
                target.text = fullText;
                return;
            }
        }

        // 停掉之前的
        Stop(target);

        Coroutine c = runner.StartCoroutine(DoPlay(target, fullText, charDelay));
        running[target] = c;
    }

    // 立即停止（并将文本设置为完整文本）
    public static void Stop(TMP_Text target, bool showFull = true, string fullText = null)
    {
        if (target == null) return;
        if (running.TryGetValue(target, out var c) && c != null)
        {
            // 协程由某个 MonoBehaviour 启动，这里我们无法直接 StopCoroutine（因为没有 runner），
            // 但我们可以尝试通过 target.gameObject 上的组件停止：遍历 MonoBehaviours 并 StopCoroutine
            var monos = target.GetComponents<MonoBehaviour>();
            foreach (var m in monos)
            {
                if (m == null) continue;
                try { m.StopCoroutine(c); } catch { }
            }
            running.Remove(target);
        }

        if (showFull)
        {
            if (!string.IsNullOrEmpty(fullText))
                target.text = fullText;
            // else 保持现有文本（但通常 caller 会传 fullText）
        }
    }

    private static IEnumerator DoPlay(TMP_Text target, string fullText, float charDelay)
    {
        target.text = "";
        int len = fullText.Length;
        for (int i = 0; i < len; i++)
        {
            target.text += fullText[i];
            yield return new WaitForSeconds(charDelay);
        }
        // 播放完毕，从字典移除（safe）
        if (running.ContainsKey(target))
            running.Remove(target);
    }
}
