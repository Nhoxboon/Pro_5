using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class AudioManager : NhoxSingleton<AudioManager>
{
    [Header("BGM Settings")]
    [SerializeField] protected bool playBgm;
    [SerializeField] protected AudioSource bgmSource;
    [SerializeField] protected AudioClip[] bgmClips;
    protected int bgmIndex;

    [Header("UI SFX Settings")]
    [SerializeField] protected AudioSource uiSfxSource;
    [SerializeField] protected SerializableDictionary<UISfx, AudioClip> uiSfxClips;

    protected override void Start()
    {
        base.Start();
        PlayBGM(3);
    }

    protected void Update()
    {
        if (!playBgm && bgmSource.isPlaying)
            StopAllBGM();
        if (playBgm && bgmSource.clip != bgmClips[bgmIndex] && !bgmSource.isPlaying)
            PlayRandomBGM();
    }

    public void PlaySFX(AudioSource sfx, bool randomPitch = false, float minPitch = 0.85f, float maxPitch = 1.1f)
    {
        if (sfx.isPlaying) sfx.Stop();

        sfx.pitch = randomPitch ? Random.Range(minPitch, maxPitch) : 1f;
        sfx.Play();
    }

    public void PlayUISfx(UISfx sfx, bool randomPitch = false)
    {
        if (!uiSfxClips.TryGetValue(sfx, out AudioClip clip)) return;
        uiSfxSource.clip = clip;
        PlaySFX(uiSfxSource, randomPitch);
    }

    public void PlayBGM(int index)
    {
        if (bgmIndex == index && bgmSource.isPlaying) return;
        bgmIndex = index;
        bgmSource.clip = bgmClips[index];
        bgmSource.Play();
    }

    public void StopAllBGM() => bgmSource.Stop();

    public void PlayRandomBGM()
    {
        StopAllBGM();
        int randomIndex = Random.Range(0, bgmClips.Length);
        PlayBGM(randomIndex);
    }

    public void SFXWithDelayAndFade(AudioSource sfx, bool play, float targetVolume, float delay = 0, float fadeDuration = 1)
        => StartCoroutine(SFXDelayAndFadeCoroutine(sfx, play, targetVolume, delay, fadeDuration));

    protected IEnumerator SFXDelayAndFadeCoroutine(AudioSource sfx, bool play, float targetVolume, float delay = 0, float fadeDuration = 1)
    {
        yield return new WaitForSeconds(delay);

        float startVolume = play ? 0 : sfx.volume;
        float endVolume = play ? targetVolume : 0;
        float elapsedTime = 0f;

        if(play)
        {
            sfx.volume = 0;
            sfx.Play();
        }

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            sfx.volume = Mathf.Lerp(startVolume, endVolume, elapsedTime / fadeDuration);
            yield return null;
        }
        sfx.volume = endVolume;

        if (!play)
            sfx.Stop();
    }
}