using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public abstract class RuntimeScriptableObject : ScriptableObject
{
    static readonly List<RuntimeScriptableObject> Instances = new();
    public bool IsResetOnLoad = true;

    void OnEnable()
    {
        Instances.Add(this);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    void OnDisable()
    {
        Instances.Remove(this);
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    protected abstract void OnReset();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void ResetAllInstances()
    {
        foreach (var instance in Instances)
        {
            if (instance.IsResetOnLoad) instance.OnReset();
        }
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // For one scene for now
        foreach (var instance in Instances)
        {
            if (instance.IsResetOnLoad) instance.OnReset();
        }
    }
}