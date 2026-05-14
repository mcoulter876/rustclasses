using System;
using System.Collections.Generic;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000440 RID: 1088
public class NPCShopKeeper : global::NPCPlayer
{
	// Token: 0x060037F3 RID: 14323 RVA: 0x0015F768 File Offset: 0x0015D968
	public global::InvisibleVendingMachine GetVendingMachine()
	{
		if (!this.invisibleVendingMachineRef.IsValid(base.isServer))
		{
			return null;
		}
		return this.invisibleVendingMachineRef.Get(base.isServer).GetComponent<global::InvisibleVendingMachine>();
	}

	// Token: 0x060037F4 RID: 14324 RVA: 0x0015F798 File Offset: 0x0015D998
	public override void UpdateProtectionFromClothing()
	{
	}

	// Token: 0x060037F5 RID: 14325 RVA: 0x0015F79C File Offset: 0x0015D99C
	protected override bool AllowRagdoll()
	{
		return this.canBeHurt;
	}

	// Token: 0x060037F6 RID: 14326 RVA: 0x0015F7A4 File Offset: 0x0015D9A4
	public override void OnDied(global::HitInfo info)
	{
		base.OnDied(info);
		if (this.invisibleVendingMachineRef.Get(base.isServer) != null)
		{
			global::InvisibleVendingMachine invisibleVendingMachine = this.invisibleVendingMachineRef.Get(base.isServer) as global::InvisibleVendingMachine;
			if (invisibleVendingMachine != null)
			{
				invisibleVendingMachine.SetAttachedNPC(null);
			}
		}
	}

	// Token: 0x060037F7 RID: 14327 RVA: 0x0015F7F4 File Offset: 0x0015D9F4
	public override void Hurt(global::HitInfo info)
	{
		if (this.canBeHurt)
		{
			base.Hurt(info);
		}
	}

	// Token: 0x170003EB RID: 1003
	// (get) Token: 0x060037F8 RID: 14328 RVA: 0x0015F808 File Offset: 0x0015DA08
	protected override string OverrideCorpseName
	{
		get
		{
			return "Shopkeeper";
		}
	}

	// Token: 0x060037F9 RID: 14329 RVA: 0x0015F810 File Offset: 0x0015DA10
	public override void ServerInit()
	{
		base.ServerInit();
		Quaternion rotation = base.transform.rotation;
		this.initialFacingDir = rotation * Vector3.forward;
		base.Invoke(new Action(this.DelayedSleepEnd), 3f);
		this.SetAimDirection(rotation * Vector3.forward);
		base.InvokeRandomized(new Action(this.Greeting), UnityEngine.Random.Range(5f, 10f), 5f, UnityEngine.Random.Range(0f, 2f));
	}

	// Token: 0x060037FA RID: 14330 RVA: 0x0015F8A0 File Offset: 0x0015DAA0
	public override void PostInitShared()
	{
		base.PostInitShared();
		if (base.isServer)
		{
			if (this.machine == null)
			{
				this.machine = global::InvisibleVendingMachine.GetMachineAtPosition(1f, base.transform.position);
			}
			if (this.invisibleVendingMachineRef.IsValid(true) && this.machine == null)
			{
				this.machine = this.GetVendingMachine();
				this.machine.SetAttachedNPC(this);
				return;
			}
			if (this.machine != null && !this.invisibleVendingMachineRef.IsValid(true))
			{
				this.invisibleVendingMachineRef.Set(this.machine);
				this.machine.SetAttachedNPC(this);
			}
		}
	}

	// Token: 0x060037FB RID: 14331 RVA: 0x0015F958 File Offset: 0x0015DB58
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.shopKeeper = Pool.Get<ShopKeeper>();
		info.msg.shopKeeper.vendingRef = this.invisibleVendingMachineRef.uid;
	}

	// Token: 0x060037FC RID: 14332 RVA: 0x0015F98C File Offset: 0x0015DB8C
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.shopKeeper != null)
		{
			this.invisibleVendingMachineRef.uid = info.msg.shopKeeper.vendingRef;
		}
	}

	// Token: 0x060037FD RID: 14333 RVA: 0x0015F9C0 File Offset: 0x0015DBC0
	public void DelayedSleepEnd()
	{
		this.EndSleeping();
	}

	// Token: 0x060037FE RID: 14334 RVA: 0x0015F9C8 File Offset: 0x0015DBC8
	public virtual void GreetPlayer(global::BasePlayer player)
	{
		if (player != null)
		{
			base.SignalBroadcast(global::BaseEntity.Signal.Gesture, "wave", null);
			this.SetAimDirection(Vector3Ex.Direction2D(player.eyes.position, base.eyes.position));
			this.lastWavedAtPlayer = player;
			return;
		}
		this.SetAimDirection(this.initialFacingDir);
	}

	// Token: 0x060037FF RID: 14335 RVA: 0x0015FA24 File Offset: 0x0015DC24
	public virtual void Greeting()
	{
		List<global::BasePlayer> list = Pool.Get<List<global::BasePlayer>>();
		global::Vis.Entities<global::BasePlayer>(base.transform.position, 10f, list, 131072, QueryTriggerInteraction.Collide);
		global::BasePlayer basePlayer = null;
		foreach (global::BasePlayer basePlayer2 in list)
		{
			if (!basePlayer2.isClient && !basePlayer2.IsNpc && !(basePlayer2 == this) && basePlayer2.IsVisible(base.eyes.position, float.PositiveInfinity) && !(basePlayer2 == this.lastWavedAtPlayer) && Vector3.Dot(Vector3Ex.Direction2D(basePlayer2.eyes.position, base.eyes.position), this.initialFacingDir) >= 0.2f)
			{
				basePlayer = basePlayer2;
				break;
			}
		}
		if (basePlayer == null && !list.Contains(this.lastWavedAtPlayer))
		{
			this.lastWavedAtPlayer = null;
		}
		if (basePlayer != null)
		{
			base.SignalBroadcast(global::BaseEntity.Signal.Gesture, "wave", null);
			this.SetAimDirection(Vector3Ex.Direction2D(basePlayer.eyes.position, base.eyes.position));
			this.lastWavedAtPlayer = basePlayer;
		}
		else
		{
			this.SetAimDirection(this.initialFacingDir);
		}
		Pool.FreeUnmanaged<global::BasePlayer>(ref list);
	}

	// Token: 0x040023E8 RID: 9192
	public global::EntityRef invisibleVendingMachineRef;

	// Token: 0x040023E9 RID: 9193
	public global::InvisibleVendingMachine machine;

	// Token: 0x040023EA RID: 9194
	public bool canBeHurt;

	// Token: 0x040023EB RID: 9195
	public float greetDir;

	// Token: 0x040023EC RID: 9196
	public Vector3 initialFacingDir;

	// Token: 0x040023ED RID: 9197
	public global::BasePlayer lastWavedAtPlayer;
}
