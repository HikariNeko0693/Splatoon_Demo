using UnityEngine;

public class Level2Trigger : MonoBehaviour
{
    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) return;

        if (other.CompareTag("Player"))
        {
            triggered = true;

            Debug.Log("Level2 Completed");

            Level2Controller.NotifyLevelCompleted();
        }
    }
}
