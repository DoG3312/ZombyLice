using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public void PlaySaund(AudioClip audioClip, AudioSource audioSource , float valume, bool destroyed = false, float p1 = 0.85f, float p2 = 1.2f)
    {
        audioSource.pitch = Random.Range(p1, p2);
        if (destroyed)
        {
            AudioSource.PlayClipAtPoint(audioClip, transform.position, valume);
        }
        else
        {
            audioSource.PlayOneShot(audioClip, valume);
        }
        
    }

}
