using UnityEngine;
using UnityEngine.UI;

public class SoundSettings : MonoBehaviour
{
    public AudioSource musicSource;
    public AudioSource sfxSource;
    public GameObject panel;
    public Button openButton;
    public Button musicButton;
    public Button sfxButton;
    public Text musicText;
    public Text sfxText;
    public Slider musicSlider;
    public Slider sfxSlider;

    private Color onColor = new Color(0.25f, 0.64f, 0.36f);
    private Color offColor = new Color(0.85f, 0.27f, 0.23f);

    private bool musicOn = true;
    private bool sfxOn = true;

    private void Awake()
    {
        musicOn = PlayerPrefs.GetInt("MusicOn", 1) == 1;
        sfxOn = PlayerPrefs.GetInt("SfxOn", 1) == 1;
        musicSlider.value = PlayerPrefs.GetFloat("MusicVolume", 0.5f);
        sfxSlider.value = PlayerPrefs.GetFloat("SfxVolume", 1f);

        openButton.onClick.AddListener(TogglePanel);
        musicButton.onClick.AddListener(ToggleMusic);
        sfxButton.onClick.AddListener(ToggleSfx);
        musicSlider.onValueChanged.AddListener(value => Apply());
        sfxSlider.onValueChanged.AddListener(value => Apply());

        panel.SetActive(false);
        Apply();
    }

    private void Start()
    {
        if (musicSource.clip == null)
        {
            musicSource.clip = Resources.Load<AudioClip>("Winter/Musik");
        }

        if (musicSource.clip != null && !musicSource.isPlaying)
        {
            musicSource.Play();
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePanel();
        }
    }

    public bool IsOverOpenButton()
    {
        return RectTransformUtility.RectangleContainsScreenPoint((RectTransform)openButton.transform, Input.mousePosition, Camera.main);
    }

    public bool IsOpen()
    {
        return panel.activeSelf;
    }

    public float SfxVolume()
    {
        if (sfxOn)
        {
            return sfxSlider.value;
        }

        return 0f;
    }

    private void TogglePanel()
    {
        panel.SetActive(!panel.activeSelf);

        if (panel.activeSelf)
        {
            Time.timeScale = 0f;
        }
        else
        {
            Time.timeScale = 1f;
            PlayerPrefs.Save();
        }
    }

    private void ToggleMusic()
    {
        musicOn = !musicOn;
        Apply();
    }

    private void ToggleSfx()
    {
        sfxOn = !sfxOn;
        Apply();
    }

    private void Apply()
    {
        musicSource.volume = musicSlider.value;
        musicSource.mute = !musicOn;
        sfxSource.volume = sfxSlider.value;
        sfxSource.mute = !sfxOn;

        musicButton.image.color = musicOn ? onColor : offColor;
        sfxButton.image.color = sfxOn ? onColor : offColor;
        musicText.text = musicOn ? "On" : "Off";
        sfxText.text = sfxOn ? "On" : "Off";

        PlayerPrefs.SetInt("MusicOn", musicOn ? 1 : 0);
        PlayerPrefs.SetInt("SfxOn", sfxOn ? 1 : 0);
        PlayerPrefs.SetFloat("MusicVolume", musicSlider.value);
        PlayerPrefs.SetFloat("SfxVolume", sfxSlider.value);
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}
