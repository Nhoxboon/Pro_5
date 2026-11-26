using UnityEngine;
using UnityEngine.Audio;

public class BGMSlider : AudioSlider
{
    [SerializeField] protected string bgmParameter = "backgroundVolume";

    public override void SliderValue(float value)
    {
        base.SliderValue(value);
        float newValue = Mathf.Log10(value) * sliderMultiplier;
        audioMixer.SetFloat(bgmParameter, newValue);
    }

    public override void LoadValue()
    {
        slider.value = PlayerPrefs.GetFloat(bgmParameter, 0.7f);
    }

    public void SaveBGMSetting() => PlayerPrefs.SetFloat(bgmParameter, slider.value);
}
