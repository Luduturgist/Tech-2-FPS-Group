using System;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

[Serializable] public struct Range { public float minimum, maximum; }

public class Movement : MonoBehaviour
{
    protected Vector2 direction = Vector2.zero;

    [SerializeField] protected Rigidbody rb;
    [SerializeField] protected float maxSpeed = 100;
    [SerializeField] protected float accelSpeed = 65;
    [SerializeField] protected float decelSpeed = 65;


    protected Transform bodyPivot;

    protected virtual void UpdateMovement(float delta, float speedMult = 1, float accelMult = 1)
    {
        Vector3 currentVelocity = rb.linearVelocity;
        Vector3 flatVelocity = new Vector3(currentVelocity.x, currentVelocity.y, currentVelocity.z);

        Vector3 targetVelocity = Vector3.zero;   // no input: aim for a standstill
        float rate = decelSpeed;

        if (direction != Vector2.zero)
        {
            Vector3 moveDir = bodyPivot.forward * direction.y + bodyPivot.right * direction.x;
            targetVelocity = moveDir * maxSpeed * speedMult;
            rate = accelSpeed;
        }

        flatVelocity = Vector3.MoveTowards(flatVelocity, targetVelocity, rate * delta * accelMult);
        rb.linearVelocity = new Vector3(flatVelocity.x, currentVelocity.y, flatVelocity.z);   // Y left to gravity and jumps

        //Vector3 dir;

        //if (direction != Vector2.zero)
        //{
        //    Vector3 dirX = bodyPivot.forward * direction.y;
        //    Vector3 dirY = bodyPivot.right * direction.x;
        //    dir = dirX + dirY;
        //    dir *= accelSpeed;
        //}

        //else
        //{
        //    //Vector2 opposite = new Vector2(rb.linearVelocity.x, rb.linearVelocity.z);

        //    dir = -rb.linearVelocity.normalized * decelSpeed;

        //    if (dir.magnitude > rb.linearVelocity.magnitude)
        //    {
        //        dir = -rb.linearVelocity;
        //    }

        //    dir.y = 0;
        //}

        //Vector3 update = dir * Time.fixedDeltaTime;
        ////add decel logic

        //if ((update + rb.linearVelocity).magnitude >= maxSpeed) rb.linearVelocity = update.normalized * maxSpeed;
        //else rb.linearVelocity += update;
    }
}