using UnityEngine;
using System.Collections;

public class TemporarySpeedEffect : MonoBehaviour
{
    public static void Apply(FishController2D fish, float multiplier, float duration)
    {
        var effect = fish.gameObject.AddComponent<TemporarySpeedEffect>();
        effect.StartCoroutine(effect.Run(fish, multiplier, duration));
    }

    private IEnumerator Run(FishController2D fish, float multiplier, float duration)
    {
        multiplier = Mathf.Max(0.1f, multiplier);

        float speedDelta = fish.maxSpeed * (multiplier - 1f);
        float forceDelta = fish.swimForce * (multiplier - 1f);

        fish.maxSpeed += speedDelta;
        fish.swimForce += forceDelta;

        Debug.Log($"Effet vitesse x{multiplier} : maxSpeed = {fish.maxSpeed}, swimForce = {fish.swimForce}");

        yield return new WaitForSeconds(duration);

        fish.maxSpeed -= speedDelta;
        fish.swimForce -= forceDelta;
        Destroy(this);
    }
}