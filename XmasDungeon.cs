using System;
using UnityEngine;

// Token: 0x0200042C RID: 1068
public class XmasDungeon : global::HalloweenDungeon
{
	// Token: 0x0600379A RID: 14234 RVA: 0x0015DE38 File Offset: 0x0015C038
	public override float GetLifetime()
	{
		return global::XmasDungeon.xmaslifetime;
	}

	// Token: 0x0600379B RID: 14235 RVA: 0x0015DE40 File Offset: 0x0015C040
	public override void ServerInit()
	{
		base.ServerInit();
		base.InvokeRepeating(new Action(this.PlayerChecks), 1f, 1f);
	}

	// Token: 0x0600379C RID: 14236 RVA: 0x0015DE64 File Offset: 0x0015C064
	public void PlayerChecks()
	{
		global::ProceduralDynamicDungeon proceduralDynamicDungeon = this.dungeonInstance.Get(true);
		if (proceduralDynamicDungeon == null)
		{
			return;
		}
		bool b = false;
		bool b2 = false;
		foreach (global::BasePlayer basePlayer in global::BasePlayer.activePlayerList)
		{
			float num = Vector3.Distance(basePlayer.transform.position, base.transform.position);
			float num2 = Vector3.Distance(basePlayer.transform.position, proceduralDynamicDungeon.GetExitPortal(true).transform.position);
			if (num < global::XmasDungeon.playerdetectrange)
			{
				b = true;
			}
			if (num2 < global::XmasDungeon.playerdetectrange * 2f)
			{
				b2 = true;
			}
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved8, b2, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved7, b, false, true);
		proceduralDynamicDungeon.SetFlag(global::BaseEntity.Flags.Reserved7, b, false, true);
		proceduralDynamicDungeon.SetFlag(global::BaseEntity.Flags.Reserved8, b2, false, true);
	}

	// Token: 0x04002386 RID: 9094
	public const global::BaseEntity.Flags HasPlayerOutside = global::BaseEntity.Flags.Reserved7;

	// Token: 0x04002387 RID: 9095
	public const global::BaseEntity.Flags HasPlayerInside = global::BaseEntity.Flags.Reserved8;

	// Token: 0x04002388 RID: 9096
	[ServerVar(Help = "Population active on the server", ShowInAdminUI = true)]
	public static float xmaspopulation = 0f;

	// Token: 0x04002389 RID: 9097
	[ServerVar(Help = "How long each active dungeon should last before dying", ShowInAdminUI = true)]
	public static float xmaslifetime = 1200f;

	// Token: 0x0400238A RID: 9098
	[ServerVar(Help = "How far we detect players from our inside/outside", ShowInAdminUI = true)]
	public static float playerdetectrange = 30f;
}
