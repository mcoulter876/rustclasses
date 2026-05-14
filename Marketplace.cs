using System;
using System.Collections.Generic;
using Facepunch;
using ProtoBuf;
using Rust;
using UnityEngine;

// Token: 0x020003EC RID: 1004
public class Marketplace : global::BaseEntity
{
	// Token: 0x0600369B RID: 13979 RVA: 0x00159390 File Offset: 0x00157590
	public NetworkableId SendDrone(global::BasePlayer player, global::MarketTerminal sourceTerminal, global::VendingMachine vendingMachine)
	{
		if (sourceTerminal == null || vendingMachine == null)
		{
			return default(NetworkableId);
		}
		global::GameManager server = global::GameManager.server;
		global::GameObjectRef gameObjectRef = this.deliveryDronePrefab;
		global::BaseEntity baseEntity = server.CreateEntity((gameObjectRef != null) ? gameObjectRef.resourcePath : null, this.droneLaunchPoint.position, this.droneLaunchPoint.rotation, true);
		global::DeliveryDrone deliveryDrone = baseEntity as global::DeliveryDrone;
		if (deliveryDrone == null)
		{
			baseEntity.Kill(global::BaseNetworkable.DestroyMode.None);
			return default(NetworkableId);
		}
		deliveryDrone.OwnerID = player.userID;
		deliveryDrone.Spawn();
		deliveryDrone.Setup(this, sourceTerminal, vendingMachine);
		return deliveryDrone.net.ID;
	}

	// Token: 0x0600369C RID: 13980 RVA: 0x00159434 File Offset: 0x00157634
	public void ReturnDrone(global::DeliveryDrone deliveryDrone)
	{
		global::MarketTerminal marketTerminal;
		if (deliveryDrone.sourceTerminal.TryGet(true, out marketTerminal))
		{
			marketTerminal.CompleteOrder(deliveryDrone.targetVendingMachine.uid);
		}
		deliveryDrone.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x0600369D RID: 13981 RVA: 0x0015946C File Offset: 0x0015766C
	public override void Spawn()
	{
		base.Spawn();
		if (!Rust.Application.isLoadingSave)
		{
			this.SpawnSubEntities();
		}
	}

	// Token: 0x0600369E RID: 13982 RVA: 0x00159484 File Offset: 0x00157684
	private void SpawnSubEntities()
	{
		if (!base.isServer)
		{
			return;
		}
		if (this.terminalEntities != null && this.terminalEntities.Length > this.terminalPoints.Length)
		{
			for (int i = this.terminalPoints.Length; i < this.terminalEntities.Length; i++)
			{
				global::MarketTerminal marketTerminal;
				if (this.terminalEntities[i].TryGet(true, out marketTerminal))
				{
					marketTerminal.Kill(global::BaseNetworkable.DestroyMode.None);
				}
			}
		}
		Array.Resize<global::EntityRef<global::MarketTerminal>>(ref this.terminalEntities, this.terminalPoints.Length);
		for (int j = 0; j < this.terminalPoints.Length; j++)
		{
			Transform transform = this.terminalPoints[j];
			global::MarketTerminal marketTerminal2;
			if (!this.terminalEntities[j].TryGet(true, out marketTerminal2))
			{
				global::GameManager server = global::GameManager.server;
				global::GameObjectRef gameObjectRef = this.terminalPrefab;
				global::BaseEntity baseEntity = server.CreateEntity((gameObjectRef != null) ? gameObjectRef.resourcePath : null, transform.position, transform.rotation, true);
				baseEntity.SetParent(this, true, false);
				baseEntity.Spawn();
				global::MarketTerminal marketTerminal3 = baseEntity as global::MarketTerminal;
				if (marketTerminal3 == null)
				{
					Debug.LogError("Marketplace.terminalPrefab did not spawn a MarketTerminal (it spawned " + baseEntity.GetType().FullName + ")");
					baseEntity.Kill(global::BaseNetworkable.DestroyMode.None);
				}
				else
				{
					marketTerminal3.Setup(this);
					this.terminalEntities[j].Set(marketTerminal3);
				}
			}
		}
	}

	// Token: 0x0600369F RID: 13983 RVA: 0x001595C8 File Offset: 0x001577C8
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.subEntityList != null)
		{
			List<NetworkableId> subEntityIds = info.msg.subEntityList.subEntityIds;
			Array.Resize<global::EntityRef<global::MarketTerminal>>(ref this.terminalEntities, subEntityIds.Count);
			for (int i = 0; i < subEntityIds.Count; i++)
			{
				this.terminalEntities[i] = new global::EntityRef<global::MarketTerminal>(subEntityIds[i]);
			}
		}
		this.SpawnSubEntities();
	}

	// Token: 0x060036A0 RID: 13984 RVA: 0x0015963C File Offset: 0x0015783C
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.subEntityList = Pool.Get<SubEntityList>();
		info.msg.subEntityList.subEntityIds = Pool.Get<List<NetworkableId>>();
		if (this.terminalEntities != null)
		{
			for (int i = 0; i < this.terminalEntities.Length; i++)
			{
				info.msg.subEntityList.subEntityIds.Add(this.terminalEntities[i].uid);
			}
		}
	}

	// Token: 0x04002231 RID: 8753
	[Header("Marketplace")]
	public global::GameObjectRef terminalPrefab;

	// Token: 0x04002232 RID: 8754
	public Transform[] terminalPoints;

	// Token: 0x04002233 RID: 8755
	public Transform droneLaunchPoint;

	// Token: 0x04002234 RID: 8756
	public global::GameObjectRef deliveryDronePrefab;

	// Token: 0x04002235 RID: 8757
	[NonSerialized]
	public global::EntityRef<global::MarketTerminal>[] terminalEntities;
}
