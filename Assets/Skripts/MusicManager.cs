using System.Collections;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    [SerializeField] private AudioClip FonMusic;
    private AudioSource audioSours;
    [SerializeField] SettingsData setingsData;
    private void Awake()
    {
        audioSours = GetComponent<AudioSource>();
    }
    private void Start()
    {
        Play(FonMusic,true);
        
    }
    
    AudioClip swethTo;

    public void Play(AudioClip music, bool interapt = false)
    {
        if (interapt == true)
        {
            volume = setingsData.musicValume;
            audioSours.volume = volume;
            audioSours.clip = music;
            audioSours.Play();
        }
        else
        {
        swethTo = music;
        StartCoroutine(SmothSwithMusic());
        }
    }
    float volume;
    [SerializeField] float timeToSweth;
    IEnumerator SmothSwithMusic()
    {
        volume = 1f;
        while (volume > 0f)
        {
            volume -= Time.deltaTime / timeToSweth;
            if(volume < 0f) { volume = 0f; }
            audioSours.volume = volume;
            yield return new WaitForEndOfFrame();
        }
        Play(swethTo, true);
    }
    public void UpdateVolume(float volume)
    {
        audioSours.volume = volume;
    }
}
