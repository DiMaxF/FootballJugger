using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class BallController : MonoBehaviour
{
    [SerializeField] private PlayerBall ball;
    [SerializeField] private float tapForce = 5f;  
    private Vector2 startPosition;

    [SerializeField] private float multiplierTime = 0.5f;
    [SerializeField] private float maxComboTime = 0.5f; 
    private float comboTimer = 0f;
    private int comboCount = 0;
    private bool canScoreCombo = false;

    [SerializeField] private GameObject comboCirclePrefab;
    [SerializeField] private GameObject comboFX;
    [SerializeField] private GameObject mistakeFX;
    private GameObject currentComboCircle;
    private SpriteRenderer circleRenderer;

    [SerializeField] private GameData gameData;
    [SerializeField] private GameManager gameManager;
    [Header("Audio")]
    [SerializeField] private AudioClip comboClip;
    [SerializeField] private AudioClip hitClip;

    private bool active = true;
    public void Enabled(bool value) => active = value;

    void Start()
    {
        startPosition = ball.transform.position;
        ApplyBall();
        ResetGame();
    }

    void Update()
    {
        if (!active || Camera.main.ScreenToWorldPoint(Input.mousePosition).y > DisplayManager.TopY - 1) return;
        if (Input.GetMouseButtonDown(0))
        {
            HandleTap();
        }

        UpdateComboSystem();
        if (currentComboCircle != null) currentComboCircle.transform.position = ball.transform.position;
        if (ball.transform.position.y <= DisplayManager.BottomY)
        {
            PlayerFall();
        }
    }

    void HandleTap()
    {
        Vector2 tapPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 ballPos = ball.transform.position;

        float verticalDirection = (tapPos.y < ballPos.y) ? 1f : -1f;
        float horizontalDirection = (tapPos.x < ballPos.x) ? 1f : -1f;
        ball.Rigidbody2D.AddTorque(horizontalDirection * -20);
        Vector2 force = new Vector2(tapForce * horizontalDirection, tapForce * verticalDirection);
        ball.Rigidbody2D.linearVelocity = force;
        


        if (canScoreCombo)
        {
            comboCount++;
            ComboSuccess();
            gameManager.AddScore(3);
            gameManager.ShowCombo(comboCount);
        }
        else
        {
            comboCount = 0;
            ComboFailed();
            gameManager.AddScore(1);
        }
        SpawnComboCircle();
        NativeShell.Vibrate();
    }

    private void ComboSuccess()
    {
        if (currentComboCircle == null || circleRenderer == null) return;
        var fx = Instantiate(comboFX, currentComboCircle.transform.position, Quaternion.identity);
        Destroy(fx, 1);
        circleRenderer.DOKill();
        circleRenderer.color = Color.white;
        circleRenderer.DOColor(Color.clear, 0.35f);

        currentComboCircle.transform.DOScale(Vector3.one * 2.5f, 0.5f).SetEase(Ease.OutExpo);
        AudioManager.PlayAudio(comboClip);
    }

    private void ComboFailed()
    {
        if (currentComboCircle == null || circleRenderer == null) return;
        var fx = Instantiate(mistakeFX, currentComboCircle.transform.position, Quaternion.identity);
        Destroy(fx, 1);
        circleRenderer.DOKill();
        circleRenderer.color = Color.red;
        circleRenderer.DOColor(Color.clear, 0.2f);
        currentComboCircle.transform.DOScale(Vector3.one * 2, 0.3f).SetEase(Ease.Flash);
        AudioManager.PlayAudio(hitClip);
    }

    void SpawnComboCircle()
    {
        if (currentComboCircle != null)
        {
            Destroy(currentComboCircle, 0.8f);
        }

        currentComboCircle = Instantiate(comboCirclePrefab, ball.transform.position, Quaternion.identity);
        circleRenderer = currentComboCircle.GetComponent<SpriteRenderer>();

        float initialScale = ball.transform.localScale.x * 2f;
        currentComboCircle.transform.localScale = new Vector2(initialScale, initialScale);

        float comboTime = Mathf.Min(CalculateComboTime(), maxComboTime); 
        currentComboCircle.transform.DOScale(ball.transform.localScale.x, comboTime).SetEase(Ease.InOutQuad);
        circleRenderer.DOColor(Color.white, comboTime).From(Color.clear);

        comboTimer = 0f;
    }

    void UpdateComboSystem()
    {
        comboTimer += Time.deltaTime;

        if (currentComboCircle != null)
        {
            float scaleDifference = Mathf.Abs(currentComboCircle.transform.localScale.x - ball.transform.localScale.x);
            canScoreCombo = scaleDifference < 0.1f && ball.Rigidbody2D.linearVelocity.y < 0 && comboTimer <= maxComboTime;
        }
        else
        {
            canScoreCombo = false;
        }
    }


    float CalculateComboTime()
    {
        float currentHeight = ball.transform.position.y - DisplayManager.BottomY;
        float g = Physics2D.gravity.y * ball.Rigidbody2D.gravityScale;
        float v0 = ball.Rigidbody2D.linearVelocity.y;

        float timeToPeak = v0 > 0 ? -v0 / g : 0;
        float peakHeight = v0 > 0 ? currentHeight + (v0 * v0) / (2 * -g) : currentHeight;
        float fallTimeFromPeak = Mathf.Sqrt(2 * peakHeight / -g);

        float totalFallTime = timeToPeak + fallTimeFromPeak;

        if (currentHeight < 2f)
        {
            return totalFallTime * 0.5f; 
        }

        return totalFallTime * multiplierTime; 
    }

    void ApplyBall()
    {
        var selectedBall = gameData.SelectedBall();
        ball.Rigidbody2D.mass = selectedBall.mass;
    }

    void ResetGame()
    {
        ball.transform.position = startPosition;
        ball.Rigidbody2D.linearVelocity = Vector2.zero;
        comboTimer = 0f;
        comboCount = 0;

        if (currentComboCircle != null)
        {
            Destroy(currentComboCircle);
        }
    }

    void PlayerFall()
    {
        ResetGame();
        gameManager.GameOver();
    }

    void OnDestroy()
    {
        if (currentComboCircle != null)
        {
            Destroy(currentComboCircle);
        }
    }
}
