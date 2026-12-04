// Copyright (c) Microsoft Corporation.
// Licensed under the MIT license.
// XNA-совместимый тип для Linux-порта (реализован на System.Numerics)

using System;
using System.Globalization;
using System.Numerics;

namespace Microsoft.Xna.Framework
{
    /// <summary>
    /// Представляет матрицу 4x4 (совместимость с XNA).
    /// </summary>
    public struct Matrix : IEquatable<Matrix>
    {
        public static readonly Matrix Identity = new Matrix(
            1, 0, 0, 0,
            0, 1, 0, 0,
            0, 0, 1, 0,
            0, 0, 0, 1);

        public float M11, M12, M13, M14;
        public float M21, M22, M23, M24;
        public float M31, M32, M33, M34;
        public float M41, M42, M43, M44;

        public Matrix(
            float m11, float m12, float m13, float m14,
            float m21, float m22, float m23, float m24,
            float m31, float m32, float m33, float m34,
            float m41, float m42, float m43, float m44)
        {
            M11 = m11; M12 = m12; M13 = m13; M14 = m14;
            M21 = m21; M22 = m22; M23 = m23; M24 = m24;
            M31 = m31; M32 = m32; M33 = m33; M34 = m34;
            M41 = m41; M42 = m42; M43 = m43; M44 = m44;
        }

        public static Matrix CreateTranslation(Vector3 position)
        {
            return new Matrix(
                1, 0, 0, 0,
                0, 1, 0, 0,
                0, 0, 1, 0,
                position.X, position.Y, position.Z, 1);
        }

        public static Matrix CreateScale(Vector3 scale)
        {
            return new Matrix(
                scale.X, 0, 0, 0,
                0, scale.Y, 0, 0,
                0, 0, scale.Z, 0,
                0, 0, 0, 1);
        }

        public static Matrix CreateRotationX(float radians)
        {
            var c = (float)Math.Cos(radians);
            var s = (float)Math.Sin(radians);
            return new Matrix(
                1, 0, 0, 0,
                0, c, s, 0,
                0, -s, c, 0,
                0, 0, 0, 1);
        }

        public static Matrix CreateRotationY(float radians)
        {
            var c = (float)Math.Cos(radians);
            var s = (float)Math.Sin(radians);
            return new Matrix(
                c, 0, -s, 0,
                0, 1, 0, 0,
                s, 0, c, 0,
                0, 0, 0, 1);
        }

        public static Matrix CreateRotationZ(float radians)
        {
            var c = (float)Math.Cos(radians);
            var s = (float)Math.Sin(radians);
            return new Matrix(
                c, s, 0, 0,
                -s, c, 0, 0,
                0, 0, 1, 0,
                0, 0, 0, 1);
        }

        public static Matrix CreatePerspectiveFieldOfView(float fieldOfView, float aspectRatio, float nearPlaneDistance, float farPlaneDistance)
        {
            var yScale = 1.0f / (float)Math.Tan(fieldOfView / 2);
            var xScale = yScale / aspectRatio;
            var frustumLength = farPlaneDistance - nearPlaneDistance;
            return new Matrix(
                xScale, 0, 0, 0,
                0, yScale, 0, 0,
                0, 0, farPlaneDistance / frustumLength, 1,
                0, 0, -(nearPlaneDistance * farPlaneDistance) / frustumLength, 0);
        }

        public static Matrix operator *(Matrix a, Matrix b)
        {
            return new Matrix(
                a.M11 * b.M11 + a.M12 * b.M21 + a.M13 * b.M31 + a.M14 * b.M41,
                a.M11 * b.M12 + a.M12 * b.M22 + a.M13 * b.M32 + a.M14 * b.M42,
                a.M11 * b.M13 + a.M12 * b.M23 + a.M13 * b.M33 + a.M14 * b.M43,
                a.M11 * b.M14 + a.M12 * b.M24 + a.M13 * b.M34 + a.M14 * b.M44,

                a.M21 * b.M11 + a.M22 * b.M21 + a.M23 * b.M31 + a.M24 * b.M41,
                a.M21 * b.M12 + a.M22 * b.M22 + a.M23 * b.M32 + a.M24 * b.M42,
                a.M21 * b.M13 + a.M22 * b.M23 + a.M23 * b.M33 + a.M24 * b.M43,
                a.M21 * b.M14 + a.M22 * b.M24 + a.M23 * b.M34 + a.M24 * b.M44,

                a.M31 * b.M11 + a.M32 * b.M21 + a.M33 * b.M31 + a.M34 * b.M41,
                a.M31 * b.M12 + a.M32 * b.M22 + a.M33 * b.M32 + a.M34 * b.M42,
                a.M31 * b.M13 + a.M32 * b.M23 + a.M33 * b.M33 + a.M34 * b.M43,
                a.M31 * b.M14 + a.M32 * b.M24 + a.M33 * b.M34 + a.M34 * b.M44,

                a.M41 * b.M11 + a.M42 * b.M21 + a.M43 * b.M31 + a.M44 * b.M41,
                a.M41 * b.M12 + a.M42 * b.M22 + a.M43 * b.M32 + a.M44 * b.M42,
                a.M41 * b.M13 + a.M42 * b.M23 + a.M43 * b.M33 + a.M44 * b.M43,
                a.M41 * b.M14 + a.M42 * b.M24 + a.M43 * b.M34 + a.M44 * b.M44);
        }

        public static Vector3 operator *(Vector3 vector, Matrix matrix)
        {
            return new Vector3(
                vector.X * matrix.M11 + vector.Y * matrix.M21 + vector.Z * matrix.M31 + matrix.M41,
                vector.X * matrix.M12 + vector.Y * matrix.M22 + vector.Z * matrix.M32 + matrix.M42,
                vector.X * matrix.M13 + vector.Y * matrix.M23 + vector.Z * matrix.M33 + matrix.M43);
        }

        public static bool operator ==(Matrix a, Matrix b) => a.Equals(b);
        public static bool operator !=(Matrix a, Matrix b) => !a.Equals(b);

        public override bool Equals(object obj) => obj is Matrix other && Equals(other);
        public bool Equals(Matrix other) =>
            M11 == other.M11 && M12 == other.M12 && M13 == other.M13 && M14 == other.M14 &&
            M21 == other.M21 && M22 == other.M22 && M23 == other.M23 && M24 == other.M24 &&
            M31 == other.M31 && M32 == other.M32 && M33 == other.M33 && M34 == other.M34 &&
            M41 == other.M41 && M42 == other.M42 && M43 == other.M43 && M44 == other.M44;

        public override int GetHashCode() =>
            HashCode.Combine(
                HashCode.Combine(M11, M12, M13, M14),
                HashCode.Combine(M21, M22, M23, M24),
                HashCode.Combine(M31, M32, M33, M34),
                HashCode.Combine(M41, M42, M43, M44));

        public override string ToString() =>
            $"{{{M11.ToString(CultureInfo.InvariantCulture)} {M12.ToString(CultureInfo.InvariantCulture)} {M13.ToString(CultureInfo.InvariantCulture)} {M14.ToString(CultureInfo.InvariantCulture)}}}";
    }
}
