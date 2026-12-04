using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject target;
    public GameObject parentOfTargets;
    public Text scoreText;
    public Text timeText;
    public SoundSettings soundSettings;

    public float roundTime = 60f;
    public float powerUpDuration = 5f;

    public TargetType[] targetTypes =
    {
        new TargetType("Schneemann", 10),
        new TargetType("Geschenk", 20),
        new TargetType("Eisblock", -10),
        new TargetType("Stern", 0, true)
    };

    public bool gameRunning = false;

    private int score = 0;
    private float timeLeft = 0f;
    private float powerUpLeft = 0f;

    private void Start()
    {
        foreach (TargetType type in targetTypes)
        {
            type.sprite = Resources.Load<Sprite>("Winter/" + type.name);
            type.hitSound = Resources.Load<AudioClip>("Winter/" + type.name + "Treffer");
        }

        StartRound();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && !soundSettings.IsOpen())
        {
            gameObject.GetComponent<AudioSource>().Play();
        }

        if (gameRunning)
        {
            timeLeft -= Time.deltaTime;
            powerUpLeft -= Time.deltaTime;

            if (timeLeft <= 0f)
            {
                timeLeft = 0f;
                EndRound();
            }
            else
            {
                ShowScore();
            }
        }
        else if (Input.GetKeyDown(KeyCode.R))
        {
            StartRound();
        }
    }

    private void StartRound()
    {
        foreach (Target oldTarget in FindObjectsByType<Target>(FindObjectsSortMode.None))
        {
            Destroy(oldTarget.gameObject);
        }

        score = 0;
        timeLeft = roundTime;
        powerUpLeft = 0f;
        gameRunning = true;
        ShowScore();

        InvokeRepeating("Spawn", 1f, 1f);
    }

    private void EndRound()
    {
        gameRunning = false;
        CancelInvoke("Spawn");

        timeText.text = "";

        int highscore = PlayerPrefs.GetInt("Highscore", 0);

        if (score > highscore)
        {
            PlayerPrefs.SetInt("Highscore", score);
            PlayerPrefs.Save();
            scoreText.text = "Score: " + score + "\n<size=30>Dein neuer Highscore ist: " + score + "</size>";
        }
        else
        {
            int missing = highscore - score + 10;
            scoreText.text = "Score: " + score + "\n<size=30>Noch " + missing + " Punkte bis zu einem neuen Highscore</size>";
        }
    }

    private void ShowScore()
    {
        scoreText.text = "Score: " + score;
        timeText.text = "Time: " + Mathf.CeilToInt(timeLeft);

        if (powerUpLeft > 0f)
        {
            scoreText.text += "\n<size=30>Doppelte Punkte: " + Mathf.CeilToInt(powerUpLeft) + " s</size>";
        }
    }

    private void Spawn()
    {
        float randomX = Random.Range(-365f, 365f);
        float randomY = Random.Range(-202f, 202f);

        Vector2 random2DPosition = new Vector2(randomX, randomY);

        GameObject newTarget = Instantiate(target, parentOfTargets.transform);
        newTarget.transform.localPosition = random2DPosition;

        int roll = Random.Range(0, 100);
        TargetType type;

        if (roll < 55)
        {
            type = targetTypes[0];
        }
        else if (roll < 85)
        {
            type = targetTypes[2];
        }
        else if (roll < 95)
        {
            type = targetTypes[1];
        }
        else
        {
            type = targetTypes[3];
        }

        newTarget.GetComponent<Target>().Setup(type);
    }

    public void AddScore(int value)
    {
        if (!gameRunning)
        {
            return;
        }

        if (powerUpLeft > 0f && value > 0)
        {
            value *= 2;
        }

        score += value;
        ShowScore();
    }

    public void StartPowerUp()
    {
        if (!gameRunning)
        {
            return;
        }

        powerUpLeft = powerUpDuration;
        ShowScore();
    }
}
