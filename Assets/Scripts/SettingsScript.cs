using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class SettingsScript : MonoBehaviour
{
    public static SettingsScript Instance { get; private set; }
    public float musicVolume;
    public float soundVolume;
    public AudioSource[] audios;
    public AudioClip[] sfx;
    public TextMeshProUGUI[] texts;
    public Slider[] sliders;
    private void Awake()
    {
        Refresh(true);
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void Refresh(bool force)
    {
        if (GameObject.FindGameObjectWithTag("MusicVolume") != null && (texts[0] == null || force))
        {
            texts[0] = GameObject.FindGameObjectWithTag("MusicVolume").GetComponent<TextMeshProUGUI>();
            texts[1] = GameObject.FindGameObjectWithTag("SoundVolume").GetComponent<TextMeshProUGUI>();
        }
        if (GameObject.FindGameObjectWithTag("SoundVolume2") != null && (audios[0] == null || force))
        {
            audios[0] = GameObject.FindGameObjectWithTag("ShapeSpawner").GetComponent<AudioSource>();
            audios[1] = GameObject.FindGameObjectWithTag("SoundVolume2").GetComponent<AudioSource>();
        }
        if (GameObject.Find("Music Volume") != null && (sliders[0] == null || force))
        {
            sliders[0] = GameObject.Find("Music Volume").GetComponent<Slider>();
            sliders[1] = GameObject.Find("Sound Volume").GetComponent<Slider>();
            sliders[0].value = (int)(musicVolume * 100f);
            sliders[1].value = (int)(soundVolume * 100f);
        }
    }
    private void Update()
    {
        Refresh(false);
    }
    public void SetMusicVolume(float value)
    {
        if (musicVolume != (float)(value / 100f)) audios[1].PlayOneShot(sfx[(musicVolume < (float)(value / 100f)) ? 0 : 1]);
        musicVolume = value / 100f;
        audios[0].volume = value / 100f;
        texts[0].text = "Music Volume: " + Mathf.Round(value);
    }
    public void SetSoundVolume(float value)
    {
        if (soundVolume != (float)(value / 100f)) audios[1].PlayOneShot(sfx[(soundVolume < (float)(value / 100f)) ? 0 : 1]);
        soundVolume = value / 100f;
        audios[1].volume = value / 100f;
        texts[1].text = "Sound Volume: " + Mathf.Round(value);
    }
    public float GetVolume(int type)
    {
        return (type == 1) ? musicVolume : soundVolume;
    }

    // Function to load a new scene
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
