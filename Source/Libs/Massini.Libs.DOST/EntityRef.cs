using Massini.Libs.Core;

namespace Massini.Libs.DOST
{
    /// <summary>
    /// A reference to an Entity.
    /// </summary>
    public readonly struct EntityRef : IEquatable<EntityRef>
    {
        /// <summary>
        /// The id of the Entity it references.
        /// </summary>
        public readonly Uid Uid;
        
        /// <summary>
        /// Crates an EntityRef to the given Entity.
        /// </summary>
        /// <param name="i_entity"></param>
        public EntityRef(Entity i_entity)
        {
            Uid = i_entity.Id;
        }

        /// <summary>
        /// Creates an EntityRef with the given id.
        /// </summary>
        /// <param name="i_id"></param>
        public EntityRef(Uid i_id)
        {
            Uid = i_id;
        }
        
        /// <summary>
        /// Returns an invalid EntityRef.
        /// </summary>
        public static EntityRef Invalid => new(Uid.Zero);

        /// <inheritdoc/>
        public bool Equals(EntityRef i_other)
        {
            return Uid.Equals(i_other.Uid);
        }

        /// <inheritdoc/>
        public override bool Equals(object? i_obj)
        {
            return i_obj is EntityRef other && Equals(other);
        }

        /// <inheritdoc/>
        public override int GetHashCode()
        {
            return Uid.GetHashCode();
        }
    }   
}