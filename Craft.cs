using System;
using UnityEngine;

namespace ConVar
{
	// Token: 0x02001751 RID: 5969
	[ConsoleSystem.Factory("craft")]
	public class Craft : ConsoleSystem
	{
		// Token: 0x060089E9 RID: 35305 RVA: 0x00314AA4 File Offset: 0x00312CA4
		[ServerUserVar]
		public static void add(ConsoleSystem.Arg args)
		{
			global::BasePlayer basePlayer = args.Player();
			if (!basePlayer)
			{
				return;
			}
			if (basePlayer.IsDead())
			{
				return;
			}
			int @int = args.GetInt(0, 0);
			int int2 = args.GetInt(1, 1);
			int num = (int)args.GetUInt64(2, 0UL);
			bool @bool = args.GetBool(3, false);
			if (int2 < 1)
			{
				return;
			}
			global::ItemDefinition itemDefinition = global::ItemManager.FindItemDefinition(@int);
			if (itemDefinition == null)
			{
				args.ReplyWith("Item not found");
				return;
			}
			global::ItemBlueprint itemBlueprint = global::ItemManager.FindBlueprint(itemDefinition);
			if (!itemBlueprint)
			{
				args.ReplyWith("Blueprint not found");
				return;
			}
			if (!itemBlueprint.userCraftable)
			{
				args.ReplyWith("Item is not craftable");
				return;
			}
			if (!basePlayer.blueprints.CanCraft(@int, num, basePlayer.userID))
			{
				num = 0;
				if (!basePlayer.blueprints.CanCraft(@int, num, basePlayer.userID))
				{
					args.ReplyWith("You can't craft this item");
					return;
				}
				args.ReplyWith("You don't have permission to use this skin, so crafting unskinned");
			}
			int num2 = int2;
			int num3 = int2;
			if (@bool)
			{
				num2 = Mathf.Min(int2, 5);
				num3 = 1;
			}
			for (int i = num2; i >= num3; i--)
			{
				if (basePlayer.inventory.crafting.CraftItem(itemBlueprint, basePlayer, null, i, num, null, false))
				{
					return;
				}
			}
			args.ReplyWith("Couldn't craft!");
		}

		// Token: 0x060089EA RID: 35306 RVA: 0x00314BE4 File Offset: 0x00312DE4
		[ServerUserVar]
		public static void canceltask(ConsoleSystem.Arg args)
		{
			global::BasePlayer basePlayer = args.Player();
			if (!basePlayer)
			{
				return;
			}
			if (basePlayer.IsDead())
			{
				return;
			}
			int @int = args.GetInt(0, 0);
			if (!basePlayer.inventory.crafting.CancelTask(@int))
			{
				args.ReplyWith("Couldn't cancel task!");
				return;
			}
		}

		// Token: 0x060089EB RID: 35307 RVA: 0x00314C34 File Offset: 0x00312E34
		[ServerUserVar]
		public static void cancel(ConsoleSystem.Arg args)
		{
			global::BasePlayer basePlayer = args.Player();
			if (!basePlayer)
			{
				return;
			}
			if (basePlayer.IsDead())
			{
				return;
			}
			int @int = args.GetInt(0, 0);
			basePlayer.inventory.crafting.CancelBlueprint(@int);
		}

		// Token: 0x060089EC RID: 35308 RVA: 0x00314C78 File Offset: 0x00312E78
		[ServerUserVar]
		public static void fasttracktask(ConsoleSystem.Arg args)
		{
			global::BasePlayer basePlayer = args.Player();
			if (!basePlayer)
			{
				return;
			}
			if (basePlayer.IsDead())
			{
				return;
			}
			int @int = args.GetInt(0, 0);
			if (!basePlayer.inventory.crafting.FastTrackTask(@int))
			{
				args.ReplyWith("Couldn't fast track task!");
			}
		}

		// Token: 0x04008503 RID: 34051
		[ServerVar]
		public static bool instant;
	}
}
