using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UISettings : NhoxBehaviour
{
    [SerializeField] protected SFXSlider sfxSlider;
    [SerializeField] protected BGMSlider bgmSlider;
    [SerializeField] protected FriendlyFireToggle friendlyFireToggle;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        LoadSFXSlider();
        LoadBGMSlider();
        LoadFriendlyFireToggle();
    }

    protected void OnDisable()
    {
        sfxSlider.SaveSFXSetting();
        bgmSlider.SaveBGMSetting();
        friendlyFireToggle.SaveFriendlyFireSetting();
    }

    protected void LoadBGMSlider()
    {
        if(bgmSlider != null) return;
        bgmSlider = GetComponentInChildren<BGMSlider>();
        Debug.Log(transform.name + ": Load BGMSlider Slider", gameObject);
    }

    protected void LoadSFXSlider()
    {
        if(sfxSlider != null) return;
        sfxSlider = GetComponentInChildren<SFXSlider>();
        Debug.Log(transform.name + ": Load SFX Slider", gameObject);
    }

    protected void LoadFriendlyFireToggle()
    {
        if(friendlyFireToggle != null) return;
        friendlyFireToggle = GetComponentInChildren<FriendlyFireToggle>();
        Debug.Log(transform.name + ": Load FriendlyFireToggle", gameObject);
    }

    public void LoadSettings()
    {
        sfxSlider.LoadValue();
        bgmSlider.LoadValue();
        friendlyFireToggle.LoadValue();
    }
}