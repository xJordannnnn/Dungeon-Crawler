using UnityEngine;

public class BossExitDoor : MonoBehaviour
{
    public bool IsUnlocked { get; private set; }

    public void UnlockDoor()
    {
        IsUnlocked = true;

        gameObject.SetActive(false);

        Debug.Log("Boss defeated, the exit door is unlocked");
    }
}