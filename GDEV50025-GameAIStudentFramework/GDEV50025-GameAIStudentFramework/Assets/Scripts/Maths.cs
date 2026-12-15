using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Maths
{
    public static float Magnitude(Vector2 a)
    {
        //replace with correct formula 
        return Mathf.Sqrt(Square(a.x) + Square(a.y));
    }

    public static Vector2 Normalise(Vector2 a)
    {
        //replace with correct formula 
        float magnitude = Magnitude(a);
        if (magnitude <= 0f) { return Vector2.zero; }
        return new Vector2(a.x / magnitude, a.y / magnitude);
    }

    public static float Dot(Vector2 lhs, Vector2 rhs)
    {
        lhs = Normalise(lhs);
        rhs = Normalise(rhs);

        //replace with correct formula 
        return ((lhs.x * rhs.x) + (lhs.y * rhs.y));
    }

    /// <summary>
    /// Returns the radians of the angle between two vectors
    /// </summary>
    public static float Angle(Vector2 lhs, Vector2 rhs)
    {
        //replace with correct formula 
        return Mathf.Acos(Dot(lhs, rhs));
    }

    /// <summary>
    /// Translates a vector by X angle in degrees
    /// </summary>
    public static Vector2 RotateVector(Vector2 vector, float degrees)
    {
        //replace with correct formula 
        float CosTheta = Mathf.Cos(DegreesToRadians(degrees));
        float SinTheta = Mathf.Sin(DegreesToRadians(degrees));
        
        float Xpos = (vector.x * CosTheta) - (vector.y * SinTheta);
        float Ypos = (vector.x * SinTheta) + (vector.y * CosTheta);

        return new Vector2(Xpos, Ypos);
    }

    /// <summary>
    /// Squares the input value
    /// </summary>
    public static float Square(float a)
    {
        return a * a;
    }
    


    /// <summary>
    /// converts degrees to radians
    /// </summary>
    public static float DegreesToRadians(float a)
    {
        return a * (Mathf.PI / 180);
    }
}
