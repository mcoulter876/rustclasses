using System;
using UnityEngine;

// Token: 0x020012CC RID: 4812
public class TimeCachedValue<T>
{
	// Token: 0x06007051 RID: 28753 RVA: 0x0027CEA4 File Offset: 0x0027B0A4
	public T Get(bool force)
	{
		if (this.cooldown < this.refreshCooldown && !force && this.hasRun && !this.forceNextRun)
		{
			return this.cachedValue;
		}
		this.hasRun = true;
		this.forceNextRun = false;
		this.cooldown = 0f - UnityEngine.Random.Range(0f, this.refreshRandomRange);
		if (this.updateValue != null)
		{
			this.cachedValue = this.updateValue();
		}
		else
		{
			this.cachedValue = default(T);
		}
		return this.cachedValue;
	}

	// Token: 0x06007052 RID: 28754 RVA: 0x0027CF3C File Offset: 0x0027B13C
	public void ForceNextRun()
	{
		this.forceNextRun = true;
	}

	// Token: 0x06007053 RID: 28755 RVA: 0x0027CF48 File Offset: 0x0027B148
	public void UpdateImmediately()
	{
		this.hasRun = true;
		this.forceNextRun = false;
		this.cooldown = 0f - UnityEngine.Random.Range(0f, this.refreshRandomRange);
		if (this.updateValue != null)
		{
			this.cachedValue = this.updateValue();
			return;
		}
		this.cachedValue = default(T);
	}

	// Token: 0x040068E6 RID: 26854
	public float refreshCooldown;

	// Token: 0x040068E7 RID: 26855
	public float refreshRandomRange;

	// Token: 0x040068E8 RID: 26856
	public Func<T> updateValue;

	// Token: 0x040068E9 RID: 26857
	private T cachedValue;

	// Token: 0x040068EA RID: 26858
	private TimeSince cooldown;

	// Token: 0x040068EB RID: 26859
	private bool hasRun;

	// Token: 0x040068EC RID: 26860
	private bool forceNextRun;
}
