using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000E39 RID: 3641
public class GenerateRailLayout : global::ProceduralComponent
{
	// Token: 0x060063C1 RID: 25537 RVA: 0x00239200 File Offset: 0x00237400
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

	// Token: 0x060063C2 RID: 25538 RVA: 0x002392A0 File Offset: 0x002374A0
	public override void Process(uint seed)
	{
		if (global::World.Networked)
		{
			global::TerrainMeta.Path.Rails.Clear();
			global::TerrainMeta.Path.Rails.AddRange(global::World.GetPaths("Rail"));
			using (List<global::PathList>.Enumerator enumerator = global::TerrainMeta.Path.Rails.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					global::PathList rail = enumerator.Current;
					Func<int, float> filter = delegate(int i)
					{
						float a3 = Mathf.InverseLerp(0f, 8f, (float)i);
						float b2 = Mathf.InverseLerp((float)rail.Path.DefaultMaxIndex, (float)(rail.Path.DefaultMaxIndex - 8), (float)i);
						return Mathf.SmoothStep(0f, 1f, Mathf.Min(a3, b2));
					};
					Vector3[] points = rail.Path.Points;
					for (int i2 = 1; i2 < points.Length - 1; i2++)
					{
						Vector3 vector = points[i2];
						vector.y = Mathf.Max(global::TerrainMeta.HeightMap.GetHeight(vector), 1f);
						points[i2] = vector;
					}
					rail.Path.Smoothen(64, new Vector3(0f, 1f, 0f), filter);
					rail.Path.RecalculateTangents();
				}
			}
			return;
		}
		if (!global::World.Config.AboveGroundRails)
		{
			return;
		}
		List<global::PathList> list = new List<global::PathList>();
		int[,] array = global::TerrainPath.CreateRailCostmap(ref seed);
		global::PathFinder pathFinder = new global::PathFinder(array, true, true);
		global::PathFinder pathFinder2 = new global::PathFinder(array, true, true);
		int length = array.GetLength(0);
		new List<global::GenerateRailLayout.PathSegment>();
		List<global::PathFinder.Point> list2 = new List<global::PathFinder.Point>();
		List<global::PathFinder.Point> list3 = new List<global::PathFinder.Point>();
		List<global::PathFinder.Point> list4 = new List<global::PathFinder.Point>();
		List<Vector3> list5 = new List<Vector3>();
		foreach (global::PathList pathList in global::TerrainMeta.Path.Rails)
		{
			for (global::PathFinder.Node node = pathList.ProcgenStartNode; node != null; node = node.next)
			{
				list2.Add(node.point);
			}
		}
		foreach (global::MonumentInfo monumentInfo in global::TerrainMeta.Path.Monuments)
		{
			pathFinder.PushPoint = monumentInfo.GetPathFinderPoint(length);
			global::PathFinder pathFinder3 = pathFinder;
			int j = pathFinder.PushDistance = monumentInfo.GetPathFinderRadius(length);
			pathFinder3.PushRadius = j;
			pathFinder.PushMultiplier = 50000;
			int num = int.MaxValue;
			global::TerrainPathConnect[] array2 = (from target in monumentInfo.GetComponentsInChildren<global::TerrainPathConnect>(true)
			where target.Type == global::InfrastructureType.Rail
			orderby global::GenerateRailLayout.<Process>g__DistanceToRail|13_0(target.transform.position)
			select target).ToArray<global::TerrainPathConnect>();
			foreach (global::TerrainPathConnect terrainPathConnect in array2)
			{
				pathFinder.PushPointsAdditional.Clear();
				pathFinder.BlockedPointsAdditional.Clear();
				Vector3 vector2 = terrainPathConnect.transform.position;
				foreach (global::TerrainPathConnect terrainPathConnect2 in array2)
				{
					if (!(terrainPathConnect == terrainPathConnect2))
					{
						Vector3 position = terrainPathConnect2.transform.position;
						global::PathFinder.Point point = global::PathFinder.GetPoint(terrainPathConnect2.transform.position, length);
						pathFinder.PushPointsAdditional.Add(point);
						vector2 += position;
					}
				}
				vector2 /= (float)array2.Length;
				Vector3 vector3 = (array2.Length > 1) ? (terrainPathConnect.transform.position - vector2).normalized : terrainPathConnect.transform.forward;
				foreach (global::PathList pathList2 in list)
				{
					pathFinder.PushPointsAdditional.Add(global::PathFinder.GetPoint(pathList2.Path.GetEndPoint(), length));
					global::PathFinder.Point point2 = global::PathFinder.GetPoint(pathList2.Path.GetStartPoint(), length);
					Vector3[] points2 = pathList2.Path.Points;
					for (int k = 0; k < points2.Length; k++)
					{
						global::PathFinder.Point point3 = global::PathFinder.GetPoint(points2[k], length);
						pathFinder.BlockedPointsAdditional.Add(point3);
						pathFinder.BlockedPointsAdditional.Add(new global::PathFinder.Point(point3.x, point2.y));
						pathFinder.BlockedPointsAdditional.Add(new global::PathFinder.Point(point2.x, point3.y));
						point2 = point3;
					}
					if (pathList2.ProcgenStartNode != null)
					{
						global::PathFinder.Point point4 = pathList2.ProcgenStartNode.point;
						for (global::PathFinder.Node node2 = pathList2.ProcgenStartNode; node2 != null; node2 = node2.next)
						{
							global::PathFinder.Point point5 = node2.point;
							pathFinder.BlockedPointsAdditional.Add(point5);
							pathFinder.BlockedPointsAdditional.Add(new global::PathFinder.Point(point5.x, point4.y));
							pathFinder.BlockedPointsAdditional.Add(new global::PathFinder.Point(point4.x, point5.y));
							point4 = point5;
						}
					}
				}
				list5.Clear();
				Vector3 vector4 = terrainPathConnect.transform.position;
				Vector3 b = terrainPathConnect.transform.forward * 7.5f;
				global::PathFinder.Point point6 = global::PathFinder.GetPoint(vector4, length);
				int num2 = 0;
				while ((num2 < 8 && pathFinder.Heuristic(point6, list2) > 1) || (num2 < 16 && !pathFinder.IsWalkable(point6)))
				{
					list5.Add(vector4);
					vector4 += b;
					point6 = global::PathFinder.GetPoint(vector4, length);
					num2++;
				}
				if (pathFinder.IsWalkable(point6))
				{
					list3.Clear();
					list3.Add(point6);
					list4.Clear();
					list4.AddRange(list2);
					global::PathFinder.Node node3 = pathFinder.FindPathDirected(list3, list4, 250000);
					bool flag = false;
					if (node3 == null && list.Count > 0 && num != 2147483647)
					{
						global::PathList pathList3 = list[list.Count - 1];
						list4.Clear();
						for (int l = 0; l < pathList3.Path.Points.Length; l++)
						{
							list4.Add(global::PathFinder.GetPoint(pathList3.Path.Points[l], length));
						}
						node3 = pathFinder2.FindPathDirected(list3, list4, 250000);
						flag = true;
					}
					if (node3 != null)
					{
						global::PathFinder.Node node4 = null;
						global::PathFinder.Node node5 = null;
						global::PathFinder.Node node6 = node3;
						while (node6 != null && node6.next != null)
						{
							if (node6 == node3.next)
							{
								node4 = node6;
							}
							if (node6.next.next == null)
							{
								node5 = node6;
								node5.next = null;
							}
							node6 = node6.next;
						}
						for (global::PathFinder.Node node7 = node4; node7 != null; node7 = node7.next)
						{
							float normX = ((float)node7.point.x + 0.5f) / (float)length;
							float normZ = ((float)node7.point.y + 0.5f) / (float)length;
							float x = global::TerrainMeta.DenormalizeX(normX);
							float z = global::TerrainMeta.DenormalizeZ(normZ);
							float y = Mathf.Max(global::TerrainMeta.HeightMap.GetHeight(normX, normZ), 1f);
							list5.Add(new Vector3(x, y, z));
						}
						if (list5.Count >= 1)
						{
							Vector3 a = list5[list5.Count - 1];
							Vector3 to = vector3;
							global::PathList pathList4 = null;
							float num3 = float.MaxValue;
							int num4 = -1;
							if (!flag)
							{
								using (List<global::PathList>.Enumerator enumerator = global::TerrainMeta.Path.Rails.GetEnumerator())
								{
									while (enumerator.MoveNext())
									{
										global::PathList pathList5 = enumerator.Current;
										Vector3[] points3 = pathList5.Path.Points;
										for (int m = 0; m < points3.Length; m++)
										{
											float num5 = Vector3.Distance(a, points3[m]);
											if (num5 < num3)
											{
												num3 = num5;
												pathList4 = pathList5;
												num4 = m;
											}
										}
									}
									goto IL_7F4;
								}
								goto IL_783;
							}
							goto IL_783;
							IL_7F4:
							int num6 = 1;
							if (!flag)
							{
								Vector3 tangentByIndex = pathList4.Path.GetTangentByIndex(num4);
								num6 = ((Vector3.Angle(tangentByIndex, to) < Vector3.Angle(-tangentByIndex, to)) ? 1 : -1);
								if (num != 2147483647)
								{
									GenericsUtil.Swap<int>(ref num, ref num6);
									num6 = -num6;
								}
								else
								{
									num = num6;
								}
							}
							Vector3 vector5 = Vector3.Normalize(pathList4.Path.GetPointByIndex(num4 + num6 * 8 * 2) - pathList4.Path.GetPointByIndex(num4));
							Vector3 a2 = global::GenerateRailLayout.rot90 * vector5;
							if (!flag)
							{
								Vector3 to2 = Vector3.Normalize(list5[list5.Count - 1] - list5[Mathf.Max(0, list5.Count - 1 - 16)]);
								if (-Vector3.SignedAngle(vector5, to2, Vector3.up) < 0f)
								{
									a2 = -a2;
								}
							}
							for (int n = 0; n < 8; n++)
							{
								float t = Mathf.InverseLerp(7f, 0f, (float)n);
								float d = Mathf.SmoothStep(0f, 2f, t) * 4f;
								list5.Add(pathList4.Path.GetPointByIndex(num4 + num6 * n) + a2 * d);
							}
							if (list5.Count >= 2)
							{
								int number = global::TerrainMeta.Path.Rails.Count + list.Count;
								global::PathList rail = this.CreateSegment(number, list5.ToArray());
								rail.Start = true;
								rail.End = false;
								rail.ProcgenStartNode = node4;
								rail.ProcgenEndNode = node5;
								Func<int, float> filter2 = delegate(int i)
								{
									float a3 = Mathf.InverseLerp(0f, 8f, (float)i);
									float b2 = Mathf.InverseLerp((float)rail.Path.DefaultMaxIndex, (float)(rail.Path.DefaultMaxIndex - 8), (float)i);
									return Mathf.SmoothStep(0f, 1f, Mathf.Min(a3, b2));
								};
								rail.Path.Smoothen(32, new Vector3(1f, 0f, 1f), filter2);
								rail.Path.Smoothen(64, new Vector3(0f, 1f, 0f), filter2);
								rail.Path.Resample(7.5f);
								rail.Path.RecalculateTangents();
								list.Add(rail);
								goto IL_A4F;
							}
							goto IL_A4F;
							IL_783:
							foreach (global::PathList pathList6 in list)
							{
								Vector3[] points4 = pathList6.Path.Points;
								for (int num7 = 0; num7 < points4.Length; num7++)
								{
									float num8 = Vector3.Distance(a, points4[num7]);
									if (num8 < num3)
									{
										num3 = num8;
										pathList4 = pathList6;
										num4 = num7;
									}
								}
							}
							goto IL_7F4;
						}
					}
				}
				IL_A4F:;
			}
		}
		foreach (global::PathList pathList7 in list)
		{
			pathList7.AdjustPlacementMap(20f);
		}
		global::TerrainMeta.Path.Rails.AddRange(list);
	}

	// Token: 0x060063C5 RID: 25541 RVA: 0x00239E40 File Offset: 0x00238040
	[CompilerGenerated]
	internal static float <Process>g__DistanceToRail|13_0(Vector3 vec)
	{
		float num = float.MaxValue;
		foreach (global::PathList pathList in global::TerrainMeta.Path.Rails)
		{
			foreach (Vector3 b in pathList.Path.Points)
			{
				num = Mathf.Min(num, (vec - b).Magnitude2D());
			}
		}
		return num;
	}

	// Token: 0x04005216 RID: 21014
	public const float Width = 4f;

	// Token: 0x04005217 RID: 21015
	public const float InnerPadding = 1f;

	// Token: 0x04005218 RID: 21016
	public const float OuterPadding = 1f;

	// Token: 0x04005219 RID: 21017
	public const float InnerFade = 1f;

	// Token: 0x0400521A RID: 21018
	public const float OuterFade = 32f;

	// Token: 0x0400521B RID: 21019
	public const float RandomScale = 1f;

	// Token: 0x0400521C RID: 21020
	public const float MeshOffset = 0f;

	// Token: 0x0400521D RID: 21021
	public const float TerrainOffset = -0.125f;

	// Token: 0x0400521E RID: 21022
	private static Quaternion rot90 = Quaternion.Euler(0f, 90f, 0f);

	// Token: 0x0400521F RID: 21023
	private const int MaxDepth = 250000;

	// Token: 0x02000E3A RID: 3642
	private class PathNode
	{
		// Token: 0x04005220 RID: 21024
		public global::MonumentInfo monument;

		// Token: 0x04005221 RID: 21025
		public global::TerrainPathConnect target;

		// Token: 0x04005222 RID: 21026
		public global::PathFinder.Node node;
	}

	// Token: 0x02000E3B RID: 3643
	private class PathSegment
	{
		// Token: 0x04005223 RID: 21027
		public global::PathFinder.Node start;

		// Token: 0x04005224 RID: 21028
		public global::PathFinder.Node end;

		// Token: 0x04005225 RID: 21029
		public global::TerrainPathConnect origin;

		// Token: 0x04005226 RID: 21030
		public global::TerrainPathConnect target;
	}
}
