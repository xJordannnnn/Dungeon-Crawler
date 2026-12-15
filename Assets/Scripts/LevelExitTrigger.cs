using UnityEngine;

public class LevelExitTrigger : MonoBehaviour
{
    public BossExitDoor bossExitDoor;
    public LevelCompleteUI levelCompleteUI;

    private bool levelCompleted = false;

    //Detects when the player leaves the boss room
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
        {
            return;
        }

        //Prevents completetion before the boss is defeated or triffer the completetion UI multiple times
        if (!bossExitDoor.IsUnlocked || levelCompleted)
        {
            return;
        }

        levelCompleted = true;

        levelCompleteUI.ShowLevelComplete();
    }
}