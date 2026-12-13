using System;
using UnityEngine;

public class WalletManager : MonoBehaviour
{
    public int cash = 500;
    public event Action<int> OnCashChanged;

    public bool CanAfford(int amount)
    {
        return cash >= amount;
    }

    public bool Spend(int amount)
    {
        if(amount < 0 || cash < amount) 
        {
            return false;
        }
        cash -= amount;
        OnCashChanged?.Invoke(cash);
        return true;
    }

    public void Add(int amount)
    {
        cash += amount;
        OnCashChanged?.Invoke(cash);
    }
}
