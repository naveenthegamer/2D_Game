using UnityEngine;

public class Ball2D : MonoBehaviour
{
    public float startSpeed = 8f;
    public float speedIncrease = 0.5f;
    public float maxSpeed = 22f;

    [Header("Middle Pivot Power Shot")]
    public float sweetSpotThreshold = 0.2f;
    public float powerShotMultiplier = 1.45f;
    public Color powerShotColor = new Color(1f, 1f, 1f);

    [Header("Glow & Color Settings")]
    public Color startColor = Color.white;
    public Color wallBounceColor = new Color(1f, 0.95f, 0.4f);
    public float glowIntensity = 2.5f;

    [Header("Hit Particles & Dynamic Trail")]
    public ParticleSystem hitSparks;
    public float minTrailTime = 0.08f;
    public float maxTrailTime = 0.35f;

    [Header("Hit Audio")]
    public AudioSource audioSource;
    public AudioClip hitSound;

    private Rigidbody2D rb;
    private Renderer ballRenderer;
    private TrailRenderer ballTrail;
    private float currentSpeed;
    private bool isPowerShot = false;
    private Color currentBaseColor;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        ballRenderer = GetComponent<Renderer>();
        ballTrail = GetComponent<TrailRenderer>();
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        SetBallColor(startColor);
    }

    void Update()
    {
        if (ballTrail != null && rb != null)
        {
            float speedRatio = Mathf.InverseLerp(startSpeed, maxSpeed * 1.25f, rb.linearVelocity.magnitude);
            ballTrail.time = Mathf.Lerp(minTrailTime, maxTrailTime, speedRatio);
        }
    }

    public void LaunchBall()
    {
        transform.position = Vector2.zero;
        currentSpeed = startSpeed;
        isPowerShot = false;
        SetBallColor(startColor);

        if (ballTrail != null)
        {
            ballTrail.time = minTrailTime;
            ballTrail.Clear();
        }

        float x = Random.value < 0.5f ? -1f : 1f;
        float y = Random.Range(-0.5f, 0.5f);

        rb.linearVelocity = new Vector2(x, y).normalized * currentSpeed;
    }

    public void StopBall()
    {
        transform.position = Vector2.zero;
        rb.linearVelocity = Vector2.zero;
        if (ballTrail != null) ballTrail.Clear();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        ContactPoint2D contact = collision.GetContact(0);

        // 1. Paddle Hit
        if (collision.gameObject.name.Contains("Player") || collision.gameObject.name.Contains("Palyer"))
        {
            float paddleY = collision.transform.position.y;
            float paddleHeight = collision.collider.bounds.size.y;
            float hitFactor = (transform.position.y - paddleY) / (paddleHeight * 0.5f);
            float xDir = transform.position.x < 0 ? 1f : -1f;

            if (Mathf.Abs(hitFactor) <= sweetSpotThreshold)
            {
                // POWER SHOT
                isPowerShot = true;
                currentSpeed = Mathf.Min(currentSpeed + speedIncrease, maxSpeed);
                float smashSpeed = Mathf.Min(currentSpeed * powerShotMultiplier, maxSpeed * 1.25f);

                Vector2 laserDir = new Vector2(xDir, hitFactor * 0.15f).normalized;
                rb.linearVelocity = laserDir * smashSpeed;

                SetBallColor(powerShotColor, glowIntensity * 1.8f);
                SpawnHitSparks(contact.point, 30);
                PlayHitSound(1.45f, 1.0f); // High-energy pitch & full volume on Power Shot!
            }
            else
            {
                // NORMAL EDGE HIT
                isPowerShot = false;
                if (collision.gameObject.TryGetComponent<Renderer>(out var paddleRend))
                {
                    SetBallColor(paddleRend.material.color, glowIntensity);
                }

                Vector2 newDir = new Vector2(xDir, hitFactor * 1.2f).normalized;
                currentSpeed = Mathf.Min(currentSpeed + speedIncrease, maxSpeed);
                rb.linearVelocity = newDir * currentSpeed;

                SpawnHitSparks(contact.point, 18);

                // Pitch rises from 0.9 to 1.3 as rally gets faster!
                float speedRatio = Mathf.InverseLerp(startSpeed, maxSpeed, currentSpeed);
                PlayHitSound(Mathf.Lerp(0.9f, 1.3f, speedRatio), 0.85f);
            }
            return;
        }

        // 2. Wall Hit
        if (!isPowerShot)
        {
            SetBallColor(wallBounceColor, glowIntensity);
        }

        SpawnHitSparks(contact.point, 12);
        PlayHitSound(0.75f, 0.55f); // Slightly lower & softer on wall bounce

        Vector2 vel = rb.linearVelocity.normalized;
        if (Mathf.Abs(vel.x) < 0.35f)
        {
            vel.x = vel.x >= 0 ? 0.35f : -0.35f;
            vel = vel.normalized;
        }

        float activeSpeed = isPowerShot ? rb.linearVelocity.magnitude : currentSpeed;
        rb.linearVelocity = vel * activeSpeed;
    }

    private void PlayHitSound(float pitch, float volume)
    {
        if (audioSource == null || hitSound == null) return;

        audioSource.pitch = pitch;
        audioSource.PlayOneShot(hitSound, volume);
    }

    private void SpawnHitSparks(Vector2 hitPos, int sparkCount)
    {
        if (hitSparks == null) return;

        hitSparks.transform.position = hitPos;
        var main = hitSparks.main;
        main.startColor = currentBaseColor * glowIntensity;
        hitSparks.Emit(sparkCount);
    }

    private void SetBallColor(Color baseCol, float intensity = -1f)
    {
        if (intensity < 0f) intensity = glowIntensity;
        currentBaseColor = baseCol;

        Color glowCol = baseCol * intensity;
        glowCol.a = 1f;

        if (ballRenderer != null)
        {
            ballRenderer.material.color = glowCol;
            ballRenderer.material.EnableKeyword("_EMISSION");
            ballRenderer.material.SetColor("_EmissionColor", glowCol);
        }

        if (ballTrail != null)
        {
            ballTrail.startColor = glowCol;
            Color endCol = baseCol;
            endCol.a = 0f;
            ballTrail.endColor = endCol;
        }
    }
}