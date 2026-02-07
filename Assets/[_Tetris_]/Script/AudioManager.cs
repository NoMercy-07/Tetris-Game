using UnityEngine;

public enum SoundNames
{
    BackGround,
    Marathon,
    TimeRush,
    Classic,
    Win,
    Lose,
    LevelUp,
    PopUp,
    Click,
    Coin,
    BonusScore
}


public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Space]
    public AudioSource bgSource;
    public AudioSource sfxSource;
    [Space(20)]
    public Sound[] sounds;

    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        bgSource.mute = !GameManager.Instance.isMusicOn;
        sfxSource.mute = !GameManager.Instance.isSoundOn;

        Play(SoundNames.BackGround);
    }

    public void Play(SoundNames soundName)
    {
        Sound s = System.Array.Find(sounds, s => s.name == soundName);

        if (s == null)
        {
            Debug.LogWarning("Sound not found: " + soundName);
            return;
        }


        bool isBackground = soundName == SoundNames.BackGround ||
                            soundName == SoundNames.Marathon ||
                            soundName == SoundNames.TimeRush ||
                            soundName == SoundNames.Classic;

        if (isBackground)
        {
            if (bgSource.isPlaying)
                bgSource.Stop();

            bgSource.clip = s.clip;
            bgSource.volume = s.volume;
            bgSource.loop = true;
            bgSource.Play();
        }
        else
        {
            sfxSource.PlayOneShot(s.clip, s.volume);
        }
    }
}
