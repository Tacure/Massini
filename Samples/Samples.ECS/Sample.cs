
using Massini.Libs.Core;
using Massini.Libs.Core.Math;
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
        protected readonly Vec3<float> Red = new Vec3<float>(1.0f, 0.0f, 0.0f);
        protected readonly Vec3<float> Green = new Vec3<float>(0.0f, 1.0f, 0.0f);
        
        protected override string Name => "ECS";

        protected override void OnInit()
        {
            base.OnInit();

            Entity root = m_scene.CreateEntity(m_scene.GetTable(), Uid.NewId());
            root.Add(new TagComponent()
            {
                p_tag = "Root",
            });
            
            // Player.
            Entity player = SpawnObject(new Vec3<float>(0), "Player", Green, root);
            // Enemies.
            Entity enemy1 = SpawnObject(new Vec3<float>(-100), "Enemy 1", Red, root);
            enemy1.Add(new EnemyComponent()
            {
                p_target = new EntityRef(player),
            });
            Entity enemy2 = SpawnObject(new Vec3<float>(100), "Enemy 2", Red, root);
            enemy2.Add(new EnemyComponent()
            {
                p_target = new EntityRef(player),
            });
        }

        protected override void OnUpdate(TimeSpan i_deltaTime)
        {
            base.OnUpdate(i_deltaTime);

            foreach (var table in m_scene.Query().Without<EnemyComponent>().Pick<TransformComponent>())
            {
                Span<Entity> entities = table.Entities.Span;
                Span<TransformComponent> transforms = table.Column1.Span;
                for (int i = 0; i < entities.Length; i++)
                {
                    ref Entity entity = ref entities[i];
                    ref TransformComponent transform = ref transforms[i];
                    
                    // Move player in a circular motion around the center point driven by the time.
                    float time = (float)Raylib_cs.Raylib.GetTime();
                    float sin = Rad<float>.Sin(new Rad<float>(time));
                    float cos = Rad<float>.Cos(new Rad<float>(time));
                    float radius = 200.0f;
                    transform.p_position = new Vec3<float>(sin * radius, cos * radius, 0);
                }
            }
            
            foreach (var table in m_scene.Query().Pick<EnemyComponent, TransformComponent>())
            {
                Span<Entity> entities = table.Entities.Span;
                Span<EnemyComponent> enemies = table.Column1.Span;
                Span<TransformComponent> transforms = table.Column2.Span;
                for (int i = 0; i < entities.Length; i++)
                {
                    ref EnemyComponent enemy = ref enemies[i];
                    ref TransformComponent transform = ref transforms[i];
                    
                    // Get target entity.
                    if (!m_scene.TryGetEntity(enemy.p_target, out Entity? target))
                    {
                        continue;
                    }
                    
                    // Get target transform.
                    ref TransformComponent targetTransform = ref target.Get<TransformComponent>();
                    
                    // Move towards the target.
                    transform.p_position = Vec3<float>.MoveTowards(transform.p_position, targetTransform.p_position, (float)i_deltaTime.TotalSeconds * 20.0f, out _);                    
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

            foreach (var table in m_scene.Query().Pick<ColorComponent, TagComponent, TransformComponent>())
            {
                Span<Entity> entities = table.Entities.Span;
                Span<ColorComponent> colors = table.Column1.Span;
                Span<TagComponent> tags = table.Column2.Span;
                Span<TransformComponent> transforms = table.Column3.Span;
                for (int i = 0; i < entities.Length; i++)
                {
                    Entity entity = entities[i];
                    ref ColorComponent color = ref colors[i];
                    ref TagComponent tag = ref tags[i];
                    ref TransformComponent transform = ref transforms[i];
                    Rl.DrawCircle((int)transform.p_position.p_x, (int)transform.p_position.p_y, 10.0f, new Color(color.p_color.p_x, color.p_color.p_y, color.p_color.p_z));
                    Rl.DrawText(tag.p_tag, (int)transform.p_position.p_x, (int)transform.p_position.p_y, 10, Color.White);
                }
            }

            foreach (var entity in m_scene.Tree().EnumTopBottom())
            {
                ref TagComponent tag = ref entity.Get<TagComponent>();
                Console.WriteLine(tag.p_tag);
            }
            
            Rl.EndDrawing();
        }
        
        private readonly Scene m_scene = new();

        private Entity SpawnObject(Vec3<float> i_position, string i_tag, Vec3<float> i_color, Entity? i_parent = null)
        {
            Entity entity = m_scene.CreateEntity(m_scene.GetTable(), Uid.NewId(), i_parent: i_parent);
            entity.Add(new TransformComponent()
            {
                p_position = i_position,
            });
            entity.Add(new TagComponent()
            {
                p_tag = i_tag,
            });
            entity.Add(new ColorComponent()
            {
                p_color = i_color,
            });
            return entity;
        }
    }   
}