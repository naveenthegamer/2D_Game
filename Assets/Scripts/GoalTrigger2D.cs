using UnityEngine;

public class GoalTrigger2D : MonoBehaviour
{
    public int winningPlayer = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("GOAL TOUCHED BY: " + other.gameObject.name);

        if (other.GetComponent<Ball2D>() != null && GoalAndWinManager.Instance != null)
        {
            GoalAndWinManager.Instance.OnPlayerWin(winningPlayer);
        }
    }
}