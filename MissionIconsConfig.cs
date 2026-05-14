using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000C9A RID: 3226
[CreateAssetMenu(menuName = "Rust/MissionIconsConfig")]
public class MissionIconsConfig : global::BaseScriptableObject
{
	// Token: 0x17000735 RID: 1845
	// (get) Token: 0x06005CD9 RID: 23769 RVA: 0x0020DBC4 File Offset: 0x0020BDC4
	public static global::MissionIconsConfig Instance
	{
		get
		{
			if (global::MissionIconsConfig._instance == null)
			{
				global::MissionIconsConfig._instance = FileSystem.Load<global::MissionIconsConfig>("assets/prefabs/missions/missioniconsconfig/missioniconsconfig.asset", true);
			}
			if (global::MissionIconsConfig._instance == null)
			{
				Debug.LogError("Failed to load MissionIconsConfig");
			}
			return global::MissionIconsConfig._instance;
		}
	}

	// Token: 0x06005CDA RID: 23770 RVA: 0x0020DC00 File Offset: 0x0020BE00
	public Sprite GetIcon(global::MissionIconsConfig.IconType iconType)
	{
		if (iconType == global::MissionIconsConfig.IconType.Undefined)
		{
			Debug.LogError("Icon type is undefined, unable to retrieve icon");
			return null;
		}
		for (int i = 0; i < this.entries.Count; i++)
		{
			global::MissionIconsConfig.Data data = this.entries[i];
			if (data != null && iconType == data.iconType)
			{
				return data.icon;
			}
		}
		Debug.LogError(string.Format("Failed to find icon for icon type {0}", iconType));
		return null;
	}

	// Token: 0x04004B86 RID: 19334
	private static global::MissionIconsConfig _instance;

	// Token: 0x04004B87 RID: 19335
	public List<global::MissionIconsConfig.Data> entries = new List<global::MissionIconsConfig.Data>();

	// Token: 0x02000C9B RID: 3227
	public enum IconType
	{
		// Token: 0x04004B89 RID: 19337
		Undefined,
		// Token: 0x04004B8A RID: 19338
		Generic,
		// Token: 0x04004B8B RID: 19339
		NPC
	}

	// Token: 0x02000C9C RID: 3228
	[Serializable]
	public class Data
	{
		// Token: 0x04004B8C RID: 19340
		[FilteredEnum(0, 1)]
		public global::MissionIconsConfig.IconType iconType;

		// Token: 0x04004B8D RID: 19341
		public Sprite icon;
	}
}
