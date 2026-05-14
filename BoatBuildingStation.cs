using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using ConVar;
using Facepunch;
using Facepunch.Rust;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using Spatial;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200015E RID: 350
public class BoatBuildingStation : global::DecayEntity
{
	// Token: 0x06001AE1 RID: 6881 RVA: 0x000A0A84 File Offset: 0x0009EC84
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("BoatBuildingStation.OnRpcMessage", 0))
		{
			if (rpc == 252213800U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ClearArea ");
				}
				using (TimeWarning.New("ClearArea", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(252213800U, "ClearArea", this, player, 1UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(252213800U, "ClearArea", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.ClearArea(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in ClearArea", true);
					}
				}
				return true;
			}
			if (rpc == 2844717662U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - EditBoat ");
				}
				using (TimeWarning.New("EditBoat", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(2844717662U, "EditBoat", this, player, 3UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2844717662U, "EditBoat", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg3 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.EditBoat(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in EditBoat", true);
					}
				}
				return true;
			}
			if (rpc == 3242354064U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - FinishBuilding ");
				}
				using (TimeWarning.New("FinishBuilding", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3242354064U, "FinishBuilding", this, player, 3UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3242354064U, "FinishBuilding", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg4 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.FinishBuilding(msg4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in FinishBuilding", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001AE2 RID: 6882 RVA: 0x000A0F5C File Offset: 0x0009F15C
	public static global::BoatBuildingStation GetStationOverlappingPosition(Vector3 position, bool isServer)
	{
		global::BoatBuildingStation.<>c__DisplayClass14_0 CS$<>8__locals1;
		CS$<>8__locals1.position = position;
		if (isServer)
		{
			return global::BoatBuildingStation.<GetStationOverlappingPosition>g__GetFromGrid|14_0(global::BoatBuildingStation.serverStations, ref CS$<>8__locals1);
		}
		return null;
	}

	// Token: 0x06001AE3 RID: 6883 RVA: 0x000A0F84 File Offset: 0x0009F184
	public static global::BoatBuildingStation GetForPlayer(global::BasePlayer player)
	{
		List<global::TriggerBoatBuildingArea> list = Facepunch.Pool.Get<List<global::TriggerBoatBuildingArea>>();
		global::Vis.Components<global::TriggerBoatBuildingArea>(player.transform.position, 4f, list, 262144, QueryTriggerInteraction.Collide);
		foreach (global::TriggerBoatBuildingArea triggerBoatBuildingArea in list)
		{
			global::BoatBuildingStation boatBuildingStation = triggerBoatBuildingArea.gameObject.ToBaseEntity(false) as global::BoatBuildingStation;
			if (!(boatBuildingStation == null))
			{
				Facepunch.Pool.FreeUnmanaged<global::TriggerBoatBuildingArea>(ref list);
				return boatBuildingStation;
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::TriggerBoatBuildingArea>(ref list);
		return null;
	}

	// Token: 0x06001AE4 RID: 6884 RVA: 0x000A101C File Offset: 0x0009F21C
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (base.isServer && info.msg.boatBuildingStation != null)
		{
			this.bbsOwnerID = info.msg.boatBuildingStation.ownerId;
			this.AddToBBSList(this.bbsOwnerID);
		}
	}

	// Token: 0x06001AE5 RID: 6885 RVA: 0x000A105C File Offset: 0x0009F25C
	public bool HasPlayerInsideNettingBlockerTrigger()
	{
		return this.StationNettingPlayerTrigger.contents != null && this.StationNettingPlayerTrigger.contents.Count > 0;
	}

	// Token: 0x06001AE6 RID: 6886 RVA: 0x000A1080 File Offset: 0x0009F280
	public bool CanPlayerBuild(global::BasePlayer player)
	{
		global::SteeringWheel steeringWheel = this.GetSteeringWheel();
		return steeringWheel == null || steeringWheel.IsAuthed(player);
	}

	// Token: 0x06001AE7 RID: 6887 RVA: 0x000A10A8 File Offset: 0x0009F2A8
	public bool CanPlayerDemolish(global::BasePlayer player)
	{
		global::SteeringWheel steeringWheel = this.GetSteeringWheel();
		return !(steeringWheel == null) && steeringWheel.IsAuthed(player);
	}

	// Token: 0x06001AE8 RID: 6888 RVA: 0x000A10D0 File Offset: 0x0009F2D0
	public global::SteeringWheel GetSteeringWheel()
	{
		List<global::SteeringWheel> list = Facepunch.Pool.Get<List<global::SteeringWheel>>();
		global::Vis.Entities<global::SteeringWheel>(global::BoatBuildingStation.GetBuildAreaOBB(this.BuildArea), list, 256, QueryTriggerInteraction.Collide);
		global::SteeringWheel result = null;
		foreach (global::SteeringWheel steeringWheel in list)
		{
			if (!(steeringWheel == null))
			{
				result = steeringWheel;
				break;
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::SteeringWheel>(ref list);
		return result;
	}

	// Token: 0x06001AE9 RID: 6889 RVA: 0x000A114C File Offset: 0x0009F34C
	public bool IsInsideBuildArea(Vector3 pos)
	{
		return global::BoatBuildingStation.GetBuildAreaOBB(this.BuildArea).Contains(pos);
	}

	// Token: 0x06001AEA RID: 6890 RVA: 0x000A1170 File Offset: 0x0009F370
	public bool IsOnEditFinishCooldown()
	{
		return base.IsBusy() || global::BoatBuildingStation.IsOnGlobalEditFinishCoolDown();
	}

	// Token: 0x06001AEB RID: 6891 RVA: 0x000A1184 File Offset: 0x0009F384
	public static bool IsOnGlobalEditFinishCoolDown()
	{
		return global::BoatBuildingStation.GlobalEditFinishUseInterval > 0f && UnityEngine.Time.time < global::BoatBuildingStation.NextGlobalEditFinishUseTime;
	}

	// Token: 0x06001AEC RID: 6892 RVA: 0x000A11A0 File Offset: 0x0009F3A0
	public bool CanEnterEditMode(global::BasePlayer player, bool sendErrorToasts)
	{
		if (!global::PlayerBoat.EditEnabled)
		{
			return false;
		}
		if (this.IsOnEditFinishCooldown())
		{
			return false;
		}
		if (this.HasPlayerInsideNettingBlockerTrigger())
		{
			return false;
		}
		global::PlayerBoat playerBoat = null;
		List<global::BaseVehicle> allVehicles = this.GetAllVehicles();
		int num = 0;
		int count = allVehicles.Count;
		foreach (global::BaseVehicle baseVehicle in allVehicles)
		{
			global::PlayerBoat playerBoat2 = baseVehicle as global::PlayerBoat;
			if (playerBoat2 != null)
			{
				playerBoat = playerBoat2;
				num++;
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::BaseVehicle>(ref allVehicles);
		return num <= 1 && num == count && (!(playerBoat != null) || (playerBoat.CanStartEditing(player, sendErrorToasts) && this.IsBoatFullyContained(playerBoat)));
	}

	// Token: 0x06001AED RID: 6893 RVA: 0x000A1260 File Offset: 0x0009F460
	private bool IsBoatFullyContained(global::PlayerBoat boat)
	{
		if (boat == null)
		{
			return false;
		}
		if (boat.children == null || boat.children.Count == 0)
		{
			return false;
		}
		OBB buildAreaOBB = global::BoatBuildingStation.GetBuildAreaOBB(this.BuildArea);
		foreach (global::BoatBuildingBlock boatBuildingBlock in boat.BoatBuildingBlocks.Cached)
		{
			if (!(boatBuildingBlock == null) && boatBuildingBlock.Floor && !boatBuildingBlock.IsFullyInsideOBB(buildAreaOBB))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06001AEE RID: 6894 RVA: 0x000A1300 File Offset: 0x0009F500
	private bool IsSingularBuilding(List<global::BoatBuildingBlock> blocks)
	{
		global::BuildingManager.Building building = null;
		foreach (global::BoatBuildingBlock boatBuildingBlock in blocks)
		{
			global::BuildingManager.Building building2 = boatBuildingBlock.GetBuilding();
			if (building == null)
			{
				building = building2;
			}
			if (building2 == null || building2 != building)
			{
				return false;
			}
			building = building2;
		}
		return true;
	}

	// Token: 0x06001AEF RID: 6895 RVA: 0x000A1364 File Offset: 0x0009F564
	private bool CanClearArea(global::BasePlayer player = null)
	{
		return !(player == null) && !this.IsOnEditFinishCooldown() && this.CanPlayerBuild(player) && !this.HasPlayerInBuildArea();
	}

	// Token: 0x06001AF0 RID: 6896 RVA: 0x000A1394 File Offset: 0x0009F594
	private global::BoatBuildingStation.BoatValidationStatus ValidBoat(List<global::BoatBuildingBlock> blocks, List<global::BaseEntity> deployables)
	{
		global::BoatBuildingStation.BoatValidationStatus boatValidationStatus = this.ValidateBoatBlocks(blocks);
		if (boatValidationStatus != global::BoatBuildingStation.BoatValidationStatus.Valid)
		{
			return boatValidationStatus;
		}
		global::BoatBuildingStation.BoatValidationStatus boatValidationStatus2 = this.ValidateBoatDeployables(deployables);
		if (boatValidationStatus2 != global::BoatBuildingStation.BoatValidationStatus.Valid)
		{
			return boatValidationStatus2;
		}
		global::BoatBuildingStation.BoatValidationStatus boatValidationStatus3 = this.HasRequiredItems(blocks, deployables);
		if (boatValidationStatus3 != global::BoatBuildingStation.BoatValidationStatus.Valid)
		{
			return boatValidationStatus3;
		}
		global::BoatBuildingStation.BoatValidationStatus boatValidationStatus4 = this.HasPropulsion(deployables);
		if (boatValidationStatus4 != global::BoatBuildingStation.BoatValidationStatus.Valid)
		{
			return boatValidationStatus4;
		}
		return global::BoatBuildingStation.BoatValidationStatus.Valid;
	}

	// Token: 0x06001AF1 RID: 6897 RVA: 0x000A13D8 File Offset: 0x0009F5D8
	private global::BoatBuildingStation.BoatValidationStatus ValidateBoatBlocks(List<global::BoatBuildingBlock> blocks)
	{
		if (blocks.Count <= 0)
		{
			return global::BoatBuildingStation.BoatValidationStatus.Invalid_No_Blocks;
		}
		if (global::PlayerBoat.MaxBlockCount > 0 && blocks.Count > global::PlayerBoat.MaxBlockCount)
		{
			return global::BoatBuildingStation.BoatValidationStatus.Invalid_Too_Many_Blocks;
		}
		if (!this.IsSingularBuilding(blocks))
		{
			return global::BoatBuildingStation.BoatValidationStatus.Invalid_Multiple_Buildings;
		}
		return global::BoatBuildingStation.BoatValidationStatus.Valid;
	}

	// Token: 0x06001AF2 RID: 6898 RVA: 0x000A1408 File Offset: 0x0009F608
	private global::BoatBuildingStation.BoatValidationStatus ValidateBoatDeployables(List<global::BaseEntity> deployables)
	{
		if (global::PlayerBoat.MaxDeployableCount > 0 && deployables.Count > global::PlayerBoat.MaxDeployableCount)
		{
			return global::BoatBuildingStation.BoatValidationStatus.Invalid_Too_Many_Deployables;
		}
		return global::BoatBuildingStation.BoatValidationStatus.Valid;
	}

	// Token: 0x06001AF3 RID: 6899 RVA: 0x000A1424 File Offset: 0x0009F624
	private global::BoatBuildingStation.BoatValidationStatus HasRequiredItems(List<global::BoatBuildingBlock> blocks, List<global::BaseEntity> ents)
	{
		foreach (global::ItemDefinition item in this.RequiredItems)
		{
			if (!this.HasRequiredItem(item, ents))
			{
				return global::BoatBuildingStation.BoatValidationStatus.Invalid_Missing_Item;
			}
		}
		return global::BoatBuildingStation.BoatValidationStatus.Valid;
	}

	// Token: 0x06001AF4 RID: 6900 RVA: 0x000A1484 File Offset: 0x0009F684
	private global::BoatBuildingStation.BoatValidationStatus HasPropulsion(List<global::BaseEntity> ents)
	{
		foreach (global::ItemDefinition item in this.PropulsionItems)
		{
			if (this.HasRequiredItem(item, ents))
			{
				return global::BoatBuildingStation.BoatValidationStatus.Valid;
			}
		}
		return global::BoatBuildingStation.BoatValidationStatus.Invalid_No_Propulsion;
	}

	// Token: 0x06001AF5 RID: 6901 RVA: 0x000A14E4 File Offset: 0x0009F6E4
	public bool HasRequiredItem(global::ItemDefinition item, List<global::BaseEntity> ents)
	{
		global::ItemModDeployable component = item.GetComponent<global::ItemModDeployable>();
		global::GameObjectRef gameObjectRef = (component != null) ? component.entityPrefab : null;
		if (gameObjectRef == null)
		{
			return false;
		}
		uint prefabID = gameObjectRef.GetEntity().prefabID;
		using (List<global::BaseEntity>.Enumerator enumerator = ents.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.prefabID == prefabID)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06001AF6 RID: 6902 RVA: 0x000A1560 File Offset: 0x0009F760
	public List<global::BaseEntity> GetDeployedEntities()
	{
		List<global::BaseEntity> entitiesInBuildArea = global::BoatBuildingStation.GetEntitiesInBuildArea<global::BaseEntity>(this.BuildArea, 2097408, base.isServer);
		if (entitiesInBuildArea.Count > 0)
		{
			for (int i = entitiesInBuildArea.Count - 1; i >= 0; i--)
			{
				global::BaseEntity baseEntity = entitiesInBuildArea[i];
				if (baseEntity == null || baseEntity is global::BoatBuildingStation || baseEntity is global::BuildingBlock || baseEntity.GetParentEntity() != null)
				{
					entitiesInBuildArea.RemoveAt(i);
				}
			}
		}
		return entitiesInBuildArea;
	}

	// Token: 0x06001AF7 RID: 6903 RVA: 0x000A15D8 File Offset: 0x0009F7D8
	public bool HasPlayerInBuildArea()
	{
		if (this.BoatBuildingAreaTrigger.contents == null)
		{
			return false;
		}
		if (this.BoatBuildingAreaTrigger.contents.Count == 0)
		{
			return false;
		}
		foreach (GameObject go in this.BoatBuildingAreaTrigger.contents)
		{
			global::BasePlayer basePlayer = go.ToBaseEntity(false) as global::BasePlayer;
			if (basePlayer != null && !basePlayer.IsNpc)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001AF8 RID: 6904 RVA: 0x000A166C File Offset: 0x0009F86C
	public int GetPlayerBoatCount()
	{
		List<global::PlayerBoat> playerBoats = this.GetPlayerBoats();
		int count = playerBoats.Count;
		Facepunch.Pool.FreeUnmanaged<global::PlayerBoat>(ref playerBoats);
		return count;
	}

	// Token: 0x06001AF9 RID: 6905 RVA: 0x000A1690 File Offset: 0x0009F890
	private List<global::PlayerBoat> GetPlayerBoats()
	{
		return global::BoatBuildingStation.GetEntitiesInBuildArea<global::PlayerBoat>(this.BuildArea, 134217728, base.isServer);
	}

	// Token: 0x06001AFA RID: 6906 RVA: 0x000A16A8 File Offset: 0x0009F8A8
	private List<global::BaseVehicle> GetAllVehicles()
	{
		return global::BoatBuildingStation.GetEntitiesInBuildArea<global::BaseVehicle>(this.BuildArea, -1, base.isServer);
	}

	// Token: 0x06001AFB RID: 6907 RVA: 0x000A16BC File Offset: 0x0009F8BC
	private List<global::BaseVehicle> GetNonPlayerBoatVehicles()
	{
		List<global::BaseVehicle> entitiesInBuildArea = global::BoatBuildingStation.GetEntitiesInBuildArea<global::BaseVehicle>(this.BuildArea, 134225920, base.isServer);
		for (int i = entitiesInBuildArea.Count - 1; i >= 0; i--)
		{
			global::BaseVehicle baseVehicle = entitiesInBuildArea[i];
			if (baseVehicle == null || baseVehicle is global::PlayerBoat)
			{
				entitiesInBuildArea.RemoveAt(i);
			}
		}
		return entitiesInBuildArea;
	}

	// Token: 0x06001AFC RID: 6908 RVA: 0x000A1714 File Offset: 0x0009F914
	public static List<T> GetEntitiesInBuildArea<T>(GameObject buildArea, int layerMask, bool server) where T : global::BaseEntity
	{
		List<T> list = Facepunch.Pool.Get<List<T>>();
		global::Vis.Entities<T>(global::BoatBuildingStation.GetBuildAreaOBB(buildArea), list, layerMask, QueryTriggerInteraction.Collide);
		if (list.Count > 0)
		{
			for (int i = list.Count - 1; i >= 0; i--)
			{
				T t = list[i];
				if (t == null || t.isServer != server)
				{
					list.RemoveAt(i);
				}
			}
		}
		return list;
	}

	// Token: 0x06001AFD RID: 6909 RVA: 0x000A1780 File Offset: 0x0009F980
	public static OBB GetBuildAreaOBB(GameObject buildArea)
	{
		Vector3 position = buildArea.transform.position;
		Vector3 lossyScale = buildArea.transform.lossyScale;
		Quaternion rotation = buildArea.transform.rotation;
		return new OBB(position, lossyScale, rotation);
	}

	// Token: 0x06001AFE RID: 6910 RVA: 0x000A17B8 File Offset: 0x0009F9B8
	public static void GetBoatBlocksOBBExtents(List<global::BoatBuildingBlock> blocks, Vector3 forward, out Vector3 center, out Vector3 halfExtents, out Quaternion rot)
	{
		List<Vector3> list = Facepunch.Pool.Get<List<Vector3>>();
		foreach (global::BoatBuildingBlock boatBuildingBlock in blocks)
		{
			if (!(boatBuildingBlock == null) && !boatBuildingBlock.isClient)
			{
				OBB obb = boatBuildingBlock.WorldSpaceBounds();
				list.Add(obb.GetPoint(-1f, -1f, -1f));
				list.Add(obb.GetPoint(-1f, -1f, 1f));
				list.Add(obb.GetPoint(1f, 1f, -1f));
				list.Add(obb.GetPoint(1f, 1f, 1f));
			}
		}
		global::BoatBuildingStation.GetOBBExtents(list, forward, out center, out halfExtents, out rot);
		Facepunch.Pool.FreeUnmanaged<Vector3>(ref list);
	}

	// Token: 0x06001AFF RID: 6911 RVA: 0x000A18A8 File Offset: 0x0009FAA8
	private static void GetOBBExtents(List<Vector3> points, Vector3 forward, out Vector3 center, out Vector3 halfExtents, out Quaternion rotation)
	{
		forward = forward.normalized;
		Vector3 normalized = Vector3.Cross(Vector3.up, forward).normalized;
		Vector3 upwards = Vector3.Cross(forward, normalized);
		rotation = Quaternion.LookRotation(forward, upwards);
		Matrix4x4 inverse = Matrix4x4.Rotate(rotation).inverse;
		Vector3 vector = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
		Vector3 vector2 = new Vector3(float.MinValue, float.MinValue, float.MinValue);
		foreach (Vector3 point in points)
		{
			Vector3 rhs = inverse.MultiplyPoint3x4(point);
			vector = Vector3.Min(vector, rhs);
			vector2 = Vector3.Max(vector2, rhs);
		}
		Vector3 point2 = (vector + vector2) * 0.5f;
		halfExtents = (vector2 - vector) * 0.5f;
		center = rotation * point2;
	}

	// Token: 0x06001B00 RID: 6912 RVA: 0x000A19C8 File Offset: 0x0009FBC8
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
	}

	// Token: 0x06001B01 RID: 6913 RVA: 0x000A19D4 File Offset: 0x0009FBD4
	public void OnDrawGizmos()
	{
		Gizmos.color = Color.magenta;
		Matrix4x4 matrix = Matrix4x4.TRS(this.BuildArea.transform.position, this.BuildArea.transform.rotation, this.BuildArea.transform.lossyScale);
		Matrix4x4 matrix2 = Gizmos.matrix;
		Gizmos.matrix = matrix;
		Gizmos.DrawWireCube(Vector3.zero, Vector3.one);
		Gizmos.matrix = matrix2;
	}

	// Token: 0x17000197 RID: 407
	// (get) Token: 0x06001B02 RID: 6914 RVA: 0x000A1A40 File Offset: 0x0009FC40
	public static Dictionary<ulong, List<global::BoatBuildingStation>> BBSPerPlayer
	{
		get
		{
			return global::BoatBuildingStation.bbsPerPlayer;
		}
	}

	// Token: 0x06001B03 RID: 6915 RVA: 0x000A1A48 File Offset: 0x0009FC48
	public static global::Planner.CanBuildResult? CanBuildBBS(global::BasePlayer player, global::Construction construction)
	{
		GameObject gameObject = global::GameManager.server.FindPrefab(construction.prefabID);
		if (((gameObject != null) ? gameObject.GetComponent<global::BaseEntity>() : null) is global::BoatBuildingStation)
		{
			int num = 1;
			List<global::BoatBuildingStation> list;
			if (global::BoatBuildingStation.bbsPerPlayer.TryGetValue(player.userID, out list))
			{
				num = list.Count + 1;
				if (list.Count >= global::BoatBuildingStation.max_bbs)
				{
					return new global::Planner.CanBuildResult?(new global::Planner.CanBuildResult
					{
						Result = false,
						Phrase = global::BoatBuildingStation.bbsLimitReachedPhrase
					});
				}
			}
			return new global::Planner.CanBuildResult?(new global::Planner.CanBuildResult
			{
				Result = true,
				Phrase = global::BoatBuildingStation.bbsLimitPhrase,
				Arguments = new string[]
				{
					num.ToString(),
					global::BoatBuildingStation.max_bbs.ToString()
				}
			});
		}
		return null;
	}

	// Token: 0x06001B04 RID: 6916 RVA: 0x000A1B20 File Offset: 0x0009FD20
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		List<global::BoatBuildingStation> list;
		if (global::BoatBuildingStation.bbsPerPlayer.TryGetValue(this.bbsOwnerID, out list))
		{
			global::BoatBuildingStation.bbsPerPlayer[this.bbsOwnerID].Remove(this);
		}
		global::BoatBuildingStation.serverStations.Remove(this);
	}

	// Token: 0x06001B05 RID: 6917 RVA: 0x000A1B6C File Offset: 0x0009FD6C
	public static int GetBBSCount(ulong userId)
	{
		if (userId == 0UL)
		{
			return 0;
		}
		List<global::BoatBuildingStation> list;
		if (!global::BoatBuildingStation.bbsPerPlayer.TryGetValue(userId, out list))
		{
			return 0;
		}
		return list.Count;
	}

	// Token: 0x06001B06 RID: 6918 RVA: 0x000A1B98 File Offset: 0x0009FD98
	private void AddToBBSList(ulong id)
	{
		if (!global::BoatBuildingStation.bbsPerPlayer.ContainsKey(id))
		{
			global::BoatBuildingStation.bbsPerPlayer.Add(id, new List<global::BoatBuildingStation>());
		}
		global::BoatBuildingStation boatBuildingStation;
		if (!this.IsBBSInList(global::BoatBuildingStation.bbsPerPlayer[id], out boatBuildingStation))
		{
			global::BoatBuildingStation.bbsPerPlayer[id].Add(this);
		}
	}

	// Token: 0x06001B07 RID: 6919 RVA: 0x000A1BE8 File Offset: 0x0009FDE8
	private bool IsBBSInList(List<global::BoatBuildingStation> bbss, out global::BoatBuildingStation thisBBS)
	{
		bool result = false;
		thisBBS = null;
		if (bbss.Count == 0)
		{
			return false;
		}
		if (thisBBS == null)
		{
			return false;
		}
		foreach (global::BoatBuildingStation boatBuildingStation in bbss)
		{
			if (boatBuildingStation.net.ID == this.net.ID)
			{
				result = true;
				thisBBS = boatBuildingStation;
				break;
			}
		}
		return result;
	}

	// Token: 0x06001B08 RID: 6920 RVA: 0x000A1C70 File Offset: 0x0009FE70
	public override void ServerInit()
	{
		if (base.isServer)
		{
			base.ServerInit();
			this.Netting.gameObject.SetActive(false);
			if (!Rust.Application.isLoadingSave)
			{
				global::BoatBuildingStation.LogBuildingEvent(base.transform.position, null, null, "Boat Building station deployed.");
				this.EnterEditMode();
			}
			else if (base.IsOn())
			{
				base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
				this.EnterEditMode();
			}
			this.SetLastInteractionTime();
			global::BoatBuildingStation.serverStations.Add(this, base.transform.position.x, base.transform.position.z);
		}
	}

	// Token: 0x06001B09 RID: 6921 RVA: 0x000A1D10 File Offset: 0x0009FF10
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (base.isServer)
		{
			info.msg.boatBuildingStation = Facepunch.Pool.Get<ProtoBuf.BoatBuildingStation>();
			info.msg.boatBuildingStation.ownerId = this.bbsOwnerID;
		}
	}

	// Token: 0x06001B0A RID: 6922 RVA: 0x000A1D48 File Offset: 0x0009FF48
	public override void OnPlaced(global::BasePlayer player)
	{
		List<global::BoatBuildingStation> list;
		if (global::BoatBuildingStation.bbsPerPlayer.TryGetValue(player.userID, out list) && list.Count >= global::BoatBuildingStation.max_bbs)
		{
			list[0].Kill(global::BaseNetworkable.DestroyMode.Gib);
		}
		this.bbsOwnerID = player.userID;
		this.AddToBBSList(this.bbsOwnerID);
		player.SendRespawnOptions();
	}

	// Token: 0x06001B0B RID: 6923 RVA: 0x000A1DAC File Offset: 0x0009FFAC
	public static void StartGlobalEditFinishCoolDown()
	{
		global::BoatBuildingStation.NextGlobalEditFinishUseTime = UnityEngine.Time.time + global::BoatBuildingStation.GlobalEditFinishUseInterval;
	}

	// Token: 0x06001B0C RID: 6924 RVA: 0x000A1DC0 File Offset: 0x0009FFC0
	private void SetLastInteractionTime()
	{
		this.LastInteractionTime = UnityEngine.Time.time;
	}

	// Token: 0x06001B0D RID: 6925 RVA: 0x000A1DD0 File Offset: 0x0009FFD0
	public static void LogBuildingEvent(Vector3 pos, global::BasePlayer player, global::PlayerBoat boat, string message)
	{
		if (!global::BoatBuildingStation.LogBoatBuildingEvents)
		{
			return;
		}
		global::BoatBuildingStation.logStringBuilder.Clear();
		global::BoatBuildingStation.logStringBuilder.Append(message);
		global::BoatBuildingStation.logStringBuilder.Append(" ");
		global::BoatBuildingStation.logStringBuilder.Append(pos);
		if (player != null)
		{
			global::BoatBuildingStation.logStringBuilder.Append(". ");
			global::BoatBuildingStation.logStringBuilder.Append(player.displayName);
			global::BoatBuildingStation.logStringBuilder.Append(" - ");
			global::BoatBuildingStation.logStringBuilder.Append(player.userID.Get());
			global::BoatBuildingStation.logStringBuilder.Append(".");
		}
		if (boat != null)
		{
			global::BoatBuildingStation.logStringBuilder.Append(". Boat alive time: ");
			global::BoatBuildingStation.logStringBuilder.Append(UnityEngine.Time.time - boat.boatSpawnTime);
			global::BoatBuildingStation.logStringBuilder.Append("s");
		}
		Debug.Log(global::BoatBuildingStation.logStringBuilder.ToString());
	}

	// Token: 0x06001B0E RID: 6926 RVA: 0x000A1ECC File Offset: 0x000A00CC
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void EditBoat(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player == null)
		{
			return;
		}
		this.SetLastInteractionTime();
		global::BoatBuildingStation.LogBuildingEvent(base.transform.position, msg.player, null, "Edit boat requested.");
		if (!this.CanEnterEditMode(msg.player, true))
		{
			this.StartCooldown();
			return;
		}
		this.EnterEditMode();
	}

	// Token: 0x06001B0F RID: 6927 RVA: 0x000A1F28 File Offset: 0x000A0128
	public void EnterEditMode()
	{
		if (base.IsOn())
		{
			return;
		}
		this.SetLastInteractionTime();
		this.StartCooldown();
		this.ConvertPlayerBoatToConstruction();
		base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
		this.StartAutoCloseInvoke();
	}

	// Token: 0x06001B10 RID: 6928 RVA: 0x000A1F58 File Offset: 0x000A0158
	private void StartCooldown()
	{
		global::BoatBuildingStation.StartGlobalEditFinishCoolDown();
		if (global::BoatBuildingStation.EditFinishUseInterval <= 0f)
		{
			this.ClearCooldown();
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Busy, true, false, true);
		if (base.IsInvoking(new Action(this.ClearCooldown)))
		{
			base.CancelInvoke(new Action(this.ClearCooldown));
		}
		base.Invoke(new Action(this.ClearCooldown), global::BoatBuildingStation.EditFinishUseInterval);
	}

	// Token: 0x06001B11 RID: 6929 RVA: 0x000A1FC8 File Offset: 0x000A01C8
	private void ClearCooldown()
	{
		base.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
	}

	// Token: 0x06001B12 RID: 6930 RVA: 0x000A1FD8 File Offset: 0x000A01D8
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	[global::BaseEntity.RPC_Server]
	public void FinishBuilding(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player == null)
		{
			return;
		}
		this.SetLastInteractionTime();
		global::BoatBuildingStation.LogBuildingEvent(base.transform.position, msg.player, null, "Finish building requested.");
		if (!this.CanPlayerBuild(msg.player))
		{
			return;
		}
		this.FinishBuilding(msg.player);
	}

	// Token: 0x06001B13 RID: 6931 RVA: 0x000A2034 File Offset: 0x000A0234
	public bool FinishBuilding(global::BasePlayer player = null)
	{
		if (!global::PlayerBoat.FinishEditingEnabled)
		{
			return false;
		}
		if (this.IsOnEditFinishCooldown())
		{
			return false;
		}
		this.SetLastInteractionTime();
		this.StartCooldown();
		if (!base.IsOn())
		{
			return true;
		}
		List<global::BoatBuildingBlock> entitiesInBuildArea = global::BoatBuildingStation.GetEntitiesInBuildArea<global::BoatBuildingBlock>(this.BuildArea, 134217728, true);
		List<global::BaseEntity> deployedEntities = this.GetDeployedEntities();
		bool flag = this.ValidBoat(entitiesInBuildArea, deployedEntities) == global::BoatBuildingStation.BoatValidationStatus.Valid;
		bool flag2 = flag || (entitiesInBuildArea.Count == 0 && deployedEntities.Count == 0);
		if (flag2)
		{
			this.Netting.gameObject.SetActive(false);
			base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
			if (flag)
			{
				this.CreateBoat(entitiesInBuildArea, deployedEntities, base.gameObject);
				if (player != null)
				{
					Facepunch.Rust.Analytics.Azure.OnPlayerBoatFinish(player, entitiesInBuildArea.Count, deployedEntities.Count);
				}
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::BoatBuildingBlock>(ref entitiesInBuildArea);
		Facepunch.Pool.FreeUnmanaged<global::BaseEntity>(ref deployedEntities);
		if (flag2)
		{
			this.StopAutoCloseInvoke();
		}
		return flag2;
	}

	// Token: 0x06001B14 RID: 6932 RVA: 0x000A210C File Offset: 0x000A030C
	private void ConvertPlayerBoatToConstruction()
	{
		List<global::PlayerBoat> playerBoats = this.GetPlayerBoats();
		if (playerBoats.Count != 1)
		{
			Facepunch.Pool.FreeUnmanaged<global::PlayerBoat>(ref playerBoats);
			return;
		}
		global::PlayerBoat playerBoat = playerBoats[0];
		playerBoat.PowerDown(true);
		playerBoat.rigidBody.isKinematic = true;
		UnityEngine.Object.Destroy(playerBoat.rigidBody);
		bool autoSyncTransforms = UnityEngine.Physics.autoSyncTransforms;
		try
		{
			UnityEngine.Physics.autoSyncTransforms = false;
			playerBoat.transform.position = playerBoat.transform.position.WithY(0f);
			playerBoat.transform.localEulerAngles = new Vector3(0f, playerBoat.transform.localEulerAngles.y, 0f);
			playerBoat.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			playerBoat.DistributeHealthAcrossBlocks();
			playerBoat.SwitchToConstruction();
			playerBoat.KilledForEditMode = true;
			playerBoat.OrphanChildEntities(false);
		}
		finally
		{
			if (autoSyncTransforms)
			{
				UnityEngine.Physics.SyncTransforms();
			}
			UnityEngine.Physics.autoSyncTransforms = autoSyncTransforms;
		}
		Interface.CallHook("OnPlayerBoatEditStarted", playerBoat, this);
		playerBoat.Kill(global::BaseNetworkable.DestroyMode.None);
		Facepunch.Pool.FreeUnmanaged<global::PlayerBoat>(ref playerBoats);
	}

	// Token: 0x06001B15 RID: 6933 RVA: 0x000A220C File Offset: 0x000A040C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(1UL)]
	public void ClearArea(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player == null)
		{
			return;
		}
		global::BoatBuildingStation.LogBuildingEvent(base.transform.position, msg.player, null, "Clear Area requested at BoatBuildingStation.");
		this.SetLastInteractionTime();
		if (!this.CanClearArea(msg.player))
		{
			this.StartCooldown();
			return;
		}
		this.ClearArea();
	}

	// Token: 0x06001B16 RID: 6934 RVA: 0x000A2268 File Offset: 0x000A0468
	private void ClearArea()
	{
		List<global::BoatBuildingBlock> entitiesInBuildArea = global::BoatBuildingStation.GetEntitiesInBuildArea<global::BoatBuildingBlock>(this.BuildArea, 134217728, true);
		List<global::BaseEntity> deployedEntities = this.GetDeployedEntities();
		for (int i = deployedEntities.Count - 1; i >= 0; i--)
		{
			global::BaseEntity baseEntity = deployedEntities[i];
			if (!(baseEntity == null) && !global::PlayerBoat.IsChildOfFinishedPlayerBoat(baseEntity))
			{
				baseEntity.Kill(global::BaseNetworkable.DestroyMode.None);
			}
		}
		for (int j = entitiesInBuildArea.Count - 1; j >= 0; j--)
		{
			global::BoatBuildingBlock boatBuildingBlock = entitiesInBuildArea[j];
			if (!(boatBuildingBlock == null) && !global::PlayerBoat.IsChildOfFinishedPlayerBoat(boatBuildingBlock))
			{
				boatBuildingBlock.Kill(global::BaseNetworkable.DestroyMode.None);
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::BoatBuildingBlock>(ref entitiesInBuildArea);
		Facepunch.Pool.FreeUnmanaged<global::BaseEntity>(ref deployedEntities);
		this.StartCooldown();
	}

	// Token: 0x06001B17 RID: 6935 RVA: 0x000A2314 File Offset: 0x000A0514
	private global::BaseEntity CreateBoat(List<global::BoatBuildingBlock> blocks, List<global::BaseEntity> ents, GameObject stationGameObject)
	{
		if (!this.BoatPrefab.isValid)
		{
			return null;
		}
		Quaternion quaternion = this.CalculateBoatForward(blocks, ents, stationGameObject);
		Vector3 v;
		Vector3 halfExtents;
		Quaternion quaternion2;
		global::BoatBuildingStation.GetBoatBlocksOBBExtents(blocks, quaternion * Vector3.forward, out v, out halfExtents, out quaternion2);
		global::PlayerBoat playerBoat = global::GameManager.server.CreateEntity(this.BoatPrefab.resourcePath, v.WithY(0f), quaternion, true) as global::PlayerBoat;
		playerBoat.Spawn();
		playerBoat.OnCreatedAtBBS(this);
		playerBoat.Init(blocks, ents, halfExtents, false);
		return playerBoat;
	}

	// Token: 0x06001B18 RID: 6936 RVA: 0x000A2390 File Offset: 0x000A0590
	private Quaternion CalculateBoatForward(List<global::BoatBuildingBlock> blocks, List<global::BaseEntity> ents, GameObject station)
	{
		foreach (global::BaseEntity baseEntity in ents)
		{
			if (baseEntity is global::SteeringWheel)
			{
				return baseEntity.gameObject.transform.rotation;
			}
		}
		return station.transform.rotation * Quaternion.AngleAxis(180f, Vector3.up);
	}

	// Token: 0x06001B19 RID: 6937 RVA: 0x000A2414 File Offset: 0x000A0614
	private void StartAutoCloseInvoke()
	{
		if (base.IsInvoking(new Action(this.CheckAutoClose)))
		{
			base.CancelInvoke(new Action(this.CheckAutoClose));
		}
		this.autoClosePassCount = 0;
		base.InvokeRandomized(new Action(this.CheckAutoClose), global::BoatBuildingStation.AutoClosePlayerCheckInterval, global::BoatBuildingStation.AutoClosePlayerCheckInterval, global::BoatBuildingStation.AutoClosePlayerCheckInterval * 0.1f);
	}

	// Token: 0x06001B1A RID: 6938 RVA: 0x000A2478 File Offset: 0x000A0678
	private void StopAutoCloseInvoke()
	{
		if (base.IsInvoking(new Action(this.CheckAutoClose)))
		{
			base.CancelInvoke(new Action(this.CheckAutoClose));
		}
	}

	// Token: 0x06001B1B RID: 6939 RVA: 0x000A24A0 File Offset: 0x000A06A0
	private void CheckAutoClose()
	{
		if (this.AutoClosePlayerTrigger.contents == null || this.AutoClosePlayerTrigger.contents.Count == 0)
		{
			if (global::BoatBuildingStation.GetEntitiesInBuildArea<global::BaseEntity>(this.BuildArea, -1, base.isServer).Count > 1)
			{
				this.autoClosePassCount = 0;
				return;
			}
			this.autoClosePassCount++;
			if (this.autoClosePassCount >= global::BoatBuildingStation.AutoClosePlayerCheckTriggerCount)
			{
				global::BoatBuildingStation.LogBuildingEvent(base.transform.position, null, null, "Finish building requested by CheckAutoClose.");
				if (this.FinishBuilding(null))
				{
					this.StopAutoCloseInvoke();
					return;
				}
			}
		}
		else
		{
			this.autoClosePassCount = 0;
		}
	}

	// Token: 0x06001B1C RID: 6940 RVA: 0x000A2538 File Offset: 0x000A0738
	public override void OnDied(global::HitInfo info)
	{
		global::BoatBuildingStation.LogBuildingEvent(base.transform.position, null, null, "BoatBuildingStation.OnDied rquesting FinishBuilding");
		this.FinishBuilding(null);
		this.KillAllBoatBuildingEntities();
		base.OnDied(info);
	}

	// Token: 0x06001B1D RID: 6941 RVA: 0x000A2568 File Offset: 0x000A0768
	public override void OnKilled()
	{
		if (!this.KilledDuringWheelFinish)
		{
			global::BoatBuildingStation.LogBuildingEvent(base.transform.position, null, null, "BoatBuildingStation.OnKilled rquesting FinishBuilding");
			this.FinishBuilding(null);
			this.KillAllBoatBuildingEntities();
		}
		base.OnKilled();
	}

	// Token: 0x06001B1E RID: 6942 RVA: 0x000A25A0 File Offset: 0x000A07A0
	private void KillAllBoatBuildingEntities()
	{
		List<global::BoatBuildingBlock> entitiesInBuildArea = global::BoatBuildingStation.GetEntitiesInBuildArea<global::BoatBuildingBlock>(this.BuildArea, 134217728, base.isServer);
		List<global::BaseEntity> deployedEntities = this.GetDeployedEntities();
		for (int i = entitiesInBuildArea.Count - 1; i >= 0; i--)
		{
			global::BoatBuildingBlock boatBuildingBlock = entitiesInBuildArea[i];
			if (!(boatBuildingBlock == null) && !boatBuildingBlock.HasParent())
			{
				boatBuildingBlock.DieInstantly();
			}
		}
		for (int j = deployedEntities.Count - 1; j >= 0; j--)
		{
			global::BaseEntity baseEntity = deployedEntities[j];
			if (!(baseEntity == null) && !baseEntity.HasParent())
			{
				baseEntity.Kill(global::BaseNetworkable.DestroyMode.None);
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::BoatBuildingBlock>(ref entitiesInBuildArea);
		Facepunch.Pool.FreeUnmanaged<global::BaseEntity>(ref deployedEntities);
	}

	// Token: 0x06001B1F RID: 6943 RVA: 0x000A2648 File Offset: 0x000A0848
	[ServerVar]
	public static void print_stats(ConsoleSystem.Arg arg)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("BOAT BUILDING STATIONS:");
		foreach (global::BoatBuildingStation boatBuildingStation in global::BaseEntity.Util.FindAll<global::BoatBuildingStation>())
		{
			if (!(boatBuildingStation == null))
			{
				stringBuilder.AppendLine("Last Interaction: " + string.Format("{0}s. Pos: ", UnityEngine.Time.time - boatBuildingStation.LastInteractionTime) + string.Format("{0}", boatBuildingStation.transform.position));
			}
		}
		arg.ReplyWith(stringBuilder.ToString());
	}

	// Token: 0x06001B22 RID: 6946 RVA: 0x000A2798 File Offset: 0x000A0998
	[CompilerGenerated]
	internal static global::BoatBuildingStation <GetStationOverlappingPosition>g__GetFromGrid|14_0(Grid<global::BoatBuildingStation> grid, ref global::BoatBuildingStation.<>c__DisplayClass14_0 A_1)
	{
		global::BoatBuildingStation result;
		using (PooledList<global::BoatBuildingStation> pooledList = Facepunch.Pool.Get<PooledList<global::BoatBuildingStation>>())
		{
			grid.Query(A_1.position.x, A_1.position.z, 2f, pooledList);
			foreach (global::BoatBuildingStation boatBuildingStation in pooledList)
			{
				if (boatBuildingStation.IsInsideBuildArea(A_1.position))
				{
					return boatBuildingStation;
				}
			}
			result = null;
		}
		return result;
	}

	// Token: 0x04000BB3 RID: 2995
	public static readonly Translate.Phrase invalidTooManyDeployablesPhrase = new Translate.Phrase("boatbuilding.invalid.tooManyDeployables", "Deployable limit reached");

	// Token: 0x04000BB4 RID: 2996
	[ReplicatedVar]
	public static float EditFinishUseInterval = 5f;

	// Token: 0x04000BB5 RID: 2997
	public global::GameObjectRef BoatPrefab;

	// Token: 0x04000BB6 RID: 2998
	public GameObject BuildArea;

	// Token: 0x04000BB7 RID: 2999
	public GameObject Netting;

	// Token: 0x04000BB8 RID: 3000
	public List<global::ItemDefinition> RequiredItems;

	// Token: 0x04000BB9 RID: 3001
	public List<global::ItemDefinition> PropulsionItems;

	// Token: 0x04000BBA RID: 3002
	public Animator Animator;

	// Token: 0x04000BBB RID: 3003
	public HashSet<ulong> authorizedPlayers = new HashSet<ulong>();

	// Token: 0x04000BBC RID: 3004
	public string boatLockCode;

	// Token: 0x04000BBD RID: 3005
	public global::TriggerPlayer AutoClosePlayerTrigger;

	// Token: 0x04000BBE RID: 3006
	public global::TriggerPlayer StationNettingPlayerTrigger;

	// Token: 0x04000BBF RID: 3007
	public global::TriggerBoatBuildingArea BoatBuildingAreaTrigger;

	// Token: 0x04000BC0 RID: 3008
	[ReplicatedVar]
	public static int max_bbs = 1;

	// Token: 0x04000BC1 RID: 3009
	private static Dictionary<ulong, List<global::BoatBuildingStation>> bbsPerPlayer = new Dictionary<ulong, List<global::BoatBuildingStation>>();

	// Token: 0x04000BC2 RID: 3010
	public static Translate.Phrase bbsLimitPhrase = new Translate.Phrase("bbs_limit_update", "You are now at {0}/{1} Boat Building Stations");

	// Token: 0x04000BC3 RID: 3011
	public static Translate.Phrase bbsLimitReachedPhrase = new Translate.Phrase("bbs_limit_reached", "You have reached your Boat Building Station limit!");

	// Token: 0x04000BC4 RID: 3012
	[ServerVar]
	[Help("When set above zero, enables a global shared cooldown for boat edit/finishing.")]
	public static float GlobalEditFinishUseInterval = 0f;

	// Token: 0x04000BC5 RID: 3013
	public static float NextGlobalEditFinishUseTime = 0f;

	// Token: 0x04000BC6 RID: 3014
	public float LastInteractionTime;

	// Token: 0x04000BC7 RID: 3015
	public bool KilledDuringWheelFinish;

	// Token: 0x04000BC8 RID: 3016
	[ServerVar]
	public static bool LogBoatBuildingEvents = false;

	// Token: 0x04000BC9 RID: 3017
	[ServerVar]
	public static float AutoClosePlayerCheckInterval = 150f;

	// Token: 0x04000BCA RID: 3018
	[ServerVar]
	public static int AutoClosePlayerCheckTriggerCount = 2;

	// Token: 0x04000BCB RID: 3019
	private static Grid<global::BoatBuildingStation> serverStations = new Grid<global::BoatBuildingStation>(32, 8096f);

	// Token: 0x04000BCC RID: 3020
	private int autoClosePassCount;

	// Token: 0x04000BCD RID: 3021
	private ulong bbsOwnerID;

	// Token: 0x04000BCE RID: 3022
	private static StringBuilder logStringBuilder = new StringBuilder();

	// Token: 0x0200015F RID: 351
	private enum BoatValidationStatus
	{
		// Token: 0x04000BD0 RID: 3024
		Valid,
		// Token: 0x04000BD1 RID: 3025
		Invalid_Multiple_Buildings,
		// Token: 0x04000BD2 RID: 3026
		Invalid_No_Blocks,
		// Token: 0x04000BD3 RID: 3027
		Invalid_No_Propulsion,
		// Token: 0x04000BD4 RID: 3028
		Invalid_Missing_Item,
		// Token: 0x04000BD5 RID: 3029
		Invalid_Too_Many_Blocks,
		// Token: 0x04000BD6 RID: 3030
		Invalid_Too_Many_Deployables
	}
}
