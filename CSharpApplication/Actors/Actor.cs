namespace CSharpApplication
{
    internal abstract class Actor
    {
        protected Transform transform;
        protected SpriteRenderer spriteRenderer;
        protected bool destroyed { get; private set; }

        protected Actor()
        {
            destroyed = false;
            transform = new Transform();
        }

        public SpriteRenderer GetSpriteRenderer()
        {
            return spriteRenderer;
        }

        public Transform GetTransform()
        {
            return transform;
        }
        public bool IsInRange(Transform _other)
        {
            float range = transform.scale.x;
            float dist = transform.position.Distance(_other.position);
            return dist < range;
        }

        public void Destroy()
        {
            destroyed = true;
        }
        public bool IsDestroyed()
        { 
            return destroyed; 
        }

        public virtual void Update(float dt) { }
        public virtual void OnCollisionEnter(float dt) { }
        public virtual void OnDestroy() { }
    }
}
