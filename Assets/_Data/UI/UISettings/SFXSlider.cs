using UnityEngine;
using UnityEngine.Audio;

public class SFXSlider : AudioSlider
{
    [SerializeField] protected string sfxParameter = "sfxVolume";

    public override void SliderValue(float value)
    {
        base.SliderValue(value);
        float newValue = Mathf.Log10(value) * sliderMultiplier;
        audioMixer.SetFloat(sfxParameter, newValue);
    }

    public override void LoadValue()
    {
        slider.value = PlayerPrefs.GetFloat(sfxParameter, 0.7f);
    }

    public void SaveSFXSetting() => PlayerPrefs.SetFloat(sfxParameter, slider.value);
}
