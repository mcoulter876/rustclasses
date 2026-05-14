using System;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using Rust.UI;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000201 RID: 513
public class HuntingTrophy : global::StorageContainer
{
	// Token: 0x06002325 RID: 8997 RVA: 0x000D91EC File Offset: 0x000D73EC
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("HuntingTrophy.OnRpcMessage", 0))
		{
			if (rpc == 1170506026U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ServerRequestClear ");
				}
				using (TimeWarning.New("ServerRequestClear", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1170506026U, "ServerRequestClear", this, player, 3f))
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
							this.ServerRequestClear(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in ServerRequestClear", true);
					}
				}
				return true;
			}
			if (rpc == 3878554182U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ServerRequestSubmit ");
				}
				using (TimeWarning.New("ServerRequestSubmit", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3878554182U, "ServerRequestSubmit", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							this.ServerRequestSubmit();
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in ServerRequestSubmit", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000236 RID: 566
	// (get) Token: 0x06002326 RID: 8998 RVA: 0x000D94D4 File Offset: 0x000D76D4
	public HeadData TrophyData
	{
		get
		{
			return this.CurrentTrophyData;
		}
	}

	// Token: 0x06002327 RID: 8999 RVA: 0x000D94DC File Offset: 0x000D76DC
	public override int GetIdealSlot(global::BasePlayer player, global::ItemContainer container, global::Item item)
	{
		return 0;
	}

	// Token: 0x06002328 RID: 9000 RVA: 0x000D94E0 File Offset: 0x000D76E0
	public override bool ItemFilter(global::Item item, int targetSlot)
	{
		return !(global::ItemModAssociatedEntity<global::HeadEntity>.GetAssociatedEntity(item, true) == null) && base.ItemFilter(item, targetSlot);
	}

	// Token: 0x06002329 RID: 9001 RVA: 0x000D94FC File Offset: 0x000D76FC
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	private void ServerRequestSubmit()
	{
		global::Item slot = base.inventory.GetSlot(0);
		if (slot == null)
		{
			return;
		}
		global::HeadEntity associatedEntity = global::ItemModAssociatedEntity<global::HeadEntity>.GetAssociatedEntity(slot, true);
		if (associatedEntity != null && !this.CanSubmitHead(associatedEntity))
		{
			return;
		}
		if (associatedEntity != null)
		{
			if (this.CurrentTrophyData == null)
			{
				this.CurrentTrophyData = Facepunch.Pool.Get<HeadData>();
				associatedEntity.CurrentTrophyData.CopyTo(this.CurrentTrophyData);
				this.CurrentTrophyData.count = 1U;
			}
			else
			{
				this.CurrentTrophyData.count += 1U;
			}
		}
		for (int i = 1; i <= base.inventory.capacity; i++)
		{
			if (base.inventory.GetSlot(i) == null)
			{
				slot.MoveToContainer(base.inventory, i, true, false, null, true);
				break;
			}
		}
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x0600232A RID: 9002 RVA: 0x000D95C4 File Offset: 0x000D77C4
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	private void ServerRequestClear(global::BaseEntity.RPCMessage msg)
	{
		if (this.CurrentTrophyData == null)
		{
			return;
		}
		Facepunch.Pool.Free<HeadData>(ref this.CurrentTrophyData);
		foreach (global::Item item in base.inventory.itemList.ToArray())
		{
			msg.player.GiveItem(item, global::BaseEntity.GiveItemReason.Generic, global::GiveItemOptions.None);
		}
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x0600232B RID: 9003 RVA: 0x000D9620 File Offset: 0x000D7820
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (this.CurrentTrophyData != null)
		{
			info.msg.headData = Facepunch.Pool.Get<HeadData>();
			this.CurrentTrophyData.CopyTo(info.msg.headData);
		}
	}

	// Token: 0x0600232C RID: 9004 RVA: 0x000D9658 File Offset: 0x000D7858
	public bool CanSubmitHead(global::HeadEntity headEnt)
	{
		bool flag = false;
		if (headEnt == null || headEnt.CurrentTrophyData == null)
		{
			return false;
		}
		bool flag2 = this.CurrentTrophyData != null;
		if (flag2 && headEnt.CurrentTrophyData.entitySource == this.CurrentTrophyData.entitySource && headEnt.CurrentTrophyData.playerId == this.CurrentTrophyData.playerId && headEnt.CurrentTrophyData.horseBreed == this.CurrentTrophyData.horseBreed)
		{
			flag = true;
		}
		if (!flag && flag2)
		{
			GameObject headSource = headEnt.GetHeadSource();
			global::BasePlayer basePlayer;
			if (headSource != null && headSource.TryGetComponent<global::BasePlayer>(out basePlayer) && this.<CanSubmitHead>g__GetCurrentTrophyDataSource|19_0() == headSource)
			{
				flag = true;
			}
		}
		if (!flag2)
		{
			foreach (global::HuntingTrophy.TrophyRoot trophyRoot in this.Trophies)
			{
				if (trophyRoot.Matches(headEnt))
				{
					flag = true;
					break;
				}
			}
		}
		return flag;
	}

	// Token: 0x0600232D RID: 9005 RVA: 0x000D973C File Offset: 0x000D793C
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.headData != null)
		{
			if (this.CurrentTrophyData == null)
			{
				this.CurrentTrophyData = Facepunch.Pool.Get<HeadData>();
			}
			info.msg.headData.CopyTo(this.CurrentTrophyData);
			return;
		}
		if (this.CurrentTrophyData != null)
		{
			Facepunch.Pool.Free<HeadData>(ref this.CurrentTrophyData);
		}
	}

	// Token: 0x0600232E RID: 9006 RVA: 0x000D979C File Offset: 0x000D799C
	public override void ResetState()
	{
		base.ResetState();
		if (this.CurrentTrophyData != null)
		{
			Facepunch.Pool.Free<HeadData>(ref this.CurrentTrophyData);
		}
		foreach (global::HuntingTrophy.TrophyRoot trophyRoot in this.Trophies)
		{
			if (trophyRoot.Root != null)
			{
				trophyRoot.Root.SetActive(false);
			}
		}
		if (this.NameRoot != null)
		{
			this.NameRoot.SetActive(false);
		}
		if (this.MaleRope != null)
		{
			this.MaleRope.SetActive(false);
		}
		if (this.FemaleRope != null)
		{
			this.FemaleRope.SetActive(false);
		}
	}

	// Token: 0x06002330 RID: 9008 RVA: 0x000D9850 File Offset: 0x000D7A50
	[CompilerGenerated]
	private GameObject <CanSubmitHead>g__GetCurrentTrophyDataSource|19_0()
	{
		return global::GameManager.server.FindPrefab(this.CurrentTrophyData.entitySource);
	}

	// Token: 0x040011ED RID: 4589
	public HeadData CurrentTrophyData;

	// Token: 0x040011EE RID: 4590
	public global::PlayerModel Player;

	// Token: 0x040011EF RID: 4591
	public GameObject MaleRope;

	// Token: 0x040011F0 RID: 4592
	public GameObject FemaleRope;

	// Token: 0x040011F1 RID: 4593
	public Renderer[] HorseRenderers;

	// Token: 0x040011F2 RID: 4594
	public Renderer[] HorseHairRenderers;

	// Token: 0x040011F3 RID: 4595
	public const uint HORSE_PREFAB_ID = 497279334U;

	// Token: 0x040011F4 RID: 4596
	public GameObject NameRoot;

	// Token: 0x040011F5 RID: 4597
	public RustText NameText;

	// Token: 0x040011F6 RID: 4598
	public global::HuntingTrophy.TrophyRoot[] Trophies;

	// Token: 0x02000202 RID: 514
	[Serializable]
	public struct TrophyRoot
	{
		// Token: 0x06002331 RID: 9009 RVA: 0x000D9868 File Offset: 0x000D7A68
		public uint GetSourcePrefabId()
		{
			global::BaseEntity entity = this.SourceEntity.GetEntity();
			if (entity != null)
			{
				return entity.prefabID;
			}
			return 0U;
		}

		// Token: 0x06002332 RID: 9010 RVA: 0x000D9894 File Offset: 0x000D7A94
		public bool Matches(global::HeadEntity headEnt)
		{
			global::BaseEntity entity = this.SourceEntity.GetEntity();
			bool flag = entity != null && headEnt.CurrentTrophyData != null && entity.prefabID == headEnt.CurrentTrophyData.entitySource;
			if (!flag)
			{
				GameObject headSource = headEnt.GetHeadSource();
				global::BasePlayer basePlayer;
				if (headSource != null && headSource.TryGetComponent<global::BasePlayer>(out basePlayer) && entity.TryGetComponent<global::BasePlayer>(out basePlayer))
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x06002333 RID: 9011 RVA: 0x000D9900 File Offset: 0x000D7B00
		public bool Matches(HeadData data)
		{
			if (data == null)
			{
				return false;
			}
			global::BaseEntity entity = this.SourceEntity.GetEntity();
			bool flag = entity != null && entity.prefabID == data.entitySource;
			if (!flag)
			{
				GameObject gameObject = global::GameManager.server.FindPrefab(data.entitySource);
				global::BasePlayer basePlayer;
				if (gameObject != null && gameObject.TryGetComponent<global::BasePlayer>(out basePlayer) && entity.TryGetComponent<global::BasePlayer>(out basePlayer))
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x040011F7 RID: 4599
		public global::GameObjectRef SourceEntity;

		// Token: 0x040011F8 RID: 4600
		public GameObject Root;
	}
}
