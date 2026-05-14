using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using Rust;
using UnityEngine;

// Token: 0x020001EF RID: 495
public class GlobalNetworkHandler : global::PointEntity
{
	// Token: 0x060021D9 RID: 8665 RVA: 0x000D1A34 File Offset: 0x000CFC34
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("GlobalNetworkHandler.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x060021DA RID: 8666 RVA: 0x000D1A74 File Offset: 0x000CFC74
	public static bool ShouldSendEntity(global::BaseEntity entity)
	{
		return !(entity == null) && !entity.IsDestroyed && !entity.HasParent() && (entity.net == null || entity.net.group == null || !entity.net.group.restricted) && entity.globalBuildingBlock;
	}

	// Token: 0x060021DB RID: 8667 RVA: 0x000D1AD4 File Offset: 0x000CFCD4
	public override void ServerInit()
	{
		global::GlobalNetworkHandler.server = this;
		base.ServerInit();
		if (!Rust.Application.isLoadingSave)
		{
			this.LoadEntitiesOnStartup();
		}
	}

	// Token: 0x060021DC RID: 8668 RVA: 0x000D1AF0 File Offset: 0x000CFCF0
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		this.LoadEntitiesOnStartup();
	}

	// Token: 0x060021DD RID: 8669 RVA: 0x000D1B00 File Offset: 0x000CFD00
	public void OnClientConnected(Connection connection)
	{
		if (connection.globalNetworking)
		{
			this.globalConnections.Add(connection);
		}
	}

	// Token: 0x060021DE RID: 8670 RVA: 0x000D1B18 File Offset: 0x000CFD18
	public void OnClientDisconnected(Connection connection)
	{
		this.globalConnections.Remove(connection);
	}

