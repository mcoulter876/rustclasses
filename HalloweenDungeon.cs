using System;
using System.Collections.Generic;
using Facepunch;
using ProtoBuf;
using Rust;
using UnityEngine;

// Token: 0x0200042B RID: 1067
public class HalloweenDungeon : global::BasePortal
{
	// Token: 0x06003787 RID: 14215 RVA: 0x0015D734 File Offset: 0x0015B934
	public virtual float GetLifetime()
	{
		return global::HalloweenDungeon.lifetime;
	}

	// Token: 0x06003788 RID: 14216 RVA: 0x0015D73C File Offset: 0x0015B93C
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.fromDisk && info.msg.ioEntity != null)
		{
			this.dungeonInstance.uid = info.msg.ioEntity.genericEntRef3;
			this.secondsUsed = info.msg.ioEntity.genericFloat1;
			this.timeAlive = info.msg.ioEntity.genericFloat2;
		}
	}

	// Token: 0x06003789 RID: 14217 RVA: 0x0015D7AC File Offset: 0x0015B9AC
	public float GetLifeFraction()
	{
		return Mathf.Clamp01(this.secondsUsed / this.GetLifetime());
	}

	// Token: 0x0600378A RID: 14218 RVA: 0x0015D7C0 File Offset: 0x0015B9C0
	public void Update()
	{
		if (base.isClient)
		{
			return;
		}
		if (this.secondsUsed > 0f)
		{
			this.secondsUsed += Time.deltaTime;
		}
		this.timeAlive += Time.deltaTime;
		float lifeFraction = this.GetLifeFraction();
		if (this.dungeonInstance.IsValid(true))
		{
			global::ProceduralDynamicDungeon proceduralDynamicDungeon = this.dungeonInstance.Get(true);
			float value = this.radiationCurve.Evaluate(lifeFraction) * 80f;
			proceduralDynamicDungeon.exitRadiation.RadiationAmountOverride = Mathf.Clamp(value, 0f, float.PositiveInfinity);
		}
		if (lifeFraction >= 1f)
		{
			this.KillIfNoPlayers();
			return;
		}
		if (this.timeAlive > 3600f && this.secondsUsed == 0f)
		{
			this.ClearAllEntitiesInRadius(80f);
			base.Kill(global::BaseNetworkable.DestroyMode.None);
		}
	}

	// Token: 0x0600378B RID: 14219 RVA: 0x0015D890 File Offset: 0x0015BA90
	public void KillIfNoPlayers()
	{
		if (!this.AnyPlayersInside())
		{
			this.ClearAllEntitiesInRadius(80f);
			base.Kill(global::BaseNetworkable.DestroyMode.None);
		}
	}

	// Token: 0x0600378C RID: 14220 RVA: 0x0015D8AC File Offset: 0x0015BAAC
	public bool AnyPlayersInside()
	{
		global::ProceduralDynamicDungeon proceduralDynamicDungeon = this.dungeonInstance.Get(true);
		if (proceduralDynamicDungeon == null)
		{
			this.anyplayers_cached = false;
		}
		else if (Time.time > this.nextPlayerCheckTime)
		{
			this.nextPlayerCheckTime = Time.time + 10f;
			this.anyplayers_cached = global::BaseNetworkable.HasCloseConnections(proceduralDynamicDungeon.transform.position, 80f);
		}
		return this.anyplayers_cached;
	}

	// Token: 0x0600378D RID: 14221 RVA: 0x0015D918 File Offset: 0x0015BB18
	private void ClearAllEntitiesInRadius(float radius)
	{
		global::ProceduralDynamicDungeon proceduralDynamicDungeon = this.dungeonInstance.Get(true);
		if (proceduralDynamicDungeon == null)
		{
			return;
		}
		List<global::BaseEntity> list = Pool.Get<List<global::BaseEntity>>();
		global::Vis.Entities<global::BaseEntity>(proceduralDynamicDungeon.transform.position, radius, list, -1, QueryTriggerInteraction.Collide);
		foreach (global::BaseEntity baseEntity in list)
		{
			if (baseEntity.IsValid() && !baseEntity.IsDestroyed)
			{
				global::LootableCorpse lootableCorpse = baseEntity as global::LootableCorpse;
				if (lootableCorpse != null)
				{
					lootableCorpse.blockBagDrop = true;
				}
				baseEntity.Kill(global::BaseNetworkable.DestroyMode.None);
			}
		}
		Pool.FreeUnmanaged<global::BaseEntity>(ref list);
	}

	// Token: 0x0600378E RID: 14222 RVA: 0x0015D9C4 File Offset: 0x0015BBC4
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.msg.ioEntity == null)
		{
			info.msg.ioEntity = Pool.Get<ProtoBuf.IOEntity>();
		}
		info.msg.ioEntity.genericEntRef3 = this.dungeonInstance.uid;
		info.msg.ioEntity.genericFloat1 = this.secondsUsed;
		info.msg.ioEntity.genericFloat2 = this.timeAlive;
	}

	// Token: 0x0600378F RID: 14223 RVA: 0x0015DA3C File Offset: 0x0015BC3C
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		this.timeAlive += UnityEngine.Random.Range(0f, 60f);
	}

	// Token: 0x06003790 RID: 14224 RVA: 0x0015DA60 File Offset: 0x0015BC60
	public override void UsePortal(global::BasePlayer player)
	{
		if (this.GetLifeFraction() > 0.8f)
		{
			player.ShowToast(global::GameTip.Styles.Blue_Normal, this.collapsePhrase, false, Array.Empty<string>());
			return;
		}
		if (player.isMounted)
		{
			player.ShowToast(global::GameTip.Styles.Blue_Normal, this.mountPhrase, false, Array.Empty<string>());
			return;
		}
		if (this.secondsUsed == 0f)
		{
			this.secondsUsed = 1f;
		}
		base.UsePortal(player);
	}

	// Token: 0x06003791 RID: 14225 RVA: 0x0015DACC File Offset: 0x0015BCCC
	public override void Spawn()
	{
		base.Spawn();
	}

	// Token: 0x06003792 RID: 14226 RVA: 0x0015DAD4 File Offset: 0x0015BCD4
	public override void ServerInit()
	{
		base.ServerInit();
		if (!Rust.Application.isLoadingSave)
		{
			this.timeAlive = UnityEngine.Random.Range(0f, 60f);
			this.SpawnSubEntities();
		}
		this.localEntryExitPos.DropToGround(false, 10f);
		this.localEntryExitPos.transform.position += Vector3.up * 0.05f;
		base.Invoke(new Action(this.CheckBlocked), 0.25f);
	}

	// Token: 0x06003793 RID: 14227 RVA: 0x0015DB5C File Offset: 0x0015BD5C
	public void CheckBlocked()
	{
		float num = 0.5f;
		float num2 = 1.8f;
		Vector3 position = this.localEntryExitPos.position;
		Vector3 start = position + new Vector3(0f, num, 0f);
		Vector3 end = position + new Vector3(0f, num2 - num, 0f);
		if (Physics.CheckCapsule(start, end, num, 1537286401))
		{
			base.Kill(global::BaseNetworkable.DestroyMode.None);
		}
	}

	// Token: 0x06003794 RID: 14228 RVA: 0x0015DBC8 File Offset: 0x0015BDC8
	public static Vector3 GetDungeonSpawnPoint()
	{
		float num = Mathf.Floor(global::TerrainMeta.Size.x / 200f);
		float num2 = 1000f;
		Vector3 zero = Vector3.zero;
		zero.x = -Mathf.Min(global::TerrainMeta.Size.x * 0.5f, 4000f) + 200f;
		zero.y = 1025f;
		zero.z = -Mathf.Min(global::TerrainMeta.Size.z * 0.5f, 4000f) + 200f;
		Vector3 zero2 = Vector3.zero;
		int num3 = 0;
		while ((float)num3 < num2)
		{
			int num4 = 0;
			while ((float)num4 < num)
			{
				Vector3 vector = zero + new Vector3((float)num4 * 200f, (float)num3 * 100f, 0f);
				bool flag = false;
				foreach (global::ProceduralDynamicDungeon proceduralDynamicDungeon in global::ProceduralDynamicDungeon.dungeons)
				{
					if (proceduralDynamicDungeon != null && proceduralDynamicDungeon.isServer && Vector3.Distance(proceduralDynamicDungeon.transform.position, vector) < 10f)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return vector;
				}
				num4++;
			}
			num3++;
		}
		return Vector3.zero;
	}

	// Token: 0x06003795 RID: 14229 RVA: 0x0015DD28 File Offset: 0x0015BF28
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		if (this.dungeonInstance.IsValid(true))
		{
			this.dungeonInstance.Get(true).Kill(global::BaseNetworkable.DestroyMode.None);
		}
	}

	// Token: 0x06003796 RID: 14230 RVA: 0x0015DD50 File Offset: 0x0015BF50
	public void DelayedDestroy()
	{
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x06003797 RID: 14231 RVA: 0x0015DD5C File Offset: 0x0015BF5C
	public void SpawnSubEntities()
	{
		Vector3 dungeonSpawnPoint = global::HalloweenDungeon.GetDungeonSpawnPoint();
		if (dungeonSpawnPoint == Vector3.zero)
		{
			Debug.LogError("No dungeon spawn point");
			base.Invoke(new Action(this.DelayedDestroy), 5f);
			return;
		}
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.dungeonPrefab.resourcePath, dungeonSpawnPoint, Quaternion.identity, true);
		global::ProceduralDynamicDungeon component = baseEntity.GetComponent<global::ProceduralDynamicDungeon>();
		component.mapOffset = base.transform.position - dungeonSpawnPoint;
		baseEntity.Spawn();
		this.dungeonInstance.Set(component);
		global::BasePortal exitPortal = component.GetExitPortal();
		this.targetPortal = exitPortal;
		exitPortal.targetPortal = this;
		base.LinkPortal();
		exitPortal.LinkPortal();
	}

	// Token: 0x0400237B RID: 9083
	public global::GameObjectRef dungeonPrefab;

	// Token: 0x0400237C RID: 9084
	public global::EntityRef<global::ProceduralDynamicDungeon> dungeonInstance;

	// Token: 0x0400237D RID: 9085
	[ServerVar(Help = "Population active on the server", ShowInAdminUI = true)]
	public static float population = 0f;

	// Token: 0x0400237E RID: 9086
	[ServerVar(Help = "How long each active dungeon should last before dying", ShowInAdminUI = true)]
	public static float lifetime = 600f;

	// Token: 0x0400237F RID: 9087
	private float secondsUsed;

	// Token: 0x04002380 RID: 9088
	private float timeAlive;

	// Token: 0x04002381 RID: 9089
	public AnimationCurve radiationCurve;

	// Token: 0x04002382 RID: 9090
	public Translate.Phrase collapsePhrase;

	// Token: 0x04002383 RID: 9091
	public Translate.Phrase mountPhrase;

	// Token: 0x04002384 RID: 9092
	private bool anyplayers_cached;

	// Token: 0x04002385 RID: 9093
	private float nextPlayerCheckTime = float.NegativeInfinity;
}
