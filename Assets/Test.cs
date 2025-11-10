using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class Test : MonoBehaviour
{
    public Object1 Object1 = new();

    public Object2 Object2 = new();

    private IEnumerator Start()
    {
        yield return SceneManager.LoadSceneAsync(Object1.Object2.Scene.Name, LoadSceneMode.Additive);

        yield return new WaitForSecondsRealtime(1);

        yield return SceneManager.LoadSceneAsync(Object2.Scene.Name, LoadSceneMode.Additive);
    }
}

[Serializable]
public class Object1
{
    public Object2 Object2 = new();
}

[Serializable]
public class Object2
{
    [SerializeReference] public SceneReference Scene;
}