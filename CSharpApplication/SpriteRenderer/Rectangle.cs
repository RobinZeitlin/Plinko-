using SDL2;

namespace CSharpApplication
{
    internal class Rectangle : SpriteRenderer
    {
        public Rectangle(Transform _transform) : base(_transform) { }

        public override void Render(IntPtr _renderer)
        {
            SDL.SDL_SetRenderDrawColor(_renderer, color.r, color.g, color.b, 255);

            SDL.SDL_Rect rect = new SDL.SDL_Rect(); 
            rect.x = (int)transform.position.x;
            rect.y = (int)transform.position.y;
            rect.w = (int)transform.scale.x;
            rect.h = (int)transform.scale.y;

            SDL.SDL_RenderDrawRect(_renderer, ref rect);
        }
    }
}
