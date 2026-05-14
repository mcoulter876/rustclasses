using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x02001036 RID: 4150
public class ChildrenFromScene : MonoBehaviour
{
	// Token: 0x06006A6B RID: 27243 RVA: 0x0026A018 File Offset: 0x00268218
	private IEnumerator Start()
	{
		Debug.LogWarning("WARNING: CHILDRENFROMSCENE(" + this.SceneName + ") - WE SHOULDN'T BE USING THIS SHITTY COMPONENT NOW WE HAVE AWESOME PREFABS", base.gameObject);
		if (!SceneManager.GetSceneByName(this.SceneName).isLoaded)
		{
			yield return SceneManager.LoadSceneAsync(this.SceneName, LoadSceneMode.Additive);
		}
		Scene sceneByName = SceneManager.GetSceneByName(this.SceneName);
		foreach (GameObject gameObject in sceneByName.GetRootGameObjects())
		{
			gameObject.transform.SetParent(base.transform, false);
			gameObject.Identity(true);
			RectTransform rectTransform = gameObject.transform as RectTransform;
			if (rectTransform)
			{
				rectTransform.pivot = Vector2.zero;
				rectTransform.anchoredPosition = Vector2.zero;
				rectTransform.anchorMin = Vector2.zero;
				rectTransform.anchorMax = Vector2.one;
				rectTransform.sizeDelta = Vector2.one;
			}
			SingletonComponent[] componentsInChildren = gameObject.GetComponentsInChildren<SingletonComponent>(true);
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				componentsInChildren[j].SingletonSetup();
			}
			if (this.StartChildrenDisabled)
			{
				gameObject.SetActive(false);
			}
		}
		SceneManager.UnloadSceneAsync(sceneByName);
		yield break;
	}

	// Token: 0x04005B80 RID: 23424
	public string SceneName;

	// Token: 0x04005B81 RID: 23425
	public bool StartChildrenDisabled;
}
