using UnityEngine;
using UnityEngine.SceneManagement;

public static class StatsApplyer
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Init()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "Game") return;

        var fish = Object.FindAnyObjectByType<FishController2D>();
        var eat = Object.FindAnyObjectByType<PlayerEat>();

       if (fish != null)
        {
            var rb = fish.GetComponent<Rigidbody>();
            if (rb != null)
            {
                Debug.Log("reduceDampling");
                rb.linearDamping = Mathf.Max(0.1f, rb.linearDamping - UpgradeStats.SpeedBonus);
            }

           fish.boostCooldown = Mathf.Max(0.2f, fish.boostCooldown - UpgradeStats.BoostCooldownReduction);
           fish.maxSpeed += UpgradeStats.SpeedBonus;

        }

        if (eat != null)
        {
          eat.attackDamage += UpgradeStats.DamageBonus;
            Debug.Log("Damage = " + eat.attackDamage);
        }
    }
}