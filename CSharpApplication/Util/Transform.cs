namespace CSharpApplication
{
    internal class Transform
    {
        public Vector2 position;
        public Vector2 scale;
    }

    internal struct Vector2
    {
        public Vector2(
            float v1, 
            float v2)
        {
            x = v1;
            y = v2;
        }

        public static Vector2 operator +(Vector2 left, Vector2 right)
            => new Vector2(left.x + right.x, left.y + right.y);
        public static Vector2 operator +(Vector2 left, float right)
            => new Vector2(left.x + right, left.y + right);

        public static Vector2 operator -(Vector2 left, Vector2 right)
            => new Vector2(left.x - right.x, left.y - right.y);

        public readonly float Distance(Vector2 _other)
        {
            return new Vector2(x - _other.x, y - _other.y).Magnitude();
        }

        public readonly float Magnitude()
        {
            return MathF.Sqrt(x * x + y * y);
        }

        public float x;
        public float y;
    }

    public struct Color
    {
        public Color(
            byte _r,
            byte _g,
            byte _b)
        {
            r = _r; 
            g = _g; 
            b = _b;
        }

        public byte r;
        public byte g;
        public byte b;
    }
}
