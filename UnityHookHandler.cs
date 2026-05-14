using System;
using UnityEngine;

// Token: 0x02001281 RID: 4737
public class UnityHookHandler : SingletonComponent<global::UnityHookHandler>
{
	// Token: 0x06006EF1 RID: 28401 RVA: 0x00275CFC File Offset: 0x00273EFC
	public static void EnsureCreated()
	{
		if (SingletonComponent<global::UnityHookHandler>.Instance == null)
		{
			global::UnityHookHandler.CreateInstance();
		}
	}

	// Token: 0x06006EF2 RID: 28402 RVA: 0x00275D10 File Offset: 0x00273F10
	private static void CreateInstance()
	{
		GameObject gameObject = new GameObject("UnityHookHandler");
		gameObject.AddComponent<global::UnityHookHandler>();
		gameObject.AddComponent<global::PreUpdateHook>();
		gameObject.AddComponent<global::PostUpdateHook>();
		UnityEngine.Object.DontDestroyOnLoad(gameObject);
		global::PerformanceMetrics.Setup();
		Debug.Log("Setup unity update hooks");
	}
}
