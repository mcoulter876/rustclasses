using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000E10 RID: 3600
public class GenerateDungeonBase : global::ProceduralComponent
{
	// Token: 0x170007B2 RID: 1970
	// (get) Token: 0x0600634C RID: 25420 RVA: 0x00232854 File Offset: 0x00230A54
	public override bool RunOnCache
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600634D RID: 25421 RVA: 0x00232858 File Offset: 0x00230A58
	public override void Process(uint seed)
	{
		if (global::World.Cached)
		{
			return;
		}
		if (global::World.Networked)
		{
			global::World.Spawn("DungeonBase", null);
			return;
		}
		if (this.ConnectionType == global::InfrastructureType.UnderwaterLab && !global::World.Config.UnderwaterLabs)
		{
			return;
		}
		global::Prefab<global::DungeonBaseLink>[] array = global::Prefab.Load<global::DungeonBaseLink>("assets/bundled/prefabs/autospawn/" + this.EntranceFolder, null, null, true, false);
		if (array == null)
		{
			return;
		}
		global::Prefab<global::DungeonBaseLink>[] array2 = global::Prefab.Load<global::DungeonBaseLink>("assets/bundled/prefabs/autospawn/" + this.LinkFolder, null, null, true, false);
		if (array2 == null)
		{
			return;
		}
		global::Prefab<global::DungeonBaseLink>[] array3 = global::Prefab.Load<global::DungeonBaseLink>("assets/bundled/prefabs/autospawn/" + this.EndFolder, null, null, true, false);
		if (array3 == null)
		{
			return;
		}
		global::Prefab<global::DungeonBaseTransition>[] array4 = global::Prefab.Load<global::DungeonBaseTransition>("assets/bundled/prefabs/autospawn/" + this.TransitionFolder, null, null, true, false);
		if (array4 == null)
		{
			return;
		}
		foreach (global::DungeonBaseInfo dungeonBaseInfo in (global::TerrainMeta.Path ? global::TerrainMeta.Path.DungeonBaseEntrances : null))
		{
			global::TerrainPathConnect[] componentsInChildren = dungeonBaseInfo.GetComponentsInChildren<global::TerrainPathConnect>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				global::TerrainPathConnect terrainPathConnect = componentsInChildren[i];
				if (terrainPathConnect.Type == this.ConnectionType)
				{
					uint num = seed++;
					List<global::GenerateDungeonBase.DungeonSegment> list = new List<global::GenerateDungeonBase.DungeonSegment>();
					global::GenerateDungeonBase.DungeonSegment segmentStart = new global::GenerateDungeonBase.DungeonSegment();
					int num2 = 0;
					segmentStart.position = dungeonBaseInfo.transform.position;
					segmentStart.rotation = dungeonBaseInfo.transform.rotation;
					segmentStart.link = dungeonBaseInfo.GetComponentInChildren<global::DungeonBaseLink>();
					segmentStart.cost = 0;
					segmentStart.floor = 0;
					for (int j = 0; j < 25; j++)
					{
						List<global::GenerateDungeonBase.DungeonSegment> list2 = new List<global::GenerateDungeonBase.DungeonSegment>();
						list2.Add(segmentStart);
						this.PlaceSegments(ref num, int.MaxValue, 3, 2, true, false, list2, array2);
						int num3 = list2.Count((global::GenerateDungeonBase.DungeonSegment x) => x.link.MaxCountLocal != -1);
						if (num3 > num2 || (num3 == num2 && list2.Count > list.Count))
						{
							list = list2;
							num2 = num3;
						}
					}
					if (list.Count > 5)
					{
						list = (from x in list
						orderby (x.position - segmentStart.position).SqrMagnitude2D() descending
						select x).ToList<global::GenerateDungeonBase.DungeonSegment>();
						this.PlaceSegments(ref num, 1, 4, 2, true, false, list, array);
					}
					if (list.Count > 25)
					{
						global::GenerateDungeonBase.DungeonSegment segmentEnd = list[list.Count - 1];
						list = (from x in list
						orderby Mathf.Min((x.position - segmentStart.position).SqrMagnitude2D(), (x.position - segmentEnd.position).SqrMagnitude2D()) descending
						select x).ToList<global::GenerateDungeonBase.DungeonSegment>();
						this.PlaceSegments(ref num, 1, 5, 2, true, false, list, array);
					}
					bool flag = true;
					while (flag)
					{
						flag = false;
						for (int k = 0; k < list.Count; k++)
						{
							global::GenerateDungeonBase.DungeonSegment dungeonSegment = list[k];
							if (dungeonSegment.link.Cost <= 0 && !this.IsFullyOccupied(list, dungeonSegment))
							{
								list.RemoveAt(k--);
								flag = true;
							}
						}
					}
					this.PlaceSegments(ref num, int.MaxValue, int.MaxValue, 3, true, true, list, array3);
					this.PlaceTransitions(ref num, list, array4);
					this.segmentsTotal.AddRange(list);
				}
			}
		}
		foreach (global::GenerateDungeonBase.DungeonSegment dungeonSegment2 in this.segmentsTotal)
		{
			if (dungeonSegment2.prefab != null)
			{
				global::World.AddPrefab("DungeonBase", dungeonSegment2.prefab, dungeonSegment2.position, dungeonSegment2.rotation, Vector3.one);
			}
		}
	}

	// Token: 0x0600634E RID: 25422 RVA: 0x00232C48 File Offset: 0x00230E48
	private Quaternion[] GetRotationList(global::DungeonBaseSocketType type)
	{
		switch (type)
		{
		case global::DungeonBaseSocketType.Horizontal:
			return this.horizontalRotations;
		case global::DungeonBaseSocketType.Vertical:
			return this.verticalRotations;
		case global::DungeonBaseSocketType.Pillar:
			return this.pillarRotations;
		default:
			return null;
		}
	}

	// Token: 0x0600634F RID: 25423 RVA: 0x00232C74 File Offset: 0x00230E74
	private int GetSocketFloor(global::DungeonBaseSocketType type)
	{
		if (type != global::DungeonBaseSocketType.Vertical)
		{
			return 0;
		}
		return 1;
	}

	// Token: 0x06006350 RID: 25424 RVA: 0x00232C80 File Offset: 0x00230E80
	private bool IsFullyOccupied(List<global::GenerateDungeonBase.DungeonSegment> segments, global::GenerateDungeonBase.DungeonSegment segment)
	{
		return this.SocketMatches(segments, segment.link, segment.position, segment.rotation) == segment.link.Sockets.Count;
	}

	// Token: 0x06006351 RID: 25425 RVA: 0x00232CB0 File Offset: 0x00230EB0
	private bool NeighbourMatches(List<global::GenerateDungeonBase.DungeonSegment> segments, global::DungeonBaseTransition transition, Vector3 transitionPos, Quaternion transitionRot)
	{
		bool flag = false;
		bool flag2 = false;
		foreach (global::GenerateDungeonBase.DungeonSegment dungeonSegment in segments)
		{
			if (dungeonSegment.link == null)
			{
				if ((dungeonSegment.position - transitionPos).sqrMagnitude < 0.01f)
				{
					flag = false;
					flag2 = false;
				}
			}
			else
			{
				foreach (global::DungeonBaseSocket dungeonBaseSocket in dungeonSegment.link.Sockets)
				{
					if ((dungeonSegment.position + dungeonSegment.rotation * dungeonBaseSocket.transform.localPosition - transitionPos).sqrMagnitude < 0.01f)
					{
						if (!flag && dungeonSegment.link.Type == transition.Neighbour1)
						{
							flag = true;
						}
						else if (!flag2 && dungeonSegment.link.Type == transition.Neighbour2)
						{
							flag2 = true;
						}
					}
				}
			}
		}
		return flag && flag2;
	}

	// Token: 0x06006352 RID: 25426 RVA: 0x00232DE8 File Offset: 0x00230FE8
	private int SocketMatches(List<global::GenerateDungeonBase.DungeonSegment> segments, global::DungeonBaseLink link, Vector3 linkPos, Quaternion linkRot)
	{
		int num = 0;
		foreach (global::GenerateDungeonBase.DungeonSegment dungeonSegment in segments)
		{
			foreach (global::DungeonBaseSocket dungeonBaseSocket in dungeonSegment.link.Sockets)
			{
				Vector3 a = dungeonSegment.position + dungeonSegment.rotation * dungeonBaseSocket.transform.localPosition;
				foreach (global::DungeonBaseSocket dungeonBaseSocket2 in link.Sockets)
				{
					if (!(dungeonBaseSocket == dungeonBaseSocket2))
					{
						Vector3 b = linkPos + linkRot * dungeonBaseSocket2.transform.localPosition;
						if ((a - b).sqrMagnitude < 0.01f)
						{
							num++;
						}
					}
				}
			}
		}
		return num;
	}

	// Token: 0x06006353 RID: 25427 RVA: 0x00232F24 File Offset: 0x00231124
	private bool IsOccupied(List<global::GenerateDungeonBase.DungeonSegment> segments, global::DungeonBaseSocket socket, Vector3 socketPos, Quaternion socketRot)
	{
		foreach (global::GenerateDungeonBase.DungeonSegment dungeonSegment in segments)
		{
			foreach (global::DungeonBaseSocket dungeonBaseSocket in dungeonSegment.link.Sockets)
			{
				if (!(dungeonBaseSocket == socket) && (dungeonSegment.position + dungeonSegment.rotation * dungeonBaseSocket.transform.localPosition - socketPos).sqrMagnitude < 0.01f)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06006354 RID: 25428 RVA: 0x00232FFC File Offset: 0x002311FC
	private int CountLocal(List<global::GenerateDungeonBase.DungeonSegment> segments, global::DungeonBaseLink link)
	{
		int num = 0;
		if (link == null)
		{
			return num;
		}
		foreach (global::GenerateDungeonBase.DungeonSegment dungeonSegment in segments)
		{
			if (!(dungeonSegment.link == null))
			{
				if (dungeonSegment.link == link)
				{
					num++;
				}
				else if (dungeonSegment.link.MaxCountIdentifier >= 0 && dungeonSegment.link.MaxCountIdentifier == link.MaxCountIdentifier)
				{
					num++;
				}
			}
		}
		return num;
	}

	// Token: 0x06006355 RID: 25429 RVA: 0x00233098 File Offset: 0x00231298
	private int CountGlobal(List<global::GenerateDungeonBase.DungeonSegment> segments, global::DungeonBaseLink link)
	{
		int num = 0;
		if (link == null)
		{
			return num;
		}
		foreach (global::GenerateDungeonBase.DungeonSegment dungeonSegment in segments)
		{
			if (!(dungeonSegment.link == null))
			{
				if (dungeonSegment.link == link)
				{
					num++;
				}
				else if (dungeonSegment.link.MaxCountIdentifier >= 0 && dungeonSegment.link.MaxCountIdentifier == link.MaxCountIdentifier)
				{
					num++;
				}
			}
		}
		foreach (global::GenerateDungeonBase.DungeonSegment dungeonSegment2 in this.segmentsTotal)
		{
			if (!(dungeonSegment2.link == null))
			{
				if (dungeonSegment2.link == link)
				{
					num++;
				}
				else if (dungeonSegment2.link.MaxCountIdentifier >= 0 && dungeonSegment2.link.MaxCountIdentifier == link.MaxCountIdentifier)
				{
					num++;
				}
			}
		}
		return num;
	}

	// Token: 0x06006356 RID: 25430 RVA: 0x002331B8 File Offset: 0x002313B8
	private bool IsBlocked(List<global::GenerateDungeonBase.DungeonSegment> segments, global::DungeonBaseLink link, Vector3 linkPos, Quaternion linkRot)
	{
		foreach (global::DungeonVolume dungeonVolume in link.Volumes)
		{
			OBB bounds = dungeonVolume.GetBounds(linkPos, linkRot, global::GenerateDungeonBase.VolumeExtrudeNegative);
			OBB bounds2 = dungeonVolume.GetBounds(linkPos, linkRot, global::GenerateDungeonBase.VolumeExtrudePositive);
			foreach (global::GenerateDungeonBase.DungeonSegment dungeonSegment in segments)
			{
				foreach (global::DungeonVolume dungeonVolume2 in dungeonSegment.link.Volumes)
				{
					OBB bounds3 = dungeonVolume2.GetBounds(dungeonSegment.position, dungeonSegment.rotation, global::GenerateDungeonBase.VolumeExtrudeNegative);
					if (bounds.Intersects(bounds3))
					{
						return true;
					}
				}
				foreach (global::DungeonBaseSocket dungeonBaseSocket in dungeonSegment.link.Sockets)
				{
					Vector3 vector = dungeonSegment.position + dungeonSegment.rotation * dungeonBaseSocket.transform.localPosition;
					if (bounds2.Contains(vector))
					{
						bool flag = false;
						foreach (global::DungeonBaseSocket dungeonBaseSocket2 in link.Sockets)
						{
							Vector3 b = linkPos + linkRot * dungeonBaseSocket2.transform.localPosition;
							if ((vector - b).sqrMagnitude < 0.01f)
							{
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							return true;
						}
					}
				}
			}
		}
		foreach (global::GenerateDungeonBase.DungeonSegment dungeonSegment2 in segments)
		{
			foreach (global::DungeonVolume dungeonVolume3 in dungeonSegment2.link.Volumes)
			{
				OBB bounds4 = dungeonVolume3.GetBounds(dungeonSegment2.position, dungeonSegment2.rotation, global::GenerateDungeonBase.VolumeExtrudePositive);
				foreach (global::DungeonBaseSocket dungeonBaseSocket3 in link.Sockets)
				{
					Vector3 vector2 = linkPos + linkRot * dungeonBaseSocket3.transform.localPosition;
					if (bounds4.Contains(vector2))
					{
						bool flag2 = false;
						foreach (global::DungeonBaseSocket dungeonBaseSocket4 in dungeonSegment2.link.Sockets)
						{
							if ((dungeonSegment2.position + dungeonSegment2.rotation * dungeonBaseSocket4.transform.localPosition - vector2).sqrMagnitude < 0.01f)
							{
								flag2 = true;
								break;
							}
						}
						if (!flag2)
						{
							return true;
						}
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06006357 RID: 25431 RVA: 0x002335D8 File Offset: 0x002317D8
	private void PlaceSegments(ref uint seed, int count, int budget, int floors, bool attachToFemale, bool attachToMale, List<global::GenerateDungeonBase.DungeonSegment> segments, global::Prefab<global::DungeonBaseLink>[] prefabs)
	{
		int num = 0;
		for (int i = 0; i < segments.Count; i++)
		{
			global::GenerateDungeonBase.DungeonSegment dungeonSegment = segments[i];
			if (dungeonSegment.cost < budget)
			{
				int num2 = SeedRandom.Range(ref seed, 0, dungeonSegment.link.Sockets.Count);
				for (int j = 0; j < dungeonSegment.link.Sockets.Count; j++)
				{
					global::DungeonBaseSocket dungeonBaseSocket = dungeonSegment.link.Sockets[(j + num2) % dungeonSegment.link.Sockets.Count];
					if ((dungeonBaseSocket.Female && attachToFemale) || (dungeonBaseSocket.Male && attachToMale))
					{
						Vector3 vector = dungeonSegment.position + dungeonSegment.rotation * dungeonBaseSocket.transform.localPosition;
						Quaternion quaternion = dungeonSegment.rotation * dungeonBaseSocket.transform.localRotation;
						if (!this.IsOccupied(segments, dungeonBaseSocket, vector, quaternion))
						{
							prefabs.Shuffle(ref seed);
							global::GenerateDungeonBase.DungeonSegment dungeonSegment2 = null;
							Quaternion[] rotationList = this.GetRotationList(dungeonBaseSocket.Type);
							foreach (global::Prefab<global::DungeonBaseLink> prefab in prefabs)
							{
								global::DungeonBaseLink component = prefab.Component;
								if (component.MaxCountLocal != 0 && component.MaxCountGlobal != 0 && (component.MaxFloor < 0 || dungeonSegment.floor <= component.MaxFloor))
								{
									int num3 = dungeonSegment.cost + component.Cost;
									if (num3 <= budget)
									{
										int num4 = dungeonSegment.floor + this.GetSocketFloor(dungeonBaseSocket.Type);
										if (num4 <= floors)
										{
											global::DungeonBaseSocket dungeonBaseSocket2 = null;
											Vector3 zero = Vector3.zero;
											Quaternion identity = Quaternion.identity;
											int score = 0;
											if (this.Place(ref seed, segments, dungeonBaseSocket, vector, quaternion, prefab, rotationList, out dungeonBaseSocket2, out zero, out identity, out score) && (component.MaxCountLocal <= 0 || this.CountLocal(segments, component) < component.MaxCountLocal) && (component.MaxCountGlobal <= 0 || this.CountGlobal(segments, component) < component.MaxCountGlobal))
											{
												global::GenerateDungeonBase.DungeonSegment dungeonSegment3 = new global::GenerateDungeonBase.DungeonSegment();
												dungeonSegment3.position = zero;
												dungeonSegment3.rotation = identity;
												dungeonSegment3.prefab = prefab;
												dungeonSegment3.link = component;
												dungeonSegment3.score = score;
												dungeonSegment3.cost = num3;
												dungeonSegment3.floor = num4;
												if (dungeonSegment2 == null || dungeonSegment2.score < dungeonSegment3.score)
												{
													dungeonSegment2 = dungeonSegment3;
												}
											}
										}
									}
								}
							}
							if (dungeonSegment2 != null)
							{
								segments.Add(dungeonSegment2);
								num++;
								if (num >= count)
								{
									return;
								}
							}
						}
					}
				}
			}
		}
	}

	// Token: 0x06006358 RID: 25432 RVA: 0x0023387C File Offset: 0x00231A7C
	private void PlaceTransitions(ref uint seed, List<global::GenerateDungeonBase.DungeonSegment> segments, global::Prefab<global::DungeonBaseTransition>[] prefabs)
	{
		int count = segments.Count;
		for (int i = 0; i < count; i++)
		{
			global::GenerateDungeonBase.DungeonSegment dungeonSegment = segments[i];
			int num = SeedRandom.Range(ref seed, 0, dungeonSegment.link.Sockets.Count);
			for (int j = 0; j < dungeonSegment.link.Sockets.Count; j++)
			{
				global::DungeonBaseSocket dungeonBaseSocket = dungeonSegment.link.Sockets[(j + num) % dungeonSegment.link.Sockets.Count];
				Vector3 vector = dungeonSegment.position + dungeonSegment.rotation * dungeonBaseSocket.transform.localPosition;
				Quaternion quaternion = dungeonSegment.rotation * dungeonBaseSocket.transform.localRotation;
				prefabs.Shuffle(ref seed);
				foreach (global::Prefab<global::DungeonBaseTransition> prefab in prefabs)
				{
					if (dungeonBaseSocket.Type == prefab.Component.Type && this.NeighbourMatches(segments, prefab.Component, vector, quaternion))
					{
						segments.Add(new global::GenerateDungeonBase.DungeonSegment
						{
							position = vector,
							rotation = quaternion,
							prefab = prefab,
							link = null,
							score = 0,
							cost = 0,
							floor = 0
						});
						break;
					}
				}
			}
		}
	}

	// Token: 0x06006359 RID: 25433 RVA: 0x002339EC File Offset: 0x00231BEC
	private bool Place(ref uint seed, List<global::GenerateDungeonBase.DungeonSegment> segments, global::DungeonBaseSocket targetSocket, Vector3 targetPos, Quaternion targetRot, global::Prefab<global::DungeonBaseLink> prefab, Quaternion[] rotations, out global::DungeonBaseSocket linkSocket, out Vector3 linkPos, out Quaternion linkRot, out int linkScore)
	{
		linkSocket = null;
		linkPos = Vector3.one;
		linkRot = Quaternion.identity;
		linkScore = 0;
		global::DungeonBaseLink component = prefab.Component;
		int num = SeedRandom.Range(ref seed, 0, component.Sockets.Count);
		for (int i = 0; i < component.Sockets.Count; i++)
		{
			global::DungeonBaseSocket dungeonBaseSocket = component.Sockets[(i + num) % component.Sockets.Count];
			if (dungeonBaseSocket.Type == targetSocket.Type && ((dungeonBaseSocket.Male && targetSocket.Female) || (dungeonBaseSocket.Female && targetSocket.Male)))
			{
				rotations.Shuffle(ref seed);
				foreach (Quaternion lhs in rotations)
				{
					Quaternion quaternion = Quaternion.FromToRotation(-dungeonBaseSocket.transform.forward, targetRot * Vector3.forward);
					if (dungeonBaseSocket.Type != global::DungeonBaseSocketType.Vertical)
					{
						quaternion = UnityEngine.QuaternionEx.LookRotationForcedUp(quaternion * Vector3.forward, Vector3.up);
					}
					Quaternion quaternion2 = lhs * quaternion;
					Vector3 vector = targetPos - quaternion2 * dungeonBaseSocket.transform.localPosition;
					if (!this.IsBlocked(segments, component, vector, quaternion2))
					{
						int num2 = this.SocketMatches(segments, component, vector, quaternion2);
						if (num2 > linkScore && prefab.CheckEnvironmentVolumesOutsideTerrain(vector, quaternion2, Vector3.one, global::EnvironmentType.UnderwaterLab, (global::EnvironmentType)0, 1f))
						{
							linkSocket = dungeonBaseSocket;
							linkPos = vector;
							linkRot = quaternion2;
							linkScore = num2;
						}
					}
				}
			}
		}
		return linkScore > 0;
	}

	// Token: 0x0600635A RID: 25434 RVA: 0x00233B9C File Offset: 0x00231D9C
	public static void SetupAI()
	{
		if (global::TerrainMeta.Path == null || global::TerrainMeta.Path.DungeonBaseEntrances == null)
		{
			return;
		}
		foreach (global::DungeonBaseInfo dungeonBaseInfo in global::TerrainMeta.Path.DungeonBaseEntrances)
		{
			if (!(dungeonBaseInfo == null))
			{
				List<global::AIInformationZone> list = new List<global::AIInformationZone>();
				int num = 0;
				global::AIInformationZone componentInChildren = dungeonBaseInfo.GetComponentInChildren<global::AIInformationZone>();
				if (componentInChildren != null)
				{
					list.Add(componentInChildren);
					num++;
				}
				foreach (GameObject gameObject in dungeonBaseInfo.GetComponent<global::DungeonBaseInfo>().Links)
				{
					global::AIInformationZone componentInChildren2 = gameObject.GetComponentInChildren<global::AIInformationZone>();
					if (!(componentInChildren2 == null))
					{
						list.Add(componentInChildren2);
						num++;
					}
				}
				GameObject gameObject2 = new GameObject("AIZ");
				gameObject2.transform.position = dungeonBaseInfo.gameObject.transform.position;
				global::AIInformationZone aiinformationZone = global::AIInformationZone.Merge(list, gameObject2);
				aiinformationZone.ShouldSleepAI = true;
				gameObject2.transform.SetParent(dungeonBaseInfo.gameObject.transform);
				GameObject gameObject3 = new GameObject("WakeTrigger");
				gameObject3.transform.position = gameObject2.transform.position + aiinformationZone.bounds.center;
				gameObject3.transform.localScale = aiinformationZone.bounds.extents + new Vector3(100f, 100f, 100f);
				gameObject3.AddComponent<BoxCollider>().isTrigger = true;
				gameObject3.layer = LayerMask.NameToLayer("Trigger");
				gameObject3.transform.SetParent(dungeonBaseInfo.gameObject.transform);
				global::TriggerWakeAIZ triggerWakeAIZ = gameObject3.AddComponent<global::TriggerWakeAIZ>();
				triggerWakeAIZ.InterestLayers = LayerMask.GetMask(new string[]
				{
					"Player (Server)"
				});
				triggerWakeAIZ.Init(aiinformationZone);
			}
		}
	}

	// Token: 0x040051A5 RID: 20901
	public string EntranceFolder = string.Empty;

	// Token: 0x040051A6 RID: 20902
	public string LinkFolder = string.Empty;

	// Token: 0x040051A7 RID: 20903
	public string EndFolder = string.Empty;

	// Token: 0x040051A8 RID: 20904
	public string TransitionFolder = string.Empty;

	// Token: 0x040051A9 RID: 20905
	public global::InfrastructureType ConnectionType = global::InfrastructureType.UnderwaterLab;

	// Token: 0x040051AA RID: 20906
	private static Vector3 VolumeExtrudePositive = Vector3.one * 0.01f;

	// Token: 0x040051AB RID: 20907
	private static Vector3 VolumeExtrudeNegative = Vector3.one * -0.01f;

	// Token: 0x040051AC RID: 20908
	private const int MaxCount = 2147483647;

	// Token: 0x040051AD RID: 20909
	private const int MaxDepth = 3;

	// Token: 0x040051AE RID: 20910
	private const int MaxFloor = 2;

	// Token: 0x040051AF RID: 20911
	private List<global::GenerateDungeonBase.DungeonSegment> segmentsTotal = new List<global::GenerateDungeonBase.DungeonSegment>();

	// Token: 0x040051B0 RID: 20912
	private Quaternion[] horizontalRotations = new Quaternion[]
	{
		Quaternion.Euler(0f, 0f, 0f)
	};

	// Token: 0x040051B1 RID: 20913
	private Quaternion[] pillarRotations = new Quaternion[]
	{
		Quaternion.Euler(0f, 0f, 0f),
		Quaternion.Euler(0f, 90f, 0f),
		Quaternion.Euler(0f, 180f, 0f),
		Quaternion.Euler(0f, 270f, 0f)
	};

	// Token: 0x040051B2 RID: 20914
	private Quaternion[] verticalRotations = new Quaternion[]
	{
		Quaternion.Euler(0f, 0f, 0f),
		Quaternion.Euler(0f, 45f, 0f),
		Quaternion.Euler(0f, 90f, 0f),
		Quaternion.Euler(0f, 135f, 0f),
		Quaternion.Euler(0f, 180f, 0f),
		Quaternion.Euler(0f, 225f, 0f),
		Quaternion.Euler(0f, 270f, 0f),
		Quaternion.Euler(0f, 315f, 0f)
	};

	// Token: 0x02000E11 RID: 3601
	private class DungeonSegment
	{
		// Token: 0x040051B3 RID: 20915
		public Vector3 position;

		// Token: 0x040051B4 RID: 20916
		public Quaternion rotation;

		// Token: 0x040051B5 RID: 20917
		public global::Prefab prefab;

		// Token: 0x040051B6 RID: 20918
		public global::DungeonBaseLink link;

		// Token: 0x040051B7 RID: 20919
		public int score;

		// Token: 0x040051B8 RID: 20920
		public int cost;

		// Token: 0x040051B9 RID: 20921
		public int floor;
	}
}
