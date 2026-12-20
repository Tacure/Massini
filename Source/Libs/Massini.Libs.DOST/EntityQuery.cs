
namespace Massini.Libs.DOST
{
    public readonly struct EntityQuery
    {
        public IEnumerable<Entity> Enum()
        {
            if (m_scene.Root == null) yield break;
            foreach (Entity node in EnumTree(m_scene.Root))
            {
                yield return node;
            }
        }
        
        public IEnumerable<Entity> EnumReverse()
        {
            if (m_scene.Root == null) yield break;
            foreach (var node in EnumTreeReverse(m_scene.Root))
            {
                yield return node;
            }
        }
        
        internal EntityQuery(Scene i_scene)
        {
            m_scene = i_scene;
        }

        private readonly Scene m_scene;

        private static IEnumerable<Entity> EnumTree(Entity i_node)
        {
            yield return i_node;
            foreach (var childNode1 in i_node.Children)
            {
                foreach (var childNode2 in EnumTree(childNode1))
                {
                    yield return childNode2;
                }
            }
        }
        
        private static IEnumerable<Entity> EnumTreeReverse(Entity i_node)
        {
            foreach (var childNode1 in i_node.Children)
            {
                foreach (var childNode2 in EnumTreeReverse(childNode1))
                {
                    yield return childNode2;
                }
            }
            yield return i_node;
        }
    }   
}