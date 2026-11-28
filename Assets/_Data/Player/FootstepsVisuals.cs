using System;
using UnityEngine;

public class FootstepsVisuals : NhoxBehaviour
{
    [SerializeField] protected LayerMask whatIsGround;

    [SerializeField] protected TrailRenderer leftFoot;    //Note: Player trail on Left(Right)ToeBase
    [SerializeField] protected TrailRenderer rightFoot;

    [Range(0.001f, 0.3f)]
    [SerializeField] protected float checkRadius = 0.05f;
    [Range(-0.15f, 0.15f)]
    [SerializeField] protected float rayDistance = -0.05f;

    protected void Update()
    {
        CheckFootstep(leftFoot);
        CheckFootstep(rightFoot);
    }

    protected void CheckFootstep(TrailRenderer foot)
    {
        Vector3 checkPos = foot.transform.position + Vector3.down * rayDistance;
        bool touchingGround = Physics.CheckSphere(checkPos, checkRadius, whatIsGround);

        foot.emitting = touchingGround;
    }

    protected void OnDrawGizmos()
    {
        DrawFootGizmos(leftFoot.transform);
        DrawFootGizmos(rightFoot.transform);
    }

    protected void DrawFootGizmos(Transform foot)
    {
        if(foot == null) return;
        Gizmos.color = Color.blue;
        Vector3 checkPos = foot.position + Vector3.down * rayDistance;

        Gizmos.DrawWireSphere(checkPos, checkRadius);
    }
}
