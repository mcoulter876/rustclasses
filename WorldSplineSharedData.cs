using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020012D4 RID: 4820
[CreateAssetMenu(menuName = "Scriptable Object/Vehicles/WorldSpline Shared Data", fileName = "WorldSpline Prefab Shared Data")]
public class WorldSplineSharedData : ScriptableObject
{
	// Token: 0x170008B8 RID: 2232
	// (get) Token: 0x0600708F RID: 28815 RVA: 0x0027DF6C File Offset: 0x0027C16C
	public static global::WorldSplineSharedData instance
	{
		get
		{
			if (global::WorldSplineSharedData._instance == null)
			{
				global::WorldSplineSharedData._instance = Resources.Load<global::WorldSplineSharedData>("WorldSpline Prefab Shared Data");
			}
			return global::WorldSplineSharedData._instance;
		}
	}

	// Token: 0x06007090 RID: 28816 RVA: 0x0027DF90 File Offset: 0x0027C190
	public static bool TryGetDataFor(global::WorldSpline worldSpline, out global::WorldSplineData data)
	{
		if (global::WorldSplineSharedData.instance == null)
		{
			Debug.LogError("No instance of WorldSplineSharedData found.");
			data = null;
			return false;
		}
		if (worldSpline.dataIndex < 0 || worldSpline.dataIndex >= global::WorldSplineSharedData.instance.dataList.Count)
		{
			data = null;
			return false;
		}
		data = global::WorldSplineSharedData.instance.dataList[worldSpline.dataIndex];
		return true;
	}

	// Token: 0x04006902 RID: 26882
	[SerializeField]
	private List<global::WorldSplineData> dataList;

	// Token: 0x04006903 RID: 26883
	public static global::WorldSplineSharedData _instance;

	// Token: 0x04006904 RID: 26884
	private static readonly string[] worldSplineFolders = new string[]
	{
		"Assets/Content/Structures",
		"Assets/bundled/Prefabs/autospawn"
	};
}
