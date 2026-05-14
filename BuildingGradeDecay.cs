using System;
using ConVar;

// Token: 0x02000828 RID: 2088
public class BuildingGradeDecay : global::Decay
{
	// Token: 0x060048BA RID: 18618 RVA: 0x001AB89C File Offset: 0x001A9A9C
	public override float GetDecayDelay(global::BaseEntity entity)
	{
		return base.GetDecayDelay(this.decayGrade);
	}

	// Token: 0x060048BB RID: 18619 RVA: 0x001AB8AC File Offset: 0x001A9AAC
	public override float GetDecayDuration(global::BaseEntity entity)
	{
		return base.GetDecayDuration(this.decayGrade);
	}

	// Token: 0x060048BC RID: 18620 RVA: 0x001AB8BC File Offset: 0x001A9ABC
	public override bool ShouldDecay(global::BaseEntity entity)
	{
		return ConVar.Decay.upkeep || entity.IsOutside();
	}

	// Token: 0x04003504 RID: 13572
	public global::BuildingGrade.Enum decayGrade;
}
