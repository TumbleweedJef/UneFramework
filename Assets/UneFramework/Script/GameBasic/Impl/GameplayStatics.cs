using System;
using System.Collections;
using UneFramework;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameplayStatics : Singleton<GameplayStatics>, IGameplayStatics
{
    public static bool IsGMMode = false;
    public Transform StartPoint;

    public static void RestartLevel()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentScene);
    }

    public static GameObject GetPlayer()
    {
        return GameObject.FindWithTag("Player");
    }

    public static void RegisterStartPoint(Transform startPoint)
    {
        Instance.StartPoint = startPoint;
    }

    public static Transform GetStartPoint()
    {
        // 如果 Instance.StartPoint 已经存在，则直接返回
        if (Instance.StartPoint != null)
        {
            return Instance.StartPoint;
        }

        // 否则，尝试在场景中查找 StartPoint 对象
        StartPoint[] startPoints = GameObject.FindObjectsByType<StartPoint>(FindObjectsSortMode.None);

        // 如果找到了 StartPoint 对象，返回第一个的 Transform
        if (startPoints.Length > 0)
        {
            Instance.StartPoint = startPoints[0].transform;
            return Instance.StartPoint;
        }

        Debug.LogError("场景中不存在StartPoint");
        // 如果没有找到 StartPoint 对象，返回 null
        return null;
    }

    public static void LoadSceneAsync(string sceneName, Action onComplete = null)
    {
        Instance.StartCoroutine(LoadSceneAsyncCoroutine(sceneName, onComplete));
    }

    public static IActor GetActor(GameObject go)
    {
        return go.GetComponent<Actor>();
    }

    private static IEnumerator LoadSceneAsyncCoroutine(string sceneName, Action onComplete)
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        if (asyncLoad != null)
        {
            asyncLoad.allowSceneActivation = false;

            while (!asyncLoad.isDone)
            {
                if (asyncLoad.progress >= 0.9f)
                {
                    asyncLoad.allowSceneActivation = true;
                }

                yield return null;
            }
        }

        onComplete?.Invoke();
    }
}