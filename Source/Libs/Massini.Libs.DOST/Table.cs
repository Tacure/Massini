
using Massini.Libs.Core;
using Massini.Libs.Core.Collections;

namespace Massini.Libs.DOST
{
    public class Table
    {
        public Bitmask128 TypesMask => m_typesMask;
        public Scene Scene => m_scene;
        public HashSet<Type> Components => m_components;
        public IReadOnlyList<Entity> Entities => m_entities;

        public void Move(Entity i_entity, Table i_dstTable)
        {
            int srcRow = i_entity.GetRow();

            // Copy components to dst.
            foreach (Column dstCol in i_dstTable.m_columns.Values) 
            {
                if (m_columns.TryGetValue(dstCol.Type, out Column? srcCol)) 
                {
                    srcCol.Copy(srcRow, dstCol);
                }
                else 
                {
                    dstCol.AddDefault();
                }
            }

            // Add entity to destination table.
            i_dstTable.m_entities.Add(i_entity);
            int newRow = i_dstTable.m_rowCount++;
            i_entity.SetRow(newRow);
            i_entity.SetArchetype(i_dstTable);

            // Remove from source table.
            int last = --m_rowCount;

            // Remove components and compact columns.
            foreach (var col in m_columns.Values)
            {
                col.RemoveAndCompact(srcRow);
            }
            
            // Compact entity list
            if (srcRow != last)
            {
                Entity lastEnt = m_entities[last];
                lastEnt.SetRow(srcRow);
                m_entities[srcRow] = lastEnt;
            }

            m_entities.RemoveAt(last);
        }

        /// <summary>
        /// Get a reference to an entity component.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="i_entity"></param>
        /// <returns></returns>
        public ref T? Get<T>(Entity i_entity) 
            where T : IComponent
        {
            return ref ((Column<T>)m_columns[typeof(T)]).Get(i_entity.GetRow());
        }
        
        internal void Add(Entity i_entity)
        {
            i_entity.SetRow(m_rowCount++);
            i_entity.SetArchetype(this);
            m_entities.Add(i_entity);

            // Create row.
            foreach (var column in m_columns.Values) 
            {
                column.AddDefault();
            }
        }

        internal void Remove(Entity i_entity)
        {
            int freeRow = i_entity.GetRow();

            // Remove row and compact columns.
            foreach (var column in m_columns.Values) 
            {
                column.RemoveAndCompact(freeRow);
            }

            // Move last entity to removed entity.
            int last = m_entities.Count - 1;
            if (freeRow != last)
            {
                Entity lastEnt = m_entities[last];
                lastEnt.SetRow(freeRow);
                m_entities[freeRow] = lastEnt;
            }
            m_entities.RemoveAt(last);
            m_rowCount--;
        }

        internal Table(Scene i_table, HashSet<Type> i_types, Bitmask128 i_typesMask) 
        {
            m_scene = i_table;
            m_components = i_types;
            m_typesMask = i_typesMask;

            // Create columns.
            foreach (Type type in i_types) 
            {
                m_columns.Add(type, (Column)Activator.CreateInstance(typeof(Column<>).MakeGenericType(type))!);
            }
        }

        internal Span<Entity> GetEntitiesAsSpan()
        {
            return m_entities.AsSpan();
        }

        internal Span<T?> GetColumnAsSpan<T>() 
            where T : IComponent
        {
            return ((Column<T>)m_columns[typeof(T)]).AsSpan();
        }

        internal Memory<Entity> GetEntitiesAsMemory()
        {
            return m_entities.AsMemory();
        }

        internal Memory<T?> GetColumnAsMemory<T>()
            where T : IComponent
        {
            return ((Column<T>)m_columns[typeof(T)]).AsMemory();
        }

        private readonly Scene m_scene;
        private readonly DynamicArray<Entity> m_entities = [];
        private readonly HashSet<Type> m_components = [];
        private readonly Bitmask128 m_typesMask = new();
        private readonly Dictionary<Type, Column> m_columns = [];
        private int m_rowCount = 0;
    }   
}