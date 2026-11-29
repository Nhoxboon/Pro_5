using System;
using UnityEngine;

public class PlayerAim : AimComponent
{
    [SerializeField] protected Camera mainCamera;

    [Header("Aim Settings")]
    [SerializeField] protected Transform aimPoint;
    public Transform AimPoint => aimPoint;
    [SerializeField] protected bool isAimingPrecisely;
    public bool IsAimingPrecisely => isAimingPrecisely;
    [SerializeField] protected float offsetChangeRate = 6f;
    protected float offsetY;

    [Header("Layer")]
    [SerializeField] protected LayerMask preciseAimLayer;
    [SerializeField] protected LayerMask regularAimLayer;
    protected RaycastHit lastKnownMouseHit;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        LoadMainCamera();
        LoadAimLayer();
        LoadAimPoint();
    }

    protected void LoadMainCamera()
    {
        if (mainCamera != null) return;
        mainCamera = Camera.main;
        Debug.Log(transform.name + " LoadMainCamera", gameObject);
    }

    protected void LoadAimLayer()
    {
        if (preciseAimLayer != 0) return;
        preciseAimLayer = LayerMask.GetMask("Default", "Ground", "Enemy", "Environment", "Enemy's Ability", "Enemy's Projectile");
        if (regularAimLayer != 0) return;
        regularAimLayer = LayerMask.GetMask("Ground", "Enemy", "Environment");
        Debug.Log(transform.name + " LoadAimLayer", gameObject);
    }

    protected void LoadAimPoint()
    {
        if (aimPoint != null) return;
        aimPoint = GameObject.Find("AimPoint").transform;
        Debug.Log(transform.name + " LoadAimPoint", gameObject);
    }

    public void EnablePreciseAiming(bool enable)
    {
        isAimingPrecisely = !isAimingPrecisely;
        Cursor.visible = false;
        aimCtrl.CamFollow.ChangeCameraDistanceWhenPrecise(enable);
    }

    public void UpdateAimPos()
    {
        aimPoint.position = GetMouseHitInfo().point;
        Vector3 newAimPos = isAimingPrecisely ? aimPoint.position : aimCtrl.transform.position;
        aimPoint.position = new Vector3(aimPoint.position.x, newAimPos.y + AdjustOffsetY(), aimPoint.position.z);
    }

    protected float AdjustOffsetY()
    {
        offsetY = isAimingPrecisely
            ? Mathf.Lerp(offsetY, 0, offsetChangeRate * Time.unscaledDeltaTime * 0.5f)
            : Mathf.Lerp(offsetY, 1f, offsetChangeRate * Time.unscaledDeltaTime);
        return offsetY;
    }

    public RaycastHit GetMouseHitInfo()
    {
        Ray ray = mainCamera.ScreenPointToRay(PlayerCtrl.Instance.PlayerInput.MouseInput);

        LayerMask aimLayer = isAimingPrecisely ? preciseAimLayer : regularAimLayer;

        if (!Physics.Raycast(ray, out var hitInfo, Mathf.Infinity, aimLayer))
            return lastKnownMouseHit;
        lastKnownMouseHit = hitInfo;
        return hitInfo;
    }

    public void SetAimPointRotationToForward() =>
        aimPoint.rotation = Quaternion.LookRotation(mainCamera.transform.forward);
}