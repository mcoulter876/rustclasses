using System;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000AA8 RID: 2728
[CreateAssetMenu(menuName = "Rust/Foliage Placement")]
public class FoliagePlacement : ScriptableObject
{
	// Token: 0x040042B4 RID: 17076
	[Header("Placement")]
	public float Density = 2f;

	// Token: 0x040042B5 RID: 17077
	public float HeightOffset;

	// Token: 0x040042B6 RID: 17078
	[Header("Filter")]
	public global::SpawnFilter Filter;

	// Token: 0x040042B7 RID: 17079
	[FormerlySerializedAs("Cutoff")]
	public float FilterCutoff = 0.5f;

	// Token: 0x040042B8 RID: 17080
	public float FilterFade = 0.1f;

	// Token: 0x040042B9 RID: 17081
	[FormerlySerializedAs("Scaling")]
	public float FilterScaling = 1f;

	// Token: 0x040042BA RID: 17082
	[Header("Randomization")]
	public float RandomScaling = 0.2f;

	// Token: 0x040042BB RID: 17083
	[Header("Placement Range")]
	[global::MinMax(0f, 1f)]
	public global::MinMax Range = new global::MinMax(0f, 1f);

	// Token: 0x040042BC RID: 17084
	public float RangeFade = 0.1f;

	// Token: 0x040042BD RID: 17085
	[Header("LOD")]
	[Range(0f, 1f)]
	public float DistanceDensity;

	// Token: 0x040042BE RID: 17086
	[Range(1f, 2f)]
	public float DistanceScaling = 2f;

	// Token: 0x040042BF RID: 17087
	[Header("Visuals")]
	public Material material;

	// Token: 0x040042C0 RID: 17088
	[FormerlySerializedAs("mesh")]
	public Mesh mesh0;

	// Token: 0x040042C1 RID: 17089
	[FormerlySerializedAs("mesh")]
	public Mesh mesh1;

	// Token: 0x040042C2 RID: 17090
	[FormerlySerializedAs("mesh")]
	public Mesh mesh2;

	// Token: 0x040042C3 RID: 17091
	public const int lods = 5;

	// Token: 0x040042C4 RID: 17092
	public const int octaves = 1;

	// Token: 0x040042C5 RID: 17093
	public const float frequency = 0.05f;

	// Token: 0x040042C6 RID: 17094
	public const float amplitude = 0.5f;

	// Token: 0x040042C7 RID: 17095
	public const float offset = 0.5f;

	// Token: 0x040042C8 RID: 17096
	[NonSerialized]
	public uint baseSeed;

	// Token: 0x040042C9 RID: 17097
	[NonSerialized]
	public int count;

	// Token: 0x040042CA RID: 17098
	[NonSerialized]
	public int mergeID;

	// Token: 0x040042CB RID: 17099
	[NonSerialized]
	public int vertexOffset;

	// Token: 0x040042CC RID: 17100
	public global::FoliagePlacement.PlacementMeshInfo info;

	// Token: 0x02000AA9 RID: 2729
	public struct PlacementMeshInfo
	{
		// Token: 0x060054F9 RID: 21753 RVA: 0x001E4580 File Offset: 0x001E2780
		public PlacementMeshInfo(int placementIdx, int matIdx, int masterIdx, int subMeshIdx, int subFoliageIdx)
		{
			this.placementIdx = placementIdx;
			this.matIdx = matIdx;
			this.masterIdx = masterIdx;
			this.subMeshIdx = subMeshIdx;
			this.subFoliageIdx = subFoliageIdx;
		}

		// Token: 0x040042CD RID: 17101
		public int placementIdx;

		// Token: 0x040042CE RID: 17102
		public int matIdx;

		// Token: 0x040042CF RID: 17103
		public int masterIdx;

		// Token: 0x040042D0 RID: 17104
		public int subMeshIdx;

		// Token: 0x040042D1 RID: 17105
		public int subFoliageIdx;
	}
}
