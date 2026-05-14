using System;

// Token: 0x020003DE RID: 990
public class HalloweenHunt : global::EggHuntEvent
{
	// Token: 0x06003663 RID: 13923 RVA: 0x00158014 File Offset: 0x00156214
	protected override Translate.Phrase GetTopBunnyPhrase()
	{
		return global::HalloweenHunt.topCreepPhrase;
	}

	// Token: 0x06003664 RID: 13924 RVA: 0x0015801C File Offset: 0x0015621C
	protected override Translate.Phrase GetPlacePhrase()
	{
		return global::HalloweenHunt.placeCreepPhrase;
	}

	// Token: 0x06003665 RID: 13925 RVA: 0x00158024 File Offset: 0x00156224
	protected override void ReportPlayerParticipated(int topCount)
	{
	}

	// Token: 0x06003666 RID: 13926 RVA: 0x00158028 File Offset: 0x00156228
	protected override void ReportEggsCollected(int numEggs)
	{
	}

	// Token: 0x040021EA RID: 8682
	public static Translate.Phrase topCreepPhrase = new Translate.Phrase("candyhunt.result.topcreeps", "{0} is the top creep with {1} candies collected.");

	// Token: 0x040021EB RID: 8683
	public static Translate.Phrase placeCreepPhrase = new Translate.Phrase("candyhunt.result.place", "You placed {0} of {1} with {2} candies collected.");
}
