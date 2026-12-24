
using System.Diagnostics.CodeAnalysis;
using Massini.Libs.Core;

namespace Massini.Libs.DOST
{
    /// <summary>
    /// Data Oriented Scene Tree.
    /// </summary>
    public class Scene
    {
        /// <summary>
        /// Creates an empty Scene.
        /// </summary>
        public Scene()
        {
            // Create default table.
            m_archetypes[Bitmask128.Zero] = new Table(this, [], Bitmask128.Zero);
        }
     
        /// <summary>
        /// The root Entity or null if the Scene is empty.
        /// </summary>
        public Entity? Root => m_root;
        
        /// <summary>
        /// Creates a new Entity.
        /// </summary>
        /// <param name="i_table">The table this Entity will be added to.</param>
        /// <param name="i_id">Entity id.</param>
        /// <param name="i_parent">A valid parent Entity or null if the Scene is empty.</param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public Entity CreateEntity(Table i_table, Uid i_id, Entity? i_parent = null)
        {
            if (i_parent == null && m_root != null)
            {
                throw new InvalidOperationException("This scene already has a root.");
            }
            
            // Create entity.
            Uid id = i_id;
            Entity entity = new();
            entity.Setup(id, this);
            m_entities[id] = entity;
            
            // Add as root.
            if (i_parent == null)
            {
                m_root = entity;
            }
            // Add as child.
            else
            {
                entity.SetParent(i_parent);
                i_parent.SetChild(entity);
            }
            
            // Update table.
            i_table.Add(entity);
            
            // Enter tree event.
            entity.EnterTree();

            return entity;
        }

        /// <summary>
        /// Removes an Entity and all its children.
        /// </summary>
        /// <param name="i_entity">The Entity that will be removed.</param>
        public void RemoveEntity(Entity i_entity)
        {
            void Unregister(Entity i_entity)
            {
                i_entity.LeaveTree();
                m_entities.Remove(i_entity.Id);
                i_entity.Table.Remove(i_entity);
                i_entity.Invalidate();
            }

            Entity? parent = i_entity.Parent;
            
            foreach (var entity in Tree(i_entity).EnumTopBottom())
            {
                Unregister(entity);
            }

            parent?.UnsetChild(i_entity);

            if (m_entities.Count == 0)
            {
                m_root = null;
            }
        }

        /// <summary>
        /// Changes the Entity parent.
        /// </summary>
        /// <param name="i_entity">The Entity which Parent is going to change.</param>
        /// <param name="i_parent">The new parent or null if its going to replace the root.</param>
        public bool MoveEntity(Entity i_entity, Entity? i_parent)
        {
            // An Entity can't be a parent of itself.
            if (i_entity == i_parent) return false;
            
            // If we are replacing the root.
            if (i_parent == null && m_root != null)
            {
                m_root.SetParent(i_entity);
                i_entity.SetChild(m_root);
                i_entity.SetParent(null);
                m_root = i_entity;
                return true;
            }
            
            // Check the parent isn't null.
            if (i_parent == null)
            {
                return false;
            }
            
            // Check the entity isn't the root.
            if (i_entity.Parent == null)
            {
                return false;
            }
            
            // Check new parent isn't a child.
            if (Tree(i_entity).EnumBottomTop().Any(child => child == i_parent))
            {
                return false;
            }
            
            // Update relationships.
            i_entity.Parent.UnsetChild(i_entity);
            i_entity.SetParent(i_parent);
            i_parent.SetChild(i_entity);
            return true;
        }
        
        public bool TryGetEntity(EntityRef i_entityRef, [NotNullWhen(true)] out Entity? i_entity)
        {
            return m_entities.TryGetValue(i_entityRef.Uid, out i_entity);
        }
        
        /// <summary>
        /// Creates a Table Query.
        /// </summary>
        public TableQuery Query()
        {
            return new TableQuery(this, m_archetypes.Values, Bitmask128.Zero, Bitmask128.Zero);
        }

        /// <summary>
        /// Creates a Tree Enumerator.
        /// </summary>
        public TreeEnumerator Tree()
        {
            return new TreeEnumerator(Root);
        }

        /// <summary>
        /// Creates a Tree Enumerator.
        /// </summary>
        /// <param name="i_root">The Entity that will be used as the root of this enumeration.</param>
        public TreeEnumerator Tree(Entity i_root)
        {
            return new TreeEnumerator(i_root);
        }
        
        public Bitmask128 GetTypeMask(Type i_type)
        {
            if (m_typeToMask.TryGetValue(i_type, out Bitmask128 mask))
            {
                return mask;
            }
            
            if (!i_type.GetInterfaces().Contains(typeof(IComponent)))
            {
                throw new InvalidOperationException($"The type {i_type} doesn't implement the {nameof(IComponent)} interface.");
            }

            mask = Bitmask128.Zero;
            mask[m_nextBit] = true;
            m_typeToMask[i_type] = mask;
            m_maskToType[mask] = i_type;
            m_nextBit++;
            return mask;
        }

        public Table GetTable()
        {
            return m_archetypes[Bitmask128.Zero];
        }
        
        public Table GetTable(Bitmask128 i_typesMask)
        {
            // Try to find an existing archetype.
            if (m_archetypes.TryGetValue(i_typesMask, out Table? archetype))
            {
                return archetype;
            }

            HashSet<Type> types = [];
            for (int i = 0; i < 128; i++)
            {
                Bitmask128 bitfield = Bitmask128.Zero;
                bitfield[i] = i_typesMask[i];
                if (!bitfield.Equals(Bitmask128.Zero))
                {
                    types.Add(m_maskToType[bitfield]);
                }
            }
            
            // Create a new archetype.
            Table newTable = new(this, types, i_typesMask);
            m_archetypes[i_typesMask] = newTable;
            return newTable;
        }
        
        public Table GetTable(HashSet<Type> i_types)
        {
            // Create archetype mask.
            Bitmask128 mask = Bitmask128.Zero;
            foreach (Type type in i_types)
            {
                mask = mask.Combine(GetTypeMask(type));
            }

            return GetTable(mask);
        }
        
        // Archetypes.
        private readonly Dictionary<Bitmask128, Table> m_archetypes = [];
        private readonly Dictionary<Type, Bitmask128> m_typeToMask = [];
        private readonly Dictionary<Bitmask128, Type> m_maskToType = [];
        private int m_nextBit = 0;
        
        // Tree.
        private readonly Dictionary<Uid, Entity> m_entities = [];
        private Entity? m_root = null;
    }   
}