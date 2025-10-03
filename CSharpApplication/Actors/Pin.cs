namespace CSharpApplication
{
    internal class Pin : Actor
    {
        public Pin()
        {
            spriteRenderer = new Circle(transform);
            spriteRenderer.color = new Color(255, 255, 255);
        }
    }
}
