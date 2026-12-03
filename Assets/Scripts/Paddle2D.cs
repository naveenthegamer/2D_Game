using UnityEngine;
using UnityEngine.InputSystem;

public class Paddle2D : MonoBehaviour
{
    public bool isPlayer1 = true;

    [Header("Movement Settings")]
    public float moveSpeed = 7.5f;
    public float limitY = 3.2f;

    [Header("Anti-Camp Ghost Collider")]
    public float maxIdleTime = 2.0f; // Collider turns off after 2s of standing still

    private float idleTimer = 0f;
    private bool isGhosted = false;

    private BoxCollider2D paddleCollider;
    private Renderer paddleRenderer;
    private Color originalColor;

    void Start()
    {
        paddleCollider = GetComponent<BoxCollider2D>();
        paddleRenderer = GetComponent<Renderer>();

        if (paddleRenderer != null)
        {
            originalColor = paddleRenderer.material.color;
        }
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        // Read input
        float move = 0f;
        if (isPlayer1)
        {
            if (Keyboard.current.wKey.isPressed) move += 1f;
            if (Keyboard.current.sKey.isPressed) move -= 1f;
        }
        else
        {
            if (Keyboard.current.upArrowKey.isPressed) move += 1f;
            if (Keyboard.current.downArrowKey.isPressed) move -= 1f;
        }

        // Did the player move?
        if (Mathf.Abs(move) > 0.01f)
        {
            idleTimer = 0f;

            // Turn collider back ON immediately when moving
            if (isGhosted)
            {
                SetGhostState(false);
            }

            Vector3 pos = transform.position;
            pos.y += move * moveSpeed * Time.deltaTime;
            pos.y = Mathf.Clamp(pos.y, -limitY, limitY);
            transform.position = pos;
        }
        else
        {
            // Standing still -> count up
            idleTimer += Time.deltaTime;

            if (!isGhosted && idleTimer >= maxIdleTime)
            {
                SetGhostState(true);
            }
        }
    }

    private void SetGhostState(bool ghost)
    {
        isGhosted = ghost;

        // Disable or enable the collider
        if (paddleCollider != null)
        {
            paddleCollider.enabled = !ghost;
        }

        // Visual feedback: fade/darken paddle when collider is off
        if (paddleRenderer != null)
        {
            Color c = originalColor;
            c.r *= ghost ? 0.3f : 1f;
            c.g *= ghost ? 0.3f : 1f;
            c.b *= ghost ? 0.3f : 1f;
            paddleRenderer.material.color = c;
        }
    }
}