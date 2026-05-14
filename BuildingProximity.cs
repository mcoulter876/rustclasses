using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x020005AF RID: 1455
public class BuildingProximity : global::PrefabAttribute
{
	// Token: 0x06003EEB RID: 16107 RVA: 0x0017CB3C File Offset: 0x0017AD3C
	public static bool Check(global::BasePlayer player, global::Construction construction, Vector3 position, Quaternion rotation)
	{
		OBB obb = new OBB(position, rotation, construction.bounds);
		float radius = obb.extents.magnitude + 2f;
		List<global::BuildingBlock> list = Pool.Get<List<global::BuildingBlock>>();
		global::Vis.Entities<global::BuildingBlock>(obb.position, radius, list, 2097152, QueryTriggerInteraction.Collide);
		uint num = 0U;
		for (int i = 0; i < list.Count; i++)
		{
			global::BuildingBlock buildingBlock = list[i];
			global::Construction blockDefinition = buildingBlock.blockDefinition;
			Vector3 position2 = buildingBlock.transform.position;
			Quaternion rotation2 = buildingBlock.transform.rotation;
			global::BuildingProximity.ProximityInfo proximity = global::BuildingProximity.GetProximity(construction, position, rotation, blockDefinition, position2, rotation2);
			global::BuildingProximity.ProximityInfo proximity2 = global::BuildingProximity.GetProximity(blockDefinition, position2, rotation2, construction, position, rotation);
			global::BuildingProximity.ProximityInfo proximityInfo = default(global::BuildingProximity.ProximityInfo);
			proximityInfo.hit = (proximity.hit || proximity2.hit);
			proximityInfo.connection = (proximity.connection || proximity2.connection);
			if (proximity.sqrDist <= proximity2.sqrDist)
			{
				proximityInfo.line = proximity.line;
				proximityInfo.sqrDist = proximity.sqrDist;
			}
			else
			{
				proximityInfo.line = proximity2.line;
				proximityInfo.sqrDist = proximity2.sqrDist;
			}
			if (proximityInfo.connection)
			{
				global::BuildingManager.Building building = buildingBlock.GetBuilding();
				if (building != null)
				{
					global::BuildingPrivlidge dominatingBuildingPrivilege = building.GetDominatingBuildingPrivilege();
					if (dominatingBuildingPrivilege != null)
					{
						if (!construction.canBypassBuildingPermission && !dominatingBuildingPrivilege.CanBuild(player))
						{
							global::Construction.lastPlacementError = global::ConstructionErrors.CannotAttachToUnauthorized.translated;
							Pool.FreeUnmanaged<global::BuildingBlock>(ref list);
							return true;
						}
						if (num == 0U)
						{
							num = building.ID;
						}
						else if (num != building.ID)
						{
							if (!dominatingBuildingPrivilege.CanBuild(player))
							{
								global::Construction.lastPlacementError = global::ConstructionErrors.CannotAttachToUnauthorized;
							}
							else
							{
								global::Construction.lastPlacementError = global::ConstructionErrors.CannotConnectTwoBuildings;
							}
							Pool.FreeUnmanaged<global::BuildingBlock>(ref list);
							return true;
						}
					}
				}
			}
			if (proximityInfo.hit)
			{
				Vector3 vector = proximityInfo.line.point1 - proximityInfo.line.point0;
				if (Mathf.Abs(vector.y) <= 1.49f && vector.Magnitude2D() <= 1.49f)
				{
					string translated = global::PrefabAttribute.server.Find<global::Construction>(buildingBlock.prefabID).info.name.translated;
					global::Construction.lastPlacementError = string.Format(global::ConstructionErrors.TooCloseTo.translated, translated);
					global::Construction.lastPlacementErrorIsDetailed = true;
					Pool.FreeUnmanaged<global::BuildingBlock>(ref list);
					return true;
				}
			}
		}
		Pool.FreeUnmanaged<global::BuildingBlock>(ref list);
		return false;
	}

