using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000E69 RID: 3689
public class PlaceCliffs : global::ProceduralComponent
{
	// Token: 0x0600643D RID: 25661 RVA: 0x0023EA70 File Offset: 0x0023CC70
	public override void Process(uint seed)
	{
		if (global::World.Networked)
		{
			global::World.Spawn("Decor", "assets/bundled/prefabs/autospawn/" + this.ResourceFolder + "/");
			return;
		}
		global::TerrainHeightMap heightMap = global::TerrainMeta.HeightMap;
		global::Prefab[] array = global::Prefab.Load("assets/bundled/prefabs/autospawn/" + this.ResourceFolder, null, null, true, true);
		if (array == null || array.Length == 0)
		{
			return;
		}
		global::Prefab[] array2 = (from prefab in array
		where prefab.Attribute.Find<global::DecorSocketMale>(prefab.ID) && prefab.Attribute.Find<global::DecorSocketFemale>(prefab.ID)
		select prefab).ToArray<global::Prefab>();
		if (array2 == null || array2.Length == 0)
		{
			return;
		}
		global::Prefab[] array3 = (from prefab in array
		where prefab.Attribute.Find<global::DecorSocketMale>(prefab.ID)
		select prefab).ToArray<global::Prefab>();
		if (array3 == null || array3.Length == 0)
		{
			return;
		}
		global::Prefab[] array4 = (from prefab in array
		where prefab.Attribute.Find<global::DecorSocketFemale>(prefab.ID)
		select prefab).ToArray<global::Prefab>();
		if (array4 == null || array4.Length == 0)
		{
			return;
		}
		Vector3 position = global::TerrainMeta.Position;
		Vector3 size = global::TerrainMeta.Size;
		float x = position.x;
		float z = position.z;
		float max = position.x + size.x;
		float max2 = position.z + size.z;
		int num = Mathf.RoundToInt(size.x * size.z * 0.001f * (float)this.RetryMultiplier);
		int i = 0;
		while (i < num)
		{
			float x2 = SeedRandom.Range(ref seed, x, max);
			float z2 = SeedRandom.Range(ref seed, z, max2);
			float normX = global::TerrainMeta.NormalizeX(x2);
			float normZ = global::TerrainMeta.NormalizeZ(z2);
			float num2 = SeedRandom.Value(ref seed);
			global::Prefab random = array2.GetRandom(ref seed);
			global::PlaceCliffParameters placeCliffParameters = random.Attribute.Find<global::PlaceCliffParameters>(random.ID);
			int num3 = placeCliffParameters ? placeCliffParameters.CutoffSlopeInitial : this.CutoffSlopeInitial;
			int num4 = placeCliffParameters ? placeCliffParameters.MinTerrainHeight : this.MinTerrainHeight;
			int num5 = placeCliffParameters ? placeCliffParameters.MaxTerrainHeight : this.MaxTerrainHeight;
			int num6 = placeCliffParameters ? placeCliffParameters.MinCliffHeight : this.MinCliffHeight;
			int num7 = placeCliffParameters ? placeCliffParameters.MaxCliffHeight : this.MaxCliffHeight;
			float num8 = placeCliffParameters ? placeCliffParameters.MinCliffScale : this.MinCliffScale;
			float num9 = placeCliffParameters ? placeCliffParameters.MaxCliffScale : this.MaxCliffScale;
			if ((this.FilterModeInitial & global::SpawnFilterMode.PivotPoint) == (global::SpawnFilterMode)0)
			{
				goto IL_284;
			}
			float factor = this.Filter.GetFactor(normX, normZ, true, 0f);
			if (factor * factor >= num2)
			{
				goto IL_284;
			}
			IL_4BD:
			i++;
			continue;
			IL_284:
			float height = heightMap.GetHeight(normX, normZ);
			if (height < (float)num4 || height > (float)num5)
			{
				goto IL_4BD;
			}
			Vector3 normal = heightMap.GetNormal(normX, normZ);
			if (Vector3.Angle(Vector3.up, normal) >= (float)num3)
			{
				Vector3 vector = new Vector3(x2, height, z2);
				Quaternion lhs = UnityEngine.QuaternionEx.LookRotationForcedUp(normal, Vector3.up);
				float num10 = Mathf.Max((num9 - num8) / (float)global::PlaceCliffs.max_scale_attempts, global::PlaceCliffs.min_scale_delta);
				for (float num11 = num9; num11 >= num8; num11 -= num10)
				{
					Vector3 vector2 = vector;
					Quaternion quaternion = lhs * random.Object.transform.localRotation;
					Vector3 vector3 = num11 * random.Object.transform.localScale;
					random.ApplyDecorComponents(ref vector2, ref quaternion, ref vector3);
					if (random.ApplyTerrainFilters(vector2, quaternion, vector3, null) && random.ApplyTerrainAnchors(ref vector2, quaternion, vector3, this.AnchorModeInitial, ((this.FilterModeInitial & global::SpawnFilterMode.TerrainAnchorPoints) != (global::SpawnFilterMode)0) ? this.Filter : null) && vector2.y >= (float)num6 && vector2.y <= (float)num7 && random.ApplyTerrainChecks(vector2, quaternion, vector3, ((this.FilterModeInitial & global::SpawnFilterMode.TerrainCheckPoints) != (global::SpawnFilterMode)0) ? this.Filter : null) && random.ApplyWaterChecks(vector2, quaternion, vector3) && random.ApplyEnvironmentVolumeChecks(vector2, quaternion, vector3))
					{
						global::PlaceCliffs.CliffPlacement cliffPlacement = this.PlaceMale(array3, ref seed, random, vector2, quaternion, vector3);
						global::PlaceCliffs.CliffPlacement cliffPlacement2 = this.PlaceFemale(array4, ref seed, random, vector2, quaternion, vector3);
						global::World.AddPrefab("Decor", random, vector2, quaternion, vector3);
						while (cliffPlacement != null)
						{
							if (cliffPlacement.prefab == null)
							{
								break;
							}
							global::World.AddPrefab("Decor", cliffPlacement.prefab, cliffPlacement.pos, cliffPlacement.rot, cliffPlacement.scale);
							cliffPlacement = cliffPlacement.next;
							i++;
						}
						while (cliffPlacement2 != null)
						{
							if (cliffPlacement2.prefab == null)
							{
								break;
							}
							global::World.AddPrefab("Decor", cliffPlacement2.prefab, cliffPlacement2.pos, cliffPlacement2.rot, cliffPlacement2.scale);
							cliffPlacement2 = cliffPlacement2.next;
							i++;
						}
						break;
					}
				}
				goto IL_4BD;
			}
			goto IL_4BD;
		}
	}

