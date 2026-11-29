using System;
using UnityEngine;

public class CarTrail : NhoxBehaviour
{
    [SerializeField] protected CarController car;
    [SerializeField] protected LayerMask whatIsGround;
    protected bool canEmitTrail = true;

    protected void FixedUpdate()
    {
        ApplyTrailOnTheGround();
    }

    protected override void LoadComponents()
    {
        base.LoadComponents();
        LoadCarController();
        LoadLayerMask();
    }

    protected void LoadCarController()
    {
        if(car != null) return;
        car = GetComponentInParent<CarController>();
        Debug.Log(transform.name + " LoadCarController", gameObject);
    }

    protected void LoadLayerMask()
    {
        if(whatIsGround != 0) return;
        whatIsGround = LayerMask.GetMask("Ground");
        Debug.Log(transform.name + " LoadLayerMask", gameObject);
    }

    protected void ApplyTrailOnTheGround()
    {
        if (!canEmitTrail) return;

        foreach (CarWheel wheel in car.Wheels)
        {
            WheelHit hit;
            if (wheel.Col.GetGroundHit(out hit))
            {
                wheel.Trail.emitting = whatIsGround == (whatIsGround | (1 << hit.collider.gameObject.layer));
            }
            else
                wheel.Trail.emitting = false;
        }
    }

    public void EmitTrailOff()
    {
        canEmitTrail = false;
        foreach (var wheel in car.Wheels)
            wheel.Trail.emitting = false;
    }
}
