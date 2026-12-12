using System;
using UnityEngine;

namespace Jigbox
{
    public struct Padding : IEquatable<Padding>
    {
        public static Padding zero;
        [SerializeField] private int left;
        [SerializeField] private int right;
        [SerializeField] private int top;
        [SerializeField] private int bottom;

        // RVA: 0x1CAEFE4 / 0x1CAEFEC
        public int Left { get => left; set => left = value; }
        // RVA: 0x1CAEFF4 / 0x1CAEFFC
        public int Right { get => right; set => right = value; }
        // RVA: 0x1CAF004 / 0x1CAF00C
        public int Top { get => top; set => top = value; }
        // RVA: 0x1CAF014 / 0x1CAF01C
        public int Bottom { get => bottom; set => bottom = value; }

        // RVA: 0x1CAF024
        public Padding(int padding)
        {
            left = right = top = bottom = padding;
        }

        // RVA: 0x1CAF030
        public Padding(int x, int y)
        {
            left = right = x;
            top = bottom = y;
        }

        // RVA: 0x1CAF03C
        public Padding(int left, int right, int top, int bottom)
        {
            this.left = left;
            this.right = right;
            this.top = top;
            this.bottom = bottom;
        }

        // RVA: 0x1CAF048
        public override bool Equals(object obj) => obj is Padding other && Equals(other);

        // RVA: 0x1CAF100
        public bool Equals(Padding other)
        {
            return left == other.left && right == other.right && top == other.top && bottom == other.bottom;
        }

        // RVA: 0x1CAF144
        public override int GetHashCode() => left ^ right ^ top ^ bottom;
        // RVA: 0x1CAF15C
        public static bool operator ==(Padding a, Padding b) => a.Equals(b);
        // RVA: 0x1CAF198
        public static bool operator !=(Padding a, Padding b) => !(a == b);
        // RVA: 0x1CAF24C
        static Padding() { zero = default(Padding); }
    }
}
