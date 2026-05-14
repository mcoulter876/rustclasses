using System;
using Rust.UI;
using UnityEngine;

// Token: 0x02001094 RID: 4244
public class TechTreeDialog : global::UIDialog, global::IInventoryChanged
{
	// Token: 0x17000854 RID: 2132
	// (get) Token: 0x06006AF9 RID: 27385 RVA: 0x0026AD3C File Offset: 0x00268F3C
	public global::TechTreeData data
	{
		get
		{
			if (this.dataOptions == null)
			{
				return null;
			}
			return this.dataOptions[this.selectedDataIndex];
		}
	}

	// Token: 0x17000855 RID: 2133
	// (get) Token: 0x06006AFA RID: 27386 RVA: 0x0026AD58 File Offset: 0x00268F58
	// (set) Token: 0x06006AFB RID: 27387 RVA: 0x0026AD68 File Offset: 0x00268F68
	private int selectedDataIndex
	{
		get
		{
			return PlayerPrefs.GetInt("techTreeLevel", 0);
		}
		set
		{
			PlayerPrefs.SetInt("techTreeLevel", value);
		}
	}

	// Token: 0x04005E25 RID: 24101
	private const string techTreeLevelPrefKey = "techTreeLevel";

	// Token: 0x04005E26 RID: 24102
	private global::TechTreeData[] dataOptions;

	// Token: 0x04005E27 RID: 24103
	public float graphScale = 1f;

	// Token: 0x04005E28 RID: 24104
	public RustButton[] tierButtons;

	// Token: 0x04005E29 RID: 24105
	public global::GameObjectRef entryPrefab;

	// Token: 0x04005E2A RID: 24106
	public global::GameObjectRef groupPrefab;

	// Token: 0x04005E2B RID: 24107
	public global::GameObjectRef linePrefab;

	// Token: 0x04005E2C RID: 24108
	public RectTransform contents;

	// Token: 0x04005E2D RID: 24109
	public RectTransform contentParent;

	// Token: 0x04005E2E RID: 24110
	public global::TechTreeSelectedNodeUI selectedNodeUI;

	// Token: 0x04005E2F RID: 24111
	public const float nodeSize = 128f;

	// Token: 0x04005E30 RID: 24112
	public const float gridSize = 64f;

	// Token: 0x04005E31 RID: 24113
	public global::GameObjectRef unlockEffect;

	// Token: 0x04005E32 RID: 24114
	public RustText scrapCount;

	// Token: 0x04005E33 RID: 24115
	private Vector2 startPos = Vector2.zero;

	// Token: 0x04005E34 RID: 24116
	public global::ScrollRectZoom zoom;
}
