using System;
using System.Collections;
using System.Collections.Generic;
using Network;
using UnityEngine;

// Token: 0x02000224 RID: 548
public class JunkPile : global::BaseEntity
{
	// Token: 0x06002454 RID: 9300 RVA: 0x000E2110 File Offset: 0x000E0310
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("JunkPile.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000255 RID: 597
	// (get) Token: 0x06002455 RID: 9301 RVA: 0x000E2150 File Offset: 0x000E0350
	public virtual bool DespawnIfAnyLootTaken
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06002456 RID: 9302 RVA: 0x000E2154 File Offset: 0x000E0354
	public override void ServerInit()
	{
		base.ServerInit();
		this.StartTimeout();
		base.StartCoroutine(this.SpawnInitialCoroutine());
		this.isSinking = false;
	}

	// Token: 0x06002457 RID: 9303 RVA: 0x000E2178 File Offset: 0x000E0378
	protected virtual void StartTimeout()
	{
		base.Invoke(new Action(this.TimeOut), 1800f);
		base.InvokeRandomized(new Action(this.CheckEmpty), 10f, 30f, 5f);
	}

	// Token: 0x06002458 RID: 9304 RVA: 0x000E21B4 File Offset: 0x000E03B4
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		global::StabilityEntity.updateSurroundingsQueue.Add(this.WorldSpaceBounds().ToBounds());
	}

	// Token: 0x06002459 RID: 9305 RVA: 0x000E21E0 File Offset: 0x000E03E0
	private IEnumerator SpawnInitialCoroutine()
	{
		yield return UnityEngine.CoroutineEx.waitForSeconds(1f);
		foreach (global::SpawnGroup s in this.spawngroups)
		{
			yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
			s.SpawnInitial();
			s = null;
		}
		global::SpawnGroup[] array = null;
		yield break;
	}

	// Token: 0x0600245A RID: 9306 RVA: 0x000E21F0 File Offset: 0x000E03F0
	public bool SpawnGroupsEmpty()
	{
		foreach (global::SpawnGroup spawnGroup in this.spawngroups)
		{
			if (spawnGroup.resetBehavior != global::SpawnGroupResetBehavior.Exclude && (!spawnGroup.DoesGroupContainNPCs() || spawnGroup.resetBehavior == global::SpawnGroupResetBehavior.Include))
			{
				if (this.DespawnIfAnyLootTaken)
				{
					if (spawnGroup.ObjectsRemoved > 0)
					{
						return true;
					}
					using (IEnumerator<global::SpawnPointInstance> enumerator = spawnGroup.SpawnInstances.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							global::SpawnPointInstance spawnPointInstance = enumerator.Current;
							global::LootContainer lootContainer = spawnPointInstance.Entity as global::LootContainer;
							if (lootContainer != null && lootContainer.HasBeenLooted)
							{
								return true;
							}
						}
						goto IL_90;
					}
				}
				if (spawnGroup.currentPopulation > 0)
				{
					return false;
				}
			}
			IL_90:;
		}
		return (!(this.NPCSpawn != null) || this.NPCSpawn.currentPopulation <= 0) && !this.DespawnIfAnyLootTaken;
	}

	// Token: 0x0600245B RID: 9307 RVA: 0x000E22D8 File Offset: 0x000E04D8
	public virtual void CheckEmpty()
	{
		if (this.SpawnGroupsEmpty() && !global::BaseNetworkable.HasCloseConnections(base.transform.position, this.TimeoutPlayerCheckRadius()))
		{
			this.timeWantingDespawn += 30f;
			if (this.timeWantingDespawn >= this.timeBeforeDespawn)
			{
				base.CancelInvoke(new Action(this.CheckEmpty));
				this.SinkAndDestroy();
				return;
			}
		}
		else
		{
			this.timeWantingDespawn = 0f;
		}
	}

	// Token: 0x0600245C RID: 9308 RVA: 0x000E234C File Offset: 0x000E054C
	public virtual float TimeoutPlayerCheckRadius()
	{
		return 15f;
	}

	// Token: 0x0600245D RID: 9309 RVA: 0x000E2354 File Offset: 0x000E0554
	public void TimeOut()
	{
		if (global::BaseNetworkable.HasCloseConnections(base.transform.position, this.TimeoutPlayerCheckRadius()))
		{
			base.Invoke(new Action(this.TimeOut), 30f);
			return;
		}
		this.SpawnGroupsEmpty();
		this.SinkAndDestroy();
	}

	// Token: 0x0600245E RID: 9310 RVA: 0x000E2394 File Offset: 0x000E0594
	public void SinkAndDestroy()
	{
		if (base.isServer)
		{
			base.CancelInvoke(new Action(this.SinkAndDestroy));
			global::SpawnGroup[] array = this.spawngroups;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Clear();
			}
			base.SetFlag(global::BaseEntity.Flags.Reserved8, true, true, true);
			if (this.NPCSpawn != null)
			{
				this.NPCSpawn.Clear();
			}
			base.ClientRPC(global::RpcTarget.NetworkGroup("CLIENT_StartSink"));
			base.transform.position -= new Vector3(0f, 5f, 0f);
			this.isSinking = true;
			base.Invoke(new Action(this.KillMe), 22f);
		}
	}

	// Token: 0x0600245F RID: 9311 RVA: 0x000E245C File Offset: 0x000E065C
	public void KillMe()
	{
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x06002460 RID: 9312 RVA: 0x000E2468 File Offset: 0x000E0668
	public static void NotifyLootContainerLooted(global::BaseEntity entity)
	{
	}

	// Token: 0x06002461 RID: 9313 RVA: 0x000E246C File Offset: 0x000E066C
	public override bool ShouldUseCastNoClipChecks()
	{
		return true;
	}

	// Token: 0x040012DB RID: 4827
	public global::GameObjectRef sinkEffect;

	// Token: 0x040012DC RID: 4828
	public global::SpawnGroup[] spawngroups;

	// Token: 0x040012DD RID: 4829
	public global::NPCSpawner NPCSpawn;

	// Token: 0x040012DE RID: 4830
	private const float lifetimeMinutes = 30f;

	// Token: 0x040012DF RID: 4831
	protected bool isSinking;

	// Token: 0x040012E0 RID: 4832
	private float timeWantingDespawn;

	// Token: 0x040012E1 RID: 4833
	private float timeBeforeDespawn = 90f;

	// Token: 0x040012E2 RID: 4834
	private const float CheckEmptyDelay = 30f;

	// Token: 0x040012E3 RID: 4835
	private const float DelayRandomness = 5f;
}
