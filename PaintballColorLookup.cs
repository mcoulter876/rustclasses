using System;
using UnityEngine;

// Token: 0x020007C4 RID: 1988
[CreateAssetMenu(menuName = "Rust/Paintball Colour Lookup")]
public class PaintballColorLookup : global::BaseScriptableObject
{
	// Token: 0x1700053A RID: 1338
	// (get) Token: 0x06004647 RID: 17991 RVA: 0x0019FBA4 File Offset: 0x0019DDA4
	public static global::PaintballColorLookup instance
	{
		get
		{
			if (global::PaintballColorLookup._instance == null)
			{
				global::PaintballColorLookup._instance = FileSystem.Load<global::PaintballColorLookup>("assets/prefabs/weapons/paintball_gun/paintballcolourlookup.asset", true);
			}
			if (global::PaintballColorLookup._instance == null)
			{
				Debug.LogError("Failed to load PaintballColorLookup");
			}
			return global::PaintballColorLookup._instance;
		}
	}

	// Token: 0x06004648 RID: 17992 RVA: 0x0019FBE0 File Offset: 0x0019DDE0
	public global::PaintballColorLookup.ColorLookupData GetColorData(int index)
	{
		return this.colors[Mathf.Clamp(index, 0, this.colors.Length - 1)];
	}

	// Token: 0x06004649 RID: 17993 RVA: 0x0019FBFC File Offset: 0x0019DDFC
	public int GetColorsCount()
	{
		return this.colors.Length;
	}

	// Token: 0x0400335A RID: 13146
	private static global::PaintballColorLookup _instance;

	// Token: 0x0400335B RID: 13147
	[SerializeField]
	private global::PaintballColorLookup.ColorLookupData[] colors;

	// Token: 0x0400335C RID: 13148
	[SerializeField]
	public global::ItemDefinition overallsItemDefinition;

	// Token: 0x020007C5 RID: 1989
	[Serializable]
	public class ColorLookupData
	{
		// Token: 0x0400335D RID: 13149
		public Translate.Phrase colorNamePhrase;

		// Token: 0x0400335E RID: 13150
		public Translate.Phrase colorDescriptionPhrase;

		// Token: 0x0400335F RID: 13151
		public Color pieMenuColor;

		// Token: 0x04003360 RID: 13152
		public Color paintballViewmodelColor;

		// Token: 0x04003361 RID: 13153
		public Color paintballDecalColor;

		// Token: 0x04003362 RID: 13154
		public Color paintballImpactParticleColor;

		// Token: 0x04003363 RID: 13155
		public Color overallsColor;
	}
}
