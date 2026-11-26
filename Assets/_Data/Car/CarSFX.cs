using System.Collections;
using UnityEngine;

public class CarSFX : NhoxBehaviour
{
    [SerializeField] protected CarController car;

    [SerializeField] protected AudioSource engineSFX;
    [SerializeField] protected AudioSource engineWork;
    [SerializeField] protected AudioClip engineStart;
    [SerializeField] protected AudioClip engineStop;

    protected float maxSpeed = 10f;

    public float minPitch = 0.75f;
    public float maxPitch = 1.5f;

    protected bool allowCarSFX;
    private Coroutine _startCoroutine;

    protected void Update()
    {
        UpdateEngineSound();
    }

    protected override void LoadComponents()
    {
        base.LoadComponents();
        LoadCar();
        LoadEngine();
        LoadEngineWork();
    }

    protected void LoadCar()
    {
        if (car != null) return;
        car = GetComponentInParent<CarController>();
        Debug.Log(transform.name + " LoadCar", gameObject);
    }

    protected void LoadEngine()
    {
        if (engineSFX != null) return;
        engineSFX = transform.Find("Engine").GetComponent<AudioSource>();
        Debug.Log(transform.name + " LoadEngine", gameObject);
    }

    protected void LoadEngineWork()
    {
        if (engineWork != null) return;
        engineWork = transform.Find("EngineWork").GetComponent<AudioSource>();
        Debug.Log(transform.name + " LoadEngineWork", gameObject);
    }

    public void ActiveCarSFX(bool active)
    {
        if (allowCarSFX == active) return;
        allowCarSFX = active;

        if (active)
        {
            if (_startCoroutine != null) StopCoroutine(_startCoroutine);
            _startCoroutine = StartCoroutine(PlayEngineStartThenLoop());
        }
        else
        {
            if (_startCoroutine != null)
            {
                StopCoroutine(_startCoroutine);
                _startCoroutine = null;
            }
            AudioManager.Instance.SFXWithDelayAndFade(engineWork, false, 0f, 0.25f);
            PlayAudioClip(engineStop, false, 0.25f);
        }
    }

    private IEnumerator PlayEngineStartThenLoop()
    {
        PlayAudioClip(engineStart, false, 0.33f);

        yield return new WaitUntil(() => !engineSFX.isPlaying);

        if (!allowCarSFX) yield break;

        AudioManager.Instance.SFXWithDelayAndFade(engineWork, true, .25f, 1f);

        _startCoroutine = null;
    }

    protected void PlayAudioClip(AudioClip clip, bool loop, float volume = 1f)
    {
        engineSFX.clip = clip;
        engineSFX.loop = loop;
        engineSFX.volume = volume;
        engineSFX.Play();
    }

    protected void UpdateEngineSound()
    {
        if (!allowCarSFX || !engineWork.isPlaying) return;
        float currentSpeed = car.speed;
        float pitch = Mathf.Lerp(minPitch, maxPitch, currentSpeed / maxSpeed);
        engineWork.pitch = pitch;
    }
}