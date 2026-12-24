using UnityEngine;
namespace GoldenLightning2
{
    

public class FrostingAudio : MonoBehaviour
{
    [SerializeField] private AudioClip Background;
    [SerializeField] private AudioClip Correct;
    [SerializeField] private AudioClip Incorrect;
    [SerializeField] private AudioClip Loser;
    [SerializeField] private AudioClip Winner;


    private AudioSource musicSource;
    private AudioSource sfxSource;

    void Start()
    {
        musicSource = Managers.AudioManager.CreateAudioSource();
        sfxSource = Managers.AudioManager.CreateAudioSource();

        if (musicSource != null)
            {
                musicSource.clip = Background;
                musicSource.loop = true;
                musicSource.volume = 0.4f;
                musicSource.spatialBlend = 0f;

                if (Background != null)
                {
                    musicSource.Play();
                }
            }
    }

    private void Player(AudioClip clip)
        {
            if (sfxSource != null && clip != null)
            {
                sfxSource.PlayOneShot(clip);
            }
        }
    public void PlayC()
        {
            Player(Correct);
        }
    public void PlayI()
        {
            Player(Incorrect);
        }
    public void PlayW()
        {
            Player(Winner);
        }
    public void PlayL()
        {
            Player(Loser);
        }
    public void StopMusic()
        {
            musicSource.Stop();
        }

}
}
