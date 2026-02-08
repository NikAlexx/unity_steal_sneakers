using System;

public partial class GameData 
{
    public float balance = 100;
    public Action<float> OnNewBalanse;
    public static float assetPrice;
    public void SafeRemoveBalance(float amount, float assetPrice = 0)
    {
        balance -= amount;
        GameData.assetPrice += assetPrice;
        balance = MathF.Max(balance, 25 - GameData.assetPrice);
        OnNewBalanse?.Invoke(balance);
    }
    public bool HasEnoughBalance(float amount)
    {
        return balance >= amount;
    }

    public void AddBalanse(float amout, bool isAsset = false)
    {
        balance += amout;
        if (isAsset) assetPrice -= amout;
        OnNewBalanse?.Invoke(balance);
    }
}
