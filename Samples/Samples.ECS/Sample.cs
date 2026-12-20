
using Massini.Libs.Core;
using Massini.Libs.Core.Math.Primitives;
using Massini.Libs.DOST;
using Massini.Libs.DOST.Extensions;
using Raylib_cs;
using Samples.Common.Raylib;
using Entity = Massini.Libs.DOST.Entity;
using Rl = Raylib_cs.Raylib;
using Table = Massini.Libs.DOST.Table;

namespace Samples.ECS
{
    public class Sample : RaylibSample
    {
        protected override string Name => "ECS";

        protected override void OnInit()
        {
            base.OnInit();

            Entity root = m_scene.AddEntity(m_scene.GetTable());
            
            SpawnObject(new Vec3<float>(0), "Child 1", root);
            SpawnObject(new Vec3<float>(20), "Child 2", root);
            SpawnObject(new Vec3<float>(40), "Child 3", root);
        }

        protected override void OnUpdate(TimeSpan i_deltaTime)
        {
            base.OnUpdate(i_deltaTime);
            
            foreach (var table in m_scene.TQuery().Enum<TransformComponent>())
            {
                Span<Entity> entities = table.Entities.Span;
                Span<TransformComponent> transforms = table.Column1.Span;
                for (int i = 0; i < entities.Length; i++)
                {
                    ref TransformComponent transform = ref transforms[i];
                    transform.p_position += (float)(10.0f * i_deltaTime.TotalSeconds);
                }
            }
        }

        protected override void OnDraw(TimeSpan i_deltaTime)
        {
            Rl.BeginDrawing();
            Rl.ClearBackground(Color.Black);
            Rl.BeginMode2D(new Camera2D()
            {
                Offset = new(GetWindowSize().p_x / 2, GetWindowSize().p_y / 2),
                Rotation = 0.0f,
                Target = default,
                Zoom = 1.0f,
            });

            foreach (var table in m_scene.TQuery().Enum<TransformComponent>())
            {
                Span<Entity> entities = table.Entities.Span;
                Span<TransformComponent> transforms = table.Column1.Span;
                for (int i = 0; i < entities.Length; i++)
                {
                    Entity entity = entities[i];
                    ref TransformComponent transform = ref transforms[i];
                    Rl.DrawCircle((int)transform.p_position.p_x, (int)transform.p_position.p_y, 10.0f, Color.Red);
                }
            }

            foreach (var entity in m_scene.EQuery().Enum())
            {
                Console.WriteLine(entity.Id);
            }
            
            Rl.EndDrawing();
        }
        
        private readonly Scene m_scene = new();

        private void SpawnObject(Vec3<float> i_position, string i_tag, Entity? i_parent = null)
        {
            Entity entity = m_scene.AddEntity(m_scene.GetTable(), i_parent);
            entity.Add(new TransformComponent()
            {
                p_position = i_position,
            });
            entity.Add(new TagComponent()
            {
                p_tag = i_tag,
            });
        }
    }   
}