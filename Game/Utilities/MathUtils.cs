using System;
using System.Numerics;

namespace GalacticOdyssey.Game.Utilities
{
    public static class MathUtils
    {
        public static float ToRadians(float degrees)
        {
            return degrees * (float)(Math.PI / 180f);
        }

        public static float ToDegrees(float radians)
        {
            return radians * (float)(180f / Math.PI);
        }

        public static Vector2 DirectionFromAngle(float degrees)
        {
            float radians = ToRadians(degrees);
            return new Vector2((float)Math.Cos(radians), (float)Math.Sin(radians));
        }
    }
}
