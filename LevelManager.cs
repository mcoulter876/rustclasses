using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Facepunch;
using Facepunch.Extend;
using Network;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x02000AD7 RID: 2775
public static class LevelManager
{
	// Token: 0x170006AF RID: 1711
	// (get) Token: 0x0600559C RID: 21916 RVA: 0x001E7B38 File Offset: 0x001E5D38
	public static bool isLoaded
	{
		get
		{
			return global::LevelManager.CurrentLevelName != null && !(global::LevelManager.CurrentLevelName == "") && !(global::LevelManager.CurrentLevelName == "Empty") && !(global::LevelManager.CurrentLevelName == "MenuBackground");
		}
	}

	// Token: 0x0600559D RID: 21917 RVA: 0x001E7B88 File Offset: 0x001E5D88
	public static bool IsValid(string strName)
	{
		return UnityEngine.Application.CanStreamedLevelBeLoaded(strName);
	}

	// Token: 0x0600559E RID: 21918 RVA: 0x001E7B90 File Offset: 0x001E5D90
	public static IEnumerator LoadLevelAsync(string strName, bool keepLoadingScreenOpen = true, bool showLoadingScreen = true)
	{
		int taskId = global::LevelManager.nextTaskId++;
		global::LevelManager.taskQueue.Enqueue(taskId);
		while (global::LevelManager.taskQueue.Peek() != taskId)
		{
			yield return null;
		}
		try
		{
			if (strName == "proceduralmap")
			{
				strName = "Procedural Map";
			}
			global::LevelManager.Log("Loading level: " + strName);
			if (!SceneManager.GetSceneByName("EmptyLastScene").IsValid())
			{
				SceneManager.CreateScene("EmptyLastScene");
			}
			List<string> list = new List<string>();
			int sceneCount = SceneManager.sceneCount;
			for (int i = 0; i < sceneCount; i++)
			{
				string name = SceneManager.GetSceneAt(i).name;
				if (global::LevelManager.<LoadLevelAsync>g__CanUnloadScene|7_0(name))
				{
					list.Add(name);
				}
			}
			int num = list.FindIndex(global::LevelManager.CurrentLevelName, StringComparer.OrdinalIgnoreCase);
			if (num >= 0)
			{
				string item = list[num];
				list.RemoveAt(num);
				list.Add(item);
			}
			List<GameObject> list2 = Pool.Get<List<GameObject>>();
			foreach (string text in list)
			{
				global::LevelManager.Log("Disabling all objects in scene: " + text);
				Scene sceneByName = SceneManager.GetSceneByName(text);
				if (!sceneByName.IsValid())
				{
					Debug.LogWarning("Cannot disable objects in scene because it was not found: " + text);
				}
				else
				{
					list2.Clear();
					sceneByName.GetRootGameObjects(list2);
					foreach (GameObject gameObject in list2)
					{
						if (!(gameObject == null))
						{
							gameObject.SetActive(false);
						}
					}
				}
			}
			Pool.FreeUnmanaged<GameObject>(ref list2);
			List<AsyncOperation> list3 = new List<AsyncOperation>();
			foreach (string text2 in list)
			{
				AsyncOperation asyncOperation = SceneManager.UnloadSceneAsync(text2);
				if (asyncOperation == null)
				{
					Debug.LogError("Failed to unload scene: " + text2);
				}
				else
				{
					global::LevelManager.Log("Unloading scene: " + text2);
					list3.Add(asyncOperation);
				}
			}
			foreach (AsyncOperation asyncOperation2 in list3)
			{
				yield return asyncOperation2;
			}
			List<AsyncOperation>.Enumerator enumerator3 = default(List<AsyncOperation>.Enumerator);
			Net.sv.Reset();
			global::LevelManager.Log("Loading scene: " + strName);
			AsyncOperation loadOp = SceneManager.LoadSceneAsync(strName, LoadSceneMode.Additive);
			if (loadOp == null)
			{
				Debug.LogError("Failed to load level: " + strName);
				yield break;
			}
			loadOp.allowSceneActivation = false;
			Scene newScene = SceneManager.GetSceneByName(strName);
			while (!loadOp.isDone)
			{
				if (loadOp.progress >= 0.9f)
				{
					global::LevelManager.Log("Level " + strName + " loaded, activating...");
					loadOp.allowSceneActivation = true;
					global::LevelManager.CurrentLevelName = strName;
				}
				yield return null;
			}
			global::LevelManager.Log("Making " + strName + " the default scene");
			SceneManager.SetActiveScene(newScene);
			global::LevelManager.Log("Level " + strName + " loaded successfully.");
			loadOp = null;
			newScene = default(Scene);
		}
		finally
		{
			global::LevelManager.taskQueue.Dequeue();
		}
		yield break;
		yield break;
	}

	// Token: 0x0600559F RID: 21919 RVA: 0x001E7BA0 File Offset: 0x001E5DA0
	public static IEnumerator UnloadLevelAsync(bool loadingScreen = true)
	{
		yield return global::LevelManager.LoadLevelAsync("Empty", false, false);
		yield break;
	}

	// Token: 0x060055A0 RID: 21920 RVA: 0x001E7BA8 File Offset: 0x001E5DA8
	private static void Log(string message)
	{
	}

	// Token: 0x060055A2 RID: 21922 RVA: 0x001E7BC0 File Offset: 0x001E5DC0
	[CompilerGenerated]
	internal static bool <LoadLevelAsync>g__CanUnloadScene|7_0(string sceneName)
	{
		if (string.Equals(sceneName, "DontDestroyOnLoad", StringComparison.OrdinalIgnoreCase) || string.Equals(sceneName, "EmptyLastScene", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (AssetBundleBackend.Enabled)
		{
			foreach (AssetSceneManifest.Entry entry in AssetSceneManifest.Current.Scenes)
			{
				if (string.Equals(sceneName, entry.Name, StringComparison.OrdinalIgnoreCase))
				{
					return false;
				}
			}
			return true;
		}
		return true;
	}

	// Token: 0x040043AF RID: 17327
	public static string CurrentLevelName;

	// Token: 0x040043B0 RID: 17328
	private static readonly Queue<int> taskQueue = new Queue<int>();

	// Token: 0x040043B1 RID: 17329
	private static int nextTaskId = 0;

	// Token: 0x040043B2 RID: 17330
	private const string emptySceneName = "EmptyLastScene";
}
