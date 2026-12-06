using System.Collections;
using UnityEngine;

public class Target : MonoBehaviour
{
    public GameManager gameManager;

    public int points = 10;
    public float speed = 100f;
    public AudioClip hitSound;
    public bool isPowerUp = false;

    private bool alreadyHit = false;
    private Vector2 direction;

    private void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        direction = Random.insideUnitCircle.normalized;
        Destroy(gameObject, 2f);
    }

    private void Update()
    {
        Vector2 position = transform.localPosition;
        position += direction * speed * Time.deltaTime;

        if (position.x < -365f || position.x > 365f)
        {
            direction.x = -direction.x;
        }

        if (position.y < -202f || position.y > 202f)
        {
            direction.y = -direction.y;
        }

        position.x = Mathf.Clamp(position.x, -365f, 365f);
        position.y = Mathf.Clamp(position.y, -202f, 202f);

        transform.localPosition = position;
    }

    public void Setup(TargetType type)
    {
        points = type.points;
        hitSound = type.hitSound;
        isPowerUp = type.isPowerUp;
        GetComponent<SpriteRenderer>().sprite = type.sprite;
    }

    private void OnMouseDown()
    {
        if (alreadyHit || !gameManager.gameRunning || gameManager.soundSettings.IsOpen())
        {
            return;
        }
        alreadyHit = true;

        gameManager.AddScore(points);
        gameManager.RegisterHit();

        if (isPowerUp)
        {
            gameManager.StartPowerUp();
        }

        AudioSource.PlayClipAtPoint(hitSound, Camera.main.transform.position, gameManager.soundSettings.SfxVolume());
        StartCoroutine(HitAnimation());
    }

    private IEnumerator HitAnimation()
    {
        GetComponent<Collider2D>().enabled = false;
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        Vector3 startScale = transform.localScale;
        float time = 0f;

        while (time < 0.2f)
        {
            time += Time.deltaTime;
            transform.localScale = startScale * (1f + time * 2f);
            spriteRenderer.color = new Color(1f, 1f, 1f, 1f - time / 0.2f);
            yield return null;
        }

        Destroy(gameObject);
    }
}
