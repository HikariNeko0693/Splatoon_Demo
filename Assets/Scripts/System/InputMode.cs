using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputMode : MonoBehaviour
{
    public static bool IsGameplayActive => !GameState.IsInputLocked;
}
