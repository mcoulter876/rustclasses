using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000482 RID: 1154
[CreateAssetMenu(menuName = "Rust/IO/Wire Color Settings")]
public class WireColorSettings : global::BaseScriptableObject
{
	// Token: 0x0600394A RID: 14666 RVA: 0x00164E48 File Offset: 0x00163048
	public static global::WireColorSettings Get(global::IOEntity.IOType type)
	{
		foreach (global::WireColorSettings wireColorSettings in global::WireColorSettings.settings)
		{
			if (wireColorSettings.ioType == type)
			{
				return wireColorSettings;
			}
		}
		global::WireColorSettings wireColorSettings2 = FileSystem.Load<global::WireColorSettings>(string.Format("Assets/Prefabs/Tools/Wire/{0} Color Settings.asset", type), true);
		if (wireColorSettings2 == null)
		{
			return null;
		}
		global::WireColorSettings.settings.Add(wireColorSettings2);
		return wireColorSettings2;
	}

	// Token: 0x0600394B RID: 14667 RVA: 0x00164ED0 File Offset: 0x001630D0
	public global::GameObjectRef GetPrefabRef(global::WireTool.WireColour wireColor)
	{
		foreach (global::WireColorSettings.WireColor wireColor2 in this.WireColors)
		{
			if (wireColor2.type == wireColor)
			{
				return wireColor2.prefab;
			}
		}
		if (this.WireColors.Length != 0)
		{
			return this.WireColors[0].prefab;
		}
		return null;
	}

	// Token: 0x04002534 RID: 9524
	private static readonly List<global::WireColorSettings> settings = new List<global::WireColorSettings>();

	// Token: 0x04002535 RID: 9525
	public global::IOEntity.IOType ioType;

	// Token: 0x04002536 RID: 9526
	public global::WireColorSettings.WireColor[] WireColors;

	// Token: 0x02000483 RID: 1155
	[Serializable]
	public struct WireColor
	{
		// Token: 0x04002537 RID: 9527
		public global::WireTool.WireColour type;

		// Token: 0x04002538 RID: 9528
		public Color color;

		// Token: 0x04002539 RID: 9529
		public global::GameObjectRef prefab;

		// Token: 0x0400253A RID: 9530
		public Translate.Phrase name;

		// Token: 0x0400253B RID: 9531
		public Translate.Phrase desc;

		// Token: 0x0400253C RID: 9532
		public bool requireCreativeMode;
	}
}
