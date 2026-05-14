using System;

// Token: 0x02000896 RID: 2198
public class LootContainerAchievement : global::LootContainer
{
	// Token: 0x06004A66 RID: 19046 RVA: 0x001B2128 File Offset: 0x001B0328
	public override bool OnStartBeingLooted(global::BasePlayer baseEntity)
	{
		if (!string.IsNullOrEmpty(this.AchievementName))
		{
			baseEntity.GiveAchievement(this.AchievementName, this.AllowDuringTutorial);
		}
		return base.OnStartBeingLooted(baseEntity);
	}

	// Token: 0x040036EA RID: 14058
	public string AchievementName = string.Empty;

	// Token: 0x040036EB RID: 14059
	public bool AllowDuringTutorial;
}
