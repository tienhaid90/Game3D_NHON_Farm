using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PlayerWallet : MonoBehaviour
{
    [SerializeField] private int currentCoins = 0;

    public int CurrentCoins => currentCoins;
    public UnityAction<int> OnCoinsChanged;

    public bool SpendCoins(int amount)
    {
        if (currentCoins < amount) return false;
        currentCoins -= amount;
        OnCoinsChanged?.Invoke(currentCoins);
        return true;
    }

    public void AddCoins(int amount)
    {
        currentCoins += amount;
        OnCoinsChanged?.Invoke(currentCoins);
    }
}
