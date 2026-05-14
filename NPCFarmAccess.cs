using System;

// Token: 0x0200043E RID: 1086
public class NPCFarmAccess : global::NPCTalking
{
	// Token: 0x060037E6 RID: 14310 RVA: 0x0015F500 File Offset: 0x0015D700
	public override void OnEntityMessage(global::BaseEntity from, string msg)
	{
		base.OnEntityMessage(from, msg);
		if (msg == "ForceOpenNPCDoor" && global::PointEntity<global::DeepSeaManager>.ServerInstance != null)
		{
			global::PointEntity<global::DeepSeaManager>.ServerInstance.RegisterPaidFoodToll(base.GetActionPlayer());
		}
	}
}
