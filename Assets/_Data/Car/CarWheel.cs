using UnityEngine;

public enum AxelType
{
    Front,
    Back,
}

[RequireComponent(typeof(WheelCollider))]
public class CarWheel : NhoxBehaviour
{
    public AxelType axelType;
    [SerializeField] protected WheelCollider col;
    public WheelCollider Col => col;
    [SerializeField] protected GameObject model;
    public GameObject Model => model;

    [SerializeField] protected TrailRenderer trail;
    public TrailRenderer Trail => trail;

    protected float defaultSideStiffness;

    protected override void Awake()
    {
        base.Awake();
        trail.emitting = false;
    }

    protected override void LoadComponents()
    {
        base.LoadComponents();
        LoadCollider();
        LoadModel();
        LoadTrail();
    }

    protected void LoadCollider()
    {
        if (col != null) return;
        col = GetComponent<WheelCollider>();
        Debug.Log(transform.name + " LoadCollider", gameObject);
    }

    protected void LoadModel()
    {
        if (model != null) return;
        model = GetComponentInChildren<MeshRenderer>().gameObject;
        Debug.Log(transform.name + " LoadModel", gameObject);
    }

    protected void LoadTrail()
    {
        if (trail != null) return;
        trail = GetComponentInChildren<TrailRenderer>();
        Debug.Log(transform.name + " LoadTrail", gameObject);
    }

    public void SetDefaultStiffness(float value)
    {
        defaultSideStiffness = value;
        RestoreDefaultStiffness();
    }

    public void RestoreDefaultStiffness()
    {
        WheelFrictionCurve sidewaysFriction = col.sidewaysFriction;

        sidewaysFriction.stiffness = defaultSideStiffness;
        col.sidewaysFriction = sidewaysFriction;
    }
}