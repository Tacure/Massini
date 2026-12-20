
using Massini.Libs.Core;

namespace Massini.Libs.DOST.Extensions
{
    public static class EntityExtensions
    {
        extension(Entity i_entity)
        {
            public bool Has<T>()
                where T : IComponent
            {
                return i_entity.Table?.Components.Contains(typeof(T)) ?? false;
            }

            public ref T? Get<T>()
                where T : IComponent
            {
                if (i_entity.Table == null)
                {
                    throw new InvalidOperationException($"Entity doesn't have a component of type {typeof(T).Name}.");
                }

                return ref i_entity.Table.Get<T>(i_entity);
            }

            public void Add<T>(in T i_component)
                where T : IComponent
            {
                if (i_entity.Table == null)
                {
                    throw new InvalidOperationException("Entity isn't valid.");
                }

                // Create mask.
                Bitmask128 mask = i_entity.Table.TypesMask;
                mask = mask.Combine(i_entity.Table.Scene.GetTypeMask(typeof(T)));

                // Get table.
                Table table = i_entity.Table.Scene.GetTable(mask);

                // Move entity.
                i_entity.Table.Move(i_entity, table);

                // Set component.
                table.Get<T>(i_entity) = i_component;
            }

            public void Remove<T>()
                where T : IComponent
            {
                if (i_entity.Table == null)
                {
                    throw new InvalidOperationException($"Entity doesn't have a component of type {typeof(T).Name}.");
                }

                // Create mask.
                Bitmask128 mask = i_entity.Table.TypesMask;
                mask = mask.Remove(i_entity.Table.Scene.GetTypeMask(typeof(T)));

                // Get table.
                Table table = i_entity.Table.Scene.GetTable(mask);

                // Move entity.
                i_entity.Table.Move(i_entity, table);
            }
        }
    }
}
