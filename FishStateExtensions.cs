using System;

// Token: 0x020007B2 RID: 1970
public static class FishStateExtensions
{
	// Token: 0x06004618 RID: 17944 RVA: 0x0019F434 File Offset: 0x0019D634
	public static bool Contains(this global::BaseFishingRod.FishState state, global::BaseFishingRod.FishState check)
	{
		return (state & check) == check;
	}

	// Token: 0x06004619 RID: 17945 RVA: 0x0019F43C File Offset: 0x0019D63C
	public static global::BaseFishingRod.FishState FlipHorizontal(this global::BaseFishingRod.FishState state)
	{
		if (state.Contains(global::BaseFishingRod.FishState.PullingLeft))
		{
			state |= global::BaseFishingRod.FishState.PullingRight;
			state &= ~global::BaseFishingRod.FishState.PullingLeft;
		}
		else if (state.Contains(global::BaseFishingRod.FishState.PullingRight))
		{
			state |= global::BaseFishingRod.FishState.PullingLeft;
			state &= ~global::BaseFishingRod.FishState.PullingRight;
		}
		return state;
	}
}
