using CSharpApplication.Actors;

namespace CSharpApplication
{
    internal class Ball : Actor
    {
        public Vector2 velocity = new Vector2(0, 0);

        private Game game;
        private Random random = new Random();

        public Ball(Game _game)
        {
            game = _game;
            spriteRenderer = new Circle(transform);
            spriteRenderer.color = new Color(67, 137, 182);
        }

        public override void Update(float dt)
        {
            // gravity
            velocity.y += 1.81f * dt;

            transform.position.x += velocity.x * dt;
            transform.position.y += velocity.y * dt;

            // slight constant decrease in velocity
            velocity.x *= 0.998f;
            velocity.y *= 0.998f;

            OnCollisionEnter(dt);
        }

        public override void OnCollisionEnter(float dt)
        {
            var nearbyActors = game.grid.GetNearby(this);

            foreach (var actor in nearbyActors)
            {
                if (actor == this)
                {
                    continue;
                }

                Transform otherTransform = actor.GetTransform();

                if (!IsInRange(otherTransform))
                {
                    continue;
                }

                switch (actor)
                {
                    case Pin:
                    {
                        Bounce(dt, otherTransform);
                        break;
                    }

                    case PayoutSlot payoutSlot:
                    {
                        payoutSlot.OnCollisionEnter();
                        Destroy();
                        break;
                    }

                    case Ball:
                    {
                        break;
                    }

                    default:
                    {
                        throw new NotImplementedException();
                    }
                }
            }
        }

        private void Bounce(float dt, Transform _otherTransform)
        {
            Vector2 vectorLength = transform.position - _otherTransform.position;
            float dist = transform.position.Distance(_otherTransform.position);

            float range = transform.scale.x;
            float strength = (range - dist) / range;

            // calculate distance basedo on range, so the further away the higher the bounce...
            velocity.x += vectorLength.x / dist * strength;
            velocity.y += vectorLength.y / dist * strength;

            // random number between -0.5f and 0.5f * 0.03f to get a slight random force on the x axis.
            velocity.x += ((float)random.NextDouble() - 0.5f) * 0.03f;
        }
    }
}