	// Token: 0x0600643E RID: 25662 RVA: 0x0023EF4C File Offset: 0x0023D14C
	private global::PlaceCliffs.CliffPlacement PlaceMale(global::Prefab[] prefabs, ref uint seed, global::Prefab parentPrefab, Vector3 parentPos, Quaternion parentRot, Vector3 parentScale)
	{
		return this.Place<global::DecorSocketFemale, global::DecorSocketMale>(prefabs, ref seed, parentPrefab, parentPos, parentRot, parentScale, 0, 0, 0);
	}

	// Token: 0x0600643F RID: 25663 RVA: 0x0023EF6C File Offset: 0x0023D16C
	private global::PlaceCliffs.CliffPlacement PlaceFemale(global::Prefab[] prefabs, ref uint seed, global::Prefab parentPrefab, Vector3 parentPos, Quaternion parentRot, Vector3 parentScale)
	{
		return this.Place<global::DecorSocketMale, global::DecorSocketFemale>(prefabs, ref seed, parentPrefab, parentPos, parentRot, parentScale, 0, 0, 0);
	}

	// Token: 0x06006440 RID: 25664 RVA: 0x0023EF8C File Offset: 0x0023D18C
	private global::PlaceCliffs.CliffPlacement Place<ParentSocketType, ChildSocketType>(global::Prefab[] prefabs, ref uint seed, global::Prefab parentPrefab, Vector3 parentPos, Quaternion parentRot, Vector3 parentScale, int parentAngle = 0, int parentCount = 0, int parentScore = 0) where ParentSocketType : global::PrefabAttribute where ChildSocketType : global::PrefabAttribute
	{
		global::PlaceCliffs.CliffPlacement cliffPlacement = null;
		if (parentAngle > 160 || parentAngle < -160)
		{
			return cliffPlacement;
		}
		int num = SeedRandom.Range(ref seed, 0, prefabs.Length);
		ParentSocketType parentSocketType = parentPrefab.Attribute.Find<ParentSocketType>(parentPrefab.ID);
		Vector3 a = parentPos + parentRot * Vector3.Scale(parentSocketType.worldPosition, parentScale);
		global::TerrainHeightMap heightMap = global::TerrainMeta.HeightMap;
		for (int i = 0; i < prefabs.Length; i++)
		{
			global::Prefab prefab = prefabs[(num + i) % prefabs.Length];
			if (prefab != parentPrefab)
			{
				ParentSocketType parentSocketType2 = prefab.Attribute.Find<ParentSocketType>(prefab.ID);
				ChildSocketType childSocketType = prefab.Attribute.Find<ChildSocketType>(prefab.ID);
				bool flag = parentSocketType2 != null;
				if (cliffPlacement == null || cliffPlacement.count <= this.TargetCount || cliffPlacement.score <= this.TargetLength || !flag)
				{
					global::PlaceCliffParameters placeCliffParameters = prefab.Attribute.Find<global::PlaceCliffParameters>(prefab.ID);
					int num2 = placeCliffParameters ? placeCliffParameters.CutoffSlopeRepeat : this.CutoffSlopeRepeat;
					int num3 = placeCliffParameters ? placeCliffParameters.MinTerrainHeight : this.MinTerrainHeight;
					int num4 = placeCliffParameters ? placeCliffParameters.MaxTerrainHeight : this.MaxTerrainHeight;
					int num5 = placeCliffParameters ? placeCliffParameters.MinCliffHeight : this.MinCliffHeight;
					int num6 = placeCliffParameters ? placeCliffParameters.MaxCliffHeight : this.MaxCliffHeight;
					float num7 = placeCliffParameters ? placeCliffParameters.MinCliffScale : this.MinCliffScale;
					float num8 = placeCliffParameters ? placeCliffParameters.MaxCliffScale : this.MaxCliffScale;
					float num9 = Mathf.Max((num8 - num7) / (float)global::PlaceCliffs.max_scale_attempts, global::PlaceCliffs.min_scale_delta);
					for (float num10 = num8; num10 >= num7; num10 -= num9)
					{
						for (int j = global::PlaceCliffs.min_rotation; j <= global::PlaceCliffs.max_rotation; j += global::PlaceCliffs.rotation_delta)
						{
							for (int k = -1; k <= 1; k += 2)
							{
								Vector3[] array = global::PlaceCliffs.offsets;
								int l = 0;
								while (l < array.Length)
								{
									Vector3 b = array[l];
									Vector3 vector = prefab.Object.transform.localScale * num10;
									Quaternion quaternion = Quaternion.Euler(0f, (float)(k * j), 0f) * parentRot;
									Vector3 vector2 = a - quaternion * (Vector3.Scale(childSocketType.worldPosition, vector) + b);
									float normX = global::TerrainMeta.NormalizeX(vector2.x);
									float normZ = global::TerrainMeta.NormalizeZ(vector2.z);
									if ((this.FilterModeRepeat & global::SpawnFilterMode.PivotPoint) == (global::SpawnFilterMode)0)
									{
										goto IL_293;
									}
									float factor = this.Filter.GetFactor(normX, normZ, true, 0f);
									if (factor * factor >= 0.5f)
									{
										goto IL_293;
									}
									IL_431:
									l++;
									continue;
									IL_293:
									float height = heightMap.GetHeight(normX, normZ);
									if (height < (float)num3 || height > (float)num4)
									{
										goto IL_431;
									}
									Vector3 normal = heightMap.GetNormal(normX, normZ);
									if (Vector3.Angle(Vector3.up, normal) < (float)num2)
									{
										goto IL_431;
									}
									prefab.ApplyDecorComponents(ref vector2, ref quaternion, ref vector);
									if (!prefab.ApplyTerrainAnchors(ref vector2, quaternion, vector, this.AnchorModeRepeat, ((this.FilterModeRepeat & global::SpawnFilterMode.TerrainAnchorPoints) != (global::SpawnFilterMode)0) ? this.Filter : null) || vector2.y < (float)num5 || vector2.y > (float)num6 || !prefab.ApplyTerrainChecks(vector2, quaternion, vector, ((this.FilterModeRepeat & global::SpawnFilterMode.TerrainCheckPoints) != (global::SpawnFilterMode)0) ? this.Filter : null) || !prefab.ApplyTerrainFilters(vector2, quaternion, vector, null) || !prefab.ApplyWaterChecks(vector2, quaternion, vector) || !prefab.ApplyEnvironmentVolumeChecks(vector2, quaternion, vector))
									{
										goto IL_431;
									}
									int parentAngle2 = parentAngle + j;
									int num11 = parentCount + 1;
									int num12 = parentScore + Mathf.CeilToInt(Vector3Ex.Distance2D(parentPos, vector2));
									global::PlaceCliffs.CliffPlacement cliffPlacement2 = null;
									if (flag)
									{
										cliffPlacement2 = this.Place<ParentSocketType, ChildSocketType>(prefabs, ref seed, prefab, vector2, quaternion, vector, parentAngle2, num11, num12);
										if (cliffPlacement2 != null)
										{
											num11 = cliffPlacement2.count;
											num12 = cliffPlacement2.score;
										}
									}
									else
									{
										num12 *= 2;
									}
									if (cliffPlacement == null)
									{
										cliffPlacement = new global::PlaceCliffs.CliffPlacement();
									}
									if (cliffPlacement.score < num12)
									{
										cliffPlacement.next = cliffPlacement2;
										cliffPlacement.count = num11;
										cliffPlacement.score = num12;
										cliffPlacement.prefab = prefab;
										cliffPlacement.pos = vector2;
										cliffPlacement.rot = quaternion;
										cliffPlacement.scale = vector;
										goto IL_476;
									}
									goto IL_476;
								}
							}
						}
					}
				}
			}
			IL_476:;
		}
		return cliffPlacement;
	}

