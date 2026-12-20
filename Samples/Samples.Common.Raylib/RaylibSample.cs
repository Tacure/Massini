using System.Numerics;
using Massini.Libs.Core.Math.Primitives;
using Raylib_cs;
using Rl = Raylib_cs.Raylib;

namespace Samples.Common.Raylib
{
    public abstract class RaylibSample
    {
        public void Run()
        {
            Rl.SetConfigFlags(ConfigFlags.ResizableWindow);
            Rl.InitWindow(800, 600, Name);

            OnInit();
            
            while (!m_stop)
            {
                Rl.PollInputEvents();
                if (Rl.WindowShouldClose())
                {
                    Quit();
                }
                
                TimeSpan dt = TimeSpan.FromSeconds(Rl.GetFrameTime());
                
                OnUpdate(dt);
                OnDraw(dt);
            }
            
            OnQuit();
            
            Rl.CloseWindow();
        }
        
        protected abstract string Name { get; }

        protected void Quit()
        {
            m_stop = true;
        }

        protected Vec2<float> GetWindowSize()
        {
            int width = Rl.GetRenderWidth();
            int height = Rl.GetRenderHeight();
            return new Vec2<float>(width, height);
        }
        
        protected virtual void OnInit() {}
        
        protected virtual void OnUpdate(TimeSpan i_deltaTime) {}

        protected virtual void OnDraw(TimeSpan i_deltaTime)
        {
            Rl.BeginDrawing();
            Rl.ClearBackground(Color.Black);
            Rl.EndDrawing();
        }
        
        protected virtual void OnQuit() {}

        private bool m_stop = false;
    }   
}