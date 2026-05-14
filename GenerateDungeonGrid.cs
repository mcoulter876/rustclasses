using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000E15 RID: 3605
public class GenerateDungeonGrid : global::ProceduralComponent
{
	// Token: 0x170007B3 RID: 1971
	// (get) Token: 0x06006365 RID: 25445 RVA: 0x00234078 File Offset: 0x00232278
	public override bool RunOnCache
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06006366 RID: 25446 RVA: 0x0023407C File Offset: 0x0023227C
	public override void Process(uint seed)
	{
		global::GenerateDungeonGrid.<>c__DisplayClass19_0 CS$<>8__locals1;
		CS$<>8__locals1.<>4__this = this;
		if (global::World.Cached)
		{
			return;
		}
		if (global::World.Networked)
		{
			global::World.Spawn("Dungeon", null);
			return;
		}
		if (this.ConnectionType == global::InfrastructureType.Tunnel && !global::World.Config.BelowGroundRails)
		{
			return;
		}
		global::Prefab<global::DungeonGridCell>[] array = global::Prefab.Load<global::DungeonGridCell>("assets/bundled/prefabs/autospawn/" + this.TunnelFolder, null, null, true, false);
		if (array == null || array.Length == 0)
		{
			return;
		}
		global::Prefab<global::DungeonGridCell>[] array2 = global::Prefab.Load<global::DungeonGridCell>("assets/bundled/prefabs/autospawn/" + this.StationFolder, null, null, true, false);
		if (array2 == null || array2.Length == 0)
		{
			return;
		}
		global::Prefab<global::DungeonGridCell>[] array3 = global::Prefab.Load<global::DungeonGridCell>("assets/bundled/prefabs/autospawn/" + this.UpwardsFolder, null, null, true, false);
		if (array3 == null)
		{
			return;
		}
		global::Prefab<global::DungeonGridCell>[] array4 = global::Prefab.Load<global::DungeonGridCell>("assets/bundled/prefabs/autospawn/" + this.TransitionFolder, null, null, true, false);
		if (array4 == null)
		{
			return;
		}
		global::Prefab<global::DungeonGridLink>[] array5 = global::Prefab.Load<global::DungeonGridLink>("assets/bundled/prefabs/autospawn/" + this.LinkFolder, null, null, true, false);
		if (array5 == null)
		{
			return;
		}
		array5 = (from x in array5
		orderby x.Component.Priority descending
		select x).ToArray<global::Prefab<global::DungeonGridLink>>();
		List<global::DungeonGridInfo> list = global::TerrainMeta.Path ? global::TerrainMeta.Path.DungeonGridEntrances : null;
		WorldSpaceGrid<global::Prefab<global::DungeonGridCell>> worldSpaceGrid = new WorldSpaceGrid<global::Prefab<global::DungeonGridCell>>(global::TerrainMeta.Size.x, (float)this.CellSize, WorldSpaceGrid.RoundingMode.Down);
		int[,] array6 = new int[worldSpaceGrid.CellCount, worldSpaceGrid.CellCount];
		CS$<>8__locals1.hashmap = new global::DungeonGridConnectionHash[worldSpaceGrid.CellCount, worldSpaceGrid.CellCount];
		CS$<>8__locals1.pathFinder = new global::PathFinder(array6, false, true);
		int cellCount = worldSpaceGrid.CellCount;
		int num = 0;
		int num2 = worldSpaceGrid.CellCount - 1;
		for (int i = 0; i < cellCount; i++)
		{
			for (int j = 0; j < cellCount; j++)
			{
				array6[j, i] = 1;
			}
		}
		List<global::GenerateDungeonGrid.PathSegment> list2 = new List<global::GenerateDungeonGrid.PathSegment>();
		List<global::GenerateDungeonGrid.PathLink> list3 = new List<global::GenerateDungeonGrid.PathLink>();
		List<global::GenerateDungeonGrid.PathNode> list4 = new List<global::GenerateDungeonGrid.PathNode>();
		CS$<>8__locals1.unconnectedNodeList = new List<global::GenerateDungeonGrid.PathNode>();
		CS$<>8__locals1.secondaryNodeList = new List<global::GenerateDungeonGrid.PathNode>();
		List<global::PathFinder.Point> list5 = new List<global::PathFinder.Point>();
		List<global::PathFinder.Point> list6 = new List<global::PathFinder.Point>();
		List<global::PathFinder.Point> list7 = new List<global::PathFinder.Point>();
		using (List<global::DungeonGridInfo>.Enumerator enumerator = list.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				global::DungeonGridInfo entrance = enumerator.Current;
				global::GenerateDungeonGrid.<>c__DisplayClass19_1 CS$<>8__locals2;
				CS$<>8__locals2.entrance = entrance;
				foreach (global::TerrainPathConnect terrainPathConnect in CS$<>8__locals2.entrance.GetComponentsInChildren<global::TerrainPathConnect>(true))
				{
					global::GenerateDungeonGrid.<>c__DisplayClass19_2 CS$<>8__locals3 = new global::GenerateDungeonGrid.<>c__DisplayClass19_2();
					if (terrainPathConnect.Type == this.ConnectionType)
					{
						Vector2i vector2i = worldSpaceGrid.WorldToGridCoords(terrainPathConnect.transform.position);
						if (array6[vector2i.x, vector2i.y] != 2147483647)
						{
							CS$<>8__locals3.stationNode = CS$<>8__locals1.pathFinder.FindClosestWalkable(new global::PathFinder.Point(vector2i.x, vector2i.y), 1);
							if (CS$<>8__locals3.stationNode != null)
							{
								global::Prefab<global::DungeonGridCell> prefab = (vector2i.x > num) ? worldSpaceGrid[vector2i.x - 1, vector2i.y] : null;
								global::Prefab<global::DungeonGridCell> prefab2 = (vector2i.x < num2) ? worldSpaceGrid[vector2i.x + 1, vector2i.y] : null;
								global::Prefab<global::DungeonGridCell> prefab3 = (vector2i.y > num) ? worldSpaceGrid[vector2i.x, vector2i.y - 1] : null;
								object obj = (vector2i.y < num2) ? worldSpaceGrid[vector2i.x, vector2i.y + 1] : null;
								global::DungeonGridConnectionType dungeonGridConnectionType = (prefab != null) ? prefab.Component.East : global::DungeonGridConnectionType.None;
								global::DungeonGridConnectionType dungeonGridConnectionType2 = (prefab2 != null) ? prefab2.Component.West : global::DungeonGridConnectionType.None;
								global::DungeonGridConnectionType dungeonGridConnectionType3 = (prefab3 != null) ? prefab3.Component.North : global::DungeonGridConnectionType.None;
								object obj2 = obj;
								global::DungeonGridConnectionType dungeonGridConnectionType4 = (obj2 != null) ? obj2.Component.South : global::DungeonGridConnectionType.None;
								bool flag = prefab != null || vector2i.x <= num;
								bool flag2 = prefab2 != null || vector2i.x >= num2;
								bool flag3 = prefab3 != null || vector2i.y <= num;
								bool flag4 = obj2 != null || vector2i.y >= num2;
								global::Prefab<global::DungeonGridCell> prefab4 = null;
								float num3 = float.MaxValue;
								array2.Shuffle(ref seed);
								foreach (global::Prefab<global::DungeonGridCell> prefab5 in array2)
								{
									if ((!flag || prefab5.Component.West == dungeonGridConnectionType) && (!flag2 || prefab5.Component.East == dungeonGridConnectionType2) && (!flag3 || prefab5.Component.South == dungeonGridConnectionType3) && (!flag4 || prefab5.Component.North == dungeonGridConnectionType4))
									{
										global::DungeonVolume componentInChildren = prefab5.Object.GetComponentInChildren<global::DungeonVolume>();
										global::DungeonVolume componentInChildren2 = CS$<>8__locals2.entrance.GetComponentInChildren<global::DungeonVolume>();
										OBB bounds = componentInChildren.GetBounds(worldSpaceGrid.GridToWorldCoords(vector2i), Quaternion.identity);
										OBB bounds2 = componentInChildren2.GetBounds(CS$<>8__locals2.entrance.transform.position, Quaternion.identity);
										if (!bounds.Intersects2D(bounds2))
										{
											global::DungeonGridLink componentInChildren3 = prefab5.Object.GetComponentInChildren<global::DungeonGridLink>();
											Vector3 b7 = worldSpaceGrid.GridToWorldCoords(new Vector2i(vector2i.x, vector2i.y)) + componentInChildren3.UpSocket.localPosition;
											float num4 = (terrainPathConnect.transform.position - b7).Magnitude2D();
											if (num3 >= num4)
											{
												prefab4 = prefab5;
												num3 = num4;
											}
										}
									}
								}
								if (prefab4 != null)
								{
									worldSpaceGrid[vector2i.x, vector2i.y] = prefab4;
									array6[vector2i.x, vector2i.y] = int.MaxValue;
									global::GenerateDungeonGrid.<>c__DisplayClass19_3 CS$<>8__locals4;
									CS$<>8__locals4.isStartPoint = (CS$<>8__locals1.secondaryNodeList.Count == 0);
									CS$<>8__locals1.secondaryNodeList.RemoveAll((global::GenerateDungeonGrid.PathNode x) => x.node.point == CS$<>8__locals3.stationNode.point);
									CS$<>8__locals1.unconnectedNodeList.RemoveAll((global::GenerateDungeonGrid.PathNode x) => x.node.point == CS$<>8__locals3.stationNode.point);
									if (prefab4.Component.West != global::DungeonGridConnectionType.None)
									{
										CS$<>8__locals3.<Process>g__AddNode|2(vector2i.x - 1, vector2i.y, ref CS$<>8__locals1, ref CS$<>8__locals2, ref CS$<>8__locals4);
									}
									if (prefab4.Component.East != global::DungeonGridConnectionType.None)
									{
										CS$<>8__locals3.<Process>g__AddNode|2(vector2i.x + 1, vector2i.y, ref CS$<>8__locals1, ref CS$<>8__locals2, ref CS$<>8__locals4);
									}
									if (prefab4.Component.South != global::DungeonGridConnectionType.None)
									{
										CS$<>8__locals3.<Process>g__AddNode|2(vector2i.x, vector2i.y - 1, ref CS$<>8__locals1, ref CS$<>8__locals2, ref CS$<>8__locals4);
									}
									if (prefab4.Component.North != global::DungeonGridConnectionType.None)
									{
										CS$<>8__locals3.<Process>g__AddNode|2(vector2i.x, vector2i.y + 1, ref CS$<>8__locals1, ref CS$<>8__locals2, ref CS$<>8__locals4);
									}
									global::GenerateDungeonGrid.PathLink pathLink = new global::GenerateDungeonGrid.PathLink();
									global::DungeonGridLink componentInChildren4 = CS$<>8__locals2.entrance.gameObject.GetComponentInChildren<global::DungeonGridLink>();
									Vector3 position = CS$<>8__locals2.entrance.transform.position;
									Vector3 eulerAngles = CS$<>8__locals2.entrance.transform.rotation.eulerAngles;
									global::DungeonGridLink componentInChildren5 = prefab4.Object.GetComponentInChildren<global::DungeonGridLink>();
									Vector3 position2 = worldSpaceGrid.GridToWorldCoords(new Vector2i(vector2i.x, vector2i.y));
									Vector3 zero = Vector3.zero;
									pathLink.downwards = new global::GenerateDungeonGrid.PathLinkSide();
									pathLink.downwards.origin = new global::GenerateDungeonGrid.PathLinkSegment();
									pathLink.downwards.origin.position = position;
									pathLink.downwards.origin.rotation = Quaternion.Euler(eulerAngles);
									pathLink.downwards.origin.scale = Vector3.one;
									pathLink.downwards.origin.link = componentInChildren4;
									pathLink.downwards.segments = new List<global::GenerateDungeonGrid.PathLinkSegment>();
									pathLink.upwards = new global::GenerateDungeonGrid.PathLinkSide();
									pathLink.upwards.origin = new global::GenerateDungeonGrid.PathLinkSegment();
									pathLink.upwards.origin.position = position2;
									pathLink.upwards.origin.rotation = Quaternion.Euler(zero);
									pathLink.upwards.origin.scale = Vector3.one;
									pathLink.upwards.origin.link = componentInChildren5;
									pathLink.upwards.segments = new List<global::GenerateDungeonGrid.PathLinkSegment>();
									list3.Add(pathLink);
								}
							}
						}
					}
				}
			}
			goto IL_B80;
		}
		IL_831:
		if (CS$<>8__locals1.unconnectedNodeList.Count == 0)
		{
			global::GenerateDungeonGrid.PathNode node = CS$<>8__locals1.secondaryNodeList[0];
			CS$<>8__locals1.unconnectedNodeList.AddRange(from x in CS$<>8__locals1.secondaryNodeList
			where x.monument == node.monument
			select x);
			CS$<>8__locals1.secondaryNodeList.RemoveAll((global::GenerateDungeonGrid.PathNode x) => x.monument == node.monument);
			Vector2i vector2i2 = worldSpaceGrid.WorldToGridCoords(node.monument.transform.position);
			CS$<>8__locals1.pathFinder.PushPoint = new global::PathFinder.Point(vector2i2.x, vector2i2.y);
			CS$<>8__locals1.pathFinder.PushRadius = (CS$<>8__locals1.pathFinder.PushDistance = 2);
			CS$<>8__locals1.pathFinder.PushMultiplier = 16;
		}
		list7.Clear();
		list7.AddRange(from x in CS$<>8__locals1.unconnectedNodeList
		select x.node.point);
		list6.Clear();
		list6.AddRange(from x in list4
		select x.node.point);
		list6.AddRange(from x in CS$<>8__locals1.secondaryNodeList
		select x.node.point);
		list6.AddRange(list5);
		global::PathFinder.Node node5 = CS$<>8__locals1.pathFinder.FindPathUndirected(list6, list7, 100000);
		if (node5 == null)
		{
			global::GenerateDungeonGrid.PathNode node = CS$<>8__locals1.unconnectedNodeList[0];
			CS$<>8__locals1.secondaryNodeList.AddRange(from x in CS$<>8__locals1.unconnectedNodeList
			where x.monument == node.monument
			select x);
			CS$<>8__locals1.unconnectedNodeList.RemoveAll((global::GenerateDungeonGrid.PathNode x) => x.monument == node.monument);
			CS$<>8__locals1.secondaryNodeList.Remove(node);
			list4.Add(node);
		}
		else
		{
			global::GenerateDungeonGrid.PathSegment segment = new global::GenerateDungeonGrid.PathSegment();
			for (global::PathFinder.Node node2 = node5; node2 != null; node2 = node2.next)
			{
				if (node2 == node5)
				{
					segment.start = node2;
				}
				if (node2.next == null)
				{
					segment.end = node2;
				}
			}
			list2.Add(segment);
			global::GenerateDungeonGrid.PathNode node = CS$<>8__locals1.unconnectedNodeList.Find((global::GenerateDungeonGrid.PathNode x) => x.node.point == segment.start.point || x.node.point == segment.end.point);
			CS$<>8__locals1.secondaryNodeList.AddRange(from x in CS$<>8__locals1.unconnectedNodeList
			where x.monument == node.monument
			select x);
			CS$<>8__locals1.unconnectedNodeList.RemoveAll((global::GenerateDungeonGrid.PathNode x) => x.monument == node.monument);
			CS$<>8__locals1.secondaryNodeList.Remove(node);
			list4.Add(node);
			global::GenerateDungeonGrid.PathNode pathNode = CS$<>8__locals1.secondaryNodeList.Find((global::GenerateDungeonGrid.PathNode x) => x.node.point == segment.start.point || x.node.point == segment.end.point);
			if (pathNode != null)
			{
				CS$<>8__locals1.secondaryNodeList.Remove(pathNode);
				list4.Add(pathNode);
			}
			for (global::PathFinder.Node node3 = node5; node3 != null; node3 = node3.next)
			{
				if (node3 != node5 && node3.next != null)
				{
					list5.Add(node3.point);
				}
			}
		}
		IL_B80:
		if (CS$<>8__locals1.unconnectedNodeList.Count == 0 && CS$<>8__locals1.secondaryNodeList.Count == 0)
		{
			foreach (global::GenerateDungeonGrid.PathSegment pathSegment in list2)
			{
				global::PathFinder.Node node4 = pathSegment.start;
				while (node4 != null && node4.next != null)
				{
					global::DungeonGridConnectionHash dungeonGridConnectionHash = CS$<>8__locals1.hashmap[node4.point.x, node4.point.y];
					global::DungeonGridConnectionHash dungeonGridConnectionHash2 = CS$<>8__locals1.hashmap[node4.next.point.x, node4.next.point.y];
					if (node4.point.x > node4.next.point.x)
					{
						dungeonGridConnectionHash.West = true;
						dungeonGridConnectionHash2.East = true;
					}
					if (node4.point.x < node4.next.point.x)
					{
						dungeonGridConnectionHash.East = true;
						dungeonGridConnectionHash2.West = true;
					}
					if (node4.point.y > node4.next.point.y)
					{
						dungeonGridConnectionHash.South = true;
						dungeonGridConnectionHash2.North = true;
					}
					if (node4.point.y < node4.next.point.y)
					{
						dungeonGridConnectionHash.North = true;
						dungeonGridConnectionHash2.South = true;
					}
					CS$<>8__locals1.hashmap[node4.point.x, node4.point.y] = dungeonGridConnectionHash;
					CS$<>8__locals1.hashmap[node4.next.point.x, node4.next.point.y] = dungeonGridConnectionHash2;
					node4 = node4.next;
				}
			}
			for (int m = 0; m < worldSpaceGrid.CellCount; m++)
			{
				for (int n = 0; n < worldSpaceGrid.CellCount; n++)
				{
					if (array6[m, n] != 2147483647)
					{
						global::DungeonGridConnectionHash dungeonGridConnectionHash3 = CS$<>8__locals1.hashmap[m, n];
						if (dungeonGridConnectionHash3.Value != 0)
						{
							array.Shuffle(ref seed);
							foreach (global::Prefab<global::DungeonGridCell> prefab6 in array)
							{
								global::Prefab<global::DungeonGridCell> prefab7 = (m > num) ? worldSpaceGrid[m - 1, n] : null;
								if ((prefab7 != null) ? (prefab6.Component.West == prefab7.Component.East) : (dungeonGridConnectionHash3.West ? (prefab6.Component.West > global::DungeonGridConnectionType.None) : (prefab6.Component.West == global::DungeonGridConnectionType.None)))
								{
									global::Prefab<global::DungeonGridCell> prefab8 = (m < num2) ? worldSpaceGrid[m + 1, n] : null;
									if ((prefab8 != null) ? (prefab6.Component.East == prefab8.Component.West) : (dungeonGridConnectionHash3.East ? (prefab6.Component.East > global::DungeonGridConnectionType.None) : (prefab6.Component.East == global::DungeonGridConnectionType.None)))
									{
										global::Prefab<global::DungeonGridCell> prefab9 = (n > num) ? worldSpaceGrid[m, n - 1] : null;
										if ((prefab9 != null) ? (prefab6.Component.South == prefab9.Component.North) : (dungeonGridConnectionHash3.South ? (prefab6.Component.South > global::DungeonGridConnectionType.None) : (prefab6.Component.South == global::DungeonGridConnectionType.None)))
										{
											global::Prefab<global::DungeonGridCell> prefab10 = (n < num2) ? worldSpaceGrid[m, n + 1] : null;
											if (((prefab10 != null) ? (prefab6.Component.North == prefab10.Component.South) : (dungeonGridConnectionHash3.North ? (prefab6.Component.North > global::DungeonGridConnectionType.None) : (prefab6.Component.North == global::DungeonGridConnectionType.None))) && (prefab6.Component.West == global::DungeonGridConnectionType.None || prefab7 == null || !prefab6.Component.ShouldAvoid(prefab7.ID)) && (prefab6.Component.East == global::DungeonGridConnectionType.None || prefab8 == null || !prefab6.Component.ShouldAvoid(prefab8.ID)) && (prefab6.Component.South == global::DungeonGridConnectionType.None || prefab9 == null || !prefab6.Component.ShouldAvoid(prefab9.ID)) && (prefab6.Component.North == global::DungeonGridConnectionType.None || prefab10 == null || !prefab6.Component.ShouldAvoid(prefab10.ID)))
											{
												worldSpaceGrid[m, n] = prefab6;
												bool flag5 = prefab7 == null || prefab6.Component.WestVariant == prefab7.Component.EastVariant;
												bool flag6 = prefab9 == null || prefab6.Component.SouthVariant == prefab9.Component.NorthVariant;
												if (flag5 && flag6)
												{
													break;
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
			Vector3 zero2 = Vector3.zero;
			Vector3 rhs = Vector3.zero;
			do
			{
				rhs = zero2;
				for (int num5 = 0; num5 < worldSpaceGrid.CellCount; num5++)
				{
					for (int num6 = 0; num6 < worldSpaceGrid.CellCount; num6++)
					{
						global::Prefab<global::DungeonGridCell> prefab11 = worldSpaceGrid[num5, num6];
						if (prefab11 != null)
						{
							Vector2i cellPos = new Vector2i(num5, num6);
							Vector3 b2 = worldSpaceGrid.GridToWorldCoords(cellPos);
							while (!this.<Process>g__IsValidPrefabPlacement|19_1(prefab11, zero2 + b2, Quaternion.identity, Vector3.one, global::EnvironmentType.Underground | global::EnvironmentType.Building, ref CS$<>8__locals1))
							{
								zero2.y -= 3f;
							}
						}
					}
				}
			}
			while (zero2 != rhs);
			foreach (global::GenerateDungeonGrid.PathLink pathLink2 in list3)
			{
				pathLink2.upwards.origin.position += zero2;
			}
			foreach (global::GenerateDungeonGrid.PathLink pathLink3 in list3)
			{
				Vector3 b3 = pathLink3.upwards.origin.position + pathLink3.upwards.origin.rotation * Vector3.Scale(pathLink3.upwards.origin.upSocket.localPosition, pathLink3.upwards.origin.scale);
				Vector3 a4 = pathLink3.downwards.origin.position + pathLink3.downwards.origin.rotation * Vector3.Scale(pathLink3.downwards.origin.downSocket.localPosition, pathLink3.downwards.origin.scale) - b3;
				foreach (Vector3 vector in new Vector3[]
				{
					new Vector3(0f, 1f, 0f),
					new Vector3(1f, 1f, 1f)
				})
				{
					int num7 = 0;
					int num8 = 0;
					while (a4.magnitude > 1f && (num7 < 8 || num8 < 8))
					{
						bool flag7 = num7 > 2 && num8 > 2;
						bool flag8 = num7 > 4 && num8 > 4;
						global::Prefab<global::DungeonGridLink> prefab12 = null;
						Vector3 vector2 = Vector3.zero;
						int num9 = int.MinValue;
						Vector3 position3 = Vector3.zero;
						Quaternion rotation = Quaternion.identity;
						global::GenerateDungeonGrid.PathLinkSegment prevSegment = pathLink3.downwards.prevSegment;
						Vector3 a2 = prevSegment.position + prevSegment.rotation * Vector3.Scale(prevSegment.scale, prevSegment.downSocket.localPosition);
						Quaternion lhs = prevSegment.rotation * prevSegment.downSocket.localRotation;
						foreach (global::Prefab<global::DungeonGridLink> prefab13 in array5)
						{
							float num10 = SeedRandom.Value(ref seed);
							global::DungeonGridLink component = prefab13.Component;
							if (prevSegment.downType == component.UpType)
							{
								switch (component.DownType)
								{
								case global::DungeonGridLinkType.Elevator:
									if (flag7 || vector.x != 0f)
									{
										goto IL_180F;
									}
									if (vector.z != 0f)
									{
										goto IL_180F;
									}
									break;
								case global::DungeonGridLinkType.Transition:
									if (vector.x != 0f || vector.z != 0f)
									{
										goto IL_180F;
									}
									break;
								}
								int num11 = flag7 ? 0 : component.Priority;
								if (num9 <= num11)
								{
									Quaternion quaternion = lhs * Quaternion.Inverse(component.UpSocket.localRotation);
									Quaternion quaternion2 = quaternion * component.DownSocket.localRotation;
									global::GenerateDungeonGrid.PathLinkSegment prevSegment2 = pathLink3.upwards.prevSegment;
									Quaternion quaternion3 = prevSegment2.rotation * prevSegment2.upSocket.localRotation;
									if (component.Rotation > 0)
									{
										if (Quaternion.Angle(quaternion3, quaternion2) > (float)component.Rotation)
										{
											goto IL_180F;
										}
										Quaternion rhs2 = quaternion3 * Quaternion.Inverse(quaternion2);
										quaternion *= rhs2;
										quaternion2 *= rhs2;
									}
									Vector3 vector3 = a2 - quaternion * component.UpSocket.localPosition;
									Vector3 vector4 = quaternion * (component.DownSocket.localPosition - component.UpSocket.localPosition);
									Vector3 vector5 = a4 + vector2;
									Vector3 vector6 = a4 + vector4;
									float magnitude = vector5.magnitude;
									float magnitude2 = vector6.magnitude;
									Vector3 vector7 = Vector3.Scale(vector5, vector);
									Vector3 vector8 = Vector3.Scale(vector6, vector);
									float magnitude3 = vector7.magnitude;
									float magnitude4 = vector8.magnitude;
									if (vector2 != Vector3.zero)
									{
										if (magnitude3 < magnitude4 || (magnitude3 == magnitude4 && magnitude < magnitude2))
										{
											goto IL_180F;
										}
										if (magnitude3 == magnitude4 && magnitude == magnitude2 && num10 < 0.5f)
										{
											goto IL_180F;
										}
									}
									else if (magnitude3 <= magnitude4)
									{
										goto IL_180F;
									}
									if (Mathf.Abs(vector8.x) - Mathf.Abs(vector7.x) <= 0.01f && (Mathf.Abs(vector8.x) <= 0.01f || vector5.x * vector6.x >= 0f) && Mathf.Abs(vector8.y) - Mathf.Abs(vector7.y) <= 0.01f && (Mathf.Abs(vector8.y) <= 0.01f || vector5.y * vector6.y >= 0f) && Mathf.Abs(vector8.z) - Mathf.Abs(vector7.z) <= 0.01f && (Mathf.Abs(vector8.z) <= 0.01f || vector5.z * vector6.z >= 0f) && (!flag7 || vector.x != 0f || vector.z != 0f || component.DownType != global::DungeonGridLinkType.Default || ((Mathf.Abs(vector6.x) <= 0.01f || Mathf.Abs(vector6.x) >= this.LinkRadius * 2f - 0.1f) && (Mathf.Abs(vector6.z) <= 0.01f || Mathf.Abs(vector6.z) >= this.LinkRadius * 2f - 0.1f))))
									{
										num9 = num11;
										if (vector.x == 0f && vector.z == 0f)
										{
											if (!flag7 && Mathf.Abs(vector6.y) < this.LinkTransition - 0.1f)
											{
												goto IL_180F;
											}
										}
										else if ((!flag7 && magnitude4 > 0.01f && (Mathf.Abs(vector6.x) < this.LinkRadius * 2f - 0.1f || Mathf.Abs(vector6.z) < this.LinkRadius * 2f - 0.1f)) || (!flag8 && magnitude4 > 0.01f && (Mathf.Abs(vector6.x) < this.LinkRadius * 1f - 0.1f || Mathf.Abs(vector6.z) < this.LinkRadius * 1f - 0.1f)))
										{
											goto IL_180F;
										}
										if (!flag7 || magnitude4 >= 0.01f || magnitude2 >= 0.01f || Quaternion.Angle(quaternion3, quaternion2) <= 10f)
										{
											prefab12 = prefab13;
											vector2 = vector4;
											num9 = num11;
											position3 = vector3;
											rotation = quaternion;
										}
									}
								}
							}
							IL_180F:;
						}
						if (vector2 != Vector3.zero)
						{
							global::GenerateDungeonGrid.PathLinkSegment pathLinkSegment = new global::GenerateDungeonGrid.PathLinkSegment();
							pathLinkSegment.position = position3;
							pathLinkSegment.rotation = rotation;
							pathLinkSegment.scale = Vector3.one;
							pathLinkSegment.prefab = prefab12;
							pathLinkSegment.link = prefab12.Component;
							pathLink3.downwards.segments.Add(pathLinkSegment);
							a4 += vector2;
						}
						else
						{
							num8++;
						}
						if (vector.x > 0f || vector.z > 0f)
						{
							global::Prefab<global::DungeonGridLink> prefab14 = null;
							Vector3 vector9 = Vector3.zero;
							int num12 = int.MinValue;
							Vector3 position4 = Vector3.zero;
							Quaternion rotation2 = Quaternion.identity;
							global::GenerateDungeonGrid.PathLinkSegment prevSegment3 = pathLink3.upwards.prevSegment;
							Vector3 a3 = prevSegment3.position + prevSegment3.rotation * Vector3.Scale(prevSegment3.scale, prevSegment3.upSocket.localPosition);
							Quaternion lhs2 = prevSegment3.rotation * prevSegment3.upSocket.localRotation;
							foreach (global::Prefab<global::DungeonGridLink> prefab15 in array5)
							{
								float num13 = SeedRandom.Value(ref seed);
								global::DungeonGridLink component2 = prefab15.Component;
								if (prevSegment3.upType == component2.DownType)
								{
									switch (component2.DownType)
									{
									case global::DungeonGridLinkType.Elevator:
										if (flag7 || vector.x != 0f)
										{
											goto IL_1E07;
										}
										if (vector.z != 0f)
										{
											goto IL_1E07;
										}
										break;
									case global::DungeonGridLinkType.Transition:
										if (vector.x != 0f || vector.z != 0f)
										{
											goto IL_1E07;
										}
										break;
									}
									int num14 = flag7 ? 0 : component2.Priority;
									if (num12 <= num14)
									{
										Quaternion quaternion4 = lhs2 * Quaternion.Inverse(component2.DownSocket.localRotation);
										Quaternion quaternion5 = quaternion4 * component2.UpSocket.localRotation;
										global::GenerateDungeonGrid.PathLinkSegment prevSegment4 = pathLink3.downwards.prevSegment;
										Quaternion quaternion6 = prevSegment4.rotation * prevSegment4.downSocket.localRotation;
										if (component2.Rotation > 0)
										{
											if (Quaternion.Angle(quaternion6, quaternion5) > (float)component2.Rotation)
											{
												goto IL_1E07;
											}
											Quaternion rhs3 = quaternion6 * Quaternion.Inverse(quaternion5);
											quaternion4 *= rhs3;
											quaternion5 *= rhs3;
										}
										Vector3 vector10 = a3 - quaternion4 * component2.DownSocket.localPosition;
										Vector3 vector11 = quaternion4 * (component2.UpSocket.localPosition - component2.DownSocket.localPosition);
										Vector3 vector12 = a4 - vector9;
										Vector3 vector13 = a4 - vector11;
										float magnitude5 = vector12.magnitude;
										float magnitude6 = vector13.magnitude;
										Vector3 vector14 = Vector3.Scale(vector12, vector);
										Vector3 vector15 = Vector3.Scale(vector13, vector);
										float magnitude7 = vector14.magnitude;
										float magnitude8 = vector15.magnitude;
										if (vector9 != Vector3.zero)
										{
											if (magnitude7 < magnitude8 || (magnitude7 == magnitude8 && magnitude5 < magnitude6))
											{
												goto IL_1E07;
											}
											if (magnitude7 == magnitude8 && magnitude5 == magnitude6 && num13 < 0.5f)
											{
												goto IL_1E07;
											}
										}
										else if (magnitude7 <= magnitude8)
										{
											goto IL_1E07;
										}
										if (Mathf.Abs(vector15.x) - Mathf.Abs(vector14.x) <= 0.01f && (Mathf.Abs(vector15.x) <= 0.01f || vector12.x * vector13.x >= 0f) && Mathf.Abs(vector15.y) - Mathf.Abs(vector14.y) <= 0.01f && (Mathf.Abs(vector15.y) <= 0.01f || vector12.y * vector13.y >= 0f) && Mathf.Abs(vector15.z) - Mathf.Abs(vector14.z) <= 0.01f && (Mathf.Abs(vector15.z) <= 0.01f || vector12.z * vector13.z >= 0f) && (!flag7 || vector.x != 0f || vector.z != 0f || component2.UpType != global::DungeonGridLinkType.Default || ((Mathf.Abs(vector13.x) <= 0.01f || Mathf.Abs(vector13.x) >= this.LinkRadius * 2f - 0.1f) && (Mathf.Abs(vector13.z) <= 0.01f || Mathf.Abs(vector13.z) >= this.LinkRadius * 2f - 0.1f))))
										{
											num12 = num14;
											if (vector.x == 0f && vector.z == 0f)
											{
												if (!flag7 && Mathf.Abs(vector13.y) < this.LinkTransition - 0.1f)
												{
													goto IL_1E07;
												}
											}
											else if ((!flag7 && magnitude8 > 0.01f && (Mathf.Abs(vector13.x) < this.LinkRadius * 2f - 0.1f || Mathf.Abs(vector13.z) < this.LinkRadius * 2f - 0.1f)) || (!flag8 && magnitude8 > 0.01f && (Mathf.Abs(vector13.x) < this.LinkRadius * 1f - 0.1f || Mathf.Abs(vector13.z) < this.LinkRadius * 1f - 0.1f)))
											{
												goto IL_1E07;
											}
											if (!flag7 || magnitude8 >= 0.01f || magnitude6 >= 0.01f || Quaternion.Angle(quaternion6, quaternion5) <= 10f)
											{
												prefab14 = prefab15;
												vector9 = vector11;
												num12 = num14;
												position4 = vector10;
												rotation2 = quaternion4;
											}
										}
									}
								}
								IL_1E07:;
							}
							if (vector9 != Vector3.zero)
							{
								global::GenerateDungeonGrid.PathLinkSegment pathLinkSegment2 = new global::GenerateDungeonGrid.PathLinkSegment();
								pathLinkSegment2.position = position4;
								pathLinkSegment2.rotation = rotation2;
								pathLinkSegment2.scale = Vector3.one;
								pathLinkSegment2.prefab = prefab14;
								pathLinkSegment2.link = prefab14.Component;
								pathLink3.upwards.segments.Add(pathLinkSegment2);
								a4 -= vector9;
							}
							else
							{
								num7++;
							}
						}
						else
						{
							num7++;
						}
					}
				}
			}
			foreach (global::GenerateDungeonGrid.PathLink pathLink4 in list3)
			{
				foreach (global::GenerateDungeonGrid.PathLinkSegment pathLinkSegment3 in pathLink4.downwards.segments)
				{
					global::World.AddPrefab("Dungeon", pathLinkSegment3.prefab, pathLinkSegment3.position, pathLinkSegment3.rotation, pathLinkSegment3.scale);
				}
				foreach (global::GenerateDungeonGrid.PathLinkSegment pathLinkSegment4 in pathLink4.upwards.segments)
				{
					global::World.AddPrefab("Dungeon", pathLinkSegment4.prefab, pathLinkSegment4.position, pathLinkSegment4.rotation, pathLinkSegment4.scale);
				}
			}
			if (global::TerrainMeta.Path.Rails.Count > 0)
			{
				List<global::GenerateDungeonGrid.PrefabReplacement> list8 = new List<global::GenerateDungeonGrid.PrefabReplacement>();
				for (int num15 = 0; num15 < worldSpaceGrid.CellCount; num15++)
				{
					for (int num16 = 0; num16 < worldSpaceGrid.CellCount; num16++)
					{
						global::Prefab<global::DungeonGridCell> prefab16 = worldSpaceGrid[num15, num16];
						if (prefab16 != null && prefab16.Component.Replaceable)
						{
							Vector2i vector2i3 = new Vector2i(num15, num16);
							Vector3 vector16 = worldSpaceGrid.GridToWorldCoords(vector2i3) + zero2;
							foreach (global::Prefab<global::DungeonGridCell> prefab17 in array3)
							{
								if (prefab16.Component.North == prefab17.Component.North && prefab16.Component.South == prefab17.Component.South && prefab16.Component.West == prefab17.Component.West && prefab16.Component.East == prefab17.Component.East && this.<Process>g__IsValidPrefabPlacement|19_1(prefab17, vector16, Quaternion.identity, Vector3.one, global::EnvironmentType.Underground, ref CS$<>8__locals1) && prefab17.ApplyTerrainChecks(vector16, Quaternion.identity, Vector3.one, null) && prefab17.ApplyTerrainFilters(vector16, Quaternion.identity, Vector3.one, null))
								{
									global::MonumentInfo componentInChildren6 = prefab17.Object.GetComponentInChildren<global::MonumentInfo>();
									Vector3 vector17 = vector16;
									if (componentInChildren6)
									{
										vector17 += componentInChildren6.transform.position;
									}
									if (vector17.y >= 1f)
									{
										float distanceToAboveGroundRail = this.GetDistanceToAboveGroundRail(vector17);
										if (distanceToAboveGroundRail >= 200f)
										{
											list8.Add(new global::GenerateDungeonGrid.PrefabReplacement
											{
												gridPosition = vector2i3,
												worldPosition = vector17,
												distance = Mathf.RoundToInt(distanceToAboveGroundRail),
												prefab = prefab17
											});
										}
									}
								}
							}
						}
					}
				}
				list8.Shuffle(ref seed);
				list8.Sort((global::GenerateDungeonGrid.PrefabReplacement a, global::GenerateDungeonGrid.PrefabReplacement b) => a.distance.CompareTo(b.distance));
				int num17 = 2;
				while (num17 > 0 && list8.Count > 0)
				{
					num17--;
					global::GenerateDungeonGrid.PrefabReplacement replacement = list8[0];
					worldSpaceGrid[replacement.gridPosition.x, replacement.gridPosition.y] = replacement.prefab;
					list8.RemoveAll((global::GenerateDungeonGrid.PrefabReplacement a) => (a.worldPosition - replacement.worldPosition).magnitude < 1500f);
				}
			}
			for (int num18 = 0; num18 < worldSpaceGrid.CellCount; num18++)
			{
				for (int num19 = 0; num19 < worldSpaceGrid.CellCount; num19++)
				{
					global::Prefab<global::DungeonGridCell> prefab18 = worldSpaceGrid[num18, num19];
					if (prefab18 != null)
					{
						Vector2i cellPos2 = new Vector2i(num18, num19);
						Vector3 b4 = worldSpaceGrid.GridToWorldCoords(cellPos2);
						global::World.AddPrefab("Dungeon", prefab18, zero2 + b4, Quaternion.identity, Vector3.one);
					}
				}
			}
			for (int num20 = 0; num20 < worldSpaceGrid.CellCount - 1; num20++)
			{
				for (int num21 = 0; num21 < worldSpaceGrid.CellCount - 1; num21++)
				{
					global::Prefab<global::DungeonGridCell> prefab19 = worldSpaceGrid[num20, num21];
					global::Prefab<global::DungeonGridCell> prefab20 = worldSpaceGrid[num20 + 1, num21];
					global::Prefab<global::DungeonGridCell> prefab21 = worldSpaceGrid[num20, num21 + 1];
					if (prefab19 != null && prefab20 != null && prefab19.Component.EastVariant != prefab20.Component.WestVariant)
					{
						array4.Shuffle(ref seed);
						foreach (global::Prefab<global::DungeonGridCell> prefab22 in array4)
						{
							if (prefab22.Component.West == prefab19.Component.East && prefab22.Component.East == prefab20.Component.West && prefab22.Component.WestVariant == prefab19.Component.EastVariant && prefab22.Component.EastVariant == prefab20.Component.WestVariant)
							{
								Vector2i cellPos3 = new Vector2i(num20, num21);
								Vector3 b5 = worldSpaceGrid.GridToWorldCoords(cellPos3) + new Vector3(worldSpaceGrid.CellSizeHalf, 0f, 0f);
								global::World.AddPrefab("Dungeon", prefab22, zero2 + b5, Quaternion.identity, Vector3.one);
								break;
							}
						}
					}
					if (prefab19 != null && prefab21 != null && prefab19.Component.NorthVariant != prefab21.Component.SouthVariant)
					{
						array4.Shuffle(ref seed);
						foreach (global::Prefab<global::DungeonGridCell> prefab23 in array4)
						{
							if (prefab23.Component.South == prefab19.Component.North && prefab23.Component.North == prefab21.Component.South && prefab23.Component.SouthVariant == prefab19.Component.NorthVariant && prefab23.Component.NorthVariant == prefab21.Component.SouthVariant)
							{
								Vector2i cellPos4 = new Vector2i(num20, num21);
								Vector3 b6 = worldSpaceGrid.GridToWorldCoords(cellPos4) + new Vector3(0f, 0f, worldSpaceGrid.CellSizeHalf);
								global::World.AddPrefab("Dungeon", prefab23, zero2 + b6, Quaternion.identity, Vector3.one);
								break;
							}
						}
					}
				}
			}
			return;
		}
		goto IL_831;
	}

	// Token: 0x06006367 RID: 25447 RVA: 0x002366B8 File Offset: 0x002348B8
	private float GetDistanceToAboveGroundRail(Vector3 pos)
	{
		float num = float.MaxValue;
		if (global::TerrainMeta.Path)
		{
			foreach (global::PathList pathList in global::TerrainMeta.Path.Rails)
			{
				foreach (Vector3 a in pathList.Path.Points)
				{
					num = Mathf.Min(num, Vector3Ex.Distance2D(a, pos));
				}
			}
		}
		return num;
	}

	// Token: 0x06006369 RID: 25449 RVA: 0x002367CC File Offset: 0x002349CC
	[CompilerGenerated]
	private bool <Process>g__IsValidPrefabPlacement|19_1(global::Prefab<global::DungeonGridCell> prefab, Vector3 pos, Quaternion rot, Vector3 scale, global::EnvironmentType type, ref global::GenerateDungeonGrid.<>c__DisplayClass19_0 A_6)
	{
		Vector3 b = Vector3.up * 9f;
		Vector3 b2 = Vector3.up * (this.LinkTransition + 1f);
		return (prefab.CheckEnvironmentVolumesBelowAltitude(pos + b, rot, scale, global::EnvironmentType.Underground, global::EnvironmentType.Entrance, 0f) || prefab.CheckEnvironmentVolumesInsideTerrain(pos + b, rot, scale, global::EnvironmentType.TrainTunnels, global::EnvironmentType.Entrance, 0f)) && !prefab.CheckEnvironmentVolumes(pos + b2, rot, scale, type) && !prefab.CheckEnvironmentVolumes(pos, rot, scale, type);
	}

	// Token: 0x040051BF RID: 20927
	public string TunnelFolder = string.Empty;

	// Token: 0x040051C0 RID: 20928
	public string StationFolder = string.Empty;

	// Token: 0x040051C1 RID: 20929
	public string UpwardsFolder = string.Empty;

	// Token: 0x040051C2 RID: 20930
	public string TransitionFolder = string.Empty;

	// Token: 0x040051C3 RID: 20931
	public string LinkFolder = string.Empty;

	// Token: 0x040051C4 RID: 20932
	public global::InfrastructureType ConnectionType = global::InfrastructureType.Tunnel;

	// Token: 0x040051C5 RID: 20933
	public int CellSize = 216;

	// Token: 0x040051C6 RID: 20934
	public float LinkHeight = 1.5f;

	// Token: 0x040051C7 RID: 20935
	public float LinkRadius = 3f;

	// Token: 0x040051C8 RID: 20936
	public float LinkTransition = 9f;

	// Token: 0x040051C9 RID: 20937
	private const int MaxDepth = 100000;

	// Token: 0x02000E16 RID: 3606
	private class PathNode
	{
		// Token: 0x040051CA RID: 20938
		public global::MonumentInfo monument;

		// Token: 0x040051CB RID: 20939
		public global::PathFinder.Node node;
	}

	// Token: 0x02000E17 RID: 3607
	private class PathSegment
	{
		// Token: 0x040051CC RID: 20940
		public global::PathFinder.Node start;

		// Token: 0x040051CD RID: 20941
		public global::PathFinder.Node end;
	}

	// Token: 0x02000E18 RID: 3608
	private class PathLink
	{
		// Token: 0x040051CE RID: 20942
		public global::GenerateDungeonGrid.PathLinkSide downwards;

		// Token: 0x040051CF RID: 20943
		public global::GenerateDungeonGrid.PathLinkSide upwards;
	}

	// Token: 0x02000E19 RID: 3609
	private class PathLinkSide
	{
		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x0600636D RID: 25453 RVA: 0x0023687C File Offset: 0x00234A7C
		public global::GenerateDungeonGrid.PathLinkSegment prevSegment
		{
			get
			{
				if (this.segments.Count <= 0)
				{
					return this.origin;
				}
				return this.segments[this.segments.Count - 1];
			}
		}

		// Token: 0x040051D0 RID: 20944
		public global::GenerateDungeonGrid.PathLinkSegment origin;

		// Token: 0x040051D1 RID: 20945
		public List<global::GenerateDungeonGrid.PathLinkSegment> segments;
	}

	// Token: 0x02000E1A RID: 3610
	private class PathLinkSegment
	{
		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x0600636F RID: 25455 RVA: 0x002368B4 File Offset: 0x00234AB4
		public Transform downSocket
		{
			get
			{
				return this.link.DownSocket;
			}
		}

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x06006370 RID: 25456 RVA: 0x002368C4 File Offset: 0x00234AC4
		public Transform upSocket
		{
			get
			{
				return this.link.UpSocket;
			}
		}

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x06006371 RID: 25457 RVA: 0x002368D4 File Offset: 0x00234AD4
		public global::DungeonGridLinkType downType
		{
			get
			{
				return this.link.DownType;
			}
		}

		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x06006372 RID: 25458 RVA: 0x002368E4 File Offset: 0x00234AE4
		public global::DungeonGridLinkType upType
		{
			get
			{
				return this.link.UpType;
			}
		}

		// Token: 0x040051D2 RID: 20946
		public Vector3 position;

		// Token: 0x040051D3 RID: 20947
		public Quaternion rotation;

		// Token: 0x040051D4 RID: 20948
		public Vector3 scale;

		// Token: 0x040051D5 RID: 20949
		public global::Prefab<global::DungeonGridLink> prefab;

		// Token: 0x040051D6 RID: 20950
		public global::DungeonGridLink link;
	}

	// Token: 0x02000E1B RID: 3611
	private struct PrefabReplacement
	{
		// Token: 0x040051D7 RID: 20951
		public Vector2i gridPosition;

		// Token: 0x040051D8 RID: 20952
		public Vector3 worldPosition;

		// Token: 0x040051D9 RID: 20953
		public int distance;

		// Token: 0x040051DA RID: 20954
		public global::Prefab<global::DungeonGridCell> prefab;
	}
}
