using UnityEngine;
using System.Collections;

// 延迟触发的往返电梯平台，兼容 CharacterController，通过计算平台位移差带动玩家移动
public class StepPlatform : MonoBehaviour
{
    public float targetY = 6f;
    public float bufferTime = 0.5f;
    public float moveSpeed = 3f;

    float initialY;    // 平台初始高度

    bool isMoving = false;    // 当前是否正在移动
    bool isLocked = false;    // 本次停留是否已经触发过（防止重复触发）

    CharacterController playerController;    // 当前站在平台上的玩家控制器
    Vector3 lastPlatformPosition;    // 上一帧平台位置（用于计算位移差）

    void Start()
    {
        initialY = transform.position.y;
        lastPlatformPosition = transform.position;
    }

    //每帧执行：将平台位移应用到玩家身上，记录当前帧位置
    void Update()
    {
        ApplyPlatformMotionToPlayer();
        lastPlatformPosition = transform.position;
    }

    // 当玩家进入触发区时：若未锁定且未移动，则启动延迟触发协程
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (isLocked || isMoving) return;

        playerController = other.GetComponent<CharacterController>();
        StartCoroutine(ActivateAfterDelay());
    }

    // 当玩家离开触发区：清除玩家引用，解锁触发状态
    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerController = null;
        // 只有离开后才允许再次触发
        isLocked = false;
    }

    // 延迟触发逻辑：锁定本次停留 -> 等待 bufferTime -> 执行平台移动
    IEnumerator ActivateAfterDelay()
    {
        isLocked = true;   // 锁住本次停留

        yield return new WaitForSeconds(bufferTime);

        yield return StartCoroutine(MovePlatform());
    }

    // 平台移动：判断当前高度, 在 initialY 和 targetY 之间切换, 使用 Lerp 平滑移动
    IEnumerator MovePlatform()
    {
        isMoving = true;

        float currentY = transform.position.y;

        // 判断移动方向（绝对高度判断）
        float destinationY = Mathf.Approximately(currentY, initialY)
            ? targetY
            : initialY;

        Vector3 startPos = transform.position;
        Vector3 endPos = new Vector3(startPos.x, destinationY, startPos.z);

        // 移动持续时间（由速度决定）
        float duration = 1f / moveSpeed;
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;

            float t = time / duration;

            // 插值移动
            transform.position = Vector3.Lerp(startPos, endPos, t);

            yield return null;
        }

        // 确保最终精确到目标点
        transform.position = endPos;

        isMoving = false;
    }

    // 通过计算平台“本帧位移差”带动 CharacterController
    // 原理：delta = 当前帧位置 - 上一帧位置
    //      playerController.Move(delta) 
    // 这样玩家会被平台“带着移动”
    void ApplyPlatformMotionToPlayer()
    {
        if (playerController == null) return;

        Vector3 delta = transform.position - lastPlatformPosition;

        playerController.Move(delta);
    }
}

/* 平台在下降后角色未动但是平台又重新触发上升的原因：
 * 平台移动导致 Trigger 边界变化，CharacterController 的接触检测在边缘帧中短暂失去重叠，从而产生虚假的 Exit / Enter 事件。
 * CharacterController：不参与物理模拟，每帧调用 Move()
 * 
 * 因此在下降时：Trigger 位置改变 -> CharacterController 重新计算接触 -> Unity 触发新的 OnTriggerEnter
 * -> 缓冲 0.5 秒 -> 再次触发上升
 * 
 * 解决方法：将平台的trigger高度提高以覆盖住整个player的高度，以此保证移动流程不会误触
 */