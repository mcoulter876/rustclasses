using System;
using Rust.Workshop;
using UnityEngine;

// Token: 0x02000AED RID: 2797
public abstract class LODComponent : global::BaseMonoBehaviour, IClientComponent, global::ILOD, IWorkshopPreview
{
	// Token: 0x040043D8 RID: 17368
	public global::LODDistanceMode DistanceMode;

	// Token: 0x040043D9 RID: 17369
	public global::LODComponent.OccludeeParameters OccludeeParams = new global::LODComponent.OccludeeParameters
	{
		isDynamic = false,
		dynamicUpdateInterval = 0.2f,
		shadowRangeScale = 3f,
		showBounds = false,
		forceVisible = false
	};

	// Token: 0x02000AEE RID: 2798
	[Serializable]
	public struct OccludeeParameters
	{
		// Token: 0x040043DA RID: 17370
		[Tooltip("Is Occludee dynamic or static?")]
		public bool isDynamic;

		// Token: 0x040043DB RID: 17371
		[Tooltip("Dynamic occludee update interval in seconds; 0 = every frame")]
		public float dynamicUpdateInterval;

		// Token: 0x040043DC RID: 17372
		[Tooltip("Distance scale combined with occludee max bounds size at which culled occludee shadows are still visible")]
		public float shadowRangeScale;

		// Token: 0x040043DD RID: 17373
		[Tooltip("Show culling bounds via gizmos; editor only")]
		public bool showBounds;

		// Token: 0x040043DE RID: 17374
		[Tooltip("Force Occludee always visible?")]
		public bool forceVisible;
	}
}
