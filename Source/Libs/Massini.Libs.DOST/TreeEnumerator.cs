
namespace Massini.Libs.DOST
{
    public readonly struct TreeEnumerator
    {
        /// <summary>
        /// Traverse left to right, from bottom to top.
        /// </summary>
        public IEnumerable<Entity> EnumBottomTop()
        {
            if (m_root == null) yield break;
            foreach (Entity node in EnumTree(m_root))
            {
                yield return node;
            }
        }
        
        /// <summary>
        /// Traverse left to right, from top to bottom.
        /// </summary>
        public IEnumerable<Entity> EnumTopBottom()
        {
            if (m_root == null) yield break;
            foreach (var node in EnumTreeReverse(m_root))
            {
                yield return node;
            }
        }
        
        internal TreeEnumerator(Entity? i_root)
        {
            m_root = i_root;
        }

        private readonly Entity? m_root;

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