	// Token: 0x040052C3 RID: 21187
	public global::SpawnFilter Filter;

	// Token: 0x040052C4 RID: 21188
	public string ResourceFolder = string.Empty;

	// Token: 0x040052C5 RID: 21189
	public int RetryMultiplier = 1;

	// Token: 0x040052C6 RID: 21190
	[FormerlySerializedAs("CutoffSlope")]
	public int CutoffSlopeInitial = 10;

	// Token: 0x040052C7 RID: 21191
	public int CutoffSlopeRepeat = 10;

	// Token: 0x040052C8 RID: 21192
	[FormerlySerializedAs("MinHeight")]
	public int MinTerrainHeight;

	// Token: 0x040052C9 RID: 21193
	[FormerlySerializedAs("MaxHeight")]
	public int MaxTerrainHeight = 500;

	// Token: 0x040052CA RID: 21194
	public int MinCliffHeight;

	// Token: 0x040052CB RID: 21195
	public int MaxCliffHeight = 500;

	// Token: 0x040052CC RID: 21196
	[FormerlySerializedAs("MinScale")]
	public float MinCliffScale = 1f;

	// Token: 0x040052CD RID: 21197
	[FormerlySerializedAs("MaxScale")]
	public float MaxCliffScale = 2f;

	// Token: 0x040052CE RID: 21198
	public int TargetCount = 8;

