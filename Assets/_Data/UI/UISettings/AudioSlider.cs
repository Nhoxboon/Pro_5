using UnityEngine;
using UnityEngine.Audio;

public abstract class AudioSlider : BaseSlider
{
    [SerializeField] protected AudioMixer audioMixer;
    [SerializeField] protected float sliderMultiplier = 25f;

    public abstract void LoadValue();
}
