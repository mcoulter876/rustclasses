using System;
using Facepunch;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000B3B RID: 2875
public class SkinViewer : FacepunchBehaviour
{
	// Token: 0x040044EB RID: 17643
	[SerializeField]
	private Camera cam;

	// Token: 0x040044EC RID: 17644
	[SerializeField]
	private Transform positionParent;

	// Token: 0x040044ED RID: 17645
	[SerializeField]
	private Transform modelParent;

	// Token: 0x040044EE RID: 17646
	[SerializeField]
	private GameObject[] lights;

	// Token: 0x040044EF RID: 17647
	[SerializeField]
	private global::SkinSetCollection skin;

	// Token: 0x040044F0 RID: 17648
	[SerializeField]
	private float rotateResetSpeed = 200f;

	// Token: 0x040044F1 RID: 17649
	[SerializeField]
	private float dragSpeed = 0.33f;

	// Token: 0x040044F2 RID: 17650
	[SerializeField]
	private bool autoSpin;

	// Token: 0x040044F3 RID: 17651
	[SerializeField]
	private float timeoutSeconds = 15f;

	// Token: 0x040044F4 RID: 17652
	[SerializeField]
	private Skeleton skinViewerSkeleton;

	// Token: 0x02000B3C RID: 2876
	[Serializable]
	public class SkinViewItem
	{
		// Token: 0x040044F5 RID: 17653
		public RawImage target;

		// Token: 0x040044F6 RID: 17654
		public global::ItemDefinition itemDef;

		// Token: 0x040044F7 RID: 17655
		public ulong skinID;
	}
}
