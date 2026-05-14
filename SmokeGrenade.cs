using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020008B2 RID: 2226
public class SmokeGrenade : global::TimedExplosive
{
	// Token: 0x06004B59 RID: 19289 RVA: 0x001B82B8 File Offset: 0x001B64B8
	public override void ServerInit()
	{
		base.ServerInit();
		base.InvokeRepeating(new Action(this.CheckForWater), 1f, 1f);
	}

	// Token: 0x06004B5A RID: 19290 RVA: 0x001B82DC File Offset: 0x001B64DC
	public override void Explode()
	{
		if (this.WaterFactor() >= 0.5f)
		{
			this.FinishUp();
			return;
		}
		if (base.IsOn())
		{
			return;
		}
		base.Invoke(new Action(this.FinishUp), this.smokeDuration);
		base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
		base.SetFlag(global::BaseEntity.Flags.Open, true, false, true);
		base.InvalidateNetworkCache();
		base.SendNetworkUpdateImmediate();
		global::SmokeGrenade.activeGrenades.Add(this);
		SingletonComponent<global::SmokeGrenadeManager>.Instance.Add(this);
	}

	// Token: 0x06004B5B RID: 19291 RVA: 0x001B8354 File Offset: 0x001B6554
	public void CheckForWater()
	{
		if (this.WaterFactor() >= 0.5f)
		{
			this.FinishUp();
		}
	}

	// Token: 0x06004B5C RID: 19292 RVA: 0x001B836C File Offset: 0x001B656C
	public void FinishUp()
	{
		if (this.killing)
		{
			return;
		}
		base.Kill(global::BaseNetworkable.DestroyMode.None);
		this.killing = true;
	}

	// Token: 0x06004B5D RID: 19293 RVA: 0x001B8388 File Offset: 0x001B6588
	public override void DestroyShared()
	{
		SingletonComponent<global::SmokeGrenadeManager>.Instance.Remove(this);
		global::SmokeGrenade.activeGrenades.Remove(this);
		base.DestroyShared();
	}

	// Token: 0x040037F7 RID: 14327
	public float smokeDuration = 45f;

	// Token: 0x040037F8 RID: 14328
	public global::GameObjectRef smokeEffectPrefab;

	// Token: 0x040037F9 RID: 14329
	public global::GameObjectRef igniteSound;

	// Token: 0x040037FA RID: 14330
	public global::SoundPlayer soundLoop;

	// Token: 0x040037FB RID: 14331
	private GameObject smokeEffectInstance;

	// Token: 0x040037FC RID: 14332
	public static List<global::SmokeGrenade> activeGrenades = new List<global::SmokeGrenade>();

	// Token: 0x040037FD RID: 14333
	public float fieldMin = 5f;

	// Token: 0x040037FE RID: 14334
	public float fieldMax = 8f;

	// Token: 0x040037FF RID: 14335
	protected bool killing;
}
