using Massini.Libs.Core;

namespace Massini.Libs.DOST
{
    public readonly partial struct TableQuery
    {
        public TableQuery Without<T>()
            where T : IComponent
        {
            return new TableQuery(m_scene, m_tables, m_exclude.Combine(m_scene.GetTypeMask(typeof(T))), m_includeSome);
        }

        public TableQuery Without<T1, T2>()
            where T1 : IComponent
            where T2 : IComponent
        {
            Bitmask128 exclude = m_exclude;
            exclude = exclude.Combine(m_scene.GetTypeMask(typeof(T1)));
            exclude = exclude.Combine(m_scene.GetTypeMask(typeof(T2)));
            return new TableQuery(m_scene, m_tables, exclude, m_includeSome);
        }

        public TableQuery WithSome<T>()
            where T : IComponent
        {
            return new TableQuery(m_scene, m_tables, m_exclude, m_includeSome.Combine(m_scene.GetTypeMask(typeof(T))));
        }

        public TableQuery WithSome<T1, T2>()
            where T1 : IComponent
            where T2 : IComponent
        {
            Bitmask128 includeSome = m_includeSome;
            includeSome = includeSome.Combine(m_scene.GetTypeMask(typeof(T1)));
            includeSome = includeSome.Combine(m_scene.GetTypeMask(typeof(T2)));
            return new TableQuery(m_scene, m_tables, m_exclude, includeSome);
        }

        internal TableQuery(Scene i_scene, IEnumerable<Table> i_archetypes, Bitmask128 i_exclude, Bitmask128 i_includeSome)
        {
            m_scene = i_scene;
            m_tables = i_archetypes;
            m_exclude = i_exclude;
            m_includeSome = i_includeSome;
        }

        private readonly Scene m_scene;
        private readonly IEnumerable<Table> m_tables;
        private readonly Bitmask128 m_exclude = Bitmask128.Zero;
        private readonly Bitmask128 m_includeSome = Bitmask128.Zero;

        private bool CheckTableAgainstRules(Bitmask128 i_include, Table i_table)
        {
            return
                i_include.SubsetOf(i_table.TypesMask) &&
                !m_exclude.Overlap(i_table.TypesMask) &&
                (m_includeSome.Overlap(i_table.TypesMask) || m_includeSome.Equals(Bitmask128.Zero));
        }
    }

    public readonly partial struct TableQuery
    {
        public IEnumerable<(Memory<Entity> Entities, Memory<T1?> Column1)> Pick<T1>()
            where T1 : IComponent
        {
            Bitmask128 include = Bitmask128.Zero;
            include = include.Combine(m_scene.GetTypeMask(typeof(T1)));

            foreach (Table table in m_tables)
            {
                if (!CheckTableAgainstRules(include, table)) continue;

                Memory<Entity> entities = table.GetEntitiesAsMemory();
                Memory<T1?> column1 = table.GetColumnAsMemory<T1>();
                yield return (entities, column1);
            }
        }
        
        public IEnumerable<(Memory<Entity> Entities, Memory<T1?> Column1, Memory<T2?> Column2)> Pick<T1, T2>()
            where T1 : IComponent
            where T2 : IComponent
        {
            Bitmask128 include = Bitmask128.Zero;
            include = include.Combine(m_scene.GetTypeMask(typeof(T1)));
            include = include.Combine(m_scene.GetTypeMask(typeof(T2)));

            foreach (Table table in m_tables)
            {
                if (!CheckTableAgainstRules(include, table)) continue;

                Memory<Entity> entities = table.GetEntitiesAsMemory();
                Memory<T1?> column1 = table.GetColumnAsMemory<T1>();
                Memory<T2?> column2 = table.GetColumnAsMemory<T2>();
                yield return (entities, column1, column2);
            }
        }

        public IEnumerable<(Memory<Entity> Entities, Memory<T1?> Column1, Memory<T2?> Column2, Memory<T3?> Column3)>Pick<T1, T2, T3>()
            where T1 : IComponent
            where T2 : IComponent
            where T3 : IComponent
        {
            Bitmask128 include = Bitmask128.Zero;
            include = include.Combine(m_scene.GetTypeMask(typeof(T1)));
            include = include.Combine(m_scene.GetTypeMask(typeof(T2)));
            include = include.Combine(m_scene.GetTypeMask(typeof(T3)));
            
            foreach (Table table in m_tables)
            {
                if (!CheckTableAgainstRules(include, table)) continue;

                Memory<Entity> entities = table.GetEntitiesAsMemory();
                Memory<T1?> column1 = table.GetColumnAsMemory<T1>();
                Memory<T2?> column2 = table.GetColumnAsMemory<T2>();
                Memory<T3?> column3 = table.GetColumnAsMemory<T3>();
                yield return (entities, column1, column2, column3);
            }
        }
    }
}