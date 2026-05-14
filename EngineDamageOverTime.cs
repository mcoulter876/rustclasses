using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020009DF RID: 2527
public class EngineDamageOverTime
{
	// Token: 0x06005148 RID: 20808 RVA: 0x001D416C File Offset: 0x001D236C
	public EngineDamageOverTime(float triggerDamage, float maxSeconds, Action trigger)
	{
		this.triggerDamage = triggerDamage;
		this.maxSeconds = maxSeconds;
		this.trigger = trigger;
	}

	// Token: 0x06005149 RID: 20809 RVA: 0x001D4194 File Offset: 0x001D2394
	public void TakeDamage(float amount)
	{
		this.recentDamage.Add(new global::EngineDamageOverTime.RecentDamage(Time.time, amount));
		if (this.GetRecentDamage() > this.triggerDamage)
		{
			this.trigger();
			this.recentDamage.Clear();
		}
	}

	// Token: 0x0600514A RID: 20810 RVA: 0x001D41D0 File Offset: 0x001D23D0
	private float GetRecentDamage()
	{
		float num = 0f;
		int i;
		for (i = this.recentDamage.Count - 1; i >= 0; i--)
		{
			global::EngineDamageOverTime.RecentDamage recentDamage = this.recentDamage[i];
			if (Time.time > recentDamage.time + this.maxSeconds)
			{
				break;
			}
			num += recentDamage.amount;
		}
		if (i > 0)
		{
			this.recentDamage.RemoveRange(0, i + 1);
		}
		return num;
	}

	// Token: 0x04003F56 RID: 16214
	private readonly List<global::EngineDamageOverTime.RecentDamage> recentDamage = new List<global::EngineDamageOverTime.RecentDamage>();

	// Token: 0x04003F57 RID: 16215
	private readonly float maxSeconds;

	// Token: 0x04003F58 RID: 16216
	private readonly float triggerDamage;

	// Token: 0x04003F59 RID: 16217
	private readonly Action trigger;

	// Token: 0x020009E0 RID: 2528
	private struct RecentDamage
	{
		// Token: 0x0600514B RID: 20811 RVA: 0x001D423C File Offset: 0x001D243C
		public RecentDamage(float time, float amount)
		{
			this.time = time;
			this.amount = amount;
		}

		// Token: 0x04003F5A RID: 16218
		public readonly float time;

		// Token: 0x04003F5B RID: 16219
		public readonly float amount;
	}
}
