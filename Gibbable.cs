using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000ABC RID: 2748
public class Gibbable : global::PrefabAttribute, IClientComponent
{
	// Token: 0x0600555A RID: 21850 RVA: 0x001E6584 File Offset: 0x001E4784
	protected override Type GetIndexedType()
	{
		return typeof(global::Gibbable);
	}

	// Token: 0x04004320 RID: 17184
	public GameObject gibSource;

	// Token: 0x04004321 RID: 17185
	public Material[] customMaterials;

	// Token: 0x04004322 RID: 17186
	public GameObject materialSource;

	// Token: 0x04004323 RID: 17187
	public bool copyMaterialBlock = true;

	// Token: 0x04004324 RID: 17188
	public bool applyDamageTexture;

	// Token: 0x04004325 RID: 17189
	public PhysicMaterial physicsMaterial;

	// Token: 0x04004326 RID: 17190
	public global::GameObjectRef fxPrefab;

	// Token: 0x04004327 RID: 17191
	public bool spawnFxPrefab = true;

	// Token: 0x04004328 RID: 17192
	[Tooltip("If enabled, gibs will spawn even though we've hit a gib limit")]
	public bool important;

	// Token: 0x04004329 RID: 17193
	public bool useContinuousCollision;

	// Token: 0x0400432A RID: 17194
	public float explodeScale;

	// Token: 0x0400432B RID: 17195
	public float scaleOverride = 1f;

	// Token: 0x0400432C RID: 17196
	[ReadOnly]
	public int uniqueId;

	// Token: 0x0400432D RID: 17197
	public global::Gibbable.BoundsEffectType boundsEffectType;

	// Token: 0x0400432E RID: 17198
	public bool isConditional;

	// Token: 0x0400432F RID: 17199
	[ReadOnly]
	public Bounds effectBounds;

	// Token: 0x04004330 RID: 17200
	public List<global::Gibbable.OverrideMesh> MeshOverrides = new List<global::Gibbable.OverrideMesh>();

	// Token: 0x04004331 RID: 17201
	public bool UsePerGibWaterCheck;

	// Token: 0x04004332 RID: 17202
	public bool ForceNoParenting;

	// Token: 0x02000ABD RID: 2749
	[Serializable]
	public struct OverrideMesh
	{
		// Token: 0x04004333 RID: 17203
		public bool enabled;

		// Token: 0x04004334 RID: 17204
		public global::Gibbable.ColliderType ColliderType;

		// Token: 0x04004335 RID: 17205
		public Vector3 BoxSize;

		// Token: 0x04004336 RID: 17206
		public Vector3 ColliderCentre;

		// Token: 0x04004337 RID: 17207
		public float ColliderRadius;

		// Token: 0x04004338 RID: 17208
		public float CapsuleHeight;

		// Token: 0x04004339 RID: 17209
		public int CapsuleDirection;

		// Token: 0x0400433A RID: 17210
		public bool BlockMaterialCopy;
	}

	// Token: 0x02000ABE RID: 2750
	public enum ColliderType
	{
		// Token: 0x0400433C RID: 17212
		Box,
		// Token: 0x0400433D RID: 17213
		Sphere,
		// Token: 0x0400433E RID: 17214
		Capsule
	}

	// Token: 0x02000ABF RID: 2751
	public enum ParentingType
	{
		// Token: 0x04004340 RID: 17216
		None,
		// Token: 0x04004341 RID: 17217
		GibsOnly,
		// Token: 0x04004342 RID: 17218
		FXOnly,
		// Token: 0x04004343 RID: 17219
		All
	}

	// Token: 0x02000AC0 RID: 2752
	public enum BoundsEffectType
	{
		// Token: 0x04004345 RID: 17221
		None,
		// Token: 0x04004346 RID: 17222
		Electrical,
		// Token: 0x04004347 RID: 17223
		Glass,
		// Token: 0x04004348 RID: 17224
		Scrap,
		// Token: 0x04004349 RID: 17225
		Stone,
		// Token: 0x0400434A RID: 17226
		Wood
	}
}
