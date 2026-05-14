using System;
using ConVar;

// Token: 0x0200082B RID: 2091
public class DeployableDecay : global::Decay
{
	// Token: 0x060048CE RID: 18638 RVA: 0x001ABB84 File Offset: 0x001A9D84
	public override float GetDecayDelay(global::BaseEntity entity)
	{
		return this.decayDelay * 60f * 60f;
	}

	// Token: 0x060048CF RID: 18639 RVA: 0x001ABB98 File Offset: 0x001A9D98
	public override float GetDecayDuration(global::BaseEntity entity)
	{
		return this.decayDuration * 60f * 60f;
	}

	// Token: 0x060048D0 RID: 18640 RVA: 0x001ABBAC File Offset: 0x001A9DAC
	public override float GetHealScale(global::BaseEntity entity)
	{
		if (!this.overrideHealRate)
		{
			return base.GetHealScale(entity);
		}
		return this.healRate;
	}

	// Token: 0x060048D1 RID: 18641 RVA: 0x001ABBC4 File Offset: 0x001A9DC4
	public override float GetDecayTickOverride()
	{
		return this.decayTickOverride;
	}

	// Token: 0x060048D2 RID: 18642 RVA: 0x001ABBCC File Offset: 0x001A9DCC
	public override bool ShouldDecay(global::BaseEntity entity)
	{
		return ConVar.Decay.upkeep || this.decayIndoors || entity.IsOutside();
	}

	// Token: 0x04003508 RID: 13576
	public float decayDelay = 8f;

	// Token: 0x04003509 RID: 13577
	public float decayDuration = 8f;

	// Token: 0x0400350A RID: 13578
	public bool overrideHealRate;

	// Token: 0x0400350B RID: 13579
	public float decayTickOverride;

	// Token: 0x0400350C RID: 13580
	public bool decayIndoors;

	// Token: 0x0400350D RID: 13581
	public float healRate = 1f;
}
