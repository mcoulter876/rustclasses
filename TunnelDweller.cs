using System;
using Rust;

// Token: 0x020004D8 RID: 1240
public class TunnelDweller : global::HumanNPC
{
	// Token: 0x1700042A RID: 1066
	// (get) Token: 0x06003B04 RID: 15108 RVA: 0x0016BB70 File Offset: 0x00169D70
	public override string displayName
	{
		get
		{
			return global::TunnelDweller.TunnelDwellerName.translated;
		}
	}

	// Token: 0x06003B05 RID: 15109 RVA: 0x0016BB7C File Offset: 0x00169D7C
	protected override void OnKilledByPlayer(global::BasePlayer p)
	{
		base.OnKilledByPlayer(p);
		if (GameInfo.HasAchievements && p.GetParentEntity() != null)
		{
			global::TrainEngine trainEngine = p.GetParentEntity() as global::TrainEngine;
			if (trainEngine != null && trainEngine.CurThrottleSetting != global::TrainEngine.EngineSpeeds.Zero && trainEngine.IsMovingOrOn)
			{
				p.stats.Add("dweller_kills_while_moving", 1, global::Stats.All);
				p.stats.Save(true);
			}
		}
	}

	// Token: 0x04002674 RID: 9844
	public static readonly Translate.Phrase TunnelDwellerName = new Translate.Phrase("npc_tunneldweller", "Tunnel Dweller");

	// Token: 0x04002675 RID: 9845
	private const string DWELLER_KILL_STAT = "dweller_kills_while_moving";
}
