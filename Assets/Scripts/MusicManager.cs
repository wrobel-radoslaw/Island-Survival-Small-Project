using UnityEngine;
using System.Collections.Generic;
using System.ComponentModel;
using System.Collections;

public class MusicManager : MonoBehaviour
{
    [Header("Music options")]
    // Muzyka do tła
    [SerializeField] public List<AudioClip> daySongs;
    [SerializeField] public List<AudioClip> nightSongs; 
    private int lastSongIndex = -1;
    private int lastDaySongIndex = -1;

    // Ustawienia dźwięku
    [SerializeField] private float soundRegulation = 0.3f;
    [SerializeField] private float fadeInOutTime = 5f;
    [SerializeField] private float timeBetweenSoundtrack = 10f;

    // Element odtwarzający muzykę
    [SerializeField] private AudioSource audioSource;
    private Coroutine musicCoroutine;
    private Coroutine transitionCoroutine;

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    // Sterowanie muzyką w tle i opóźnieniami
    public void PlayMusicPlayList(List<AudioClip> playlist)
    {
        if (transitionCoroutine != null) StopCoroutine(transitionCoroutine);
        transitionCoroutine = StartCoroutine(TransitionToPlaylist(playlist));

    }

    IEnumerator TransitionToPlaylist(List<AudioClip> newPlaylist)
    {
        // Zatrzymanie kolejnej piosenki do odtwarzania po skończeniu obecnej
        if (musicCoroutine != null) StopCoroutine(musicCoroutine);

        lastSongIndex = -1;

        // Płynne wyciszanie obecnie grającej piosenki
        if (audioSource.isPlaying)
        {
            float startVolume = audioSource.volume;
            float timer = 0;

            // Pętla działa, dopóki nie wybije wartość fadeInOutTime
            while (timer < fadeInOutTime)
            {
                timer += Time.deltaTime;
                audioSource.volume = Mathf.Lerp(startVolume, 0, timer/fadeInOutTime);
                yield return null;
            }

            audioSource.Stop();
            audioSource.volume = 0;
        }
        musicCoroutine = StartCoroutine(PlayMusicCoroutine(newPlaylist));
    }

    IEnumerator PlayMusicCoroutine(List<AudioClip> playlist)
    {
        if (playlist.Count == 0) yield break;
        
        while(true)
        {
            int songIndex;
            bool isDayPlaylist = (playlist == daySongs);

            // Zabezpieczenie: jeśli jest więcej niż 1 piosenka, losuj aż trafisz inną
            if (playlist.Count > 1)
            {
                do
                {
                    songIndex = Random.Range(0, playlist.Count);
                } 
                while (isDayPlaylist ? (songIndex == lastDaySongIndex) : (songIndex == lastSongIndex));
            }
            else
            {
                songIndex = 0;
            }
            lastSongIndex = songIndex; // Zapamiętujemy wybór

            if (isDayPlaylist)
            {
                lastDaySongIndex = songIndex;
            }
            
            audioSource.clip = playlist[songIndex];
            audioSource.volume = 0;
            audioSource.Play();

            // Music Fade In
            float fadeInTimer = 0;
            while (fadeInTimer < fadeInOutTime)
            { 
                fadeInTimer += Time.deltaTime;
                audioSource.volume = Mathf.Lerp(0f, soundRegulation, fadeInTimer / fadeInOutTime);
                yield return null;
            }
            audioSource.volume = soundRegulation;
            float WaitTime = audioSource.clip.length - (2 * fadeInOutTime);
            yield return new WaitForSeconds(WaitTime);

            // Music Fade Out
            float fadeOutTimer = 0;
            while (fadeOutTimer < fadeInOutTime)
            {
                fadeOutTimer += Time.deltaTime;
                audioSource.volume = Mathf.Lerp(soundRegulation, 0, fadeOutTimer / fadeInOutTime);
                yield return null;
            }

            audioSource.Stop();
            yield return new WaitForSeconds(timeBetweenSoundtrack);
        }
    }
}