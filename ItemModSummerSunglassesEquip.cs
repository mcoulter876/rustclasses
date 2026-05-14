using System;
using ConVar;

// Token: 0x02000C63 RID: 3171
public class ItemModSummerSunglassesEquip : global::ItemMod
{
	// Token: 0x06005C09 RID: 23561 RVA: 0x00209398 File Offset: 0x00207598
	public override void DoAction(global::Item item, global::BasePlayer player)
	{
		base.DoAction(item, player);
		if (player != null && !string.IsNullOrEmpty(this.AchivementName) && player.inventory.containerWear.FindItemByUID(item.uid) != null)
		{
			float time = ConVar.Env.time;
			if (time < this.SunriseTime || time > this.SunsetTime)
			{
				player.GiveAchievement(this.AchivementName, false);
			}
		}
	}

	// Token: 0x04004A46 RID: 19014
	public float SunsetTime;

	// Token: 0x04004A47 RID: 19015
	public float SunriseTime;

	// Token: 0x04004A48 RID: 19016
	public string AchivementName;
}
