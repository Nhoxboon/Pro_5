using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class OnEnableSFX : NhoxBehaviour
{
    [SerializeField] protected AudioSource sfx;
    [SerializeField] protected float volume = 0.3f;
    [SerializeField] protected float minPitch = 0.85f;
    [SerializeField] protected float maxPitch = 1.1f;

    protected void OnEnable()
    {
        PlaySFX();
    }

    protected override void LoadComponents()
    {
        base.LoadComponents();
        LoadAudioSource();
    }

    protected void LoadAudioSource()
    {
        if(sfx != null) return;
        sfx = GetComponentInChildren<AudioSource>();
        Debug.Log(transform.name + " LoadAudioSource", gameObject);
    }

    protected void PlaySFX()
    {
        if (sfx == null) return;
        sfx.volume = volume;
        sfx.pitch = Random.Range(minPitch, maxPitch);
        sfx.Play();
    }
}
