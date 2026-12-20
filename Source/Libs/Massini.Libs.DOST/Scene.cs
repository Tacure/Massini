
using Massini.Libs.Core;

namespace Massini.Libs.DOST
{
    /// <summary>
    /// Data Oriented Scene Tree.
    /// </summary>
    public class Scene
    {
        public Scene()
        {
            // Create default table.
            m_archetypes[Bitmask128.Zero] = new Table(this, [], Bitmask128.Zero);
        }
     
        public Entity? Root => m_root;
        
        public Entity AddEntity(Table i_table, Entity? i_parent = null)
        {
            if (i_parent == null && m_root != null)
            {
                throw new InvalidOperationException("This scene already has a root.");
            }
            
            // Create entity.
            Rid id = Rid.NewId();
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

        public void RemoveEntity(Entity i_entity)
        {
            // If it's the root.
            if (i_entity == m_root)
            {
                // If the root is the only node just remove it.
                if (m_entities.Count == 1)
                {
                    m_root = null;
                    m_entities.Clear();
                }
                // Can't remove the root if it has children.
                else
                {
                    throw new InvalidOperationException("Can't remove root if it has children.");
                }
            }
            // If it's a child.
            else
            {
                i_entity.Parent!.UnsetChild(i_entity);
                foreach (Entity child in i_entity.Children)
                {
                    child.SetParent(i_entity.Parent);
                    i_entity.Parent.SetChild(child);
                }
            }
            
            i_entity.LeaveTree();
            i_entity.Table.Remove(i_entity);
            i_entity.Invalidate();
        }
        
        public TableQuery TQuery()
        {
            return new TableQuery(this, m_archetypes.Values, Bitmask128.Zero, Bitmask128.Zero);
        }

        public EntityQuery EQuery()
        {
            return new EntityQuery(this);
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
        private readonly Dictionary<Rid, Entity> m_entities = [];
        private Entity? m_root = null;
    }   
}