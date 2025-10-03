using CSharpApplication.Actors;

namespace CSharpApplication
{
    internal class Game
    {
        public static Game Instance { get; private set; }

        public SpatialGrid grid;
        public BalanceHandler balanceHandler;
        public AnalyticsHandler analyticsHandler;

        public List<Actor> currentActors = new List<Actor>();

        public Game() => StartUp();

        private void StartUp()
        {
            Instance = this;

            grid = new SpatialGrid(200f);

            DebugLogger.WriteVoid();
            DebugLogger.Log("Game Started Successfully");

            balanceHandler = new BalanceHandler(100);
            analyticsHandler = new AnalyticsHandler();

            GeneratePins();
            SpawnPayoutSlots();
        }

        public void Update()
        {
            grid.Clear();
            foreach(var actor in currentActors)
            {
                grid.Add(actor);
            }
            
            foreach (var actor in currentActors)
            {
                actor.Update(0.016f);
            }

            CleanUpActors();
        }

        public void Render(IntPtr _renderer)
        {
            foreach (var actor in currentActors)
            {
                actor.GetSpriteRenderer().Render(_renderer);
            }
        }

        private void SpawnPayoutSlots()
        {
            List<float> multipliers = new List<float>();

            const int count = 22;
            const int padding = 10;
            const int slotWidth = 20;
            const int centerWidget = 400;

            for (int i = 0;  i < count; i++)
            {
                // calculates steps away from middle we should place the slot
                int offsetIndex = (i + 1) / 2;

                int dir = (i % 2 == 0) ? -1 : 1;

                PayoutSlot slot = new PayoutSlot();

                slot.GetTransform().position.x = (centerWidget + dir * offsetIndex * (slotWidth + padding)) - (slotWidth);
                slot.GetTransform().position.y = (float)(520 - Math.Pow(1.2, i));

                slot.GetTransform().scale.x = slotWidth;
                slot.GetTransform().scale.y = 20;

                // smooth fade from center 
                // step 1 : 255, 255, 0
                // step 2 : 255, 230, 0
                // step 3 : 255, 205, 0
                // step 4 : ....

                slot.GetSpriteRenderer().color = new Color(
                    255,
                    (byte)(255 - (255 / count * i)),
                    0);

                float multiplier = (float)(0.2f + 0.1f * Math.Pow(1.3, i));
                slot.SetMultiplier(multiplier);

                int position = dir == -1 ? 0 : multipliers.Count;
                multipliers.Insert(position, multiplier);

                currentActors.Add(slot);
            }

            for (int i = 0; i < count; i++)
            {
                DebugLogger.Log(multipliers[i].ToString());
            }
        }

        public void BuyBall()
        {
            if (balanceHandler.GetBalance() <= 0)
            {
                return;
            }

            Ball ball = new Ball(this);
            ball.GetTransform().scale.x = 20;
            ball.GetTransform().position.x = 400;
            ball.GetTransform().position.y = 50;
            currentActors.Add(ball);

            if(balanceHandler.RemoveMoney(10))
            {
                DebugLogger.Log($"Bought a ball for $10. New balance '${balanceHandler.GetBalance()}'.");
            }
        }

        private void GeneratePins()
        {
            float horizontalSpacing = 65f;
            float verticalSpacing = 95;

            float centerX = 400f;
            float centerY = 100f;

            float rowCount = 8;

            for (int row = 0; row < rowCount; row++)
            {
                int count = row + 1;

                // total width
                float rowWidth = (count - 1) * horizontalSpacing;
                float rowHeight = (count - 1) * verticalSpacing;

                // starts from far left
                float startX = centerX - rowWidth / 2f;
                float startY = centerY - rowHeight / 2f;

                for (int column = 0; column < count; column++)
                {
                    Pin pin = new Pin();
                    pin.GetTransform().scale.x = 8 + (row / 1.5f);
                    pin.GetTransform().position.y = startY + row * verticalSpacing;
                    pin.GetTransform().position.x = startX + column * horizontalSpacing;
                    currentActors.Add(pin);
                }
            }
        }

        internal void CleanUpActors()
        {
            List<Actor> actorsToRemove = new List<Actor>();

            foreach (var actor in currentActors)
            {
                if (actor.IsDestroyed())
                {
                    actorsToRemove.Add(actor);
                }
            }

            foreach (var actor in actorsToRemove)
            {
                currentActors.Remove(actor);
            }
        }
    }
}
