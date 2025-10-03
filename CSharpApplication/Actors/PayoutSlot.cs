namespace CSharpApplication.Actors
{
    internal class PayoutSlot : Actor
    {
        protected float multiplier;

        private bool bAnimating = false;

        public PayoutSlot()
        {
            spriteRenderer = new Circle(transform);
            spriteRenderer.color = new Color(0, 255, 0);
        }

        public void OnCollisionEnter()
        {
            BalanceHandler balanceHandler = Game.Instance.balanceHandler;

            // '10' being the hardcoded cost of a ball
            int newBalance = (int)(10 * multiplier);

            balanceHandler.AddMoney(newBalance);

            Game.Instance.analyticsHandler.AddData(multiplier);

            ScaleUpAndDown();
        }

        public async void ScaleUpAndDown()
        {
            if (bAnimating)
            {
                return;
            }

            var originalScale = transform.scale;

            transform.scale.x += 10f;
            bAnimating = true;

            await Task.Delay(200);

            bAnimating = false;
            transform.scale = originalScale;
        }

        public void SetMultiplier(float _multiplier)
        {
            multiplier = _multiplier;
        }
        public float GetMultiplier()
        {
            return multiplier;
        }
    }
}
