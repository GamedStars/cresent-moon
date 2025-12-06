using Godot;
using System;

public static class UtilityHelpers
{
    public static float degToRad(float deg)
    {
        return (float) (deg * (Math.PI/180));
    }
}
