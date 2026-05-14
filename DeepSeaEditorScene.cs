using System;
using UnityEngine;

// Token: 0x02000833 RID: 2099
[ExecuteAlways]
public class DeepSeaEditorScene : SingletonComponent<global::DeepSeaEditorScene>, IEditorComponent
{
	// Token: 0x17000576 RID: 1398
	// (get) Token: 0x060048E3 RID: 18659 RVA: 0x001ABE34 File Offset: 0x001AA034
	public static bool TerrainIgnoreDeepseaFlag
	{
		get
		{
			return SingletonComponent<global::DeepSeaEditorScene>.Instance != null && SingletonComponent<global::DeepSeaEditorScene>.Instance.terrainIgnoreDeepseaFlag;
		}
	}

	// Token: 0x04003523 RID: 13603
	[Tooltip("When emulating deepsea with source terrain, need to use main textures since deepsea shore textures/data don't exist yet")]
	[SerializeField]
	private bool terrainIgnoreDeepseaFlag;

	// Token: 0x04003524 RID: 13604
	private global::SpawnGroup[] spawnGroups;
}
