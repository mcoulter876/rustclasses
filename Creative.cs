using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

namespace ConVar
{
	// Token: 0x02001752 RID: 5970
	public class Creative : ConsoleSystem
	{
		// Token: 0x060089EE RID: 35310 RVA: 0x00314CD0 File Offset: 0x00312ED0
		[ServerVar]
		public static void toggleCreativeModeUser(ConsoleSystem.Arg arg)
		{
			global::BasePlayer player = arg.GetPlayer(0);
			bool @bool = arg.GetBool(1, false);
			if (player == null)
			{
				arg.ReplyWith("Invalid player provided " + arg.GetString(0, ""));
				return;
			}
			player.SetPlayerFlag(global::BasePlayer.PlayerFlags.CreativeMode, @bool);
			arg.ReplyWith(string.Format("{0} creative mode: {1}", player.displayName, @bool));
		}

		// Token: 0x060089EF RID: 35311 RVA: 0x00314D3C File Offset: 0x00312F3C
		[ServerVar]
		public static void toggleAlwaysOnAll(ConsoleSystem.Arg arg)
		{
			if (!Creative.alwaysOnEnabled)
			{
				return;
			}
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null)
			{
				return;
			}
			if (!basePlayer.IsInCreativeMode)
			{
				return;
			}
			bool @bool = arg.GetBool(0, false);
			foreach (global::BaseCombatEntity baseCombatEntity in global::BaseEntity.Util.FindAll<global::BaseCombatEntity>())
			{
				if (!baseCombatEntity.isClient)
				{
					global::IAlwaysOn alwaysOn = baseCombatEntity as global::IAlwaysOn;
					if (alwaysOn != null)
					{
						alwaysOn.SetAlwaysOn(@bool);
					}
				}
			}
		}

		// Token: 0x060089F0 RID: 35312 RVA: 0x00314DAC File Offset: 0x00312FAC
		[ServerUserVar(ServerAdmin = true)]
		public static void toggleAlwaysOnRadius(ConsoleSystem.Arg arg)
		{
			if (!Creative.alwaysOnEnabled)
			{
				return;
			}
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null)
			{
				return;
			}
			if (!basePlayer.IsInCreativeMode)
			{
				return;
			}
			bool @bool = arg.GetBool(0, false);
			float radius = Mathf.Clamp(arg.GetFloat(1, 0f), 0f, 100f);
			List<global::BaseCombatEntity> list = Pool.Get<List<global::BaseCombatEntity>>();
			global::Vis.Entities<global::BaseCombatEntity>(basePlayer.transform.position, radius, list, -1, QueryTriggerInteraction.Collide);
			foreach (global::BaseCombatEntity baseCombatEntity in list)
			{
				if (!baseCombatEntity.isClient)
				{
					global::IAlwaysOn alwaysOn = baseCombatEntity as global::IAlwaysOn;
					if (alwaysOn != null)
					{
						alwaysOn.SetAlwaysOn(@bool);
					}
				}
			}
			Pool.FreeUnmanaged<global::BaseCombatEntity>(ref list);
		}

		// Token: 0x060089F1 RID: 35313 RVA: 0x00314E7C File Offset: 0x0031307C
		[ServerUserVar(ServerAdmin = true)]
		public static void toggleAlwaysOn(ConsoleSystem.Arg arg)
		{
			if (!Creative.alwaysOnEnabled)
			{
				return;
			}
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null)
			{
				return;
			}
			if (!basePlayer.IsInCreativeMode)
			{
				return;
			}
			bool @bool = arg.GetBool(0, false);
			RaycastHit hit;
			if (!Physics.Raycast(basePlayer.eyes.position, basePlayer.eyes.HeadForward(), out hit, 5f, 1218652417, QueryTriggerInteraction.Ignore))
			{
				return;
			}
			global::IAlwaysOn alwaysOn = hit.GetEntity() as global::IAlwaysOn;
			if (alwaysOn == null)
			{
				return;
			}
			alwaysOn.SetAlwaysOn(@bool);
		}

		// Token: 0x04008504 RID: 34052
		[ReplicatedVar(Help = "Apply creative mode to the entire server", Saved = true)]
		public static bool allUsers;

		// Token: 0x04008505 RID: 34053
		[ServerVar(Saved = true)]
		public static bool alwaysOnEnabled;

		// Token: 0x04008506 RID: 34054
		[ReplicatedVar(Help = "Bypass the 30s repair cooldown when repairing objects", Saved = true)]
		public static bool freeRepair;

		// Token: 0x04008507 RID: 34055
		[ReplicatedVar(Help = "Build blocks for free", Saved = true)]
		public static bool freeBuild;

		// Token: 0x04008508 RID: 34056
		[ReplicatedVar(Help = "Bypasses all placement checks", Saved = true)]
		public static bool freePlacement;

		// Token: 0x04008509 RID: 34057
		[ReplicatedVar(Help = "Bypasses bypassHoldToPlaceDuration when deploying items", Saved = true)]
		public static bool bypassHoldToPlaceDuration;

		// Token: 0x0400850A RID: 34058
		[ReplicatedVar(Help = "Bypasses limits on IO length and points", Saved = true)]
		public static bool unlimitedIo;
	}
}
