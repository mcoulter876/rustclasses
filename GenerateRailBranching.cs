using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000E36 RID: 3638
public class GenerateRailBranching : global::ProceduralComponent
{
	// Token: 0x060063B8 RID: 25528 RVA: 0x002387C0 File Offset: 0x002369C0
	private global::PathList CreateSegment(int number, Vector3[] points)
	{
		return new global::PathList("Rail " + number.ToString(), points)
		{
			Spline = true,
			Width = 4f,
			InnerPadding = 1f,
			OuterPadding = 1f,
			InnerFade = 1f,
			OuterFade = 32f,
			RandomScale = 1f,
			MeshOffset = 0f,
			TerrainOffset = -0.125f,
			Topology = 524288,
			Splat = 128,
			Hierarchy = 1
		};
	}

	// Token: 0x060063B9 RID: 25529 RVA: 0x00238860 File Offset: 0x00236A60
	public override void Process(uint seed)
	{
		if (global::World.Networked)
		{
			return;
		}
		int min = Mathf.RoundToInt(40f);
		int max = Mathf.RoundToInt(53.333332f);
		int min2 = Mathf.RoundToInt(40f);
		int max2 = Mathf.RoundToInt(120f);
		float num = 120f;
		float num2 = num * num;
		List<global::PathList> list = new List<global::PathList>();
		int[,] array = global::TerrainPath.CreateRailCostmap(ref seed);
		global::PathFinder pathFinder = new global::PathFinder(array, true, true);
		int length = array.GetLength(0);
		foreach (global::MonumentInfo monumentInfo in global::TerrainMeta.Path.Monuments)
		{
			foreach (global::TerrainPathConnect terrainPathConnect in (from target in monumentInfo.GetComponentsInChildren<global::TerrainPathConnect>(true)
			where target.Type == global::InfrastructureType.Rail
			select target).ToArray<global::TerrainPathConnect>())
			{
				pathFinder.PushPointsAdditional.Add(global::PathFinder.GetPoint(terrainPathConnect.transform.position, length));
			}
		}
		if (pathFinder.PushPointsAdditional.Count > 0)
		{
			pathFinder.PushDistance = 10;
			pathFinder.PushMultiplier = int.MaxValue;
		}
		List<Vector3> list2 = new List<Vector3>();
		List<Vector3> list3 = new List<Vector3>();
		List<Vector3> list4 = new List<Vector3>();
		HashSet<Vector3> hashSet = new HashSet<Vector3>();
		foreach (global::PathList pathList in global::TerrainMeta.Path.Rails)
		{
			foreach (global::PathList pathList2 in global::TerrainMeta.Path.Rails)
			{
				if (pathList != pathList2)
				{
					foreach (Vector3 vector in pathList.Path.Points)
					{
						foreach (Vector3 b in pathList2.Path.Points)
						{
							if ((vector - b).sqrMagnitude < num2)
							{
								hashSet.Add(vector);
								break;
							}
						}
					}
				}
			}
		}
		foreach (global::PathList pathList3 in global::TerrainMeta.Path.Rails)
		{
			global::PathInterpolator path = pathList3.Path;
			Vector3[] points3 = path.Points;
			Vector3[] tangents = path.Tangents;
			int num3 = path.MinIndex + 1 + 8;
			int num4 = path.MaxIndex - 1 - 8;
			for (int k = num3; k <= num4; k++)
			{
				list2.Clear();
				list3.Clear();
				list4.Clear();
				int num5 = SeedRandom.Range(ref seed, min2, max2);
				int num6 = SeedRandom.Range(ref seed, min, max);
				int num7 = k;
				int num8 = k + num5;
				if (num8 < num4)
				{
					Vector3 from = tangents[num7];
					Vector3 to = tangents[num8];
					if (Vector3.Angle(from, to) <= 30f)
					{
						Vector3 vector2 = points3[num7];
						Vector3 vector3 = points3[num8];
						if (!hashSet.Contains(vector2) && !hashSet.Contains(vector3))
						{
							global::PathFinder.Point point = global::PathFinder.GetPoint(vector2, length);
							global::PathFinder.Point point2 = global::PathFinder.GetPoint(vector3, length);
							k += num6;
							global::PathFinder.Node node = pathFinder.FindPath(point, point2, 250000);
							if (node != null)
							{
								global::PathFinder.Node node2 = null;
								global::PathFinder.Node node3 = null;
								global::PathFinder.Node node4 = node;
								while (node4 != null && node4.next != null)
								{
									if (node4 == node.next)
									{
										node2 = node4;
									}
									if (node4.next.next == null)
									{
										node3 = node4;
									}
									node4 = node4.next;
								}
								if (node2 != null && node3 != null)
								{
									node3.next = null;
									for (int l = 0; l < 8; l++)
									{
										int num9 = num7 + (l + 1 - 8);
										int num10 = num8 + l;
										list2.Add(points3[num9]);
										list3.Add(points3[num10]);
									}
									list4.AddRange(list2);
									for (global::PathFinder.Node node5 = node2; node5 != null; node5 = node5.next)
									{
										float normX = ((float)node5.point.x + 0.5f) / (float)length;
										float normZ = ((float)node5.point.y + 0.5f) / (float)length;
										float x = global::TerrainMeta.DenormalizeX(normX);
										float z = global::TerrainMeta.DenormalizeZ(normZ);
										float y = Mathf.Max(global::TerrainMeta.HeightMap.GetHeight(normX, normZ), 1f);
										list4.Add(new Vector3(x, y, z));
									}
									list4.AddRange(list3);
									int num11 = 8;
									int num12 = list4.Count - 1 - 8;
									Vector3 to2 = Vector3.Normalize(list4[num11 + 16] - list4[num11]);
									Vector3 to3 = Vector3.Normalize(list4[num12] - list4[num12 - 16]);
									Vector3 vector4 = Vector3.Normalize(points3[num7 + 16] - points3[num7]);
									Vector3 vector5 = Vector3.Normalize(points3[num8] - points3[(num8 - 16 + points3.Length) % points3.Length]);
									float num13 = Vector3.SignedAngle(vector4, to2, Vector3.up);
									float num14 = -Vector3.SignedAngle(vector5, to3, Vector3.up);
									if (Mathf.Sign(num13) == Mathf.Sign(num14) && Mathf.Abs(num13) <= 60f && Mathf.Abs(num14) <= 60f)
									{
										Vector3 a = global::GenerateRailBranching.rot90 * vector4;
										Vector3 a2 = global::GenerateRailBranching.rot90 * vector5;
										if (num13 < 0f)
										{
											a = -a;
										}
										if (num14 < 0f)
										{
											a2 = -a2;
										}
										for (int m = 0; m < 16; m++)
										{
											int num15 = m;
											int num16 = list4.Count - m - 1;
											float t = Mathf.InverseLerp(0f, 8f, (float)m);
											float d = Mathf.SmoothStep(0f, 2f, t) * 4f;
											List<Vector3> list5 = list4;
											int n = num15;
											list5[n] += a * d;
											list5 = list4;
											n = num16;
											list5[n] += a2 * d;
										}
										bool flag = false;
										bool flag2 = false;
										foreach (Vector3 worldPos in list4)
										{
											bool blocked = global::TerrainMeta.PlacementMap.GetBlocked(worldPos);
											if (!flag2 && !flag && !blocked)
											{
												flag = true;
											}
											if (flag && !flag2 && blocked)
											{
												flag2 = true;
											}
											if (flag && flag2 && !blocked)
											{
												list4.Clear();
												break;
											}
										}
										if (list4.Count != 0)
										{
											if (list4.Count >= 2)
											{
												int number = global::TerrainMeta.Path.Rails.Count + list.Count;
												global::PathList pathList4 = this.CreateSegment(number, list4.ToArray());
												pathList4.Start = false;
												pathList4.End = false;
												pathList4.ProcgenStartNode = node2;
												pathList4.ProcgenEndNode = node3;
												list.Add(pathList4);
											}
											k += num5;
										}
									}
								}
							}
						}
					}
				}
			}
		}
		using (List<global::PathList>.Enumerator enumerator2 = list.GetEnumerator())
		{
			while (enumerator2.MoveNext())
			{
				global::PathList rail = enumerator2.Current;
				Func<int, float> filter = delegate(int i)
				{
					float a3 = Mathf.InverseLerp(0f, 8f, (float)i);
					float b2 = Mathf.InverseLerp((float)rail.Path.DefaultMaxIndex, (float)(rail.Path.DefaultMaxIndex - 8), (float)i);
					return Mathf.SmoothStep(0f, 1f, Mathf.Min(a3, b2));
				};
				rail.Path.Smoothen(32, new Vector3(1f, 0f, 1f), filter);
				rail.Path.Smoothen(64, new Vector3(0f, 1f, 0f), filter);
				rail.Path.Resample(7.5f);
				rail.Path.RecalculateTangents();
				rail.AdjustPlacementMap(20f);
			}
		}
		global::TerrainMeta.Path.Rails.AddRange(list);
	}

	// Token: 0x04005209 RID: 21001
	public const float Width = 4f;

	// Token: 0x0400520A RID: 21002
	public const float InnerPadding = 1f;

	// Token: 0x0400520B RID: 21003
	public const float OuterPadding = 1f;

	// Token: 0x0400520C RID: 21004
	public const float InnerFade = 1f;

	// Token: 0x0400520D RID: 21005
	public const float OuterFade = 32f;

	// Token: 0x0400520E RID: 21006
	public const float RandomScale = 1f;

	// Token: 0x0400520F RID: 21007
	public const float MeshOffset = 0f;

	// Token: 0x04005210 RID: 21008
	public const float TerrainOffset = -0.125f;

	// Token: 0x04005211 RID: 21009
	private static Quaternion rot90 = Quaternion.Euler(0f, 90f, 0f);

	// Token: 0x04005212 RID: 21010
	private const int MaxDepth = 250000;
}
