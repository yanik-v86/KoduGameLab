// Copyright (c) Microsoft Corporation.
// Licensed under the MIT license.
// XNA-совместимый тип для Linux-порта (реализован на System.Numerics)

using System;
using System.Globalization;
using System.Numerics;

namespace Microsoft.Xna.Framework
{
    /// <summary>
    /// Представляет трехмерный вектор (совместимость с XNA).
    /// </summary>
    public struct Vector3 : IEquatable<Vector3>
    {
        public static readonly Vector3 Zero = new Vector3(0, 0, 0);
        public static readonly Vector3 One = new Vector3(1, 1, 1);
        public static readonly Vector3 UnitX = new Vector3(1, 0, 0);
        public static readonly Vector3 UnitY = new Vector3(0, 1, 0);
        public static readonly Vector3 UnitZ = new Vector3(0, 0, 1);
        public static readonly Vector3 Up = new Vector3(0, 1, 0);
        public static readonly Vector3 Down = new Vector3(0, -1, 0);
        public static readonly Vector3 Left = new Vector3(-1, 0, 0);
        public static readonly Vector3 Right = new Vector3(1, 0, 0);
        public static readonly Vector3 Forward = new Vector3(0, 0, -1);
        public static readonly Vector3 Backward = new Vector3(0, 0, 1);

        public float X;
        public float Y;
        public float Z;

        public Vector3(float x, float y, float z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public Vector3(float value)
        {
            X = value;
            Y = value;
            Z = value;
        }

        public float Length()
        {
            return (float)Math.Sqrt(X * X + Y * Y + Z * Z);
        }

        public float LengthSquared()
        {
            return X * X + Y * Y + Z * Z;
        }

        public Vector3 Normalize()
        {
            var len = Length();
            if (len > 0)
            {
                X /= len;
                Y /= len;
                Z /= len;
            }
            return this;
        }

        public static Vector3 operator +(Vector3 a, Vector3 b) => new Vector3(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        public static Vector3 operator -(Vector3 a, Vector3 b) => new Vector3(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        public static Vector3 operator -(Vector3 a) => new Vector3(-a.X, -a.Y, -a.Z);
        public static Vector3 operator *(Vector3 a, float scale) => new Vector3(a.X * scale, a.Y * scale, a.Z * scale);
        public static Vector3 operator *(float scale, Vector3 a) => new Vector3(a.X * scale, a.Y * scale, a.Z * scale);
        public static Vector3 operator /(Vector3 a, float scale) => new Vector3(a.X / scale, a.Y / scale, a.Z / scale);
        public static bool operator ==(Vector3 a, Vector3 b) => a.Equals(b);
        public static bool operator !=(Vector3 a, Vector3 b) => !a.Equals(b);

        public override bool Equals(object obj) => obj is Vector3 other && Equals(other);
        public bool Equals(Vector3 other) => X == other.X && Y == other.Y && Z == other.Z;
        public override int GetHashCode() => HashCode.Combine(X, Y, Z);
        public override string ToString() => $"{{X:{X.ToString(CultureInfo.InvariantCulture)} Y:{Y.ToString(CultureInfo.InvariantCulture)} Z:{Z.ToString(CultureInfo.InvariantCulture)}}}";

        public static float Distance(Vector3 a, Vector3 b) => (a - b).Length();
        public static float Dot(Vector3 a, Vector3 b) => a.X * b.X + a.Y * b.Y + a.Z * b.Z;
        public static Vector3 Cross(Vector3 a, Vector3 b) => new Vector3(
            a.Y * b.Z - a.Z * b.Y,
            a.Z * b.X - a.X * b.Z,
            a.X * b.Y - a.Y * b.X);
        public static Vector3 Min(Vector3 a, Vector3 b) => new Vector3(Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), Math.Min(a.Z, b.Z));
        public static Vector3 Max(Vector3 a, Vector3 b) => new Vector3(Math.Max(a.X, b.X), Math.Max(a.Y, b.Y), Math.Max(a.Z, b.Z));
        public static Vector3 Clamp(Vector3 value, Vector3 min, Vector3 max) => new Vector3(
            Math.Clamp(value.X, min.X, max.X),
            Math.Clamp(value.Y, min.Y, max.Y),
            Math.Clamp(value.Z, min.Z, max.Z));
        public static Vector3 Reflect(Vector3 vector, Vector3 normal) => vector - 2 * Dot(vector, normal) * normal;
        public static Vector3 Transform(Vector3 position, Matrix matrix)
        {
            return Vector3.Transform(position, matrix);
        }
    }
}