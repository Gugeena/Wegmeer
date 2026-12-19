using UnityEngine;
using UnityEngine.Audio;

[System.Serializable]
public class FootstepSoundManager 
{
    [SerializeField] private AudioSource aSource;

    public void pauseStep()
    {
        aSource.mute = true;
    }

    public void resumeStep()
    {
        aSource.mute = false;
    }
}

public class AudioManager : MonoBehaviour 
{
    public static AudioManager instance;
    [SerializeField] private AudioSource source;
    public AudioMixerGroup sfx, music;

    [SerializeField] private FootstepSoundManager footstepSoundManager;

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }
    public AudioSource playAudio(AudioClip a, float volume, float pitch, Transform pos, AudioMixerGroup channel)
    {
        if (a == null) return null;

        AudioSource audioSource = Instantiate(source, pos.position, Quaternion.identity);
        audioSource.clip = a;
        audioSource.volume = volume;
        audioSource.pitch = pitch;
        audioSource.outputAudioMixerGroup = channel;
        audioSource.Play();
        float len = audioSource.clip.length;
        Destroy(audioSource.gameObject, len);
        return audioSource;
    }
    public AudioSource playRandomAudio(AudioClip[] a, float volume, float pitch, Transform pos, AudioMixerGroup channel)
    {
        if (a == null) return null;

        AudioSource audioSource = Instantiate(source, pos.position, Quaternion.identity);
        audioSource.clip = a[Random.Range(0, a.Length)];
        audioSource.volume = volume;
        audioSource.pitch = pitch;
        audioSource.outputAudioMixerGroup = channel;
        audioSource.Play();
        float len = audioSource.clip.length;
        Destroy(audioSource.gameObject, len);
        return audioSource;
    }

    public void footStepOn()
    {
        footstepSoundManager.resumeStep();
        print("walk");
    }

    public void footStepOff()
    {
        footstepSoundManager.pauseStep();

        print("stop");
    }
}
