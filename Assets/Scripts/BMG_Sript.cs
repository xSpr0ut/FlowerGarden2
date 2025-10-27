using UnityEngine;

public class BMG_Sript : MonoBehaviour
{
    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.loop = true;
    }

    // Update is called once per frame
    void Update()
    {

        // play sound
        if (!audioSource.isPlaying)
        {
            audioSource.Play();
        }
        
    }
}
