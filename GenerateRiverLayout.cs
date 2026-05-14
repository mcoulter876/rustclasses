using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000E4A RID: 3658
public class GenerateRiverLayout : global::ProceduralComponent
{
	// Token: 0x060063EE RID: 25582 RVA: 0x0023B8D8 File Offset: 0x00239AD8
	public override void Process(uint seed)
	{
		if (global::World.Networked)
		{
			global::TerrainMeta.Path.Rivers.Clear();
			global::TerrainMeta.Path.Rivers.AddRange(global::World.GetPaths("River"));
			return;
		}
		if (!global::World.Config.Rivers)
		{
			return;
		}
		List<global::PathList> list = new List<global::PathList>();
		global::TerrainHeightMap heightMap = global::TerrainMeta.HeightMap;
		global::TerrainTopologyMap topologyMap = global::TerrainMeta.TopologyMap;
		global::TerrainBiomeMap biomeMap = global::TerrainMeta.BiomeMap;
		List<Vector3> list2 = new List<Vector3>();
		int num = 3;
		if (global::World.Size <= 4000U)
		{
			num = 2;
		}
		Vector3[] array = new Vector3[]
		{
			new Vector3(-1f, 0f, -1f),
			new Vector3(-1f, 0f, 1f),
			new Vector3(1f, 0f, -1f),
			new Vector3(1f, 0f, 1f)
		};
		for (float num2 = global::TerrainMeta.Center.z + 250f; num2 < global::TerrainMeta.Max.z - 750f; num2 += 5f)
		{
			for (float num3 = global::TerrainMeta.Center.x + 250f; num3 < global::TerrainMeta.Max.x - 750f; num3 += 5f)
			{
				foreach (Vector3 vector in array)
				{
					Vector3 vector2 = new Vector3(vector.x * num3, 0f, vector.z * num2);
					float num4 = vector2.y = heightMap.GetHeight(vector2);
					if (vector2.y > 15f)
					{
						Vector3 normal = heightMap.GetNormal(vector2);
						if (normal.y > 0.01f && normal.y < 0.99f)
						{
							bool flag = false;
							foreach (global::PathList pathList in list)
							{
								foreach (Vector3 b8 in pathList.Path.Points)
								{
									if ((vector2 - b8).SqrMagnitude2D() < 67600f)
									{
										flag = true;
										break;
									}
								}
								if (flag)
								{
									break;
								}
							}
							if (!flag)
							{
								Vector2 normalized = normal.XZ2D().normalized;
								float value = Vector3.Angle(Vector3.up, normal);
								list2.Add(vector2);
								float baseRadius = 4f;
								int num5 = 0;
								int k = 0;
								while (k < 5000)
								{
									int num6 = k * 4;
									Vector2 vector3 = normalized.Rotate(Mathf.Sin((float)num6 * 0.017453292f * 0.5f) * Mathf.InverseLerp(30f, 10f, value) * 60f);
									vector2.x += vector3.x * 4f;
									vector2.z += vector3.y * 4f;
									bool flag2 = false;
									for (int l = 0; l < list2.Count - 10; l++)
									{
										Line line = new Line(list2[l], list2[l + 1]);
										Vector3 b2 = line.ClosestPoint(vector2);
										if ((vector2 - b2).SqrMagnitude2D() < 16900f)
										{
											flag2 = true;
											break;
										}
									}
									if (flag2)
									{
										break;
									}
									float height = heightMap.GetHeight(vector2);
									if (height > num4 + 32f)
									{
										break;
									}
									float num7 = Mathf.Min(height, num4);
									float t = Mathf.Lerp(0.15f, 0.95f, Mathf.InverseLerp(10f, 0f, num7));
									vector2.y = Mathf.Lerp(vector2.y, num7, t);
									float radius = global::PathList.GetRadius((float)num6, 0f, baseRadius, 0.75f, true);
									float radius2 = global::PathList.GetRadius((float)num6, (float)num6, baseRadius, 0.75f, true);
									int num8 = Mathf.RoundToInt(radius2 / 4f);
									Vector3 vector4 = new Vector3(vector3.x, 0f, vector3.y);
									Vector3 b3 = vector4 * (radius * 1.5f);
									Vector3 b4 = vector4 * (radius2 + 1f + 64f);
									Vector3 a3 = global::GenerateRiverLayout.rot90 * vector4;
									Vector3 b5 = a3 * (radius * 1.5f);
									Vector3 b6 = a3 * (radius2 + 1f + 64f);
									bool topology = topologyMap.GetTopology(vector2, radius + 1f + 64f) != 0;
									int num9 = topologyMap.GetTopology(vector2) & topologyMap.GetTopology(vector2 - b3) & topologyMap.GetTopology(vector2 + b3) & topologyMap.GetTopology(vector2 + b4) & topologyMap.GetTopology(vector2 - b5) & topologyMap.GetTopology(vector2 - b6) & topologyMap.GetTopology(vector2 + b5) & topologyMap.GetTopology(vector2 + b6);
									int topology2 = topologyMap.GetTopology(vector2);
									int num10 = 3742724;
									int num11 = 128;
									int num12 = 128;
									if (((topology ? 1 : 0) & num10) != 0)
									{
										break;
									}
									if ((num9 & num11) != 0)
									{
										list2.Add(vector2);
										if (list2.Count >= 62)
										{
											list.Add(new global::PathList("River " + (global::TerrainMeta.Path.Rivers.Count + list.Count).ToString(), list2.ToArray())
											{
												Spline = true,
												Width = 8f,
												InnerPadding = 1f,
												OuterPadding = 1f,
												InnerFade = 16f,
												OuterFade = 64f,
												RandomScale = 0.75f,
												MeshOffset = -0.5f,
												TerrainOffset = -1.5f,
												Topology = 16384,
												Splat = 128,
												Start = true,
												End = true
											});
											break;
										}
										break;
									}
									else
									{
										if ((topology2 & num12) != 0 || vector2.y < 0f)
										{
											if (num5++ >= num8)
											{
												break;
											}
										}
										else if (num5 > 0)
										{
											break;
										}
										if (k % 4 == 0)
										{
											list2.Add(vector2);
										}
										normal = heightMap.GetNormal(vector2);
										value = Vector3.Angle(Vector3.up, normal);
										normalized = Vector2.Lerp(normalized, normal.XZ2D().normalized, 0.025f).normalized;
										num4 = num7;
										k++;
									}
								}
								list2.Clear();
							}
						}
					}
				}
			}
		}
		list.Sort((global::PathList a, global::PathList b) => b.Path.Points.Length.CompareTo(a.Path.Points.Length));
		int num13 = (int)(global::World.Size / 16U);
		bool[,] array3 = new bool[num13, num13];
		int num14 = 0;
		for (int m = 0; m < list.Count; m++)
		{
			global::PathList pathList2 = list[m];
			bool flag3 = biomeMap.GetBiomeMaxType(pathList2.Path.GetEndPoint(), -1) == 16;
			if (num14 >= num && !flag3)
			{
				list.RemoveAt(m--);
			}
			else
			{
				bool flag4 = false;
				for (int n = 0; n < m; n++)
				{
					global::PathList pathList3 = list[n];
					foreach (Vector3 a2 in pathList2.Path.Points)
					{
						foreach (Vector3 b7 in pathList3.Path.Points)
						{
							if ((a2 - b7).sqrMagnitude < 67600f)
							{
								list.RemoveAt(m--);
								flag4 = true;
							}
							if (flag4)
							{
								break;
							}
						}
						if (flag4)
						{
							break;
						}
					}
					if (flag4)
					{
						break;
					}
				}
				if (!flag4)
				{
					for (int num15 = 0; num15 < pathList2.Path.Points.Length; num15++)
					{
						Vector3 vector5 = pathList2.Path.Points[num15];
						int num16 = Mathf.Clamp((int)(global::TerrainMeta.NormalizeX(vector5.x) * (float)num13), 0, num13 - 1);
						int num17 = Mathf.Clamp((int)(global::TerrainMeta.NormalizeZ(vector5.z) * (float)num13), 0, num13 - 1);
						if (array3[num17, num16])
						{
							list.RemoveAt(m--);
							flag4 = true;
							break;
						}
					}
					if (!flag4)
					{
						int num18 = -1;
						int num19 = -1;
						for (int num20 = 0; num20 < pathList2.Path.Points.Length; num20++)
						{
							Vector3 vector6 = pathList2.Path.Points[num20];
							int num21 = Mathf.Clamp((int)(global::TerrainMeta.NormalizeX(vector6.x) * (float)num13), 0, num13 - 1);
							int num22 = Mathf.Clamp((int)(global::TerrainMeta.NormalizeZ(vector6.z) * (float)num13), 0, num13 - 1);
							if (num18 != -1)
							{
								array3[num22, num18] = true;
							}
							if (num19 != -1)
							{
								array3[num19, num21] = true;
							}
							array3[num22, num21] = true;
							num18 = num21;
							num19 = num22;
						}
						if (!flag3)
						{
							num14++;
						}
					}
				}
			}
		}
		for (int num23 = 0; num23 < list.Count; num23++)
		{
			global::PathList pathList4 = list[num23];
			string str = "River ";
			int i = global::TerrainMeta.Path.Rivers.Count + num23;
			pathList4.Name = str + i.ToString();
		}
		foreach (global::PathList pathList5 in list)
		{
			pathList5.Path.Smoothen(4, new Vector3(1f, 0f, 1f), null);
			pathList5.Path.Smoothen(8, new Vector3(0f, 1f, 0f), null);
			pathList5.Path.Resample(7.5f);
			pathList5.Path.RecalculateTangents();
		}
		global::TerrainMeta.Path.Rivers.AddRange(list);
	}

	// Token: 0x0400525E RID: 21086
	public const float Width = 8f;

	// Token: 0x0400525F RID: 21087
	public const float InnerPadding = 1f;

	// Token: 0x04005260 RID: 21088
	public const float OuterPadding = 1f;

	// Token: 0x04005261 RID: 21089
	public const float InnerFade = 16f;

	// Token: 0x04005262 RID: 21090
	public const float OuterFade = 64f;

	// Token: 0x04005263 RID: 21091
	public const float RandomScale = 0.75f;

	// Token: 0x04005264 RID: 21092
	public const float MeshOffset = -0.5f;

	// Token: 0x04005265 RID: 21093
	public const float TerrainOffset = -1.5f;

	// Token: 0x04005266 RID: 21094
	private static Quaternion rot90 = Quaternion.Euler(0f, 90f, 0f);
}
