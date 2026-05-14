using System;
using System.Collections.Generic;
using ConVar;
using Network;
using Oxide.Core;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000074 RID: 116
public class AdventCalendar : global::BaseCombatEntity
{
	// Token: 0x06000E4D RID: 3661 RVA: 0x0004B000 File Offset: 0x00049200
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("AdventCalendar.OnRpcMessage", 0))
		{
			if (rpc == 1911254136U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_RequestGift ");
				}
				using (TimeWarning.New("RPC_RequestGift", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1911254136U, "RPC_RequestGift", this, player, 1UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1911254136U, "RPC_RequestGift", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_RequestGift(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_RequestGift", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06000E4E RID: 3662 RVA: 0x0004B1D0 File Offset: 0x000493D0
	public override void ServerInit()
	{
		base.ServerInit();
		global::AdventCalendar.all.Add(this);
	}

	// Token: 0x06000E4F RID: 3663 RVA: 0x0004B1E4 File Offset: 0x000493E4
	public override void DestroyShared()
	{
		global::AdventCalendar.all.Remove(this);
		base.DestroyShared();
	}

	// Token: 0x06000E50 RID: 3664 RVA: 0x0004B1F8 File Offset: 0x000493F8
	public void AwardGift(global::BasePlayer player)
	{
		if (Interface.CallHook("OnAdventGiftAward", this, player) != null)
		{
			return;
		}
		DateTime now = DateTime.Now;
		int num = ((global::AdventCalendar.overrideAdventCalendarDay > 0) ? global::AdventCalendar.overrideAdventCalendarDay : now.Day) - this.startDay;
		if (((global::AdventCalendar.overrideAdventCalendarMonth > 0) ? global::AdventCalendar.overrideAdventCalendarMonth : now.Month) != this.startMonth)
		{
			return;
		}
		if (num < 0 || num >= this.days.Length)
		{
			return;
		}
		if (!global::AdventCalendar.playerRewardHistory.ContainsKey(player.userID))
		{
			global::AdventCalendar.playerRewardHistory.Add(player.userID, new List<int>());
		}
		global::AdventCalendar.playerRewardHistory[player.userID].Add(num);
		global::Effect.server.Run(this.giftEffect.resourcePath, player.transform.position, default(Vector3), null, false, null, 0, global::Effect.Type.Generic);
		if (num >= 0 && num < this.crosses.Length)
		{
			global::Effect.server.Run(this.boxCloseEffect.resourcePath, base.transform.position + Vector3.up * 1.5f, default(Vector3), null, false, null, 0, global::Effect.Type.Generic);
		}
		global::AdventCalendar.DayReward dayReward = this.days[num];
		global::ItemAmount[] rewards = dayReward.rewards;
		if (ConVar.Server.Era != Era.None && dayReward.alternativeRewards != null)
		{
			foreach (global::AdventCalendar.AlternativeReward alternativeReward in dayReward.alternativeRewards)
			{
				if (alternativeReward.era == ConVar.Server.Era)
				{
					rewards = alternativeReward.rewards;
					break;
				}
			}
		}
		foreach (global::ItemAmount itemAmount in rewards)
		{
			if (itemAmount.itemDef.IsAllowed(EraRestriction.Loot))
			{
				player.GiveItem(global::ItemManager.CreateByItemID(itemAmount.itemid, Mathf.CeilToInt(itemAmount.amount), 0UL).SetItemOwnership(player, global::ItemOwnershipPhrases.AdventCalendar), global::BaseEntity.GiveItemReason.PickedUp, global::GiveItemOptions.None);
			}
		}
		Interface.CallHook("OnAdventGiftAwarded", this, player);
	}

	// Token: 0x06000E51 RID: 3665 RVA: 0x0004B3E8 File Offset: 0x000495E8
	public bool WasAwardedTodaysGift(global::BasePlayer player)
	{
		object obj = Interface.CallHook("CanBeAwardedAdventGift", this, player);
		if (obj is bool)
		{
			return !(bool)obj;
		}
		if (!global::AdventCalendar.playerRewardHistory.ContainsKey(player.userID))
		{
			return false;
		}
		DateTime now = DateTime.Now;
		if (((global::AdventCalendar.overrideAdventCalendarMonth > 0) ? global::AdventCalendar.overrideAdventCalendarMonth : now.Month) != this.startMonth)
		{
			return true;
		}
		int num = ((global::AdventCalendar.overrideAdventCalendarDay > 0) ? global::AdventCalendar.overrideAdventCalendarDay : now.Day) - this.startDay;
		return num < 0 || num >= this.days.Length || global::AdventCalendar.playerRewardHistory[player.userID].Contains(num);
	}

	// Token: 0x06000E52 RID: 3666 RVA: 0x0004B4A8 File Offset: 0x000496A8
	[global::BaseEntity.RPC_Server.CallsPerSecond(1UL)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void RPC_RequestGift(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (this.WasAwardedTodaysGift(player))
		{
			player.ShowToast(global::GameTip.Styles.Red_Normal, global::AdventCalendar.CheckLater, false, Array.Empty<string>());
			return;
		}
		this.AwardGift(player);
	}

	// Token: 0x0400028A RID: 650
	public int startMonth;

	// Token: 0x0400028B RID: 651
	public int startDay;

	// Token: 0x0400028C RID: 652
	public global::AdventCalendar.DayReward[] days;

	// Token: 0x0400028D RID: 653
	public GameObject[] crosses;

	// Token: 0x0400028E RID: 654
	public static List<global::AdventCalendar> all = new List<global::AdventCalendar>();

	// Token: 0x0400028F RID: 655
	public static Dictionary<ulong, List<int>> playerRewardHistory = new Dictionary<ulong, List<int>>();

	// Token: 0x04000290 RID: 656
	public static readonly Translate.Phrase CheckLater = new Translate.Phrase("adventcalendar.checklater", "You've already claimed today's gift. Come back tomorrow.");

	// Token: 0x04000291 RID: 657
	public static readonly Translate.Phrase EventOver = new Translate.Phrase("adventcalendar.eventover", "The Advent Calendar event is over. See you next year.");

	// Token: 0x04000292 RID: 658
	public global::GameObjectRef giftEffect;

	// Token: 0x04000293 RID: 659
	public global::GameObjectRef boxCloseEffect;

	// Token: 0x04000294 RID: 660
	[ServerVar]
	public static int overrideAdventCalendarDay = 0;

	// Token: 0x04000295 RID: 661
	[ServerVar]
	public static int overrideAdventCalendarMonth = 0;

	// Token: 0x02000075 RID: 117
	[Serializable]
	public class DayReward
	{
		// Token: 0x04000296 RID: 662
		public global::ItemAmount[] rewards;

		// Token: 0x04000297 RID: 663
		public global::AdventCalendar.AlternativeReward[] alternativeRewards;
	}

	// Token: 0x02000076 RID: 118
	[Serializable]
	public class AlternativeReward
	{
		// Token: 0x04000298 RID: 664
		public global::ItemAmount[] rewards;

		// Token: 0x04000299 RID: 665
		public Era era;
	}
}
