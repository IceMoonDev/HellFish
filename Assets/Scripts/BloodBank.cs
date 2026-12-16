using UnityEngine;

public static class BloodBank
{
    private const string TotalBloodKey = "TotalBlood";

    public static int TotalBlood => PlayerPrefs.GetInt(TotalBloodKey, 0);

    public static void AddBlood(int amount)
    {
        if (amount <= 0) return;
        PlayerPrefs.SetInt(TotalBloodKey, TotalBlood + amount);
        PlayerPrefs.Save();
    }

    public static bool SpendBlood(int cost)
    {
        if (cost <= 0 || TotalBlood < cost) return false;
        PlayerPrefs.SetInt(TotalBloodKey, TotalBlood - cost);
        PlayerPrefs.Save();
        return true;
    }

    public static void ResetBank()
    {
        PlayerPrefs.SetInt(TotalBloodKey, 0);
        PlayerPrefs.Save();
    }
}
