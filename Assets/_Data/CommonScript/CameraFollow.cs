using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : HungMonoBehaviour
{
    [SerializeField] private Transform targetTrans;
    [SerializeField] private float followSpeed = 10f;
    [SerializeField] private Vector3 offsetCamera;

    protected override void LoadComponents()
    {
        this.LoadTarget();
        base.LoadComponents();
    }

    protected void LoadTarget()
    {
        if (this.targetTrans != null) return;
        this.targetTrans = GameObject.Find("Player").transform;
        offsetCamera = new(0f, 2f, 0f);
        Debug.Log(transform.name + " :LoadTarget" + gameObject);
    }
    private void FixedUpdate()
    {
        Vector3 targetPos = targetTrans.position + offsetCamera;
        Vector3 smoothPos = Vector3.Lerp(transform.position, targetPos, followSpeed * Time.fixedDeltaTime);

        smoothPos.z = -10;
        transform.position = smoothPos;
    }

    public void SetTarget(Transform newTarget)
    {
        targetTrans = newTarget;
    }
}
