using System;
using UnityEngine;

// Token: 0x02000E6C RID: 3692
public class PlaceCliffsUniform : global::ProceduralComponent
{
	// Token: 0x06006449 RID: 25673 RVA: 0x0023F630 File Offset: 0x0023D830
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
		Vector3 position = global::TerrainMeta.Position;
		Vector3 size = global::TerrainMeta.Size;
		float x = position.x;
		float z = position.z;
		float num = position.x + size.x;
		float num2 = position.z + size.z;
		for (int i = 128; i > 0; i /= 2)
		{
			float num3 = this.ObjectDistance * (float)i;
			for (float num4 = z; num4 < num2; num4 += num3)
			{
				float num5 = x;
				while (num5 < num)
				{
					float x2 = num5 + SeedRandom.Range(ref seed, -this.ObjectDithering, this.ObjectDithering);
					float z2 = num4 + SeedRandom.Range(ref seed, -this.ObjectDithering, this.ObjectDithering);
					float normX = global::TerrainMeta.NormalizeX(x2);
					float normZ = global::TerrainMeta.NormalizeZ(z2);
					float num6 = SeedRandom.Value(ref seed);
					array.BubbleSort<global::Prefab>();
					if ((this.FilterMode & global::SpawnFilterMode.PivotPoint) == (global::SpawnFilterMode)0)
					{
						goto IL_12A;
					}
					float factor = this.Filter.GetFactor(normX, normZ, true, 0f);
					if (factor * factor >= num6)
					{
						goto IL_12A;
					}
					IL_30D:
					num5 += num3;
					continue;
					IL_12A:
					float height = heightMap.GetHeight(normX, normZ);
					foreach (global::Prefab prefab in array)
					{
						Vector3 vector = new Vector3(x2, height, z2);
						Quaternion localRotation = prefab.Object.transform.localRotation;
						Vector3 localScale = prefab.Object.transform.localScale;
						bool flag = false;
						Vector3 vector2 = Vector3.zero;
						Quaternion rotation = Quaternion.identity;
						Vector3 scale = Vector3.zero;
						prefab.ApplyDecorComponents(ref vector, ref localRotation, ref localScale);
						for (int k = global::PlaceCliffsUniform.min_rotation_z; k <= global::PlaceCliffsUniform.max_rotation_z; k += global::PlaceCliffsUniform.rotation_delta_z)
						{
							for (int l = global::PlaceCliffsUniform.min_rotation_x; l <= global::PlaceCliffsUniform.max_rotation_x; l += global::PlaceCliffsUniform.rotation_delta_x)
							{
								for (int m = -1; m <= 1; m += 2)
								{
									for (int n = -1; n <= 1; n += 2)
									{
										Vector3 vector3 = vector;
										Quaternion quaternion = localRotation * Quaternion.Euler((float)(n * l), 0f, (float)(m * k));
										Vector3 vector4 = localScale;
										if (prefab.ApplyTerrainFilters(vector3, quaternion, vector4, null) && prefab.ApplyTerrainAnchors(ref vector3, quaternion, vector4, this.AnchorMode, ((this.FilterMode & global::SpawnFilterMode.TerrainAnchorPoints) != (global::SpawnFilterMode)0) ? this.Filter : null) && prefab.ApplyTerrainChecks(vector3, quaternion, vector4, ((this.FilterMode & global::SpawnFilterMode.TerrainCheckPoints) != (global::SpawnFilterMode)0) ? this.Filter : null) && prefab.ApplyWaterChecks(vector3, quaternion, vector4) && prefab.ApplyEnvironmentVolumeChecks(vector3, quaternion, vector4) && (!flag || vector2.y < vector3.y))
										{
											flag = true;
											vector2 = vector3;
											rotation = quaternion;
											scale = vector4;
										}
									}
								}
							}
						}
						if (flag)
						{
							prefab.SpawnedCount++;
							global::World.AddPrefab("Decor", prefab, vector2, rotation, scale);
							break;
						}
					}
					goto IL_30D;
				}
			}
		}
	}

	// Token: 0x040052E8 RID: 21224
	public global::SpawnFilter Filter;

	// Token: 0x040052E9 RID: 21225
	public string ResourceFolder = string.Empty;

	// Token: 0x040052EA RID: 21226
	public float ObjectDistance = 10f;

	// Token: 0x040052EB RID: 21227
	public float ObjectDithering = 5f;

	// Token: 0x040052EC RID: 21228
	public global::TerrainAnchorMode AnchorMode;

	// Token: 0x040052ED RID: 21229
	[InspectorFlags]
	public global::SpawnFilterMode FilterMode = (global::SpawnFilterMode)-1;

	// Token: 0x040052EE RID: 21230
	private static int min_rotation_z = 0;

	// Token: 0x040052EF RID: 21231
	private static int max_rotation_z = 12;

	// Token: 0x040052F0 RID: 21232
	private static int rotation_delta_z = 4;

	// Token: 0x040052F1 RID: 21233
	private static int min_rotation_x = 0;

	// Token: 0x040052F2 RID: 21234
	private static int max_rotation_x = 12;

	// Token: 0x040052F3 RID: 21235
	private static int rotation_delta_x = 2;
}
