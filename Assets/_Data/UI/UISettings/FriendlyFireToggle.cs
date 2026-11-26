using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class FriendlyFireToggle : NhoxBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
{
    [SerializeField] protected Toggle friendlyFireToggle;
    [SerializeField] protected TextMeshProUGUI toolTipTxt;

    protected void OnEnable()
    {
        friendlyFireToggle.onValueChanged.AddListener(OnFriendlyFireToggle);
    }

    protected void OnDisable()
    {
        friendlyFireToggle.onValueChanged.RemoveListener(OnFriendlyFireToggle);
    }

    protected override void LoadComponents()
    {
        base.LoadComponents();
        LoadFriendlyFireToggle();
    }

    protected void LoadFriendlyFireToggle()
    {
        if(friendlyFireToggle != null) return;
        friendlyFireToggle = GetComponentInChildren<Toggle>();
        Debug.Log(transform.name + ": Load Friendly Fire Toggle", gameObject);
    }

    public void OnFriendlyFireToggle(bool value)
    {
        GameManager.Instance.friendlyFire = value;
    }

    public void LoadValue()
    {
        int friendlyFireInt = PlayerPrefs.GetInt("FriendlyFire", 0);
        bool friendlyFire = friendlyFireInt == 1;
        friendlyFireToggle.isOn = friendlyFire;
    }

    public void SaveFriendlyFireSetting()
    {
        bool friendlyFire = GameManager.Instance.friendlyFire;
        int friendlyFireInt = friendlyFire ? 1 : 0;
        PlayerPrefs.SetInt("FriendlyFire", friendlyFireInt);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        toolTipTxt?.gameObject.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        toolTipTxt?.gameObject.SetActive(false);
    }

    public void OnPointerDown(PointerEventData eventData) => AudioManager.Instance.PlayUISfx(UISfx.PointerDown);
}
