using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SteeringBehaviour_Evade : SteeringBehaviour
{
    [Header("Evade Properties")]
    [Header("Settings")]
    public MovingEntity m_EvadingEntity;
    public float m_EvadeRadius;
    private Vector2 m_EvadePosition;

    [Space(10)]

    [Header("Debugs")]
    [SerializeField]
    protected Color m_Debug_RadiusColour = Color.yellow;

    public override Vector2 CalculateForce()
    {
        if (m_EvadingEntity)
        {
            float combinedSpeed = Maths.Magnitude(m_Manager.m_Entity.m_Velocity) + Maths.Magnitude(m_EvadingEntity.m_Velocity);
            if (combinedSpeed > 0.0f)
            {
                Vector2 distance = (Vector2)m_EvadingEntity.transform.position - (Vector2)transform.position ;
                if (Maths.Magnitude(distance) < m_EvadeRadius)
                { 
                    float predictionTime = Maths.Magnitude(distance) / combinedSpeed;
                    m_EvadePosition = (Vector2)m_EvadingEntity.transform.position + m_EvadingEntity.m_Velocity * predictionTime;

                    m_DesiredVelocity = (Vector2)transform.position - m_EvadePosition;
                    m_DesiredVelocity = Maths.Normalise(m_DesiredVelocity) * m_Manager.m_Entity.m_MaxSpeed;
                    m_Steering = m_DesiredVelocity - m_Manager.m_Entity.m_Velocity;
                    return m_Steering * Mathf.Lerp(m_Weight, 0, Mathf.Min(Maths.Magnitude(distance), m_EvadeRadius) / m_EvadeRadius);
                }
            }


        }

        return Vector2.zero;
    }

    protected override void OnDrawGizmosSelected()
    {
        if (Application.isPlaying)
        {
            if (m_Debug_ShowDebugLines && m_Active && m_Manager.m_Entity)
            {
                Gizmos.color = m_Debug_RadiusColour;
                Gizmos.DrawWireSphere(transform.position, m_EvadeRadius);

                Gizmos.color = Color.purple;
                Gizmos.DrawLine(transform.position, m_EvadePosition);

                base.OnDrawGizmosSelected();
            }
        }
    }
}
