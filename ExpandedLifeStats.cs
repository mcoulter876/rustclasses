using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020010A0 RID: 4256
public class ExpandedLifeStats : MonoBehaviour
{
	// Token: 0x04005E75 RID: 24181
	public GameObject DisplayRoot;

	// Token: 0x04005E76 RID: 24182
	public global::GameObjectRef GenericStatRow;

	// Token: 0x04005E77 RID: 24183
	[Header("Resources")]
	public Transform ResourcesStatRoot;

	// Token: 0x04005E78 RID: 24184
	public List<global::ExpandedLifeStats.GenericStatDisplay> ResourceStats;

	// Token: 0x04005E79 RID: 24185
	[Header("Weapons")]
	public global::GameObjectRef WeaponStatRow;

	// Token: 0x04005E7A RID: 24186
	public Transform WeaponsRoot;

	// Token: 0x04005E7B RID: 24187
	[Header("Misc")]
	public Transform MiscRoot;

	// Token: 0x04005E7C RID: 24188
	public List<global::ExpandedLifeStats.GenericStatDisplay> MiscStats;

	// Token: 0x04005E7D RID: 24189
	public global::LifeInfographic Infographic;

	// Token: 0x04005E7E RID: 24190
	public RectTransform MoveRoot;

	// Token: 0x04005E7F RID: 24191
	public Vector2 OpenPosition;

	// Token: 0x04005E80 RID: 24192
	public Vector2 ClosedPosition;

	// Token: 0x04005E81 RID: 24193
	public GameObject OpenButtonRoot;

	// Token: 0x04005E82 RID: 24194
	public GameObject CloseButtonRoot;

	// Token: 0x04005E83 RID: 24195
	public GameObject ScrollGradient;

	// Token: 0x04005E84 RID: 24196
	public ScrollRect Scroller;

	// Token: 0x020010A1 RID: 4257
	[Serializable]
	public struct GenericStatDisplay
	{
		// Token: 0x04005E85 RID: 24197
		public string statKey;

		// Token: 0x04005E86 RID: 24198
		public Sprite statSprite;

		// Token: 0x04005E87 RID: 24199
		public Translate.Phrase displayPhrase;
	}
}
