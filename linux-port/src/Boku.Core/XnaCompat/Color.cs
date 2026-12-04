// Copyright (c) Microsoft Corporation.
// Licensed under the MIT license.
// XNA-совместимый тип Color для Linux-порта.

using System;
using System.Globalization;

namespace Microsoft.Xna.Framework
{
    /// <summary>
    /// Представляет цвет RGBA (совместимость с XNA).
    /// </summary>
    public struct Color : IEquatable<Color>
    {
        public static readonly Color Black = new Color(0, 0, 0);
        public static readonly Color White = new Color(255, 255, 255);
        public static readonly Color Red = new Color(255, 0, 0);
        public static readonly Color Green = new Color(0, 255, 0);
        public static readonly Color Blue = new Color(0, 0, 255);
        public static readonly Color CornflowerBlue = new Color(100, 149, 237);
        public static readonly Color DarkSlateGray = new Color(47, 79, 79);
        public static readonly Color Transparent = new Color(0, 0, 0, 0);

        public byte R;
        public byte G;
        public byte B;
        public byte A;

        public Color(byte r, byte g, byte b)
        {
            R = r; G = g; B = b; A = 255;
        }

        public Color(byte r, byte g, byte b, byte a)
        {
            R = r; G = g; B = b; A = a;
        }

        public Color(float r, float g, float b)
        {
            R = (byte)(r * 255);
            G = (byte)(g * 255);
            B = (byte)(b * 255);
            A = 255;
        }

        public Color(float r, float g, float b, float a)
        {
            R = (byte)(r * 255);
            G = (byte)(g * 255);
            B = (byte)(b * 255);
            A = (byte)(a * 255);
        }

        public Color(uint packedValue)
        {
            R = (byte)(packedValue & 0xFF);
            G = (byte)((packedValue >> 8) & 0xFF);
            B = (byte)((packedValue >> 16) & 0xFF);
            A = (byte)((packedValue >> 24) & 0xFF);
        }

        public uint PackedValue =>
            (uint)(A << 24 | B << 16 | G << 8 | R);

        public static Color operator +(Color a, Color b) => new Color(
            (byte)Math.Min(a.R + b.R, 255),
            (byte)Math.Min(a.G + b.G, 255),
            (byte)Math.Min(a.B + b.B, 255),
            (byte)Math.Min(a.A + b.A, 255));

        public static Color operator *(Color a, float scale) => new Color(
            (byte)(a.R * scale),
            (byte)(a.G * scale),
            (byte)(a.B * scale),
            (byte)(a.A * scale));

        public static bool operator ==(Color a, Color b) => a.Equals(b);
        public static bool operator !=(Color a, Color b) => !a.Equals(b);

        public override bool Equals(object obj) => obj is Color other && Equals(other);
        public bool Equals(Color other) => R == other.R && G == other.G && B == other.B && A == other.A;
        public override int GetHashCode() => HashCode.Combine(R, G, B, A);
        public override string ToString() => $"{{R:{R} G:{G} B:{B} A:{A}}}";
    }
}