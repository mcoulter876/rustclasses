using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000AAF RID: 2735
[CreateAssetMenu(menuName = "Rust/Game Mode Manifest")]
public class GameModeManifest : ScriptableObject
{
	// Token: 0x06005518 RID: 21784 RVA: 0x001E5148 File Offset: 0x001E3348
	public static global::GameModeManifest Get()
	{
		if (global::GameModeManifest.instance == null)
		{
			global::GameModeManifest.instance = Resources.Load<global::GameModeManifest>("GameModeManifest");
		}
		return global::GameModeManifest.instance;
	}

	// Token: 0x040042ED RID: 17133
	public static global::GameModeManifest instance;

	// Token: 0x040042EE RID: 17134
	public List<global::GameObjectRef> gameModePrefabs;
}
