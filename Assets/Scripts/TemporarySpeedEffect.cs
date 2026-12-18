using UnityEngine;
using System.Collections;

public class TemporarySpeedEffect : MonoBehaviour
{
    public static void Apply(FishController2D fish, float amount, float duration)
    {
        var effect = fish.gameObject.AddComponent<TemporarySpeedEffect>();
        effect.StartCoroutine(effect.Run(fish, amount, duration));
    }

    private IEnumerator Run(FishController2D fish, float amount, float duration)
    {
        float before = fish.maxSpeed;
        fish.maxSpeed = Mathf.Max(0.5f, before + amount); // évite une vitesse nulle ou négative
        float applied = fish.maxSpeed - before;

        yield return new WaitForSeconds(duration);

        fish.maxSpeed -= applied; // annule exactement l'effet, sans toucher aux bonus permanents
        Destroy(this);
    }
}