	// Token: 0x06003EEC RID: 16108 RVA: 0x0017CDC4 File Offset: 0x0017AFC4
	public static global::BuildingProximity.ProximityInfo GetProximity(global::Construction construction1, Vector3 position1, Quaternion rotation1, global::Construction construction2, Vector3 position2, Quaternion rotation2)
	{
		global::BuildingProximity.ProximityInfo proximityInfo = default(global::BuildingProximity.ProximityInfo);
		proximityInfo.hit = false;
		proximityInfo.connection = false;
		proximityInfo.line = default(Line);
		proximityInfo.sqrDist = float.MaxValue;
		for (int i = 0; i < construction1.allSockets.Length; i++)
		{
			global::ConstructionSocket constructionSocket = construction1.allSockets[i] as global::ConstructionSocket;
			if (!(constructionSocket == null))
			{
				for (int j = 0; j < construction2.allSockets.Length; j++)
				{
					global::Socket_Base socket = construction2.allSockets[j];
					if (constructionSocket.CanConnect(position1, rotation1, socket, position2, rotation2))
					{
						proximityInfo.connection = true;
						return proximityInfo;
					}
				}
			}
		}
		if (construction1.isServer)
		{
			for (int k = 0; k < construction1.allSockets.Length; k++)
			{
				global::Socket_Base socket_Base = construction1.allSockets[k];
				if (socket_Base is global::NeighbourSocket || socket_Base is global::StabilitySocket)
				{
					for (int l = 0; l < construction2.allSockets.Length; l++)
					{
						global::Socket_Base socket2 = construction2.allSockets[l];
						if (socket_Base.CanConnect(position1, rotation1, socket2, position2, rotation2))
						{
							proximityInfo.connection = true;
							return proximityInfo;
						}
					}
				}
			}
		}
		if (!proximityInfo.connection && construction1.allProximities.Length != 0)
		{
			for (int m = 0; m < construction1.allSockets.Length; m++)
			{
				global::ConstructionSocket constructionSocket2 = construction1.allSockets[m] as global::ConstructionSocket;
				if (!(constructionSocket2 == null) && constructionSocket2.socketType == global::ConstructionSocket.Type.Wall)
				{
					Vector3 selectPivot = constructionSocket2.GetSelectPivot(position1, rotation1);
					for (int n = 0; n < construction2.allProximities.Length; n++)
					{
						Vector3 selectPivot2 = construction2.allProximities[n].GetSelectPivot(position2, rotation2);
						Line line = new Line(selectPivot, selectPivot2);
						float sqrMagnitude = (line.point1 - line.point0).sqrMagnitude;
						if (sqrMagnitude < proximityInfo.sqrDist)
						{
							proximityInfo.hit = true;
							proximityInfo.line = line;
							proximityInfo.sqrDist = sqrMagnitude;
						}
					}
				}
			}
		}
		return proximityInfo;
	}

	// Token: 0x06003EED RID: 16109 RVA: 0x0017CFC0 File Offset: 0x0017B1C0
	public Vector3 GetSelectPivot(Vector3 position, Quaternion rotation)
	{
		return position + rotation * this.worldPosition;
	}

	// Token: 0x06003EEE RID: 16110 RVA: 0x0017CFD4 File Offset: 0x0017B1D4
	protected override Type GetIndexedType()
	{
		return typeof(global::BuildingProximity);
	}

	// Token: 0x04002ACF RID: 10959
	private const float check_radius = 2f;

	// Token: 0x04002AD0 RID: 10960
	private const float check_forgiveness = 0.01f;

	// Token: 0x04002AD1 RID: 10961
	private const float foundation_width = 3f;

	// Token: 0x04002AD2 RID: 10962
	private const float foundation_extents = 1.5f;

	// Token: 0x020005B0 RID: 1456
	public struct ProximityInfo
	{
		// Token: 0x04002AD3 RID: 10963
		public bool hit;

		// Token: 0x04002AD4 RID: 10964
		public bool connection;

		// Token: 0x04002AD5 RID: 10965
		public Line line;

		// Token: 0x04002AD6 RID: 10966
		public float sqrDist;
	}
}
