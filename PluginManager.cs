using System;
using System.Collections.Concurrent;
using UnityEngine;
using Il2CppInterop.Runtime;

using SgrYuki;

namespace MystiaExpansion;

[AutoLog]
public partial class PluginManager : MonoBehaviour
{
    public static PluginManager Instance { get; private set; }
    public static bool DEBUG => Plugin.ConfigDebug.Value;

    public PluginManager(IntPtr ptr) : base(ptr)
    {
        if (Instance != null)
        {
            Log.LogWarning($"Another instance of PluginManager already exists! Destroying this one.");
            Destroy(this);
            return;
        }
        Instance = this;
    }

    internal static GameObject Create(string name)
    {
        var gameObject = new GameObject(name);
        DontDestroyOnLoad(gameObject);

        gameObject.AddComponent(Il2CppType.Of<PluginManager>());

        return gameObject;
    }

    private void Awake()
    {
    }

    private void OnGUI()
    {

    }

    private void Update()
    {

    }

    private void FixedUpdate()
    {
        CommandScheduler.Tick();
    }

    private void OnDestroy()
    {
    }
}