	// Token: 0x060021DF RID: 8671 RVA: 0x000D1B28 File Offset: 0x000CFD28
	private void LoadEntitiesOnStartup()
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		UnityEngine.Debug.Log("Starting to load entities into GlobalNetworkHandler...");
		foreach (global::BaseEntity entity in global::BaseNetworkable.serverEntities.OfType<global::BaseEntity>())
		{
			if (global::GlobalNetworkHandler.ShouldSendEntity(entity))
			{
				this.OnEntityUpdate(entity, false);
			}
		}
		UnityEngine.Debug.Log(string.Format("Took {0}ms to load entities into GlobalNetworkHandler", stopwatch.ElapsedMilliseconds));
	}

	// Token: 0x060021E0 RID: 8672 RVA: 0x000D1BAC File Offset: 0x000CFDAC
	public void TrySendNetworkUpdate(global::BaseNetworkable net)
	{
		global::BaseEntity baseEntity = net as global::BaseEntity;
		if (baseEntity == null)
		{
			return;
		}
		if (!global::GlobalNetworkHandler.ShouldSendEntity(baseEntity))
		{
			return;
		}
		this.OnEntityUpdate(baseEntity, true);
	}

	// Token: 0x060021E1 RID: 8673 RVA: 0x000D1BD8 File Offset: 0x000CFDD8
	private void OnEntityUpdate(global::BaseEntity entity, bool sendNetworkUpdate = true)
	{
		if (entity.net == null)
		{
			return;
		}
		GlobalEntityData globalEntityData = Facepunch.Pool.Get<GlobalEntityData>();
		globalEntityData.prefabId = entity.prefabID;
		globalEntityData.uid = entity.net.ID;
		globalEntityData.pos = entity.transform.position;
		globalEntityData.rot = entity.transform.rotation.eulerAngles;
		global::BuildingBlock buildingBlock = entity as global::BuildingBlock;
		if (buildingBlock != null)
		{
			globalEntityData.grade = (int)buildingBlock.grade;
			globalEntityData.modelState = buildingBlock.modelState;
			globalEntityData.skin = buildingBlock.skinID;
			globalEntityData.customColor = (int)buildingBlock.customColour;
		}
		global::Door door = entity as global::Door;
		if (door != null)
		{
			globalEntityData.flags = (int)(door.flags & global::BaseEntity.Flags.Open);
		}
		GlobalEntityData globalEntityData2;
		if (this.serverData.TryGetValue(entity.net.ID, out globalEntityData2))
		{
			Facepunch.Pool.Free<GlobalEntityData>(ref globalEntityData2);
		}
		this.serverData[entity.net.ID] = globalEntityData;
		if (sendNetworkUpdate)
		{
			this.SendGlobalEntity(globalEntityData, new SendInfo(ConVar.Net.limit_global_update_broadcast ? this.globalConnections : Network.Net.sv.connections));
		}
	}

	// Token: 0x060021E2 RID: 8674 RVA: 0x000D1CF0 File Offset: 0x000CFEF0
	public void OnEntityKilled(global::BaseNetworkable entity)
	{
		if (this.serverData.Remove(entity.net.ID))
		{
			this.SendEntityDelete(entity.net.ID, new SendInfo(ConVar.Net.limit_global_update_broadcast ? this.globalConnections : Network.Net.sv.connections));
		}
	}

	// Token: 0x060021E3 RID: 8675 RVA: 0x000D1D44 File Offset: 0x000CFF44
	public void StartSendingSnapshot(global::BasePlayer player)
	{
		this.OnClientConnected(player.Connection);
		if (ConVar.Net.limit_global_update_broadcast && !player.Connection.globalNetworking)
		{
			return;
		}
		base.SendAsSnapshot(player.Connection, true);
		this.SendSnapshot(player);
	}

	// Token: 0x060021E4 RID: 8676 RVA: 0x000D1D7C File Offset: 0x000CFF7C
	private void SendSnapshot(global::BasePlayer player)
	{
		if (!ConVar.Net.globalNetworkedBases)
		{
			return;
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		using (GlobalEntityCollection globalEntityCollection = Facepunch.Pool.Get<GlobalEntityCollection>())
		{
			globalEntityCollection.entities = Facepunch.Pool.Get<List<GlobalEntityData>>();
			foreach (GlobalEntityData item in this.serverData.Values)
			{
				globalEntityCollection.entities.Add(item);
				if (globalEntityCollection.entities.Count >= ConVar.Server.maxpacketsize_globalentities)
				{
					this.SendGlobalEntities(globalEntityCollection, new SendInfo(player.Connection));
					globalEntityCollection.entities.Clear();
				}
			}
			if (globalEntityCollection.entities.Count > 0)
			{
				this.SendGlobalEntities(globalEntityCollection, new SendInfo(player.Connection));
				globalEntityCollection.entities.Clear();
			}
		}
		stopwatch.Stop();
		if (ConVar.Net.global_network_debug)
		{
			UnityEngine.Debug.Log(string.Format("Took {0}ms to send {1} global entities to {2}", stopwatch.ElapsedMilliseconds, this.serverData.Count, player.ToString()));
		}
	}

	// Token: 0x060021E5 RID: 8677 RVA: 0x000D1EA8 File Offset: 0x000D00A8
	private void SendEntityDelete(NetworkableId networkableId, SendInfo info)
	{
		if (!ConVar.Net.globalNetworkedBases)
		{
			return;
		}
		NetWrite netWrite = base.ClientRPCStart("CLIENT_EntityDeletes");
		int num = Math.Min(ConVar.Server.maxpacketsize_globalentities, 1);
		netWrite.UInt16((ushort)num);
		for (int i = 0; i < num; i++)
		{
			netWrite.EntityID(networkableId);
		}
		base.ClientRPCSend(netWrite, info);
	}

	// Token: 0x060021E6 RID: 8678 RVA: 0x000D1EF8 File Offset: 0x000D00F8
	private void SendGlobalEntities(GlobalEntityCollection entities, SendInfo info)
	{
		if (!ConVar.Net.globalNetworkedBases)
		{
			return;
		}
		base.ClientRPC(global::RpcTarget.SendInfo("CLIENT_EntityUpdates", info), entities);
	}

	// Token: 0x060021E7 RID: 8679 RVA: 0x000D1F14 File Offset: 0x000D0114
	private void SendGlobalEntity(GlobalEntityData entity, SendInfo info)
	{
		if (!ConVar.Net.globalNetworkedBases)
		{
			return;
		}
		using (GlobalEntityCollection globalEntityCollection = Facepunch.Pool.Get<GlobalEntityCollection>())
		{
			globalEntityCollection.entities = Facepunch.Pool.Get<List<GlobalEntityData>>();
			globalEntityCollection.entities.Add(entity);
			this.SendGlobalEntities(globalEntityCollection, info);
			globalEntityCollection.entities.Clear();
		}
	}

	// Token: 0x04001116 RID: 4374
	public static global::GlobalNetworkHandler server;

	// Token: 0x04001117 RID: 4375
	[NonSerialized]
	public Dictionary<NetworkableId, GlobalEntityData> serverData = new Dictionary<NetworkableId, GlobalEntityData>();

	// Token: 0x04001118 RID: 4376
	private List<Connection> globalConnections = new List<Connection>();
}
