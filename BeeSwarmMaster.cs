using System;
using ConVar;
using Facepunch;
using Network;
using UnityEngine;

// Token: 0x02000159 RID: 345
public class BeeSwarmMaster : global::BaseCombatEntity, global::ISplashable
{
	// Token: 0x06001A67 RID: 6759 RVA: 0x0009E4A0 File Offset: 0x0009C6A0
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("BeeSwarmMaster.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001A68 RID: 6760 RVA: 0x0009E4E0 File Offset: 0x0009C6E0
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
	}

	// Token: 0x06001A69 RID: 6761 RVA: 0x0009E4EC File Offset: 0x0009C6EC
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.fromDisk && base.isServer)
		{
			this.StartDie();
			return;
		}
	}

	// Token: 0x06001A6A RID: 6762 RVA: 0x0009E50C File Offset: 0x0009C70C
	public override void ServerInit()
	{
		base.ServerInit();
		if (base.isClient)
		{
			return;
		}
		this.timeSinceLastSpawnedSwarm = global::BeeSwarmMaster.secondsBetweenSpawns;
		base.InvokeRepeating(new Action(this.ThinkAI), 0f, 0.25f);
	}

	// Token: 0x06001A6B RID: 6763 RVA: 0x0009E54C File Offset: 0x0009C74C
	private void ThinkAI()
	{
		using (TimeWarning.New("BeeSwarmMaster.ThinkAI", 0))
		{
			if (ConVar.AI.effectaiweapons)
			{
				if (ConVar.AI.ignoreplayers)
				{
					return;
				}
				if (!ConVar.AI.think)
				{
					return;
				}
			}
			if (this.IsSmoke())
			{
				this.StartDie();
			}
			if (this.IsFire())
			{
				this.SetOnFire();
			}
			if (this.timeSinceLastSpawnedSwarm > global::BeeSwarmMaster.killWithoutATargetTime)
			{
				this.StartDie();
			}
			if (this.timeSinceLastSpawnedSwarm >= global::BeeSwarmMaster.secondsBetweenSpawns && global::BeeSwarmAI.FindTarget(base.transform) != null)
			{
				this.SpawnSwarm();
			}
		}
	}

	// Token: 0x06001A6C RID: 6764 RVA: 0x0009E5FC File Offset: 0x0009C7FC
	private void StartDie()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved13, true, false, true);
		base.Invoke(new Action(this.ActuallyDie), 3f, 0f);
	}

	// Token: 0x06001A6D RID: 6765 RVA: 0x0009E628 File Offset: 0x0009C828
	private void ActuallyDie()
	{
		this.Die(null);
	}

	// Token: 0x06001A6E RID: 6766 RVA: 0x0009E634 File Offset: 0x0009C834
	private void SpawnSwarm()
	{
		this.timeSinceLastSpawnedSwarm = 0f;
		this.hasSpawnedCount++;
		if (this.hasSpawnedCount >= global::BeeSwarmMaster.amountToSpawn)
		{
			this.StartDie();
		}
		else
		{
			float arg = (float)this.hasSpawnedCount / (float)global::BeeSwarmMaster.amountToSpawn;
			if (this.net.group != null)
			{
				base.ClientRPC(global::RpcTarget.NetworkGroup("RPC_PopulationChange"), arg);
			}
		}
		Vector3 position = base.transform.position;
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.beeSwarmPrefab.resourcePath, position, Quaternion.identity, true);
		baseEntity.OwnerID = base.OwnerID;
		baseEntity.creatorEntity = this.creatorEntity;
		baseEntity.Spawn();
	}

	// Token: 0x06001A6F RID: 6767 RVA: 0x0009E6E8 File Offset: 0x0009C8E8
	private void SetOnFire()
	{
		base.SetFlag(global::BaseEntity.Flags.OnFire, true, false, true);
		this.StartDie();
	}

	// Token: 0x06001A70 RID: 6768 RVA: 0x0009E6FC File Offset: 0x0009C8FC
	private bool IsSmoke()
	{
		bool result;
		using (PooledList<global::BaseEntity> pooledList = Facepunch.Pool.Get<PooledList<global::BaseEntity>>())
		{
			SingletonComponent<global::SmokeGrenadeManager>.Instance.GetSmokeAround(base.transform.position, 5f, pooledList);
			result = (pooledList != null && pooledList.Count > 0);
		}
		return result;
	}

	// Token: 0x06001A71 RID: 6769 RVA: 0x0009E758 File Offset: 0x0009C958
	private bool IsFire()
	{
		bool result;
		using (PooledList<global::BaseEntity> pooledList = Facepunch.Pool.Get<PooledList<global::BaseEntity>>())
		{
			SingletonComponent<global::NpcFireManager>.Instance.GetFiresAround(base.transform.position, 10f, pooledList);
			foreach (global::BaseEntity baseEntity in pooledList)
			{
				if (!(baseEntity == null) && !baseEntity.IsDestroyed && baseEntity is global::FlameThrower && Vector3.Distance(base.transform.position, baseEntity.transform.position) <= global::BeeSwarmAI.flameSettingDistance)
				{
					return true;
				}
			}
			result = false;
		}
		return result;
	}

	// Token: 0x06001A72 RID: 6770 RVA: 0x0009E81C File Offset: 0x0009CA1C
	public bool WantsSplash(global::ItemDefinition splashType, int amount)
	{
		return !(splashType == null) && splashType.shortname != null && !base.HasFlag(global::BaseEntity.Flags.Reserved13) && amount > 0;
	}

	// Token: 0x06001A73 RID: 6771 RVA: 0x0009E848 File Offset: 0x0009CA48
	public int DoSplash(global::ItemDefinition splashType, int amount)
	{
		float num = base.health - 10f;
		if (num > 0f)
		{
			base.Hurt(num);
		}
		if (base.health <= 10f)
		{
			this.StartDie();
		}
		return amount;
	}

	// Token: 0x04000B35 RID: 2869
	[Header("References")]
	public ParticleSystem PSystem;

	// Token: 0x04000B36 RID: 2870
	public Light OnFireLight;

	// Token: 0x04000B37 RID: 2871
	public ParticleSystemForceField AngerForceField;

	// Token: 0x04000B38 RID: 2872
	public GameObject sound;

	// Token: 0x04000B39 RID: 2873
	public global::GameObjectRef beeSwarmPrefab;

	// Token: 0x04000B3A RID: 2874
	public const global::BaseEntity.Flags IsDying = global::BaseEntity.Flags.Reserved13;

	// Token: 0x04000B3B RID: 2875
	[ServerVar(Help = "How long a master swarm will stick around without a target")]
	public static float killWithoutATargetTime = 150f;

	// Token: 0x04000B3C RID: 2876
	[ServerVar(Help = "How many child swarms a master swarm will create")]
	public static int amountToSpawn = 3;

	// Token: 0x04000B3D RID: 2877
	[ServerVar(Help = "How long before a master swarm will create a child")]
	public static float secondsBetweenSpawns = 60f;

	// Token: 0x04000B3E RID: 2878
	private TimeSince timeSinceLastSpawnedSwarm;

	// Token: 0x04000B3F RID: 2879
	private int hasSpawnedCount;
}
