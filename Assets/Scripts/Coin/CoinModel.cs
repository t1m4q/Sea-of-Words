using System;

public class CoinModel
{
    public int Balance { get; private set; }

    public event Action<int> BalanceChanged;

    public void AddCoins(int amount)
    {
        if (amount <= 0)
            return;

        Balance += amount;
        BalanceChanged?.Invoke(Balance);
    }
}