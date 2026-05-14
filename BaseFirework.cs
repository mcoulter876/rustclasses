using System;
using System.Collections.Generic;
using Oxide.Core;
using Rust;
using UnityEngine;

// Token: 0x02000052 RID: 82
public class BaseFirework : global::BaseCombatEntity, global::IIgniteable
{
	// Token: 0x06000157 RID: 343 RVA: 0x0000820C File Offset: 0x0000640C
	public bool IsLit()
	{
		return base.HasFlag(global::BaseEntity.Flags.OnFire);
	}

	// Token: 0x06000158 RID: 344 RVA: 0x00008218 File Offset: 0x00006418
	public bool IsExhausted()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved8);
	}

	// Token: 0x06000159 RID: 345 RVA: 0x00008228 File Offset: 0x00006428
	public static int NumActiveFireworks()
	{
		return global::BaseFirework._activeFireworks.Count;
	}

	// Token: 0x0600015A RID: 346 RVA: 0x00008234 File Offset: 0x00006434
	public virtual void TryLightFuse()
	{
		if (this.IsExhausted() || this.IsLit())
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.OnFire, true, false, true);
		base.EnableGlobalBroadcast(true);
		base.Invoke(new Action(this.Begin), this.fuseLength);
		this.pickup.enabled = false;
		base.EnableSaving(false);
	}

	// Token: 0x0600015B RID: 347 RVA: 0x00008290 File Offset: 0x00006490
	public virtual void Begin()
	{
		base.SetFlag(global::BaseEntity.Flags.OnFire, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.On, true, false, false);
		base.SendNetworkUpdate_Flags();
		Interface.CallHook("OnFireworkStarted", this);
		base.Invoke(new Action(this.OnExhausted), this.activityLength);
	}

	// Token: 0x0600015C RID: 348 RVA: 0x000082DC File Offset: 0x000064DC
	public virtual void OnExhausted()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved8, true, false, false);
		base.SetFlag(global::BaseEntity.Flags.OnFire, false, false, false);
		base.SetFlag(global::BaseEntity.Flags.On, false, false, false);
		base.EnableGlobalBroadcast(false);
		base.SendNetworkUpdate_Flags();
		Interface.CallHook("OnFireworkExhausted", this);
		base.Invoke(new Action(this.Cleanup), this.corpseDuration);
		global::BaseFirework._activeFireworks.Remove(this);
	}

	// Token: 0x0600015D RID: 349 RVA: 0x00008348 File Offset: 0x00006548
	public void Cleanup()
	{
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x0600015E RID: 350 RVA: 0x00008354 File Offset: 0x00006554
	internal override void DoServerDestroy()
	{
		global::BaseFirework._activeFireworks.Remove(this);
		base.DoServerDestroy();
	}

	// Token: 0x0600015F RID: 351 RVA: 0x00008368 File Offset: 0x00006568
	public override void OnAttacked(global::HitInfo info)
	{
		base.OnAttacked(info);
		if (!base.isServer)
		{
			return;
		}
		if (Interface.CallHook("OnFireworkDamage", this, info) != null)
		{
			return;
		}
		if (info.damageTypes.Has(Rust.DamageType.Heat))
		{
			this.StaggeredTryLightFuse();
		}
	}

	// Token: 0x06000160 RID: 352 RVA: 0x000083A0 File Offset: 0x000065A0
	public void Ignite(Vector3 fromPos)
	{
		this.StaggeredTryLightFuse();
	}

	// Token: 0x06000161 RID: 353 RVA: 0x000083A8 File Offset: 0x000065A8
	public void StaggeredTryLightFuse()
	{
		if (this.IsExhausted() || (this.IsLit() && global::BaseFirework._activeFireworks.Contains(this)))
		{
			return;
		}
		if (this.limitActiveCount)
		{
			if (global::BaseFirework.NumActiveFireworks() >= global::BaseFirework.maxActiveFireworks)
			{
				base.SetFlag(global::BaseEntity.Flags.OnFire, true, false, true);
				base.Invoke(new Action(this.StaggeredTryLightFuse), 0.35f);
				return;
			}
			global::BaseFirework._activeFireworks.Add(this);
			base.SetFlag(global::BaseEntity.Flags.OnFire, false, false, false);
		}
		base.Invoke(new Action(this.TryLightFuse), UnityEngine.Random.Range(0.1f, 0.3f));
	}

	// Token: 0x06000162 RID: 354 RVA: 0x00008444 File Offset: 0x00006644
	public bool CanIgnite()
	{
		return !this.IsExhausted() && !this.IsLit();
	}

	// Token: 0x06000163 RID: 355 RVA: 0x0000845C File Offset: 0x0000665C
	protected override bool ShouldDisplayPickupOption(global::BasePlayer player)
	{
		return !this.IsExhausted() && !this.IsLit() && !base.IsOn() && base.ShouldDisplayPickupOption(player);
	}

	// Token: 0x04000155 RID: 341
	public float fuseLength = 3f;

	// Token: 0x04000156 RID: 342
	public float activityLength = 10f;

	// Token: 0x04000157 RID: 343
	public const global::BaseEntity.Flags Flag_Spent = global::BaseEntity.Flags.Reserved8;

	// Token: 0x04000158 RID: 344
	public float corpseDuration = 15f;

	// Token: 0x04000159 RID: 345
	public bool limitActiveCount;

	// Token: 0x0400015A RID: 346
	[ServerVar]
	public static int maxActiveFireworks = 25;

	// Token: 0x0400015B RID: 347
	public static HashSet<global::BaseFirework> _activeFireworks = new HashSet<global::BaseFirework>();
}
