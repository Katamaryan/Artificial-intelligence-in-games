using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SteeringBehaviour_Arrive : SteeringBehaviour
{
    [Header("Arrive Properties")]
    [Header("Settings")]
    public Vector2 m_TargetPosition;
    public float m_SlowingRadius;
    [SerializeField] private float m_deceleration;

    [Space(10)]

    [Header("Debugs")]
    [SerializeField]
    protected Color m_Debug_RadiusColour = Color.yellow;
    [SerializeField]
    protected Color m_Debug_TargetColour = Color.cyan;


    public override Vector2 CalculateForce()
    {
        m_DesiredVelocity = m_TargetPosition - (Vector2)transform.position;
        if (Maths.Magnitude(m_DesiredVelocity) < m_SlowingRadius)
        {
            float ArriveSpeed = Mathf.Clamp(Maths.Magnitude(m_DesiredVelocity) * m_deceleration, m_Manager.m_Entity.m_MaxSpeed / 10, m_Manager.m_Entity.m_MaxSpeed);

            m_DesiredVelocity = Maths.Normalise(m_DesiredVelocity) * ArriveSpeed ;


        }
        else
            m_DesiredVelocity = Maths.Normalise(m_DesiredVelocity) * m_Manager.m_Entity.m_MaxSpeed;
        m_Steering = m_DesiredVelocity - m_Manager.m_Entity.m_Velocity;
        return m_Steering * m_Weight;
    }

    protected override void OnDrawGizmosSelected()
    {
        if (Application.isPlaying)
        {
            if (m_Debug_ShowDebugLines && m_Active && m_Manager.m_Entity)
            {
                Gizmos.color = m_Debug_TargetColour;
                Gizmos.DrawSphere(m_TargetPosition, 0.5f);

                Gizmos.color = m_Debug_RadiusColour;
                Gizmos.DrawWireSphere(transform.position, m_SlowingRadius);

                base.OnDrawGizmosSelected();
            }
        }
    }
}
