using System;

// Token: 0x02000826 RID: 2086
public class BoatBuildingBlockDecay : global::BuildingBlockDecay
{
	// Token: 0x060048B1 RID: 18609 RVA: 0x001AB774 File Offset: 0x001A9974
	public override float GetDecayDuration(global::BaseEntity entity)
	{
		return base.GetDecayDuration(entity) * global::BoatBuildingBlockDecay.DecayDurationMultiplier;
	}

	// Token: 0x060048B2 RID: 18610 RVA: 0x001AB784 File Offset: 0x001A9984
	public override float GetDecayDelay(global::BaseEntity entity)
	{
		return global::BoatBuildingBlockDecay.DecayDelayMinutes * 60f;
	}

	// Token: 0x04003501 RID: 13569
	[ServerVar(Help = "Multiplied by the base BuildingBlockDecay duration")]
	public static float DecayDurationMultiplier = 1f;

	// Token: 0x04003502 RID: 13570
	[ServerVar(Help = "Multiplied by the base BuildingBlockDecay duration")]
	public static float DecayDelayMinutes = 30f;
}
