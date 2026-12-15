using UnityEngine;
using UnityEngine.UI;
using System;
using Unity.Scripting.LifecycleManagement;

[AutoStaticsCleanup]
public partial class ButtonScript : MonoBehaviour
{
    public Button bouton;
    public int degats = 10;
    public static event Action<int> OnDegatsChanges;

    void Start()
    {
        bouton.onClick.AddListener(() => OnDegatsChanges?.Invoke(degats));
    }
}