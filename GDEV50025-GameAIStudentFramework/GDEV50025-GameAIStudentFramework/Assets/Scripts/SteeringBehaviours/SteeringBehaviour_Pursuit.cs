using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SteeringBehaviour_Pursuit : SteeringBehaviour
{

    [Header("Pursuit Properties")]
    [Header("Settings")]
    public MovingEntity m_PursuingEntity;
    public Vector2 m_PredictedPosition;

    public override Vector2 CalculateForce()
    {
        if (m_PursuingEntity)
        {
            float combinedSpeed = Maths.Magnitude(m_Manager.m_Entity.m_Velocity) + Maths.Magnitude(m_PursuingEntity.m_Velocity);
            if (combinedSpeed > 0.0f)
            {
                Vector2 distance = (Vector2)m_PursuingEntity.transform.position - (Vector2)transform.position;
                float predictionTime = Maths.Magnitude(distance) / combinedSpeed;

                m_PredictedPosition = (Vector2)m_PursuingEntity.transform.position + m_PursuingEntity.m_Velocity * predictionTime;
                
                Vector2 vecToPosition = m_PredictedPosition - (Vector2)transform.position;
                m_DesiredVelocity = Maths.Normalise(vecToPosition) * m_Manager.m_Entity.m_MaxSpeed;
                m_Steering = m_DesiredVelocity - m_Manager.m_Entity.m_Velocity;
                return m_Steering * m_Weight;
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
                Gizmos.color = Color.purple;
                Gizmos.DrawLine(transform.position, m_PredictedPosition);

                base.OnDrawGizmosSelected();
            }
        }
    }
}
