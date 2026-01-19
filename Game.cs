using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Hello_Triangle
{
    internal class Game : GameWindow
    {
        Model _rubyModel;
        Shader _rubyShader;

        Camera _camera;

        private bool _firstMove = true;
        private Vector2 _lastPos;

        Vector3 _lightPos = new Vector3(2.0f, 3.0f, 2.0f);
        int _lightVAO;
        Shader _lightShader;

        public Game(int width, int height, string title) : base(GameWindowSettings.Default, new NativeWindowSettings() { ClientSize = (width, height), Title = title }) { }

        protected override void OnLoad()
        {
            base.OnLoad();

            _lightShader = new Shader("../../../Shaders/light.vert", "../../../Shaders/light.frag");

            float[] cubeVertices = {
                // Back face
                -0.5f, -0.5f, -0.5f,
                 0.5f, -0.5f, -0.5f,
                 0.5f,  0.5f, -0.5f,
                 0.5f,  0.5f, -0.5f,
                -0.5f,  0.5f, -0.5f,
                -0.5f, -0.5f, -0.5f,

                // Front face
                -0.5f, -0.5f,  0.5f,
                 0.5f, -0.5f,  0.5f,
                 0.5f,  0.5f,  0.5f,
                 0.5f,  0.5f,  0.5f,
                -0.5f,  0.5f,  0.5f,
                -0.5f, -0.5f,  0.5f,

                // Left face
                -0.5f,  0.5f,  0.5f,
                -0.5f,  0.5f, -0.5f,
                -0.5f, -0.5f, -0.5f,
                -0.5f, -0.5f, -0.5f,
                -0.5f, -0.5f,  0.5f,
                -0.5f,  0.5f,  0.5f,

                // Right face
                 0.5f,  0.5f,  0.5f,
                 0.5f,  0.5f, -0.5f,
                 0.5f, -0.5f, -0.5f,
                 0.5f, -0.5f, -0.5f,
                 0.5f, -0.5f,  0.5f,
                 0.5f,  0.5f,  0.5f,

                // Bottom face
                -0.5f, -0.5f, -0.5f,
                 0.5f, -0.5f, -0.5f,
                 0.5f, -0.5f,  0.5f,
                 0.5f, -0.5f,  0.5f,
                -0.5f, -0.5f,  0.5f,
                -0.5f, -0.5f, -0.5f,

                // Top face
                -0.5f,  0.5f, -0.5f,
                 0.5f,  0.5f, -0.5f,
                 0.5f,  0.5f,  0.5f,
                 0.5f,  0.5f,  0.5f,
                -0.5f,  0.5f,  0.5f,
                -0.5f,  0.5f, -0.5f
            };

            int vbo = GL.GenBuffer();
            _lightVAO = GL.GenVertexArray();

            GL.BindVertexArray(_lightVAO);
            GL.BindBuffer(BufferTarget.ArrayBuffer, vbo);
            GL.BufferData(BufferTarget.ArrayBuffer, cubeVertices.Length * sizeof(float), cubeVertices, BufferUsageHint.StaticDraw);

            GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 3 * sizeof(float), 0);
            GL.EnableVertexAttribArray(0);


            GL.Enable(EnableCap.DepthTest);
            GL.Enable(EnableCap.Blend);
            GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);

            GL.ClearColor(0.05f, 0.05f, 0.1f, 1.0f);

            _rubyModel = new Model("../../../Resources/Ruby.fbx");
            _rubyShader = new Shader("../../../Shaders/ruby.vert", "../../../Shaders/ruby.frag");


            _camera = new Camera(Vector3.UnitZ * 3, Size.X / (float)Size.Y);

            CursorState = CursorState.Grabbed;

        }

        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e);

            if (!IsFocused)
            {
                return;
            }

            var input = KeyboardState;

            if (input.IsKeyDown(Keys.Escape))
            {
                Close();
            }

            const float cameraSpeed = 1.5f;
            const float sensitivity = 0.2f;

            if (input.IsKeyDown(Keys.W))
            {
                _camera.Position += _camera.Front * cameraSpeed * (float)e.Time; // Forward
            }
            if (input.IsKeyDown(Keys.S))
            {
                _camera.Position -= _camera.Front * cameraSpeed * (float)e.Time; // Backwards
            }
            if (input.IsKeyDown(Keys.A))
            {
                _camera.Position -= _camera.Right * cameraSpeed * (float)e.Time; // Left
            }
            if (input.IsKeyDown(Keys.D))
            {
                _camera.Position += _camera.Right * cameraSpeed * (float)e.Time; // Right
            }
            if (input.IsKeyDown(Keys.E))
            {
                _camera.Position += _camera.Up * cameraSpeed * (float)e.Time; // Up
            }
            if (input.IsKeyDown(Keys.Q))
            {
                _camera.Position -= _camera.Up * cameraSpeed * (float)e.Time; // Down
            }

            var mouse = MouseState;

            if (_firstMove)
            {
                _lastPos = new Vector2(mouse.X, mouse.Y);
                _firstMove = false;
            }
            else
            {
                var deltaX = mouse.X - _lastPos.X;
                var deltaY = mouse.Y - _lastPos.Y;
                _lastPos = new Vector2(mouse.X, mouse.Y);

                _camera.Yaw += deltaX * sensitivity;
                _camera.Pitch -= deltaY * sensitivity;
            }
        }

        protected override void OnRenderFrame(FrameEventArgs args)
        {
            base.OnRenderFrame(args);

            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            // Draw the light cube
            _lightShader.Use();

            Matrix4 lightModel =
                Matrix4.CreateScale(0.2f) *
                Matrix4.CreateTranslation(_lightPos);

            _lightShader.SetMatrix4("model", lightModel);
            _lightShader.SetMatrix4("view", _camera.GetViewMatrix());
            _lightShader.SetMatrix4("projection", _camera.GetProjectionMatrix());

            GL.BindVertexArray(_lightVAO);
            GL.DrawArrays(PrimitiveType.Triangles, 0, 36);

            // Draw the ruby with custom shader
            _rubyShader.Use();

            // Set camera position
            _rubyShader.SetVector3("viewPos", _camera.Position);
            
            // Set light properties
            _rubyShader.SetVector3("lightPos", _lightPos);
            _rubyShader.SetVector3("lightColor", new Vector3(1.0f, 1.0f, 1.0f)); // White light
            
            // Set ruby material properties
            _rubyShader.SetVector3("rubyColor", new Vector3(0.8f, 0.1f, 0.15f)); // Deep red color
            _rubyShader.SetFloat("shininess", 128.0f);        // Very shiny
            _rubyShader.SetFloat("glassiness", 0.2f);         // Glass-like effect (reduced from 0.6)
            _rubyShader.SetFloat("emissionStrength", 0.6f);   // Self-illumination (increased from 0.3)

            // Rotate ruby: X rotation (90 degrees to stand upright) + Y rotation (slow spin for presentation)
            Matrix4 model = Matrix4.CreateRotationX(MathHelper.DegreesToRadians(90)) * 
                           Matrix4.CreateRotationY((float)args.Time * 0.5f) * 
                           Matrix4.CreateScale(0.5f);

            _rubyShader.SetMatrix4("model", model);
            _rubyShader.SetMatrix4("view", _camera.GetViewMatrix());
            _rubyShader.SetMatrix4("projection", _camera.GetProjectionMatrix());

            _rubyModel.Draw(_rubyShader);

            SwapBuffers();
        }

        protected override void OnMouseWheel(MouseWheelEventArgs e)
        {
            base.OnMouseWheel(e);

            _camera.Fov -= e.OffsetY;
        }


        protected override void OnFramebufferResize(FramebufferResizeEventArgs e)
        {
            base.OnFramebufferResize(e);

            GL.Viewport(0, 0, e.Width, e.Height);
        }

    }
}
