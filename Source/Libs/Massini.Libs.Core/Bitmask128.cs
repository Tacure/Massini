
using System.Diagnostics.CodeAnalysis;

namespace Massini.Libs.Core
{
    public struct Bitmask128 : IEquatable<Bitmask128>
    {
        public Bitmask128(ulong i_bitsHigher, ulong i_bitsLower)
        {
            m_bitsHigher = i_bitsHigher;
            m_bitsLower = i_bitsLower;
        }

        public bool this[int i_index]
        {
            readonly get
            {
                // Validate range.
                if ((uint)i_index >= MAX) throw new ArgumentOutOfRangeException(nameof(i_index));

                if (i_index < HALF)
                {
                    return (m_bitsLower & (1UL << i_index)) != 0;
                }
                else
                {
                    return (m_bitsHigher & (1UL << (i_index - HALF))) != 0;
                }
            }
            set
            {
                // Validate range.
                if ((uint)i_index >= MAX) throw new ArgumentOutOfRangeException(nameof(i_index));

                if (i_index < HALF)
                {
                    if (value) m_bitsLower |= 1UL << i_index;
                    else       m_bitsLower &= ~(1UL << i_index);
                }
                else
                {
                    int shift = i_index - HALF;
                    if (value) m_bitsHigher |= 1UL << shift;
                    else       m_bitsHigher &= ~(1UL << shift);
                }
            }
        }

        public static Bitmask128 Zero => new(0, 0);

        public readonly Bitmask128 Combine(Bitmask128 i_other)
        {
            return new(m_bitsHigher | i_other.m_bitsHigher, m_bitsLower | i_other.m_bitsLower);
        }

        public readonly Bitmask128 Remove(Bitmask128 i_other)
        {
            return new(m_bitsHigher & ~i_other.m_bitsHigher, m_bitsLower & ~i_other.m_bitsLower);
        }

        public readonly bool SubsetOf(Bitmask128 i_other)
        {
            return (m_bitsHigher & i_other.m_bitsHigher) == m_bitsHigher && (m_bitsLower & i_other.m_bitsLower) == m_bitsLower;
        }

        public readonly bool Overlap(Bitmask128 i_other)
        {
            return (m_bitsHigher & i_other.m_bitsHigher) != 0 || (m_bitsLower & i_other.m_bitsLower) != 0;
        }

        public readonly bool Equals(Bitmask128 i_other)
        {
            return m_bitsHigher == i_other.m_bitsHigher && m_bitsLower == i_other.m_bitsLower;
        }

        public readonly override bool Equals([NotNullWhen(true)] object? i_obj)
        {
            return i_obj is Bitmask128 other && Equals(other);
        }

        public readonly override int GetHashCode()
        {
            return HashCode.Combine(m_bitsHigher, m_bitsLower);
        }

        public readonly override string ToString()
        {
            return $"{m_bitsHigher} {m_bitsLower}";
        }

        private const int MAX = 128;
        private const int HALF = 64;
        
        private ulong m_bitsHigher;
        private ulong m_bitsLower;
    } 
}