	// Token: 0x040052CF RID: 21199
	public int TargetLength;

	// Token: 0x040052D0 RID: 21200
	public global::TerrainAnchorMode AnchorModeInitial = global::TerrainAnchorMode.MaximizeHeight;

	// Token: 0x040052D1 RID: 21201
	public global::TerrainAnchorMode AnchorModeRepeat = global::TerrainAnchorMode.MinimizeMovement;

	// Token: 0x040052D2 RID: 21202
	[InspectorFlags]
	public global::SpawnFilterMode FilterModeInitial = global::SpawnFilterMode.PivotPoint;

	// Token: 0x040052D3 RID: 21203
	[InspectorFlags]
	public global::SpawnFilterMode FilterModeRepeat = global::SpawnFilterMode.PivotPoint;

	// Token: 0x040052D4 RID: 21204
	private static float min_scale_delta = 0.1f;

	// Token: 0x040052D5 RID: 21205
	private static int max_scale_attempts = 10;

	// Token: 0x040052D6 RID: 21206
	private static int min_rotation = global::PlaceCliffs.rotation_delta;

	// Token: 0x040052D7 RID: 21207
	private static int max_rotation = 60;

	// Token: 0x040052D8 RID: 21208
	private static int rotation_delta = 10;

	// Token: 0x040052D9 RID: 21209
	private static float offset_c = 0f;

	// Token: 0x040052DA RID: 21210
	private static float offset_l = -0.75f;

	// Token: 0x040052DB RID: 21211
	private static float offset_r = 0.75f;

	// Token: 0x040052DC RID: 21212
	private static Vector3[] offsets = new Vector3[]
	{
		new Vector3(global::PlaceCliffs.offset_c, global::PlaceCliffs.offset_c, global::PlaceCliffs.offset_c),
		new Vector3(global::PlaceCliffs.offset_l, global::PlaceCliffs.offset_c, global::PlaceCliffs.offset_c),
		new Vector3(global::PlaceCliffs.offset_r, global::PlaceCliffs.offset_c, global::PlaceCliffs.offset_c),
		new Vector3(global::PlaceCliffs.offset_c, global::PlaceCliffs.offset_c, global::PlaceCliffs.offset_l),
		new Vector3(global::PlaceCliffs.offset_c, global::PlaceCliffs.offset_c, global::PlaceCliffs.offset_r)
	};

	// Token: 0x02000E6A RID: 3690
	private class CliffPlacement
	{
		// Token: 0x040052DD RID: 21213
		public int count;

		// Token: 0x040052DE RID: 21214
		public int score;

		// Token: 0x040052DF RID: 21215
		public global::Prefab prefab;

		// Token: 0x040052E0 RID: 21216
		public Vector3 pos = Vector3.zero;

		// Token: 0x040052E1 RID: 21217
		public Quaternion rot = Quaternion.identity;

		// Token: 0x040052E2 RID: 21218
		public Vector3 scale = Vector3.one;

		// Token: 0x040052E3 RID: 21219
		public global::PlaceCliffs.CliffPlacement next;
	}
}
