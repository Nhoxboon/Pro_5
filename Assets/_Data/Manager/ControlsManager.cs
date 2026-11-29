using UnityEngine;

public class ControlsManager : NhoxSingleton<ControlsManager>
{
    public PlayerControls Controls { get; private set; }

    protected override void Awake()
    {
        base.Awake();
        Controls = new PlayerControls();
    }

    protected override void Start()
    {
        base.Start();
        if (GameManager.Instance.quickStart)
            SwitchToCharacterControls();
        else
            SwitchToUIControls();
    }

    public void SwitchToCharacterControls()
    {
        Controls.Player.Enable();
        Controls.UI.Disable();
        Controls.Car.Disable();
        PlayerCtrl.Instance?.PlayerInput.SetControlsEnabled(true);
        UIManager.Instance?.UIInGame.SwitchToPlayerUI();
        Cursor.visible = false;
    }

    public void SwitchToUIControls()
    {
        Controls.UI.Enable();
        Controls.Player.Disable();
        Controls.Car.Disable();
        Cursor.visible = true;
        PlayerCtrl.Instance?.PlayerInput.SetControlsEnabled(false);
    }

    public void SwitchToCarControls()
    {
        Controls.Car.Enable();
        Controls.UI.Disable();
        Controls.Player.Disable();
        PlayerCtrl.Instance?.PlayerInput.SetControlsEnabled(false);
        UIManager.Instance?.UIInGame.SwitchToCarUI();
        Cursor.visible = false;
    }
}