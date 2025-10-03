namespace CSharpApplication
{
    internal abstract class SpriteRenderer
    {
        public Transform transform;
        public Color color;

        public SpriteRenderer(Transform _transform)
        {
            transform = _transform;
        }

        public abstract void Render(IntPtr _renderer);
    }
}
