using System;
using System.Collections.Generic;
using ConVar;
using Network;
using Oxide.Core;
using UnityEngine;

// Token: 0x0200031E RID: 798
public class XMasRefill : global::BaseEntity
{
	// Token: 0x06003319 RID: 13081 RVA: 0x00149404 File Offset: 0x00147604
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("XMasRefill.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x0600331A RID: 13082 RVA: 0x00149444 File Offset: 0x00147644
	public float GiftRadius()
	{
		return ConVar.XMas.spawnRange;
	}

	// Token: 0x0600331B RID: 13083 RVA: 0x0014944C File Offset: 0x0014764C
	public int GiftsPerPlayer()
	{
		return ConVar.XMas.giftsPerPlayer;
	}

	// Token: 0x0600331C RID: 13084 RVA: 0x00149454 File Offset: 0x00147654
	public int GiftSpawnAttempts()
	{
		return ConVar.XMas.giftsPerPlayer * ConVar.XMas.spawnAttempts;
	}

	// Token: 0x0600331D RID: 13085 RVA: 0x00149464 File Offset: 0x00147664
	public override void ServerInit()
	{
		base.ServerInit();
		if (!ConVar.XMas.enabled)
		{
			base.Invoke(new Action(this.RemoveMe), 0.1f);
			return;
		}
		this.goodKids = ((global::BasePlayer.activePlayerList != null) ? new List<global::BasePlayer>(global::BasePlayer.activePlayerList) : new List<global::BasePlayer>());
		this.stockings = ((global::Stocking.stockings != null) ? new List<global::Stocking>(global::Stocking.stockings.Values) : new List<global::Stocking>());
		base.Invoke(new Action(this.RemoveMe), 60f);
		if (Interface.CallHook("OnXmasLootDistribute", this) != null)
		{
			return;
		}
		base.InvokeRepeating(new Action(this.DistributeLoot), 3f, 0.02f);
		base.Invoke(new Action(this.SendBells), 0.5f);
	}

	// Token: 0x0600331E RID: 13086 RVA: 0x00149530 File Offset: 0x00147730
	public void SendBells()
	{
		base.ClientRPC(global::RpcTarget.NetworkGroup("PlayBells"));
	}

	// Token: 0x0600331F RID: 13087 RVA: 0x00149544 File Offset: 0x00147744
	public void RemoveMe()
	{
		if (this.goodKids.Count == 0 && this.stockings.Count == 0)
		{
			base.Kill(global::BaseNetworkable.DestroyMode.None);
			return;
		}
		base.Invoke(new Action(this.RemoveMe), 60f);
	}

	// Token: 0x06003320 RID: 13088 RVA: 0x00149580 File Offset: 0x00147780
	public void DistributeLoot()
	{
		if (this.goodKids.Count > 0)
		{
			global::BasePlayer basePlayer = null;
			foreach (global::BasePlayer basePlayer2 in this.goodKids)
			{
				if (!basePlayer2.IsSleeping() && !basePlayer2.IsWounded() && basePlayer2.IsAlive() && !basePlayer2.isInvisible)
				{
					basePlayer = basePlayer2;
					break;
				}
			}
			if (basePlayer)
			{
				this.DistributeGiftsForPlayer(basePlayer);
				this.goodKids.Remove(basePlayer);
			}
		}
		if (this.stockings.Count > 0)
		{
			global::Stocking stocking = this.stockings[0];
			if (stocking != null)
			{
				stocking.SpawnLoot();
			}
			this.stockings.RemoveAt(0);
		}
	}

	// Token: 0x06003321 RID: 13089 RVA: 0x00149654 File Offset: 0x00147854
	protected bool DropToGround(ref Vector3 pos)
	{
		int intVal = 1235288065;
		int num = 8454144;
		if (global::TerrainMeta.TopologyMap && (global::TerrainMeta.TopologyMap.GetTopology(pos) & 82048) != 0)
		{
			return false;
		}
		if (global::TerrainMeta.HeightMap && global::TerrainMeta.Collision && !global::TerrainMeta.Collision.GetIgnore(pos, 0.01f))
		{
			float height = global::TerrainMeta.HeightMap.GetHeight(pos);
			pos.y = Mathf.Max(pos.y, height);
		}
		RaycastHit raycastHit;
		if (!global::TransformUtil.GetGroundInfo(pos, out raycastHit, 80f, intVal, null))
		{
			return false;
		}
		if ((1 << raycastHit.transform.gameObject.layer & num) == 0)
		{
			return false;
		}
		pos = raycastHit.point;
		return true;
	}

	// Token: 0x06003322 RID: 13090 RVA: 0x0014972C File Offset: 0x0014792C
	public bool DistributeGiftsForPlayer(global::BasePlayer player)
	{
		if (Interface.CallHook("OnXmasGiftsDistribute", this, player) != null)
		{
			return false;
		}
		int num = this.GiftsPerPlayer();
		int num2 = this.GiftSpawnAttempts();
		int num3 = 0;
		while (num3 < num2 && num > 0)
		{
			Vector2 vector = UnityEngine.Random.insideUnitCircle * this.GiftRadius();
			Vector3 pos = player.transform.position + new Vector3(vector.x, 10f, vector.y);
			Quaternion rot = Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f);
			if (this.DropToGround(ref pos))
			{
				string resourcePath = this.giftPrefabs[UnityEngine.Random.Range(0, this.giftPrefabs.Length)].resourcePath;
				global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(resourcePath, pos, rot, true);
				if (baseEntity)
				{
					baseEntity.Spawn();
					num--;
				}
			}
			num3++;
		}
		return true;
	}

	// Token: 0x04001E18 RID: 7704
	public global::GameObjectRef[] giftPrefabs;

	// Token: 0x04001E19 RID: 7705
	public List<global::BasePlayer> goodKids;

	// Token: 0x04001E1A RID: 7706
	public List<global::Stocking> stockings;

	// Token: 0x04001E1B RID: 7707
	public AudioSource bells;
}
