using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class GoalAndWinManager : MonoBehaviour
{
    public static GoalAndWinManager Instance;

    public Ball2D ball;
    public GameObject startPanel;
    public GameObject p1WinPanel;
    public GameObject p2WinPanel;

    private bool canPressSpace = true;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (p1WinPanel != null) p1WinPanel.SetActive(false);
        if (p2WinPanel != null) p2WinPanel.SetActive(false);

        if (startPanel != null)
        {
            startPanel.SetActive(true);
            canPressSpace = true;
            if (ball != null) ball.gameObject.SetActive(false);
        }
        else
        {
            StartRound();
        }
    }

    void Update()
    {
        if (canPressSpace && Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            StartRound();
        }
    }

    public void StartRound()
    {
        canPressSpace = false;

        if (startPanel != null) startPanel.SetActive(false);
        if (p1WinPanel != null) p1WinPanel.SetActive(false);
        if (p2WinPanel != null) p2WinPanel.SetActive(false);

        if (ball != null)
        {
            ball.gameObject.SetActive(true);
            ball.LaunchBall();
        }
    }

    public void OnPlayerWin(int winnerNumber)
    {
        StartCoroutine(ShowWinAfterDelay(winnerNumber));
    }

    private IEnumerator ShowWinAfterDelay(int winnerNumber)
    {
        // Hide ball immediately when it hits the goal
        if (ball != null)
        {
            ball.StopBall();
            ball.gameObject.SetActive(false);
        }

        // Wait 1 second
        yield return new WaitForSeconds(1.0f);

        canPressSpace = true;

        if (winnerNumber == 1 && p1WinPanel != null)
            p1WinPanel.SetActive(true);
        else if (winnerNumber == 2 && p2WinPanel != null)
            p2WinPanel.SetActive(true);
    }
}