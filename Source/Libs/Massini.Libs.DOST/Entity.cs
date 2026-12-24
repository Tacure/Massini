
using Massini.Libs.Core;
using Massini.Libs.Core.Collections;

namespace Massini.Libs.DOST
{
    public sealed class Entity : IResettable
    {
        public Uid Id => m_id;
        
        public Scene Scene => m_scene;
        
        public Table Table => table;
        
        public Entity? Parent => m_parent;
        
        public IReadOnlyList<Entity> Children => m_children.Values;
        
        public void TryReset()
        {
            m_id = Uid.Zero;
            m_scene = null;
            table = null;
            m_parent = null;
            m_children.Clear();
        }
        
        internal void EnterTree()
        {
            
        }

        internal void LeaveTree()
        {
            
        }

        internal void SetParent(Entity? i_entity)
        {
            m_parent = i_entity;
        }
        
        internal void SetChild(Entity i_entity)
        {
            m_children[i_entity.Id] = i_entity;
        }

        internal void UnsetChild(Entity i_entity)
        {
            m_children.Remove(i_entity.Id);
        }

        internal void SetRow(int i_row)
        {
            m_row = i_row;
        }

        internal int GetRow()
        {
            return m_row;
        }

        internal void SetArchetype(Table i_table)
        {
            table = i_table;
        }

        internal Table? GetArchetype()
        {
            return table;
        }
        
        internal void Setup(Uid i_id, Scene i_scene)
        {
            m_id = i_id;
            m_scene = i_scene;
        }

        internal void Invalidate()
        {
            m_row = -1;
            m_scene = null;
            m_parent = null;
            m_children.Clear();
            table = null;
        }

        private Uid m_id;
        private int m_row;
        private Scene? m_scene;
        private Table? table;
        private Entity? m_parent = null;
        private readonly OrderedDictionary<Uid, Entity> m_children = [];
    }   
}