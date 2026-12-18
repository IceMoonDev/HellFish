using UnityEngine;

public class StatsApplier : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init() { new GameObject("StatsApplier").AddComponent<StatsApplier>(); }

    void Start()
    {
        var fish = FindAnyObjectByType<FishController2D>();
        var eat = FindAnyObjectByType<PlayerEat>();
        if (fish != null)
        {
            fish.maxSpeed += UpgradeStats.SpeedBonus;
            fish.swimForce += UpgradeStats.SwimForceBonus;
            fish.boostCooldown = Mathf.Max(0.2f, fish.boostCooldown - UpgradeStats.BoostCooldownReduction);
        }
        if (eat != null) eat.attackDamage += UpgradeStats.DamageBonus;
    }
}
