using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000E7C RID: 3708
public class PlaceMonumentsOffshore : global::ProceduralComponent
{
	// Token: 0x06006460 RID: 25696 RVA: 0x002410FC File Offset: 0x0023F2FC
	public override void Process(uint seed)
	{
		string[] array = (from folder in this.ResourceFolder.Split(',', StringSplitOptions.None)
		select "assets/bundled/prefabs/autospawn/" + folder + "/").ToArray<string>();
		if (global::World.Networked)
		{
			global::World.Spawn("Monument", array);
			return;
		}
		if ((ulong)global::World.Size < (ulong)((long)this.MinWorldSize))
		{
			return;
		}
		global::TerrainHeightMap heightMap = global::TerrainMeta.HeightMap;
		List<global::Prefab<global::MonumentInfo>> list = new List<global::Prefab<global::MonumentInfo>>();
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			global::Prefab<global::MonumentInfo>[] array3 = global::Prefab.Load<global::MonumentInfo>(array2[i], null, null, true, true);
			array3.Shuffle(ref seed);
			list.AddRange(array3);
		}
		global::Prefab<global::MonumentInfo>[] array4 = list.ToArray();
		if (array4 == null || array4.Length == 0)
		{
			return;
		}
		array4.BubbleSort<global::Prefab<global::MonumentInfo>>();
		Vector3 position = global::TerrainMeta.Position;
		Vector3 size = global::TerrainMeta.Size;
		float min = position.x - (float)this.MaxDistanceFromTerrain;
		float max = position.x - (float)this.MinDistanceFromTerrain;
		float min2 = position.x + size.x + (float)this.MinDistanceFromTerrain;
		float max2 = position.x + size.x + (float)this.MaxDistanceFromTerrain;
		float min3 = position.z - (float)this.MaxDistanceFromTerrain;
		float max3 = position.z - (float)this.MinDistanceFromTerrain;
		float min4 = position.z + size.z + (float)this.MinDistanceFromTerrain;
		float max4 = position.z + size.z + (float)this.MaxDistanceFromTerrain;
		List<global::PlaceMonumentsOffshore.SpawnInfo> list2 = new List<global::PlaceMonumentsOffshore.SpawnInfo>();
		int num = 0;
		List<global::PlaceMonumentsOffshore.SpawnInfo> list3 = new List<global::PlaceMonumentsOffshore.SpawnInfo>();
		for (int j = 0; j < 10; j++)
		{
			int num2 = 0;
			list2.Clear();
			foreach (global::Prefab<global::MonumentInfo> prefab in array4)
			{
				int num3 = (int)(prefab.Parameters ? (prefab.Parameters.Priority + 1) : global::PrefabPriority.Low);
				int num4 = num3 * num3 * num3 * num3;
				for (int k = 0; k < 10000; k++)
				{
					float x = 0f;
					float z = 0f;
					switch (seed % 4U)
					{
					case 0U:
						x = SeedRandom.Range(ref seed, min, max);
						z = SeedRandom.Range(ref seed, min3, max4);
						break;
					case 1U:
						x = SeedRandom.Range(ref seed, min2, max2);
						z = SeedRandom.Range(ref seed, min3, max4);
						break;
					case 2U:
						x = SeedRandom.Range(ref seed, min, max2);
						z = SeedRandom.Range(ref seed, min3, max3);
						break;
					case 3U:
						x = SeedRandom.Range(ref seed, min, max2);
						z = SeedRandom.Range(ref seed, min4, max4);
						break;
					}
					float normX = global::TerrainMeta.NormalizeX(x);
					float normZ = global::TerrainMeta.NormalizeZ(z);
					float height = heightMap.GetHeight(normX, normZ);
					Vector3 vector = new Vector3(x, height, z);
					Quaternion localRotation = prefab.Object.transform.localRotation;
					Vector3 localScale = prefab.Object.transform.localScale;
					if (!this.CheckRadius(list2, vector, (float)this.DistanceBetweenMonuments))
					{
						prefab.ApplyDecorComponents(ref vector, ref localRotation, ref localScale);
						if ((!prefab.Component || prefab.Component.CheckPlacement(vector, localRotation, localScale)) && prefab.ApplyEnvironmentVolumeChecks(vector, localRotation, localScale) && !prefab.CheckEnvironmentVolumes(vector, localRotation, localScale, global::EnvironmentType.Underground | global::EnvironmentType.TrainTunnels))
						{
							global::PlaceMonumentsOffshore.SpawnInfo item = new global::PlaceMonumentsOffshore.SpawnInfo
							{
								prefab = prefab,
								position = vector,
								rotation = localRotation,
								scale = localScale
							};
							list2.Add(item);
							num2 += num4;
							break;
						}
					}
				}
				if (this.TargetCount > 0 && list2.Count >= this.TargetCount)
				{
					break;
				}
			}
			if (num2 > num)
			{
				num = num2;
				GenericsUtil.Swap<List<global::PlaceMonumentsOffshore.SpawnInfo>>(ref list2, ref list3);
			}
		}
		foreach (global::PlaceMonumentsOffshore.SpawnInfo spawnInfo in list3)
		{
			global::World.AddPrefab("Monument", spawnInfo.prefab, spawnInfo.position, spawnInfo.rotation, spawnInfo.scale);
		}
	}

	// Token: 0x06006461 RID: 25697 RVA: 0x00241524 File Offset: 0x0023F724
	public bool CheckRadius(List<global::PlaceMonumentsOffshore.SpawnInfo> spawns, Vector3 pos, float radius)
	{
		float num = radius * radius;
		using (List<global::PlaceMonumentsOffshore.SpawnInfo>.Enumerator enumerator = spawns.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if ((enumerator.Current.position - pos).sqrMagnitude < num)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x04005340 RID: 21312
	public string ResourceFolder = string.Empty;

	// Token: 0x04005341 RID: 21313
	public int TargetCount;

	// Token: 0x04005342 RID: 21314
	public int MinDistanceFromTerrain = 100;

	// Token: 0x04005343 RID: 21315
	public int MaxDistanceFromTerrain = 500;

	// Token: 0x04005344 RID: 21316
	public int DistanceBetweenMonuments = 500;

	// Token: 0x04005345 RID: 21317
	[FormerlySerializedAs("MinSize")]
	public int MinWorldSize;

	// Token: 0x04005346 RID: 21318
	private const int Candidates = 10;

	// Token: 0x04005347 RID: 21319
	private const int Attempts = 10000;

	// Token: 0x02000E7D RID: 3709
	private struct SpawnInfo
	{
		// Token: 0x04005348 RID: 21320
		public global::Prefab prefab;

		// Token: 0x04005349 RID: 21321
		public Vector3 position;

		// Token: 0x0400534A RID: 21322
		public Quaternion rotation;

		// Token: 0x0400534B RID: 21323
		public Vector3 scale;
	}
}
