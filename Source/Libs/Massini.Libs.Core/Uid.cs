
namespace Massini.Libs.Core
{
    /// <summary>
    /// Universal Unique Identifier.
    /// </summary>
    public readonly struct Uid : IEquatable<Uid>
    {
        /// <summary>
        /// Returns true if the ids are equal.
        /// </summary>
        public static bool operator ==(Uid i_left, Uid i_right)
        {
            return i_left.Equals(i_right);
        }

        /// <summary>
        /// Returns true if the ids are not equal.
        /// </summary>
        public static bool operator !=(Uid i_left, Uid i_right)
        {
            return i_left.Equals(i_right);
        }
        
        /// <summary>
        /// Returns a all zeroes uid.
        /// </summary>
        public static Uid Zero => new Uid(Guid.Empty);
        
        /// <summary>
        /// Returns true if the id is valid (not zero).
        /// </summary>
        public readonly bool IsValid => !m_guid.Equals(Guid.Empty);
        
        /// <summary>
        /// Creates a new uid.
        /// </summary>
        public static Uid NewId()
        {
            return new Uid(Guid.NewGuid());
        }
        
        /// <summary>
        /// Parses a guid in text format.
        /// </summary>
        public static Uid Parse(string i_id)
        {
            return new Uid(Guid.Parse(i_id));
        }

        /// <inheritdoc/>
        public bool Equals(Uid i_other)
        {
            return m_guid.Equals(i_other.m_guid);
        }

        /// <inheritdoc/>
        public override bool Equals(object? i_obj)
        {
            return i_obj is Uid other && Equals(other);
        }

        /// <inheritdoc/>
        public override int GetHashCode()
        {
            return m_guid.GetHashCode();
        }

        /// <summary>
        /// Returns the string representation of this uid.
        /// </summary>
        public override string ToString()
        {
            return m_guid.ToString();
        }

        private readonly Guid m_guid;

        private Uid(Guid i_guid)
        {
            m_guid = i_guid;
        }
    }   
}