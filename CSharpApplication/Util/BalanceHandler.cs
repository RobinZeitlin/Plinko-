namespace CSharpApplication
{
    internal class BalanceHandler
    {
        protected int balance;

        public BalanceHandler(int _initialBalance)
        {
            balance = _initialBalance;
            DebugLogger.Log($"Starting Balance '${balance}'");
        }

        public void AddMoney(int _amount)
        {
            balance += _amount;
            DebugLogger.Log($"New Balance '${balance}'");
        }

        public bool RemoveMoney(int _amount)
        {
            if ((balance - _amount) >= 0)
            {
                balance -= _amount;
                return true;
            }

            DebugLogger.Warning("No more money! :L");
            return false;
        }
        public int GetBalance()
        {
            return balance;
        }
    }
}
