using OpenTK;
using OpenTK.Graphics;
using OpenTK.Graphics.OpenGL;
using OpenTK.Input;
using System;
using System.Collections.Generic;
using System.Drawing;

namespace lab_5
{
    class Window3D : GameWindow
    {
        private KeyboardState keyboardState;
        private KeyboardState previousKeyboard;
        private MouseState mouseState;
        private MouseState previousMouse;
        private Randomizer rando;
        private readonly Axes ax;
        private readonly Grid grid;
        private readonly Camera3DIsometric camera;

        private List<Objectoid> objectoidList;
        private List<Objectoid> rainOfObjects;

        private readonly Color DEFAULT_BGK_COLOR = Color.FromArgb(49,50,51);

        // CONST
        private Color DEFAULT_BACK_COLOR = Color.LightSteelBlue;
        public Window3D() : base(800, 600 , new OpenTK.Graphics.GraphicsMode(32,24,0,8))
        {
            
            VSync = VSyncMode.On;
            rando = new Randomizer();
            ax = new Axes();
            grid = new Grid();
            camera = new Camera3DIsometric();

            objectoidList = new List<Objectoid>();
            rainOfObjects = new List<Objectoid>();



            DisplayHelp();

        }
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            GL.Enable(EnableCap.DepthTest);
            GL.DepthFunc(DepthFunction.Less);

            GL.Hint(HintTarget.PointSmoothHint, HintMode.Nicest);

           
        }
        protected override void OnResize(EventArgs e) { 
            
            base.OnResize(e);

            GL.ClearColor(DEFAULT_BGK_COLOR);
            GL.Viewport(0, 0, Width, Height);

            //setam perspectiva
            Matrix4 perspective = Matrix4.CreatePerspectiveFieldOfView(MathHelper.DegreesToRadians(45f), Width / (float)Height, 1f, 1000f);
            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadMatrix(ref perspective);

            //setam camera
            camera.SetCamera();


        }
        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e);


            // LOGIC CODE
            KeyboardState currentKeyboard = Keyboard.GetState();
            MouseState currentMouse = Mouse.GetState();

            if (currentKeyboard[Key.Escape])
            {
                Exit();
            }
            if (currentKeyboard[Key.H] && !previousKeyboard[Key.H])
            {
                DisplayHelp();
            }
            if (currentKeyboard[Key.R] && !previousKeyboard[Key.R])
            {
                GL.ClearColor(DEFAULT_BGK_COLOR);
                ax.Show();
                grid.Show();
            }
            if (currentKeyboard[Key.K] && !previousKeyboard[Key.K])
            {
                ax.ToggleVisibility();
            }
            if (currentKeyboard[Key.V] && !previousKeyboard[Key.V])
            {
                grid.ToggleVisibility();
            }
            if (currentKeyboard[Key.B] && !previousKeyboard[Key.B])
            {
                Color newColor = rando.GenerateColor();
                GL.ClearColor(newColor);
            }

            // camera movement
            if (currentKeyboard[Key.W])
            {
                camera.MoveForward();
            }
            if (currentKeyboard[Key.S])
            {
                camera.MoveBackward();
            }
            if (currentKeyboard[Key.A])
            {
                camera.MoveLeft();
            }
            if (currentKeyboard[Key.D])
            {
                camera.MoveRight();
            }
            if (currentKeyboard[Key.Q])
            {
                camera.MoveUp();
            }
            if (currentKeyboard[Key.E])
            {
                camera.MoveDown();
            }

            if (currentMouse[MouseButton.Left] && !previousMouse[MouseButton.Left])
            {
                rainOfObjects.Add(new Objectoid());
            }
            if (currentMouse[MouseButton.Right] && !previousMouse[MouseButton.Right])
            {
                if (rainOfObjects.Count > 0)
                {
                    rainOfObjects.RemoveAt(rainOfObjects.Count - 1);
                }
            }

            foreach(Objectoid obj in rainOfObjects)
            {
                obj.UpdatePosition();
            }


            previousKeyboard = currentKeyboard;
            previousMouse = currentMouse;
        }
        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);

            GL.Clear(ClearBufferMask.ColorBufferBit);
            GL.Clear(ClearBufferMask.DepthBufferBit);

            // RENDER CODE
            grid.Draw();
            ax.Draw();

            foreach (Objectoid rainObj in rainOfObjects)
            {
                rainObj.Drow();
            }

            Objectoid obj = new Objectoid();
            obj.Drow();
            // END render code
            SwapBuffers();

        }
        private void DisplayHelp()
        {
            Console.WriteLine("\n     MENU");
            Console.WriteLine(" H - meniu ajutor");
            Console.WriteLine("(K) - schimbare vizibilitate sisteme de axe");
            Console.WriteLine("(R) - resetare scene de valori");
            Console.WriteLine("(B) - schimbare culoare fundal");
            Console.WriteLine("(V) - schimbare vizibilitate grid");
            Console.WriteLine("(W,A,S,D) - deplasare camera");
            Console.WriteLine("(Mouse left) - adaugare de obiecte cu gravitate");
            Console.WriteLine("(Mouse right) - stergerea obiectelor cu gravitate");
        }

    }

    
}
