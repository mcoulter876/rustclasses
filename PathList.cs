using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x02000D4A RID: 3402
public class PathList
{
	// Token: 0x06005F8A RID: 24458 RVA: 0x0021D9C0 File Offset: 0x0021BBC0
	public PathList(string name, Vector3[] points)
	{
		this.Name = name;
		this.Path = new global::PathInterpolator(points);
	}

	// Token: 0x06005F8B RID: 24459 RVA: 0x0021D9DC File Offset: 0x0021BBDC
	private void SpawnObjectsNeighborAligned(ref uint seed, global::Prefab[] prefabs, List<Vector3> positions, global::SpawnFilter filter = null)
	{
		if (positions.Count < 2)
		{
			return;
		}
		List<global::Prefab> list = Pool.Get<List<global::Prefab>>();
		for (int i = 0; i < positions.Count; i++)
		{
			int index = Mathf.Max(i - 1, 0);
			int index2 = Mathf.Min(i + 1, positions.Count - 1);
			Vector3 position = positions[i];
			Quaternion rotation = Quaternion.LookRotation((positions[index2] - positions[index]).XZ3D());
			global::Prefab prefab;
			this.SpawnObject(ref seed, prefabs, position, rotation, list, out prefab, positions.Count, i, filter);
			if (prefab != null)
			{
				list.Add(prefab);
			}
		}
		Pool.FreeUnmanaged<global::Prefab>(ref list);
	}

	// Token: 0x06005F8C RID: 24460 RVA: 0x0021DA7C File Offset: 0x0021BC7C
	private bool SpawnObject(ref uint seed, global::Prefab[] prefabs, Vector3 position, Quaternion rotation, global::SpawnFilter filter = null)
	{
		global::Prefab random = prefabs.GetRandom(ref seed);
		Vector3 position2 = position;
		Quaternion quaternion = rotation;
		Vector3 localScale = random.Object.transform.localScale;
		random.ApplyDecorComponents(ref position2, ref quaternion, ref localScale);
		if (!random.ApplyTerrainAnchors(ref position2, quaternion, localScale, filter))
		{
			return false;
		}
		global::World.AddPrefab(this.Name, random, position2, quaternion, localScale);
		return true;
	}

	// Token: 0x06005F8D RID: 24461 RVA: 0x0021DAD4 File Offset: 0x0021BCD4
	private bool SpawnObject(ref uint seed, global::Prefab[] prefabs, Vector3 position, Quaternion rotation, List<global::Prefab> previousSpawns, out global::Prefab spawned, int pathLength, int index, global::SpawnFilter filter = null)
	{
		spawned = null;
		global::Prefab random = prefabs.GetRandom(ref seed);
		random.ApplySequenceReplacement(previousSpawns, ref random, prefabs, pathLength, index, position);
		Vector3 position2 = position;
		Quaternion quaternion = rotation;
		Vector3 localScale = random.Object.transform.localScale;
		random.ApplyDecorComponents(ref position2, ref quaternion, ref localScale);
		if (!random.ApplyTerrainAnchors(ref position2, quaternion, localScale, filter))
		{
			return false;
		}
		global::World.AddPrefab(this.Name, random, position2, quaternion, localScale);
		spawned = random;
		return true;
	}

