using UnityEngine;

[RequireComponent (typeof(AudioSource))]
public class FootstepSoundManager1 : MonoBehaviour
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
