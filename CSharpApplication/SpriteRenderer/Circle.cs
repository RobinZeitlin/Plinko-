using SDL2;

namespace CSharpApplication
{
    internal class Circle : SpriteRenderer
    {
        protected int resolution = 10;

        public Circle(Transform _transform) : base(_transform) { }

        public override void Render(IntPtr _renderer)
        {
            SDL.SDL_SetRenderDrawColor(_renderer, color.r, color.g, color.b, 255);

            int radius = (int)transform.scale.x / 2;

            int centerX = (int)transform.position.x + radius;
            int centerY = (int)transform.position.y + radius;

            // size of each angular step
            float step = (2.0f * (float)Math.PI) / resolution;

            for (int i = 0; i < resolution; i++)
            {
                float angle1 = i * step;
                float angle2 = (i + 1) * step;

                // where horizontally from its (center + world position) is this point
                int x1 = (int)(centerX + radius * Math.Cos(angle1)) - radius;
                // where vertically from its (center + world position) is this point
                int y1 = (int)(centerY + radius * Math.Sin(angle1)) - radius;

                // next step, so we can draw a line between point 'a' and 'b'
                int x2 = (int)(centerX + radius * Math.Cos(angle2)) - radius;
                int y2 = (int)(centerY + radius * Math.Sin(angle2)) - radius;

                SDL.SDL_RenderDrawLine(_renderer, x1, y1, x2, y2);
            }
        }
    }
}