	// Token: 0x06005F8E RID: 24462 RVA: 0x0021DB44 File Offset: 0x0021BD44
	private bool CheckObjects(global::Prefab[] prefabs, Vector3 position, Quaternion rotation, global::SpawnFilter filter = null)
	{
		foreach (global::Prefab prefab in prefabs)
		{
			Vector3 vector = position;
			Vector3 localScale = prefab.Object.transform.localScale;
			if (!prefab.ApplyTerrainAnchors(ref vector, rotation, localScale, filter))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06005F8F RID: 24463 RVA: 0x0021DB88 File Offset: 0x0021BD88
	private void SpawnObject(ref uint seed, global::Prefab[] prefabs, Vector3 pos, Vector3 dir, global::PathList.BasicObject obj)
	{
		if (!obj.AlignToNormal)
		{
			dir = dir.XZ3D().normalized;
		}
		global::SpawnFilter filter = obj.Filter;
		Vector3 a = (this.Width * 0.5f + obj.Offset) * (global::PathList.rot90 * dir);
		for (int i = 0; i < global::PathList.placements.Length; i++)
		{
			if ((obj.Placement != global::PathList.Placement.Center || i == 0) && (obj.Placement != global::PathList.Placement.Side || i != 0))
			{
				Vector3 vector = pos + global::PathList.placements[i] * a;
				if (obj.HeightToTerrain)
				{
					vector.y = global::TerrainMeta.HeightMap.GetHeight(vector);
				}
				if (filter.Test(vector))
				{
					Quaternion rotation = (i == 2) ? Quaternion.LookRotation(global::PathList.rot180 * dir) : Quaternion.LookRotation(dir);
					if (this.SpawnObject(ref seed, prefabs, vector, rotation, filter))
					{
						break;
					}
				}
			}
		}
	}

	// Token: 0x06005F90 RID: 24464 RVA: 0x0021DC78 File Offset: 0x0021BE78
	private bool CheckObjects(global::Prefab[] prefabs, Vector3 pos, Vector3 dir, global::PathList.BasicObject obj)
	{
		if (!obj.AlignToNormal)
		{
			dir = dir.XZ3D().normalized;
		}
		global::SpawnFilter filter = obj.Filter;
		Vector3 a = (this.Width * 0.5f + obj.Offset) * (global::PathList.rot90 * dir);
		for (int i = 0; i < global::PathList.placements.Length; i++)
		{
			if ((obj.Placement != global::PathList.Placement.Center || i == 0) && (obj.Placement != global::PathList.Placement.Side || i != 0))
			{
				Vector3 vector = pos + global::PathList.placements[i] * a;
				if (obj.HeightToTerrain)
				{
					vector.y = global::TerrainMeta.HeightMap.GetHeight(vector);
				}
				if (filter.Test(vector))
				{
					Quaternion rotation = (i == 2) ? Quaternion.LookRotation(global::PathList.rot180 * dir) : Quaternion.LookRotation(dir);
					if (this.CheckObjects(prefabs, vector, rotation, filter))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06005F91 RID: 24465 RVA: 0x0021DD68 File Offset: 0x0021BF68
	public void SpawnSide(ref uint seed, global::PathList.SideObject obj)
	{
		if (string.IsNullOrEmpty(obj.Folder))
		{
			return;
		}
		global::Prefab[] array = global::Prefab.Load("assets/bundled/prefabs/autospawn/" + obj.Folder, null, null, true, true);
		if (array == null || array.Length == 0)
		{
			Debug.LogError("Empty decor folder: " + obj.Folder);
			return;
		}
		global::PathList.Side side = obj.Side;
		global::SpawnFilter filter = obj.Filter;
		float density = obj.Density;
		float distance = obj.Distance;
		float num = this.Width * 0.5f + obj.Offset;
		global::TerrainHeightMap heightMap = global::TerrainMeta.HeightMap;
		float[] array2 = new float[]
		{
			-num,
			num
		};
		int num2 = 0;
		Vector3 b = this.Path.GetStartPoint();
		List<Vector3> list = new List<Vector3>();
		float num3 = distance * 0.25f;
		float num4 = distance * 0.5f;
		float num5 = this.Path.StartOffset + num4;
		float num6 = this.Path.Length - this.Path.EndOffset - num4;
		for (float num7 = num5; num7 <= num6; num7 += num3)
		{
			Vector3 vector = this.Spline ? this.Path.GetPointCubicHermite(num7) : this.Path.GetPoint(num7);
			if ((vector - b).magnitude >= distance)
			{
				Vector3 tangent = this.Path.GetTangent(num7);
				Vector3 vector2 = global::PathList.rot90 * tangent;
				for (int i = 0; i < array2.Length; i++)
				{
					int num8 = (num2 + i) % array2.Length;
					if ((side != global::PathList.Side.Left || num8 == 0) && (side != global::PathList.Side.Right || num8 == 1))
					{
						float num9 = array2[num8];
						Vector3 vector3 = vector;
						vector3.x += vector2.x * num9;
						vector3.z += vector2.z * num9;
						float normX = global::TerrainMeta.NormalizeX(vector3.x);
						float normZ = global::TerrainMeta.NormalizeZ(vector3.z);
						if (filter.GetFactor(normX, normZ, true, 0f) >= SeedRandom.Value(ref seed))
						{
							if (density >= SeedRandom.Value(ref seed))
							{
								vector3.y = heightMap.GetHeight(normX, normZ);
								if (obj.Alignment == global::PathList.Alignment.None)
								{
									if (!this.SpawnObject(ref seed, array, vector3, Quaternion.LookRotation(Vector3.zero), filter))
									{
										goto IL_28A;
									}
								}
								else if (obj.Alignment == global::PathList.Alignment.Forward)
								{
									if (!this.SpawnObject(ref seed, array, vector3, Quaternion.LookRotation(tangent * num9), filter))
									{
										goto IL_28A;
									}
								}
								else if (obj.Alignment == global::PathList.Alignment.Inward)
								{
									if (!this.SpawnObject(ref seed, array, vector3, Quaternion.LookRotation(tangent * num9) * global::PathList.rot270, filter))
									{
										goto IL_28A;
									}
								}
								else
								{
									list.Add(vector3);
								}
							}
							num2 = num8;
							b = vector;
							if (side == global::PathList.Side.Any)
							{
								break;
							}
						}
					}
					IL_28A:;
				}
			}
		}
		if (list.Count > 0)
		{
			this.SpawnObjectsNeighborAligned(ref seed, array, list, filter);
		}
	}

	// Token: 0x06005F92 RID: 24466 RVA: 0x0021E038 File Offset: 0x0021C238
	public void SpawnAlong(ref uint seed, global::PathList.PathObject obj)
	{
		if (string.IsNullOrEmpty(obj.Folder))
		{
			return;
		}
		global::Prefab[] array = global::Prefab.Load("assets/bundled/prefabs/autospawn/" + obj.Folder, null, null, true, true);
		if (array == null || array.Length == 0)
		{
			Debug.LogError("Empty decor folder: " + obj.Folder);
			return;
		}
		global::SpawnFilter filter = obj.Filter;
		float density = obj.Density;
		float distance = obj.Distance;
		float dithering = obj.Dithering;
		global::TerrainHeightMap heightMap = global::TerrainMeta.HeightMap;
		Vector3 b = this.Path.GetStartPoint();
		List<Vector3> list = new List<Vector3>();
		float num = distance * 0.25f;
		float num2 = distance * 0.5f;
		float num3 = this.Path.StartOffset + num2;
		float num4 = this.Path.Length - this.Path.EndOffset - num2;
		for (float num5 = num3; num5 <= num4; num5 += num)
		{
			Vector3 vector = this.Spline ? this.Path.GetPointCubicHermite(num5) : this.Path.GetPoint(num5);
			if ((vector - b).magnitude >= distance)
			{
				Vector3 tangent = this.Path.GetTangent(num5);
				Vector3 forward = global::PathList.rot90 * tangent;
				Vector3 vector2 = vector;
				vector2.x += SeedRandom.Range(ref seed, -dithering, dithering);
				vector2.z += SeedRandom.Range(ref seed, -dithering, dithering);
				float normX = global::TerrainMeta.NormalizeX(vector2.x);
				float normZ = global::TerrainMeta.NormalizeZ(vector2.z);
				if (filter.GetFactor(normX, normZ, true, 0f) >= SeedRandom.Value(ref seed))
				{
					if (density >= SeedRandom.Value(ref seed))
					{
						vector2.y = heightMap.GetHeight(normX, normZ);
						if (obj.Alignment == global::PathList.Alignment.None)
						{
							if (!this.SpawnObject(ref seed, array, vector2, Quaternion.identity, filter))
							{
								goto IL_204;
							}
						}
						else if (obj.Alignment == global::PathList.Alignment.Forward)
						{
							if (!this.SpawnObject(ref seed, array, vector2, Quaternion.LookRotation(tangent), filter))
							{
								goto IL_204;
							}
						}
						else if (obj.Alignment == global::PathList.Alignment.Inward)
						{
							if (!this.SpawnObject(ref seed, array, vector2, Quaternion.LookRotation(forward), filter))
							{
								goto IL_204;
							}
						}
						else
						{
							list.Add(vector2);
						}
					}
					b = vector;
				}
			}
			IL_204:;
		}
		if (list.Count > 0)
		{
			this.SpawnObjectsNeighborAligned(ref seed, array, list, filter);
		}
	}

	// Token: 0x06005F93 RID: 24467 RVA: 0x0021E270 File Offset: 0x0021C470
	public void SpawnBridge(ref uint seed, global::PathList.BridgeObject obj)
	{
		if (string.IsNullOrEmpty(obj.Folder))
		{
			return;
		}
		global::Prefab[] array = global::Prefab.Load("assets/bundled/prefabs/autospawn/" + obj.Folder, null, null, true, true);
		if (array == null || array.Length == 0)
		{
			Debug.LogError("Empty decor folder: " + obj.Folder);
			return;
		}
		Vector3 startPoint = this.Path.GetStartPoint();
		Vector3 a = this.Path.GetEndPoint() - startPoint;
		float magnitude = a.magnitude;
		Vector3 vector = a / magnitude;
		float num = magnitude / obj.Distance;
		int num2 = Mathf.RoundToInt(num);
		float num3 = 0.5f * (num - (float)num2);
		Vector3 vector2 = obj.Distance * vector;
		Vector3 vector3 = startPoint + (0.5f + num3) * vector2;
		Quaternion rotation = Quaternion.LookRotation(vector);
		for (int i = 0; i < num2; i++)
		{
			float num4 = global::WaterLevel.GetWaterOrTerrainSurface(vector3, false, false, null) - 1f;
			if (vector3.y > num4)
			{
				this.SpawnObject(ref seed, array, vector3, rotation, null);
			}
			vector3 += vector2;
		}
	}

	// Token: 0x06005F94 RID: 24468 RVA: 0x0021E388 File Offset: 0x0021C588
	public void SpawnStart(ref uint seed, global::PathList.BasicObject obj)
	{
		if (!this.Start)
		{
			return;
		}
		if (string.IsNullOrEmpty(obj.Folder))
		{
			return;
		}
		global::Prefab[] array = global::Prefab.Load("assets/bundled/prefabs/autospawn/" + obj.Folder, null, null, true, true);
		if (array == null || array.Length == 0)
		{
			Debug.LogError("Empty decor folder: " + obj.Folder);
			return;
		}
		Vector3 startPoint = this.Path.GetStartPoint();
		Vector3 startTangent = this.Path.GetStartTangent();
		this.SpawnObject(ref seed, array, startPoint, startTangent, obj);
	}

	// Token: 0x06005F95 RID: 24469 RVA: 0x0021E408 File Offset: 0x0021C608
	public void SpawnEnd(ref uint seed, global::PathList.BasicObject obj)
	{
		if (!this.End)
		{
			return;
		}
		if (string.IsNullOrEmpty(obj.Folder))
		{
			return;
		}
		global::Prefab[] array = global::Prefab.Load("assets/bundled/prefabs/autospawn/" + obj.Folder, null, null, true, true);
		if (array == null || array.Length == 0)
		{
			Debug.LogError("Empty decor folder: " + obj.Folder);
			return;
		}
		Vector3 endPoint = this.Path.GetEndPoint();
		Vector3 dir = -this.Path.GetEndTangent();
		this.SpawnObject(ref seed, array, endPoint, dir, obj);
	}

	// Token: 0x06005F96 RID: 24470 RVA: 0x0021E48C File Offset: 0x0021C68C
	public void TrimStart(global::PathList.BasicObject obj)
	{
		if (!this.Start)
		{
			return;
		}
		if (string.IsNullOrEmpty(obj.Folder))
		{
			return;
		}
		global::Prefab[] array = global::Prefab.Load("assets/bundled/prefabs/autospawn/" + obj.Folder, null, null, true, true);
		if (array == null || array.Length == 0)
		{
			Debug.LogError("Empty decor folder: " + obj.Folder);
			return;
		}
		Vector3[] points = this.Path.Points;
		Vector3[] tangents = this.Path.Tangents;
		int num = points.Length / 4;
		for (int i = 0; i < num; i++)
		{
			Vector3 pos = points[this.Path.MinIndex + i];
			Vector3 dir = tangents[this.Path.MinIndex + i];
			if (this.CheckObjects(array, pos, dir, obj))
			{
				this.Path.MinIndex += i;
				return;
			}
		}
	}

	// Token: 0x06005F97 RID: 24471 RVA: 0x0021E564 File Offset: 0x0021C764
	public void TrimEnd(global::PathList.BasicObject obj)
	{
		if (!this.End)
		{
			return;
		}
		if (string.IsNullOrEmpty(obj.Folder))
		{
			return;
		}
		global::Prefab[] array = global::Prefab.Load("assets/bundled/prefabs/autospawn/" + obj.Folder, null, null, true, true);
		if (array == null || array.Length == 0)
		{
			Debug.LogError("Empty decor folder: " + obj.Folder);
			return;
		}
		Vector3[] points = this.Path.Points;
		Vector3[] tangents = this.Path.Tangents;
		int num = points.Length / 4;
		for (int i = 0; i < num; i++)
		{
			Vector3 pos = points[this.Path.MaxIndex - i];
			Vector3 dir = -tangents[this.Path.MaxIndex - i];
			if (this.CheckObjects(array, pos, dir, obj))
			{
				this.Path.MaxIndex -= i;
				return;
			}
		}
	}

	// Token: 0x06005F98 RID: 24472 RVA: 0x0021E644 File Offset: 0x0021C844
	public void TrimTopology(int topology)
	{
		Vector3[] points = this.Path.Points;
		int num = points.Length / 4;
		for (int i = 0; i < num; i++)
		{
			Vector3 worldPos = points[this.Path.MinIndex + i];
			if (!global::TerrainMeta.TopologyMap.GetTopology(worldPos, topology))
			{
				this.Path.MinIndex += i;
				break;
			}
		}
		for (int j = 0; j < num; j++)
		{
			Vector3 worldPos2 = points[this.Path.MaxIndex - j];
			if (!global::TerrainMeta.TopologyMap.GetTopology(worldPos2, topology))
			{
				this.Path.MaxIndex -= j;
				return;
			}
		}
	}

	// Token: 0x06005F99 RID: 24473 RVA: 0x0021E6F0 File Offset: 0x0021C8F0
	public void ResetTrims()
	{
		this.Path.MinIndex = this.Path.DefaultMinIndex;
		this.Path.MaxIndex = this.Path.DefaultMaxIndex;
	}

	// Token: 0x06005F9A RID: 24474 RVA: 0x0021E720 File Offset: 0x0021C920
	public void AdjustTerrainHeight(float intensity = 1f, float fade = 1f, bool scaleWidthWithLength = false)
	{
		this.AdjustTerrainHeight((float xn, float zn) => intensity, (float xn, float zn) => fade, scaleWidthWithLength);
	}

	// Token: 0x06005F9B RID: 24475 RVA: 0x0021E760 File Offset: 0x0021C960
	public void AdjustTerrainHeight(Func<float, float, float> intensity, Func<float, float, float> fade, bool scaleWidthWithLength = false)
	{
		global::TerrainHeightMap heightmap = global::TerrainMeta.HeightMap;
		global::TerrainTopologyMap topologyMap = global::TerrainMeta.TopologyMap;
		float num = 1f;
		float randomScale = this.RandomScale;
		float outerPadding = this.OuterPadding;
		float innerPadding = this.InnerPadding;
		float outerFade = this.OuterFade;
		float innerFade = this.InnerFade;
		float terrainOffset = this.TerrainOffset;
		float num2 = this.Width * 0.5f;
		Vector3 startPoint = this.Path.GetStartPoint();
		Vector3 endPoint = this.Path.GetEndPoint();
		Vector3 startTangent = this.Path.GetStartTangent();
		Vector3 normalized = startTangent.XZ3D().normalized;
		Vector3 a = global::PathList.rot90 * normalized;
		Vector3 vector = startPoint;
		Vector3 vector2 = startTangent;
		Line prev_line = new Line(startPoint, startPoint + startTangent * num);
		Vector3 v = startPoint - a * (num2 + outerPadding + outerFade);
		Vector3 v2 = startPoint + a * (num2 + outerPadding + outerFade);
		Vector3 vector3 = vector;
		Vector3 v3 = vector2;
		Line cur_line = prev_line;
		float num3 = this.Path.Length + num;
		float d;
		for (d = 0f; d < num3; d += num)
		{
			Vector3 vector4 = this.Spline ? this.Path.GetPointCubicHermite(d + num) : this.Path.GetPoint(d + num);
			Vector3 tangent = this.Path.GetTangent(d + num);
			Line next_line = new Line(vector4, vector4 + tangent * num);
			float opacity = 1f;
			float radius = global::PathList.GetRadius(d, this.Path.Length, num2, randomScale, scaleWidthWithLength);
			float depth = global::PathList.GetDepth(d, this.Path.Length, terrainOffset, randomScale, scaleWidthWithLength);
			float offset01 = depth * global::TerrainMeta.OneOverSize.y;
			if (!this.Path.Circular)
			{
				float a2 = (startPoint - vector3).Magnitude2D();
				float b = (endPoint - vector3).Magnitude2D();
				opacity = Mathf.InverseLerp(0f, num2, Mathf.Min(a2, b));
			}
			normalized = v3.XZ3D().normalized;
			a = global::PathList.rot90 * normalized;
			Vector3 vector5 = vector3 - a * (radius + outerPadding + outerFade);
			Vector3 vector6 = vector3 + a * (radius + outerPadding + outerFade);
			float yn = global::TerrainMeta.NormalizeY((vector3.y + vector.y) * 0.5f);
			heightmap.ForEach(v, v2, vector5, vector6, delegate(int x, int z)
			{
				float num4 = heightmap.Coordinate(x);
				float num5 = heightmap.Coordinate(z);
				Vector3 vector7 = global::TerrainMeta.Denormalize(new Vector3(num4, yn, num5));
				Vector3 vector8 = prev_line.ClosestPoint2D(vector7);
				Vector3 vector9 = cur_line.ClosestPoint2D(vector7);
				Vector3 vector10 = next_line.ClosestPoint2D(vector7);
				float num6 = (vector7 - vector8).Magnitude2D();
				float num7 = (vector7 - vector9).Magnitude2D();
				float num8 = (vector7 - vector10).Magnitude2D();
				float value = num7;
				Vector3 vector11 = vector9;
				if (num7 > num6 || num7 > num8)
				{
					if (num6 <= num8)
					{
						value = num6;
						vector11 = vector8;
					}
					else
					{
						value = num8;
						vector11 = vector10;
					}
				}
				float num9 = Mathf.InverseLerp(radius + outerPadding + outerFade * fade(num4, num5), radius + outerPadding, value);
				float num10 = intensity(num4, num5) * opacity * num9;
				if (num10 > 0f)
				{
					float num11 = scaleWidthWithLength ? Mathf.Lerp(0.3f, 1f, d / 1000f) : 1f;
					float t = Mathf.InverseLerp(radius - innerPadding * num11, radius - innerPadding * num11 - innerFade * num11, value);
					float num12 = global::TerrainMeta.NormalizeY(vector11.y);
					float num13 = Mathf.SmoothStep(0f, offset01, t);
					heightmap.SetHeight(x, z, num12 + num13, num10);
				}
			});
			vector = vector3;
			v = vector5;
			v2 = vector6;
			prev_line = cur_line;
			vector3 = vector4;
			v3 = tangent;
			cur_line = next_line;
		}
	}

	// Token: 0x06005F9C RID: 24476 RVA: 0x0021EB3C File Offset: 0x0021CD3C
	public void AdjustTerrainTexture(bool scaleWidthWithLength = false)
	{
		if (this.Splat == 0)
		{
			return;
		}
		global::TerrainSplatMap splatmap = global::TerrainMeta.SplatMap;
		float num = 1f;
		float randomScale = this.RandomScale;
		float outerPadding = this.OuterPadding;
		float innerPadding = this.InnerPadding;
		float num2 = this.Width * 0.5f;
		Vector3 startPoint = this.Path.GetStartPoint();
		Vector3 endPoint = this.Path.GetEndPoint();
		Vector3 vector = this.Path.GetStartTangent();
		Vector3 normalized = vector.XZ3D().normalized;
		Vector3 a = global::PathList.rot90 * normalized;
		Vector3 v = startPoint - a * (num2 + outerPadding);
		Vector3 v2 = startPoint + a * (num2 + outerPadding);
		float num3 = this.Path.Length + num;
		for (float num4 = 0f; num4 < num3; num4 += num)
		{
			Vector3 vector2 = this.Spline ? this.Path.GetPointCubicHermite(num4) : this.Path.GetPoint(num4);
			float opacity = 1f;
			float radius = global::PathList.GetRadius(num4, this.Path.Length, num2, randomScale, scaleWidthWithLength);
			if (!this.Path.Circular)
			{
				float a2 = (startPoint - vector2).Magnitude2D();
				float b = (endPoint - vector2).Magnitude2D();
				opacity = Mathf.InverseLerp(0f, num2, Mathf.Min(a2, b));
			}
			vector = this.Path.GetTangent(num4);
			normalized = vector.XZ3D().normalized;
			a = global::PathList.rot90 * normalized;
			Ray ray = new Ray(vector2, vector);
			Vector3 vector3 = vector2 - a * (radius + outerPadding);
			Vector3 vector4 = vector2 + a * (radius + outerPadding);
			float yn = global::TerrainMeta.NormalizeY(vector2.y);
			splatmap.ForEach(v, v2, vector3, vector4, delegate(int x, int z)
			{
				float x2 = splatmap.Coordinate(x);
				float z2 = splatmap.Coordinate(z);
				Vector3 vector5 = global::TerrainMeta.Denormalize(new Vector3(x2, yn, z2));
				Vector3 b2 = ray.ClosestPoint(vector5);
				float value = (vector5 - b2).Magnitude2D();
				float num5 = Mathf.InverseLerp(radius + outerPadding, radius - innerPadding, value);
				splatmap.SetSplat(x, z, this.Splat, num5 * opacity);
			});
			v = vector3;
			v2 = vector4;
		}
	}

	// Token: 0x06005F9D RID: 24477 RVA: 0x0021EDAC File Offset: 0x0021CFAC
	public void AdjustTerrainWaterFlow(bool scaleWidthWithLength = false)
	{
		global::TerrainWaterFlowMap flowMap = global::TerrainMeta.WaterFlowMap;
		float num = 1f;
		float randomScale = this.RandomScale;
		float outerPadding = this.OuterPadding;
		float num2 = this.Width * 0.5f;
		Vector3 startPoint = this.Path.GetStartPoint();
		Vector3 dir = this.Path.GetStartTangent();
		Vector3 normalized = dir.XZ3D().normalized;
		Vector3 a = global::PathList.rot90 * normalized;
		Vector3 vector = startPoint - a * (num2 + outerPadding);
		Vector3 vector2 = startPoint + a * (num2 + outerPadding);
		float num3 = this.Path.Length + num;
		Action<int, int> <>9__0;
		for (float num4 = 0f; num4 < num3; num4 += num)
		{
			object obj = this.Spline ? this.Path.GetPointCubicHermite(num4) : this.Path.GetPoint(num4);
			float radius = global::PathList.GetRadius(num4, this.Path.Length, num2, randomScale, scaleWidthWithLength);
			dir = this.Path.GetTangent(num4);
			normalized = dir.XZ3D().normalized;
			a = global::PathList.rot90 * normalized;
			object a2 = obj;
			Vector3 vector3 = a2 - a * (radius + outerPadding);
			Vector3 vector4 = a2 + a * (radius + outerPadding);
			global::TerrainMap flowMap2 = flowMap;
			Vector3 v = vector;
			Vector3 v2 = vector2;
			Vector3 v3 = vector3;
			Vector3 v4 = vector4;
			Action<int, int> action;
			if ((action = <>9__0) == null)
			{
				action = (<>9__0 = delegate(int x, int z)
				{
					float normX = flowMap.Coordinate(x);
					float normZ = flowMap.Coordinate(z);
					flowMap.SetFlowDirection(normX, normZ, dir);
				});
			}
			flowMap2.ForEach(v, v2, v3, v4, action);
			vector = vector3;
			vector2 = vector4;
		}
	}

	// Token: 0x06005F9E RID: 24478 RVA: 0x0021EF50 File Offset: 0x0021D150
	public void AdjustTerrainTopology(bool scaleWidthWithLength = false)
	{
		if (this.Topology == 0)
		{
			return;
		}
		global::TerrainTopologyMap topomap = global::TerrainMeta.TopologyMap;
		float num = 1f;
		float randomScale = this.RandomScale;
		float outerPadding = this.OuterPadding;
		float innerPadding = this.InnerPadding;
		float num2 = this.Width * 0.5f;
		Vector3 startPoint = this.Path.GetStartPoint();
		Vector3 endPoint = this.Path.GetEndPoint();
		Vector3 vector = this.Path.GetStartTangent();
		Vector3 normalized = vector.XZ3D().normalized;
		Vector3 a = global::PathList.rot90 * normalized;
		Vector3 v = startPoint - a * (num2 + outerPadding);
		Vector3 v2 = startPoint + a * (num2 + outerPadding);
		float num3 = this.Path.Length + num;
		for (float num4 = 0f; num4 < num3; num4 += num)
		{
			Vector3 vector2 = this.Spline ? this.Path.GetPointCubicHermite(num4) : this.Path.GetPoint(num4);
			float opacity = 1f;
			float radius = global::PathList.GetRadius(num4, this.Path.Length, num2, randomScale, scaleWidthWithLength);
			if (!this.Path.Circular)
			{
				float a2 = (startPoint - vector2).Magnitude2D();
				float b = (endPoint - vector2).Magnitude2D();
				opacity = Mathf.InverseLerp(0f, num2, Mathf.Min(a2, b));
			}
			vector = this.Path.GetTangent(num4);
			normalized = vector.XZ3D().normalized;
			a = global::PathList.rot90 * normalized;
			Ray ray = new Ray(vector2, vector);
			Vector3 vector3 = vector2 - a * (radius + outerPadding);
			Vector3 vector4 = vector2 + a * (radius + outerPadding);
			float yn = global::TerrainMeta.NormalizeY(vector2.y);
			topomap.ForEach(v, v2, vector3, vector4, delegate(int x, int z)
			{
				float x2 = topomap.Coordinate(x);
				float z2 = topomap.Coordinate(z);
				Vector3 vector5 = global::TerrainMeta.Denormalize(new Vector3(x2, yn, z2));
				Vector3 b2 = ray.ClosestPoint(vector5);
				float value = (vector5 - b2).Magnitude2D();
				if (Mathf.InverseLerp(radius + outerPadding, radius - innerPadding, value) * opacity > 0.3f)
				{
					topomap.AddTopology(x, z, this.Topology);
				}
			});
			v = vector3;
			v2 = vector4;
		}
	}

	// Token: 0x06005F9F RID: 24479 RVA: 0x0021F1C0 File Offset: 0x0021D3C0
	public void AdjustPlacementMap(float width)
	{
		global::TerrainPlacementMap placementmap = global::TerrainMeta.PlacementMap;
		float num = 1f;
		float radius = width * 0.5f;
		Vector3 startPoint = this.Path.GetStartPoint();
		this.Path.GetEndPoint();
		Vector3 vector = this.Path.GetStartTangent();
		Vector3 normalized = vector.XZ3D().normalized;
		Vector3 a = global::PathList.rot90 * normalized;
		Vector3 v = startPoint - a * radius;
		Vector3 v2 = startPoint + a * radius;
		float num2 = this.Path.Length + num;
		for (float num3 = 0f; num3 < num2; num3 += num)
		{
			Vector3 vector2 = this.Spline ? this.Path.GetPointCubicHermite(num3) : this.Path.GetPoint(num3);
			vector = this.Path.GetTangent(num3);
			normalized = vector.XZ3D().normalized;
			a = global::PathList.rot90 * normalized;
			Ray ray = new Ray(vector2, vector);
			Vector3 vector3 = vector2 - a * radius;
			Vector3 vector4 = vector2 + a * radius;
			float yn = global::TerrainMeta.NormalizeY(vector2.y);
			placementmap.ForEach(v, v2, vector3, vector4, delegate(int x, int z)
			{
				float x2 = placementmap.Coordinate(x);
				float z2 = placementmap.Coordinate(z);
				Vector3 vector5 = global::TerrainMeta.Denormalize(new Vector3(x2, yn, z2));
				Vector3 b = ray.ClosestPoint(vector5);
				if ((vector5 - b).Magnitude2D() <= radius)
				{
					placementmap.SetBlocked(x, z);
				}
			});
			v = vector3;
			v2 = vector4;
		}
	}

	// Token: 0x06005FA0 RID: 24480 RVA: 0x0021F36C File Offset: 0x0021D56C
	public List<global::PathList.MeshObject> CreateMesh(Mesh[] meshes, float normalSmoothing, bool snapToTerrain, bool snapStartToTerrain, bool snapEndToTerrain, bool scaleWidthWithLength = false, bool topAligned = false, int roundVertices = 0)
	{
		global::MeshCache.Data[] array = new global::MeshCache.Data[meshes.Length];
		global::MeshData[] array2 = new global::MeshData[meshes.Length];
		for (int i = 0; i < meshes.Length; i++)
		{
			array[i] = global::MeshCache.Get(meshes[i]);
			array2[i] = new global::MeshData();
		}
		global::MeshData[] array3 = array2;
		for (int j = 0; j < array3.Length; j++)
		{
			array3[j].AllocMinimal();
		}
		Bounds bounds = meshes[meshes.Length - 1].bounds;
		Vector3 min = bounds.min;
		Vector3 size = bounds.size;
		float num = this.Width / bounds.size.x;
		List<global::PathList.MeshObject> list = new List<global::PathList.MeshObject>();
		int num2 = (int)(this.Path.Length / (num * bounds.size.z));
		int num3 = 5;
		float num4 = this.Path.Length / (float)num2;
		float randomScale = this.RandomScale;
		float meshOffset = this.MeshOffset;
		float baseRadius = this.Width * 0.5f;
		int num5 = array[0].vertices.Length;
		int num6 = array[0].triangles.Length;
		global::TerrainHeightMap heightMap = global::TerrainMeta.HeightMap;
		for (int k = 0; k < num2; k += num3)
		{
			float distance = (float)k * num4 + 0.5f * (float)num3 * num4;
			Vector3 vector = this.Spline ? this.Path.GetPointCubicHermite(distance) : this.Path.GetPoint(distance);
			int num7 = 0;
			while (num7 < num3 && k + num7 < num2)
			{
				float num8 = (float)(k + num7) * num4;
				for (int l = 0; l < meshes.Length; l++)
				{
					global::MeshCache.Data data = array[l];
					global::MeshData meshData = array2[l];
					int count = meshData.vertices.Count;
					for (int m = 0; m < data.vertices.Length; m++)
					{
						Vector2 item = data.uv[m];
						Vector3 vector2 = data.vertices[m];
						Vector3 vector3 = data.normals[m];
						Vector4 vector4 = data.tangents[m];
						float t = (vector2.x - min.x) / size.x;
						float num9 = vector2.y - min.y;
						if (topAligned)
						{
							num9 -= size.y;
						}
						float num10 = (vector2.z - min.z) / size.z;
						float num11 = num8 + num10 * num4;
						object obj = this.Spline ? this.Path.GetPointCubicHermite(num11) : this.Path.GetPoint(num11);
						Vector3 tangent = this.Path.GetTangent(num11);
						Vector3 normalized = tangent.XZ3D().normalized;
						Vector3 vector5 = global::PathList.rot90 * normalized;
						Vector3 vector6 = Vector3.Cross(tangent, vector5);
						Quaternion rotation = Quaternion.LookRotation(normalized, vector6);
						float radius = global::PathList.GetRadius(num11, this.Path.Length, baseRadius, randomScale, scaleWidthWithLength);
						object a = obj;
						Vector3 vector7 = a - vector5 * radius;
						Vector3 vector8 = a + vector5 * radius;
						if (snapToTerrain)
						{
							vector7.y = heightMap.GetHeight(vector7);
							vector8.y = heightMap.GetHeight(vector8);
						}
						vector7 += vector6 * meshOffset;
						vector8 += vector6 * meshOffset;
						vector2 = Vector3.Lerp(vector7, vector8, t);
						if ((snapStartToTerrain && num11 < 0.1f) || (snapEndToTerrain && num11 > this.Path.Length - 0.1f))
						{
							vector2.y = heightMap.GetHeight(vector2);
						}
						else
						{
							vector2.y += num9;
						}
						vector2 -= vector;
						vector3 = rotation * vector3;
						Vector3 vector9 = new Vector3(vector4.x, vector4.y, vector4.z);
						vector9 = rotation * vector9;
						vector4.Set(vector9.x, vector9.y, vector9.z, vector4.w);
						if (normalSmoothing > 0f)
						{
							vector3 = Vector3.Slerp(vector3, Vector3.up, normalSmoothing);
						}
						if (roundVertices > 0)
						{
							vector2.x = (float)Math.Round((double)vector2.x, roundVertices);
							vector2.y = (float)Math.Round((double)vector2.y, roundVertices);
							vector2.z = (float)Math.Round((double)vector2.z, roundVertices);
						}
						meshData.vertices.Add(vector2);
						meshData.normals.Add(vector3);
						meshData.tangents.Add(vector4);
						meshData.uv.Add(item);
					}
					for (int n = 0; n < data.triangles.Length; n++)
					{
						int num12 = data.triangles[n];
						meshData.triangles.Add(count + num12);
					}
				}
				num7++;
			}
			list.Add(new global::PathList.MeshObject(vector, array2));
			array3 = array2;
			for (int j = 0; j < array3.Length; j++)
			{
				array3[j].Clear();
			}
		}
		array3 = array2;
		for (int j = 0; j < array3.Length; j++)
		{
			array3[j].Free();
		}
		return list;
	}

	// Token: 0x06005FA1 RID: 24481 RVA: 0x0021F89C File Offset: 0x0021DA9C
	public List<global::PathList.MeshObject> CreateMeshRiverInterior(Mesh[] meshes, bool snapToTerrain, bool snapStartToTerrain, bool snapEndToTerrain, Bounds bounds, bool scaleWidthWithLength = false, int roundVertices = 0)
	{
		global::MeshCache.Data[] array = new global::MeshCache.Data[meshes.Length];
		for (int i = 0; i < meshes.Length; i++)
		{
			array[i] = global::MeshCache.Get(meshes[i]);
		}
		global::MeshData meshData = new global::MeshData();
		meshData.vertices = Pool.Get<List<Vector3>>();
		meshData.triangles = Pool.Get<List<int>>();
		meshData.uv = Pool.Get<List<Vector2>>();
		global::MeshData meshData2 = new global::MeshData();
		meshData2.vertices = Pool.Get<List<Vector3>>();
		meshData2.triangles = Pool.Get<List<int>>();
		meshData2.uv = Pool.Get<List<Vector2>>();
		Dictionary<global::PathList.WeldVertex, int> dictionary = new Dictionary<global::PathList.WeldVertex, int>();
		Vector3 min = bounds.min;
		Vector3 size = bounds.size;
		float num = this.Width / bounds.size.x;
		int num2 = (int)(this.Path.Length / (num * bounds.size.z));
		int num3 = 5;
		float num4 = this.Path.Length / (float)num2;
		float randomScale = this.RandomScale;
		float meshOffset = this.MeshOffset;
		float baseRadius = this.Width * 0.5f;
		global::TerrainHeightMap heightMap = global::TerrainMeta.HeightMap;
		List<global::PathList.MeshObject> list = new List<global::PathList.MeshObject>();
		for (int j = 0; j < num2; j += num3)
		{
			float distance = (float)j * num4 + 0.5f * (float)num3 * num4;
			Vector3 vector = this.Spline ? this.Path.GetPointCubicHermite(distance) : this.Path.GetPoint(distance);
			int num5 = 0;
			while (num5 < num3 && j + num5 < num2)
			{
				float num6 = (float)(j + num5) * num4;
				bool flag = j == 0;
				bool flag2 = num5 == 0;
				bool flag3 = j == num2 - 1;
				bool flag4 = num5 == num3 - 1 || j + num5 == num2 - 1;
				int num7 = flag2 ? 4 : 3;
				for (int k = 0; k < num7; k++)
				{
					int num8 = k;
					global::MeshCache.Data data = array[num8];
					global::MeshData meshData3 = meshData;
					int count = meshData3.vertices.Count;
					float x;
					if (num8 == 2 && (!flag4 || !flag3))
					{
						x = 1f;
					}
					else if (num8 == 3 && flag2 && !flag)
					{
						x = 1f;
					}
					else
					{
						x = 0f;
					}
					float y = (num8 == 0) ? 1f : 0f;
					for (int l = 0; l < data.vertices.Length; l++)
					{
						Vector3 vector2 = data.vertices[l];
						float t = (vector2.x - min.x) / size.x;
						float num9 = vector2.y - min.y;
						float num10 = (vector2.z - min.z) / size.z;
						float num11 = num6 + num10 * num4;
						object obj = this.Spline ? this.Path.GetPointCubicHermite(num11) : this.Path.GetPoint(num11);
						Vector3 tangent = this.Path.GetTangent(num11);
						Vector3 normalized = tangent.XZ3D().normalized;
						Vector3 vector3 = global::PathList.rot90 * normalized;
						Vector3 a = Vector3.Cross(tangent, vector3);
						float radius = global::PathList.GetRadius(num11, this.Path.Length, baseRadius, randomScale, scaleWidthWithLength);
						object a2 = obj;
						Vector3 vector4 = a2 - vector3 * radius;
						Vector3 vector5 = a2 + vector3 * radius;
						if (snapToTerrain)
						{
							vector4.y = heightMap.GetHeight(vector4);
							vector5.y = heightMap.GetHeight(vector5);
						}
						vector4 += a * meshOffset;
						vector5 += a * meshOffset;
						vector2 = Vector3.Lerp(vector4, vector5, t);
						if ((snapStartToTerrain && num11 < 0.1f) || (snapEndToTerrain && num11 > this.Path.Length - 0.1f))
						{
							vector2.y = heightMap.GetHeight(vector2);
						}
						else
						{
							vector2.y += num9;
						}
						vector2 -= vector;
						if (roundVertices > 0)
						{
							vector2.x = (float)Math.Round((double)vector2.x, roundVertices);
							vector2.y = (float)Math.Round((double)vector2.y, roundVertices);
							vector2.z = (float)Math.Round((double)vector2.z, roundVertices);
						}
						meshData3.vertices.Add(vector2);
						meshData3.uv.Add(new Vector2(x, y));
					}
					for (int m = 0; m < data.triangles.Length; m++)
					{
						int num12 = data.triangles[m];
						meshData3.triangles.Add(count + num12);
					}
				}
				num5++;
			}
			for (int n = 0; n < meshData.triangles.Count; n++)
			{
				int index = meshData.triangles[n];
				Vector3 vector6 = meshData.vertices[index];
				Vector2 item = meshData.uv[index];
				global::PathList.WeldVertex key = new global::PathList.WeldVertex
				{
					x = vector6.x,
					y = vector6.y,
					z = vector6.z,
					alwaysUnderwater = meshData.uv[index].x,
					topSurface = meshData.uv[index].y
				};
				int count2;
				if (!dictionary.TryGetValue(key, out count2))
				{
					count2 = meshData2.vertices.Count;
					dictionary.Add(key, count2);
					meshData2.vertices.Add(vector6);
					meshData2.uv.Add(item);
				}
				meshData2.triangles.Add(count2);
			}
			list.Add(new global::PathList.MeshObject(vector, new global::MeshData[]
			{
				meshData2
			}));
			meshData.Clear();
			meshData2.Clear();
			dictionary.Clear();
		}
		meshData.Free();
		meshData2.Free();
		return list;
	}

	// Token: 0x06005FA2 RID: 24482 RVA: 0x0021FE60 File Offset: 0x0021E060
	public static float GetRadius(float distance, float length, float baseRadius, float randomScale, bool scaleWidthWithLength)
	{
		if (scaleWidthWithLength)
		{
			float t = Mathf.Sqrt(Mathf.Max(0f, length - distance) / 100f);
			float num = (length > 0f) ? Mathf.Lerp(3f, 1f, t) : 1f;
			float t2 = distance / 1000f;
			float num2 = Mathf.Lerp(1f, 8f, t2);
			baseRadius = baseRadius * num2 * num;
		}
		return Mathf.Lerp(baseRadius, baseRadius * randomScale, global::Noise.SimplexUnsigned(distance * 0.005f));
	}

	// Token: 0x06005FA3 RID: 24483 RVA: 0x0021FEE0 File Offset: 0x0021E0E0
	public static float GetDepth(float distance, float length, float baseDepth, float randomScale, bool scaleWidthWithLength)
	{
		if (scaleWidthWithLength)
		{
			float t = distance / 1000f;
			float num = Mathf.Lerp(1f, 3f, t);
			baseDepth *= num;
		}
		return Mathf.Lerp(baseDepth, baseDepth * randomScale, global::Noise.SimplexUnsigned(distance * 0.005f));
	}

	// Token: 0x04004E5C RID: 20060
	private static Quaternion rot90 = Quaternion.Euler(0f, 90f, 0f);

	// Token: 0x04004E5D RID: 20061
	private static Quaternion rot180 = Quaternion.Euler(0f, 180f, 0f);

	// Token: 0x04004E5E RID: 20062
	private static Quaternion rot270 = Quaternion.Euler(0f, 270f, 0f);

	// Token: 0x04004E5F RID: 20063
	public const float EndWidthScale = 3f;

	// Token: 0x04004E60 RID: 20064
	public const float EndScaleDistance = 100f;

	// Token: 0x04004E61 RID: 20065
	public const float LengthWidthScale = 8f;

	// Token: 0x04004E62 RID: 20066
	public const float LengthDepthScale = 3f;

	// Token: 0x04004E63 RID: 20067
	public const float LengthScaleDistance = 1000f;

	// Token: 0x04004E64 RID: 20068
	public string Name;

	// Token: 0x04004E65 RID: 20069
	public global::PathInterpolator Path;

	// Token: 0x04004E66 RID: 20070
	public bool Spline;

	// Token: 0x04004E67 RID: 20071
	public bool Start;

	// Token: 0x04004E68 RID: 20072
	public bool End;

	// Token: 0x04004E69 RID: 20073
	public float Width;

	// Token: 0x04004E6A RID: 20074
	public float InnerPadding;

	// Token: 0x04004E6B RID: 20075
	public float OuterPadding;

	// Token: 0x04004E6C RID: 20076
	public float InnerFade;

	// Token: 0x04004E6D RID: 20077
	public float OuterFade;

	// Token: 0x04004E6E RID: 20078
	public float RandomScale;

	// Token: 0x04004E6F RID: 20079
	public float MeshOffset;

	// Token: 0x04004E70 RID: 20080
	public float TerrainOffset;

	// Token: 0x04004E71 RID: 20081
	public int Topology;

	// Token: 0x04004E72 RID: 20082
	public int Splat;

	// Token: 0x04004E73 RID: 20083
	public int Hierarchy;

	// Token: 0x04004E74 RID: 20084
	public global::PathFinder.Node ProcgenStartNode;

	// Token: 0x04004E75 RID: 20085
	public global::PathFinder.Node ProcgenEndNode;

	// Token: 0x04004E76 RID: 20086
	public const float StepSize = 1f;

	// Token: 0x04004E77 RID: 20087
	private static float[] placements = new float[]
	{
		0f,
		-1f,
		1f
	};

	// Token: 0x02000D4B RID: 3403
	public enum Side
	{
		// Token: 0x04004E79 RID: 20089
		Both,
		// Token: 0x04004E7A RID: 20090
		Left,
		// Token: 0x04004E7B RID: 20091
		Right,
		// Token: 0x04004E7C RID: 20092
		Any
	}

	// Token: 0x02000D4C RID: 3404
	public enum Placement
	{
		// Token: 0x04004E7E RID: 20094
		Center,
		// Token: 0x04004E7F RID: 20095
		Side
	}

	// Token: 0x02000D4D RID: 3405
	public enum Alignment
	{
		// Token: 0x04004E81 RID: 20097
		None,
		// Token: 0x04004E82 RID: 20098
		Neighbor,
		// Token: 0x04004E83 RID: 20099
		Forward,
		// Token: 0x04004E84 RID: 20100
		Inward
	}

	// Token: 0x02000D4E RID: 3406
	[Serializable]
	public class BasicObject
	{
		// Token: 0x04004E85 RID: 20101
		public string Folder;

		// Token: 0x04004E86 RID: 20102
		public global::SpawnFilter Filter;

		// Token: 0x04004E87 RID: 20103
		public global::PathList.Placement Placement;

		// Token: 0x04004E88 RID: 20104
		public bool AlignToNormal = true;

		// Token: 0x04004E89 RID: 20105
		public bool HeightToTerrain = true;

		// Token: 0x04004E8A RID: 20106
		public float Offset;
	}

	// Token: 0x02000D4F RID: 3407
	[Serializable]
	public class SideObject
	{
		// Token: 0x04004E8B RID: 20107
		public string Folder;

		// Token: 0x04004E8C RID: 20108
		public global::SpawnFilter Filter;

		// Token: 0x04004E8D RID: 20109
		public global::PathList.Side Side;

		// Token: 0x04004E8E RID: 20110
		public global::PathList.Alignment Alignment;

		// Token: 0x04004E8F RID: 20111
		public float Density = 1f;

		// Token: 0x04004E90 RID: 20112
		public float Distance = 25f;

		// Token: 0x04004E91 RID: 20113
		public float Offset = 2f;
	}

	// Token: 0x02000D50 RID: 3408
	[Serializable]
	public class PathObject
	{
		// Token: 0x04004E92 RID: 20114
		public string Folder;

		// Token: 0x04004E93 RID: 20115
		public global::SpawnFilter Filter;

		// Token: 0x04004E94 RID: 20116
		public global::PathList.Alignment Alignment;

		// Token: 0x04004E95 RID: 20117
		public float Density = 1f;

		// Token: 0x04004E96 RID: 20118
		public float Distance = 5f;

		// Token: 0x04004E97 RID: 20119
		public float Dithering = 5f;
	}

	// Token: 0x02000D51 RID: 3409
	[Serializable]
	public class BridgeObject
	{
		// Token: 0x04004E98 RID: 20120
		public string Folder;

		// Token: 0x04004E99 RID: 20121
		public float Distance = 10f;
	}

	// Token: 0x02000D52 RID: 3410
	public class MeshObject
	{
		// Token: 0x06005FA9 RID: 24489 RVA: 0x0022001C File Offset: 0x0021E21C
		public MeshObject(Vector3 meshPivot, global::MeshData[] meshData)
		{
			this.Position = meshPivot;
			this.Meshes = new Mesh[meshData.Length];
			for (int i = 0; i < this.Meshes.Length; i++)
			{
				global::MeshData meshData2 = meshData[i];
				Mesh mesh = this.Meshes[i] = new Mesh();
				meshData2.Apply(mesh);
				mesh.RecalculateUVDistributionMetrics(1E-09f);
			}
		}

		// Token: 0x04004E9A RID: 20122
		public Vector3 Position;

		// Token: 0x04004E9B RID: 20123
		public Mesh[] Meshes;
	}

	// Token: 0x02000D53 RID: 3411
	private struct WeldVertex : IEquatable<global::PathList.WeldVertex>
	{
		// Token: 0x06005FAA RID: 24490 RVA: 0x0022007C File Offset: 0x0021E27C
		public override bool Equals(object other)
		{
			return other is global::PathList.WeldVertex && this.Equals((global::PathList.WeldVertex)other);
		}

		// Token: 0x06005FAB RID: 24491 RVA: 0x00220094 File Offset: 0x0021E294
		public bool Equals(global::PathList.WeldVertex other)
		{
			return Vector3.Distance(new Vector3(this.x, this.y, this.z), new Vector3(other.x, other.y, other.z)) < 0.001f && this.alwaysUnderwater == other.alwaysUnderwater && this.topSurface == other.topSurface;
		}

		// Token: 0x06005FAC RID: 24492 RVA: 0x002200FC File Offset: 0x0021E2FC
		public override int GetHashCode()
		{
			int value = Mathf.RoundToInt(this.x * 999.99994f);
			int value2 = Mathf.RoundToInt(this.y * 999.99994f);
			int value3 = Mathf.RoundToInt(this.z * 999.99994f);
			return HashCode.Combine<int, int, int, float, float>(value, value2, value3, this.alwaysUnderwater, this.topSurface);
		}

		// Token: 0x04004E9C RID: 20124
		private const float EPSILON = 0.001f;

		// Token: 0x04004E9D RID: 20125
		private const float INV_EPSILON = 999.99994f;

		// Token: 0x04004E9E RID: 20126
		public float x;

		// Token: 0x04004E9F RID: 20127
		public float y;

		// Token: 0x04004EA0 RID: 20128
		public float z;

		// Token: 0x04004EA1 RID: 20129
		public float alwaysUnderwater;

		// Token: 0x04004EA2 RID: 20130
		public float topSurface;
	}
}
