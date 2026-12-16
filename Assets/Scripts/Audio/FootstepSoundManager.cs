using UnityEngine;

[RequireComponent (typeof(AudioSource))]
public class FootstepSoundManager : MonoBehaviour
{
    private AudioSource aSource;

    private void Awake()
    {
        aSource = GetComponent<AudioSource> ();
    }

    public void pauseStep()
    {
        aSource.mute = true;
    }

    public void resumeStep()
    {
        aSource.mute = false;
    }
}
