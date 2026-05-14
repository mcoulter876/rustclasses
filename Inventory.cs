using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Facepunch;
using Newtonsoft.Json;
using Steamworks;
using UnityEngine;

namespace ConVar
{
	// Token: 0x0200178A RID: 6026
	[ConsoleSystem.Factory("inventory")]
	public class Inventory : ConsoleSystem
	{
		// Token: 0x06008BBD RID: 35773 RVA: 0x0031DEA8 File Offset: 0x0031C0A8
		[ServerUserVar(Name = "lighttoggle")]
		public static void lighttoggle_sv(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (!basePlayer)
			{
				return;
			}
			if (basePlayer.IsDead())
			{
				return;
			}
			if (basePlayer.IsSleeping())
			{
				return;
			}
			if (basePlayer.InGesture)
			{
				return;
			}
			basePlayer.LightToggle(true);
		}

		// Token: 0x06008BBE RID: 35774 RVA: 0x0031DEE8 File Offset: 0x0031C0E8
		[ServerUserVar]
		public static void endloot(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (!basePlayer)
			{
				return;
			}
			if (basePlayer.IsDead())
			{
				return;
			}
			if (basePlayer.IsSleeping())
			{
				return;
			}
			basePlayer.inventory.loot.Clear();
		}

		// Token: 0x06008BBF RID: 35775 RVA: 0x0031DF28 File Offset: 0x0031C128
		[ServerVar(Help = "{item} {amount} {condition} {skin} {container} {slot}")]
		public static void give(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (!basePlayer)
			{
				return;
			}
			bool flag = arg.HasArg("--silent", true);
			global::Item item = global::ItemManager.CreateByPartialName(arg.GetString(0, ""), 1, arg.GetULong(3, 0UL));
			if (item == null)
			{
				arg.ReplyWith("Invalid Item!");
				return;
			}
			int @int = arg.GetInt(1, 1);
			item.amount = @int;
			float @float = arg.GetFloat(2, 1f);
			item.conditionNormalized = @float;
			item.OnVirginSpawn(null);
			item.SetItemOwnership(basePlayer, global::ItemOwnershipPhrases.SpawnedPhrase);
			string @string = arg.GetString(4, "");
			int num = arg.GetInt(5, -1);
			global::ItemContainer itemContainer = null;
			if (!(@string == "0") && !(@string == "main"))
			{
				if (!(@string == "1") && !(@string == "belt"))
				{
					if (@string == "2" || @string == "wear")
					{
						itemContainer = basePlayer.inventory.containerWear;
					}
				}
				else
				{
					itemContainer = basePlayer.inventory.containerBelt;
				}
			}
			else
			{
				itemContainer = basePlayer.inventory.containerMain;
			}
			if (itemContainer == null)
			{
				if (!basePlayer.inventory.GiveItem(item, null, global::GiveItemOptions.None))
				{
					item.Remove(0f);
					arg.ReplyWith("Couldn't give item (inventory full?)");
					return;
				}
			}
			else
			{
				if (num != -1)
				{
					global::Item slot = itemContainer.GetSlot(num);
					if (slot != null && slot.contents != null)
					{
						itemContainer = slot.contents;
						num = -1;
					}
				}
				if (!item.MoveToContainer(itemContainer, num, true, false, null, true))
				{
					item.Remove(0f);
					arg.ReplyWith("Couldn't give item (inventory full?)");
					return;
				}
			}
			if (!flag)
			{
				basePlayer.Command("note.inv", new object[]
				{
					item.info.itemid,
					@int
				});
			}
			Debug.Log(string.Concat(new string[]
			{
				"giving ",
				basePlayer.displayName,
				" ",
				@int.ToString(),
				" x ",
				item.info.displayName.english
			}));
			if (basePlayer.IsDeveloper)
			{
				if (!flag)
				{
					basePlayer.ChatMessage("you silently gave yourself " + @int.ToString() + " x " + item.info.displayName.english);
					return;
				}
			}
			else
			{
				Chat.Broadcast(string.Concat(new string[]
				{
					basePlayer.displayName,
					" gave themselves ",
					@int.ToString(),
					" x ",
					item.info.displayName.english
				}), "SERVER", "#eee", 0UL);
			}
		}

		// Token: 0x06008BC0 RID: 35776 RVA: 0x0031E1D8 File Offset: 0x0031C3D8
		[ServerVar]
		public static void resetbp(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.GetPlayer(0);
			if (basePlayer == null)
			{
				if (arg.HasArgs(1))
				{
					arg.ReplyWith("Can't find player");
					return;
				}
				basePlayer = arg.Player();
			}
			basePlayer.blueprints.Reset();
		}

		// Token: 0x06008BC1 RID: 35777 RVA: 0x0031E220 File Offset: 0x0031C420
		[ServerVar]
		public static void unlockall(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.GetPlayer(0);
			if (basePlayer == null)
			{
				if (arg.HasArgs(1))
				{
					arg.ReplyWith("Can't find player");
					return;
				}
				basePlayer = arg.Player();
			}
			basePlayer.blueprints.UnlockAll();
		}

		// Token: 0x06008BC2 RID: 35778 RVA: 0x0031E268 File Offset: 0x0031C468
		[ServerVar]
		public static void giveall(ConsoleSystem.Arg arg)
		{
			global::Item item = null;
			string text = "SERVER";
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer != null)
			{
				text = basePlayer.displayName;
			}
			foreach (global::BasePlayer basePlayer2 in global::BasePlayer.activePlayerList)
			{
				item = global::ItemManager.CreateByPartialName(arg.GetString(0, ""), 1, 0UL);
				if (item == null)
				{
					arg.ReplyWith("Invalid Item!");
					return;
				}
				int @int = arg.GetInt(1, 1);
				item.amount = @int;
				item.OnVirginSpawn(null);
				item.SetItemOwnership(text, global::ItemOwnershipPhrases.SpawnedPhrase);
				if (!basePlayer2.inventory.GiveItem(item, null, global::GiveItemOptions.None))
				{
					item.Remove(0f);
					arg.ReplyWith("Couldn't give item (inventory full?)");
				}
				else
				{
					basePlayer2.Command("note.inv", new object[]
					{
						item.info.itemid,
						@int
					});
					Debug.Log(string.Concat(new string[]
					{
						" [ServerVar] giving ",
						basePlayer2.displayName,
						" ",
						item.amount.ToString(),
						" x ",
						item.info.displayName.english
					}));
				}
			}
			if (item != null)
			{
				Chat.Broadcast(string.Concat(new string[]
				{
					text,
					" gave everyone ",
					item.amount.ToString(),
					" x ",
					item.info.displayName.english
				}), "SERVER", "#eee", 0UL);
			}
		}

		// Token: 0x06008BC3 RID: 35779 RVA: 0x0031E438 File Offset: 0x0031C638
		[ServerVar(Help = "{item} {player} {amount} {skin}")]
		public static void giveto(ConsoleSystem.Arg arg)
		{
			string text = "SERVER";
			if (arg.Player() != null)
			{
				text = arg.Player().displayName;
			}
			global::BasePlayer basePlayer = global::BasePlayer.Find(arg.GetString(0, ""));
			if (basePlayer == null)
			{
				arg.ReplyWith("Couldn't find player!");
				return;
			}
			global::Item item = global::ItemManager.CreateByPartialName(arg.GetString(1, ""), 1, arg.GetULong(3, 0UL));
			if (item == null)
			{
				arg.ReplyWith("Invalid Item!");
				return;
			}
			int @int = arg.GetInt(2, 1);
			item.amount = @int;
			item.OnVirginSpawn(null);
			item.SetItemOwnership(basePlayer, global::ItemOwnershipPhrases.SpawnedPhrase);
			if (!basePlayer.inventory.GiveItem(item, null, global::GiveItemOptions.None))
			{
				item.Remove(0f);
				arg.ReplyWith("Couldn't give item (inventory full?)");
				return;
			}
			basePlayer.Command("note.inv", new object[]
			{
				item.info.itemid,
				@int
			});
			Debug.Log(string.Concat(new string[]
			{
				" [ServerVar] giving ",
				basePlayer.displayName,
				" ",
				@int.ToString(),
				" x ",
				item.info.displayName.english
			}));
			Chat.Broadcast(string.Concat(new string[]
			{
				text,
				" gave ",
				basePlayer.displayName,
				" ",
				@int.ToString(),
				" x ",
				item.info.displayName.english
			}), "SERVER", "#eee", 0UL);
		}

		// Token: 0x06008BC4 RID: 35780 RVA: 0x0031E5DC File Offset: 0x0031C7DC
		[ServerVar(Help = "{itemid} {amount}")]
		public static void giveid(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (!basePlayer)
			{
				return;
			}
			global::Item item = global::ItemManager.CreateByItemID(arg.GetInt(0, 0), 1, 0UL);
			if (item == null)
			{
				arg.ReplyWith("Invalid Item!");
				return;
			}
			int @int = arg.GetInt(1, 1);
			item.amount = @int;
			item.OnVirginSpawn(null);
			item.SetItemOwnership(basePlayer, global::ItemOwnershipPhrases.SpawnedPhrase);
			if (!basePlayer.inventory.GiveItem(item, null, global::GiveItemOptions.None))
			{
				item.Remove(0f);
				arg.ReplyWith("Couldn't give item (inventory full?)");
				return;
			}
			basePlayer.Command("note.inv", new object[]
			{
				item.info.itemid,
				@int
			});
			Debug.Log(string.Concat(new string[]
			{
				" [ServerVar] giving ",
				basePlayer.displayName,
				" ",
				@int.ToString(),
				" x ",
				item.info.displayName.english
			}));
			if (basePlayer.IsDeveloper)
			{
				basePlayer.ChatMessage("you silently gave yourself " + @int.ToString() + " x " + item.info.displayName.english);
				return;
			}
			Chat.Broadcast(string.Concat(new string[]
			{
				basePlayer.displayName,
				" gave themselves ",
				@int.ToString(),
				" x ",
				item.info.displayName.english
			}), "SERVER", "#eee", 0UL);
		}

		// Token: 0x06008BC5 RID: 35781 RVA: 0x0031E768 File Offset: 0x0031C968
		[ServerVar(Help = "{itemid} {amount}")]
		public static void givearm(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (!basePlayer)
			{
				return;
			}
			global::Item item = global::ItemManager.CreateByItemID(arg.GetInt(0, 0), 1, 0UL);
			if (item == null)
			{
				arg.ReplyWith("Invalid Item!");
				return;
			}
			int @int = arg.GetInt(1, 1);
			item.amount = @int;
			item.OnVirginSpawn(null);
			item.SetItemOwnership(basePlayer, global::ItemOwnershipPhrases.SpawnedPhrase);
			if (!basePlayer.inventory.GiveItem(item, basePlayer.inventory.containerBelt, global::GiveItemOptions.None))
			{
				item.Remove(0f);
				arg.ReplyWith("Couldn't give item (inventory full?)");
				return;
			}
			basePlayer.Command("note.inv", new object[]
			{
				item.info.itemid,
				@int
			});
			Debug.Log(string.Concat(new string[]
			{
				" [ServerVar] giving ",
				basePlayer.displayName,
				" ",
				item.amount.ToString(),
				" x ",
				item.info.displayName.english
			}));
			if (basePlayer.IsDeveloper)
			{
				basePlayer.ChatMessage("you silently gave yourself " + item.amount.ToString() + " x " + item.info.displayName.english);
				return;
			}
			Chat.Broadcast(string.Concat(new string[]
			{
				basePlayer.displayName,
				" gave themselves ",
				item.amount.ToString(),
				" x ",
				item.info.displayName.english
			}), "SERVER", "#eee", 0UL);
		}

		// Token: 0x06008BC6 RID: 35782 RVA: 0x0031E908 File Offset: 0x0031CB08
		[ServerVar(Help = "Set worn items to have maximum armor slots supported")]
		public static void setwornarmorslots(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (!basePlayer)
			{
				return;
			}
			int @int = arg.GetInt(0, 4);
			foreach (global::Item item in basePlayer.inventory.containerWear.itemList)
			{
				global::ItemModContainerArmorSlot component = item.info.GetComponent<global::ItemModContainerArmorSlot>();
				if (component != null)
				{
					component.SetSlotAmount(item, Mathf.Min(@int, component.MaxSlots));
				}
			}
		}

		// Token: 0x06008BC7 RID: 35783 RVA: 0x0031E9A4 File Offset: 0x0031CBA4
		[ServerVar]
		public static void pipetteid(ConsoleSystem.Arg arg)
		{
			global::BasePlayer ply = arg.Player();
			int itemId = arg.GetInt(0, 0);
			using (PooledList<global::Item> pooledList = Pool.Get<PooledList<global::Item>>())
			{
				ply.inventory.FindItemsByItemID(pooledList, itemId);
				ulong skinId = arg.GetULong(1, 1UL);
				bool flag = false;
				using (List<global::Item>.Enumerator enumerator = pooledList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.skin == skinId)
						{
							flag = true;
						}
					}
				}
				if (!flag)
				{
					global::ItemDefinition itemDefinition = global::ItemManager.FindItemDefinition(itemId);
					ply.Command(string.Format("give {0} 1 1 {1}", itemDefinition.shortname, skinId), Array.Empty<object>());
				}
				InvokeHandler.Invoke(ply, delegate()
				{
					ply.Command(string.Format("inventory.selectitem {0} {1}", itemId, skinId), Array.Empty<object>());
				}, 0.2f);
			}
		}

		// Token: 0x06008BC8 RID: 35784 RVA: 0x0031EAB8 File Offset: 0x0031CCB8
		[ServerVar(Help = "Copies the players inventory to the player in front of them")]
		public static void copyTo(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (!basePlayer.IsAdmin && !basePlayer.IsDeveloper && !Server.cinematic)
			{
				return;
			}
			if (basePlayer == null)
			{
				return;
			}
			global::BasePlayer basePlayer2;
			if (arg.HasArgs(1) && arg.GetString(0, "").ToLower() != "true")
			{
				basePlayer2 = arg.GetPlayer(0);
				if (basePlayer2 == null)
				{
					uint @uint = arg.GetUInt(0, 0U);
					basePlayer2 = global::BasePlayer.FindByID((ulong)@uint);
					if (basePlayer2 == null)
					{
						basePlayer2 = global::BasePlayer.FindBot((ulong)@uint);
					}
				}
			}
			else
			{
				basePlayer2 = global::RelationshipManager.GetLookingAtPlayer(basePlayer);
			}
			if (basePlayer2 == null)
			{
				return;
			}
			Inventory.copyTo(basePlayer, basePlayer2);
		}

		// Token: 0x06008BC9 RID: 35785 RVA: 0x0031EB64 File Offset: 0x0031CD64
		public static void copyTo(global::BasePlayer from, global::BasePlayer toply)
		{
			toply.inventory.containerBelt.Clear();
			toply.inventory.containerWear.Clear();
			int num = 0;
			foreach (global::Item item in from.inventory.containerBelt.itemList)
			{
				toply.inventory.containerBelt.AddItem(item.info, item.amount, item.skin, global::ItemContainer.LimitStack.Existing);
				if (item.contents != null && !Inventory.CopyArmorSlots(item, toply.inventory.containerBelt.itemList[num], toply))
				{
					global::Item item2 = toply.inventory.containerBelt.itemList[num];
					foreach (global::Item item3 in item.contents.itemList)
					{
						item2.contents.AddItem(item3.info, item3.amount, item3.skin, global::ItemContainer.LimitStack.Existing);
					}
				}
				num++;
			}
			foreach (global::Item item4 in from.inventory.containerWear.itemList)
			{
				toply.inventory.containerWear.AddItem(item4.info, item4.amount, item4.skin, global::ItemContainer.LimitStack.Existing);
				if (item4.contents != null)
				{
					List<global::Item> itemList = toply.inventory.containerWear.itemList;
					global::Item item5 = itemList[itemList.Count - 1];
					if (item4.IsBackpack())
					{
						if (item5 == null)
						{
							continue;
						}
						using (List<global::Item>.Enumerator enumerator2 = item4.contents.itemList.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								global::Item item6 = enumerator2.Current;
								item5.contents.AddItem(item6.info, item6.amount, item6.skin, global::ItemContainer.LimitStack.Existing);
								if (item6.contents != null)
								{
									List<global::Item> itemList2 = item5.contents.itemList;
									global::Item item7 = itemList2[itemList2.Count - 1];
									if (!Inventory.CopyArmorSlots(item6, item7, toply))
									{
										foreach (global::Item item8 in item6.contents.itemList)
										{
											item7.contents.AddItem(item8.info, item8.amount, item8.skin, global::ItemContainer.LimitStack.Existing);
										}
									}
								}
							}
							continue;
						}
					}
					Inventory.CopyArmorSlots(item4, item5, toply);
				}
			}
			if (from.IsDeveloper)
			{
				from.ChatMessage("you silently copied items to " + toply.displayName);
				return;
			}
			Chat.Broadcast(from.displayName + " copied their inventory to " + toply.displayName, "SERVER", "#eee", 0UL);
		}

		// Token: 0x06008BCA RID: 35786 RVA: 0x0031EEF0 File Offset: 0x0031D0F0
		private static bool CopyArmorSlots(global::Item sourceItem, global::Item destItem, global::BasePlayer player)
		{
			if (sourceItem == null)
			{
				return false;
			}
			if (sourceItem.contents == null)
			{
				return false;
			}
			if (destItem == null)
			{
				return false;
			}
			if (player == null)
			{
				return false;
			}
			global::ItemModContainerArmorSlot itemModContainerArmorSlot;
			if (!sourceItem.info.TryGetComponent<global::ItemModContainerArmorSlot>(out itemModContainerArmorSlot))
			{
				return false;
			}
			int capacity = sourceItem.contents.capacity;
			if (capacity == 0)
			{
				return false;
			}
			destItem.info.GetComponent<global::ItemModContainerArmorSlot>().CreateAtCapacity(capacity, destItem);
			foreach (global::Item item in sourceItem.contents.itemList)
			{
				destItem.contents.AddItem(item.info, item.amount, item.skin, global::ItemContainer.LimitStack.Existing);
			}
			return true;
		}

		// Token: 0x06008BCB RID: 35787 RVA: 0x0031EFB4 File Offset: 0x0031D1B4
		[ServerVar(Help = "Deploys a loadout to players in a radius eg. inventory.deployLoadoutInRange testloadout 30")]
		public static void deployLoadoutInRange(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (!basePlayer.IsAdmin && !basePlayer.IsDeveloper && !Server.cinematic)
			{
				return;
			}
			if (basePlayer == null)
			{
				return;
			}
			string @string = arg.GetString(0, "");
			Inventory.SavedLoadout savedLoadout;
			if (!Inventory.LoadLoadout(@string, out savedLoadout))
			{
				arg.ReplyWith("Can't find loadout: " + @string);
				return;
			}
			float @float = arg.GetFloat(1, 0f);
			List<global::BasePlayer> list = Pool.Get<List<global::BasePlayer>>();
			global::Vis.Entities<global::BasePlayer>(basePlayer.transform.position, @float, list, 131072, QueryTriggerInteraction.Collide);
			int num = 0;
			foreach (global::BasePlayer basePlayer2 in list)
			{
				if (!(basePlayer2 == basePlayer) && !basePlayer2.isClient)
				{
					savedLoadout.LoadItemsOnTo(basePlayer2);
					num++;
				}
			}
			arg.ReplyWith(string.Format("Applied loadout {0} to {1} players", @string, num));
			Pool.FreeUnmanaged<global::BasePlayer>(ref list);
		}

		// Token: 0x06008BCC RID: 35788 RVA: 0x0031F0C0 File Offset: 0x0031D2C0
		[ServerVar(Help = "Deploys the given loadout to a target player. eg. inventory.deployLoadout testloadout jim")]
		public static void deployLoadout(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null)
			{
				return;
			}
			if (!basePlayer.IsAdmin && !basePlayer.IsDeveloper && !Server.cinematic)
			{
				return;
			}
			string @string = arg.GetString(0, "");
			global::BasePlayer basePlayer2 = string.IsNullOrEmpty(arg.GetString(1, "")) ? null : arg.GetPlayerOrSleeperOrBot(1);
			if (basePlayer2 == null)
			{
				basePlayer2 = basePlayer;
			}
			if (basePlayer2 == null)
			{
				arg.ReplyWith("Could not find player " + arg.GetString(1, "") + " and no local player available");
				return;
			}
			Inventory.SavedLoadout savedLoadout;
			if (Inventory.LoadLoadout(@string, out savedLoadout))
			{
				savedLoadout.LoadItemsOnTo(basePlayer2);
				arg.ReplyWith("Deployed loadout " + @string + " to " + basePlayer2.displayName);
				return;
			}
			arg.ReplyWith("Could not find loadout " + @string);
		}

		// Token: 0x06008BCD RID: 35789 RVA: 0x0031F198 File Offset: 0x0031D398
		[ServerVar(Help = "Clears the inventory of a target player. eg. inventory.clearInventory jim. Can take container names as arguments: --belt --wear --backpack")]
		public static void clearInventory(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null)
			{
				return;
			}
			if (!basePlayer.IsAdmin && !basePlayer.IsDeveloper && !Server.cinematic)
			{
				return;
			}
			arg.TryRemoveKeyBindEventArgs();
			global::BasePlayer basePlayer2 = basePlayer;
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = false;
			if (arg.Args == null || arg.Args.Length == 0)
			{
				flag = true;
			}
			else
			{
				basePlayer2 = arg.GetPlayerOrSleeperOrBot(0);
				int num;
				if (basePlayer2 == null)
				{
					string a = arg.GetString(0, "").ToLower();
					if (!(a == "--main") && !(a == "--belt") && !(a == "--wear") && !(a == "--backpack"))
					{
						arg.ReplyWith("Could not find player '" + arg.GetString(0, "") + "'");
						return;
					}
					basePlayer2 = basePlayer;
					num = 0;
				}
				else
				{
					num = 1;
				}
				if (num == 1 && arg.Args.Length == 1)
				{
					flag = true;
				}
				else
				{
					bool flag2 = false;
					bool flag3 = false;
					bool flag4 = false;
					bool flag5 = false;
					for (int i = num; i < arg.Args.Length; i++)
					{
						string a2 = arg.GetString(i, "").ToLower();
						if (!(a2 == "--main"))
						{
							if (!(a2 == "--belt"))
							{
								if (!(a2 == "--wear"))
								{
									if (a2 == "--backpack")
									{
										flag5 = true;
									}
								}
								else
								{
									flag4 = true;
								}
							}
							else
							{
								flag3 = true;
							}
						}
						else
						{
							flag2 = true;
						}
					}
					if (flag2)
					{
						basePlayer2.inventory.containerMain.Clear();
						stringBuilder.AppendLine("Cleared " + basePlayer2.displayName + "'s main inventory");
					}
					if (flag3)
					{
						basePlayer2.inventory.containerBelt.Clear();
						stringBuilder.AppendLine("Cleared " + basePlayer2.displayName + "'s belt");
					}
					if (flag4)
					{
						basePlayer2.inventory.containerWear.Clear();
						stringBuilder.AppendLine("Cleared " + basePlayer2.displayName + "'s clothings");
					}
					if (flag5 && basePlayer2.inventory.GetContainer(global::PlayerInventory.Type.BackpackContents) != null)
					{
						basePlayer2.inventory.GetContainer(global::PlayerInventory.Type.BackpackContents).Clear();
						stringBuilder.AppendLine("Cleared " + basePlayer2.displayName + "'s backpack");
					}
				}
			}
			if (flag)
			{
				basePlayer2.inventory.containerMain.Clear();
				basePlayer2.inventory.containerBelt.Clear();
				basePlayer2.inventory.containerWear.Clear();
				global::ItemContainer container = basePlayer2.inventory.GetContainer(global::PlayerInventory.Type.BackpackContents);
				if (container != null)
				{
					container.Clear();
				}
				stringBuilder.AppendLine(basePlayer2.displayName + "'s whole inventory cleared");
			}
			basePlayer2.SV_ClothingChanged();
			arg.ReplyWith(stringBuilder.ToString());
			global::ItemManager.DoRemoves(false);
		}

		// Token: 0x06008BCE RID: 35790 RVA: 0x0031F468 File Offset: 0x0031D668
		private static string GetLoadoutPath(string loadoutName)
		{
			return Server.GetServerFolder("loadouts") + "/" + loadoutName + ".ldt";
		}

		// Token: 0x06008BCF RID: 35791 RVA: 0x0031F484 File Offset: 0x0031D684
		[ServerVar(Help = "Saves the current equipped loadout of the calling player. eg. inventory.saveLoadout loaduoutname")]
		public static void saveloadout(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null)
			{
				return;
			}
			if (!basePlayer.IsAdmin && !basePlayer.IsDeveloper && !Server.cinematic)
			{
				return;
			}
			string @string = arg.GetString(0, "");
			string contents = JsonConvert.SerializeObject(new Inventory.SavedLoadout(basePlayer), Formatting.Indented);
			string loadoutPath = Inventory.GetLoadoutPath(@string);
			File.WriteAllText(loadoutPath, contents);
			arg.ReplyWith("Saved loadout to " + loadoutPath);
		}

		// Token: 0x06008BD0 RID: 35792 RVA: 0x0031F4F4 File Offset: 0x0031D6F4
		public static bool LoadLoadout(string name, out Inventory.SavedLoadout so)
		{
			global::PlayerInventoryProperties inventoryConfig = global::PlayerInventoryProperties.GetInventoryConfig(name);
			if (inventoryConfig != null)
			{
				Debug.Log("Found builtin config!");
				so = new Inventory.SavedLoadout(inventoryConfig);
				return true;
			}
			so = new Inventory.SavedLoadout();
			string loadoutPath = Inventory.GetLoadoutPath(name);
			if (!File.Exists(loadoutPath))
			{
				return false;
			}
			so = JsonConvert.DeserializeObject<Inventory.SavedLoadout>(File.ReadAllText(loadoutPath));
			return so != null;
		}

		// Token: 0x06008BD1 RID: 35793 RVA: 0x0031F554 File Offset: 0x0031D754
		[ServerVar(Help = "Prints all saved inventory loadouts")]
		public static void listloadouts(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null)
			{
				return;
			}
			if (!basePlayer.IsAdmin && !basePlayer.IsDeveloper && !Server.cinematic)
			{
				return;
			}
			string serverFolder = Server.GetServerFolder("loadouts");
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string value in Directory.EnumerateFiles(serverFolder))
			{
				stringBuilder.AppendLine(value);
			}
			arg.ReplyWith(stringBuilder.ToString());
		}

		// Token: 0x06008BD2 RID: 35794 RVA: 0x0031F5E8 File Offset: 0x0031D7E8
		[ServerVar]
		[ClientVar]
		public static void defs(ConsoleSystem.Arg arg)
		{
			if (Steamworks.SteamInventory.Definitions == null)
			{
				arg.ReplyWith("no definitions");
				return;
			}
			if (Steamworks.SteamInventory.Definitions.Length == 0)
			{
				arg.ReplyWith("0 definitions");
				return;
			}
			string[] obj = (from x in Steamworks.SteamInventory.Definitions
			select x.Name).ToArray<string>();
			arg.ReplyWith(obj);
		}

		// Token: 0x06008BD3 RID: 35795 RVA: 0x0031F654 File Offset: 0x0031D854
		[ServerVar]
		[ClientVar]
		public static void reloaddefs(ConsoleSystem.Arg arg)
		{
			Steamworks.SteamInventory.LoadItemDefinitions();
		}

		// Token: 0x06008BD4 RID: 35796 RVA: 0x0031F65C File Offset: 0x0031D85C
		[ServerVar]
		public static void equipslottarget(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (!basePlayer.IsAdmin && !basePlayer.IsDeveloper && !Server.cinematic)
			{
				return;
			}
			if (basePlayer == null)
			{
				return;
			}
			global::BasePlayer lookingAtPlayer = global::RelationshipManager.GetLookingAtPlayer(basePlayer);
			if (lookingAtPlayer == null)
			{
				return;
			}
			int @int = arg.GetInt(0, 0);
			Inventory.EquipItemInSlot(lookingAtPlayer, @int);
			arg.ReplyWith(string.Format("Equipped slot {0} on player {1}", @int, lookingAtPlayer.displayName));
		}

		// Token: 0x06008BD5 RID: 35797 RVA: 0x0031F6D0 File Offset: 0x0031D8D0
		[ServerVar]
		public static void equipslot(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (!basePlayer.IsAdmin && !basePlayer.IsDeveloper && !Server.cinematic)
			{
				return;
			}
			if (basePlayer == null)
			{
				return;
			}
			global::BasePlayer basePlayer2 = null;
			if (arg.HasArgs(2))
			{
				basePlayer2 = arg.GetPlayer(1);
				if (basePlayer2 == null)
				{
					uint @uint = arg.GetUInt(1, 0U);
					basePlayer2 = global::BasePlayer.FindByID((ulong)@uint);
					if (basePlayer2 == null)
					{
						basePlayer2 = global::BasePlayer.FindBot((ulong)@uint);
					}
				}
			}
			if (basePlayer2 == null)
			{
				return;
			}
			int @int = arg.GetInt(0, 0);
			Inventory.EquipItemInSlot(basePlayer2, @int);
			Debug.Log(string.Format("Equipped slot {0} on player {1}", @int, basePlayer2.displayName));
		}

		// Token: 0x06008BD6 RID: 35798 RVA: 0x0031F77C File Offset: 0x0031D97C
		public static void EquipItemInSlot(global::BasePlayer player, int slot)
		{
			ItemId itemID = default(ItemId);
			for (int i = 0; i < player.inventory.containerBelt.itemList.Count; i++)
			{
				if (player.inventory.containerBelt.itemList[i] != null && i == slot)
				{
					itemID = player.inventory.containerBelt.itemList[i].uid;
					break;
				}
			}
			player.UpdateActiveItem(itemID);
		}

		// Token: 0x06008BD7 RID: 35799 RVA: 0x0031F7F4 File Offset: 0x0031D9F4
		private static int GetSlotIndex(global::BasePlayer player)
		{
			if (player.GetActiveItem() == null)
			{
				return -1;
			}
			ItemId uid = player.GetActiveItem().uid;
			for (int i = 0; i < player.inventory.containerBelt.itemList.Count; i++)
			{
				if (player.inventory.containerBelt.itemList[i] != null && player.inventory.containerBelt.itemList[i].uid == uid)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06008BD8 RID: 35800 RVA: 0x0031F878 File Offset: 0x0031DA78
		[ServerVar]
		public static void giveBp(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (!basePlayer)
			{
				return;
			}
			global::ItemDefinition itemDefinition = global::ItemManager.FindDefinitionByPartialName(arg.GetString(0, ""));
			if (itemDefinition == null)
			{
				arg.ReplyWith("Could not find item: " + arg.GetString(0, ""));
				return;
			}
			if (itemDefinition.Blueprint == null)
			{
				arg.ReplyWith(itemDefinition.shortname + " has no blueprint!");
				return;
			}
			global::Item item = global::ItemManager.Create(global::ItemManager.blueprintBaseDef, 1, 0UL, true);
			item.blueprintTarget = itemDefinition.itemid;
			item.OnVirginSpawn(null);
			if (!basePlayer.inventory.GiveItem(item, null, global::GiveItemOptions.None))
			{
				item.Remove(0f);
				arg.ReplyWith("Couldn't give item (inventory full?)");
				return;
			}
			basePlayer.Command("note.inv", new object[]
			{
				item.info.itemid,
				1
			});
			Debug.Log(string.Concat(new string[]
			{
				"giving ",
				basePlayer.displayName,
				" 1 x ",
				item.blueprintTargetDef.shortname,
				" blueprint"
			}));
			if (basePlayer.IsDeveloper)
			{
				basePlayer.ChatMessage("you silently gave yourself 1 x " + item.blueprintTargetDef.shortname + " blueprint");
				return;
			}
			Chat.Broadcast(basePlayer.displayName + " gave themselves 1 x " + item.blueprintTargetDef.shortname + " blueprint", "SERVER", "#eee", 0UL);
		}

		// Token: 0x06008BD9 RID: 35801 RVA: 0x0031FA04 File Offset: 0x0031DC04
		[ServerVar]
		public static void set_item_image(ConsoleSystem.Arg arg)
		{
			global::Item activeItem = arg.Player().GetActiveItem();
			if (activeItem == null)
			{
				arg.ReplyWith("No active item");
				return;
			}
			if (!arg.HasArgs(1))
			{
				arg.ReplyWith("No image id provided");
				return;
			}
			uint @uint = arg.GetUInt(0, 0U);
			activeItem.iconImageId = @uint;
			activeItem.MarkDirty();
			arg.ReplyWith(string.Format("Set image id to {0}", @uint));
		}

		// Token: 0x06008BDA RID: 35802 RVA: 0x0031FA70 File Offset: 0x0031DC70
		[ServerVar(Help = "Add ownership to item")]
		public static void addownership(ConsoleSystem.Arg args)
		{
			global::Item activeItem = args.Player().GetActiveItem();
			if (activeItem == null)
			{
				args.ReplyWith("You must be holding an item to use this command");
				return;
			}
			if (!args.HasArgs(3))
			{
				args.ReplyWith("Usage: addownership {username} {reason} {amount}");
				return;
			}
			string @string = args.GetString(0, "");
			string string2 = args.GetString(1, "");
			int @int = args.GetInt(2, 1);
			activeItem.AddItemOwnership(@string, string2, @int);
			args.ReplyWith(string.Format("Added '{0}' ownership to item", @int));
		}

		// Token: 0x06008BDB RID: 35803 RVA: 0x0031FAF0 File Offset: 0x0031DCF0
		[ServerVar(Help = "Reduce ownership to item to allow new ownership to be added")]
		public static void reduceownership(ConsoleSystem.Arg args)
		{
			global::Item activeItem = args.Player().GetActiveItem();
			if (activeItem == null)
			{
				args.ReplyWith("You must be holding an item to use this command");
				return;
			}
			if (!args.HasArgs(1))
			{
				args.ReplyWith("Usage: reduceownership {amount}");
				return;
			}
			int @int = args.GetInt(0, 1);
			activeItem.ReduceItemOwnership(@int);
			args.ReplyWith(string.Format("Reduced ownership of item by '{0}'", @int));
		}

		// Token: 0x06008BDC RID: 35804 RVA: 0x0031FB54 File Offset: 0x0031DD54
		[ServerVar(Help = "Reduce ownership to item to allow new ownership to be added")]
		public static void convertownership(ConsoleSystem.Arg args)
		{
			global::Item activeItem = args.Player().GetActiveItem();
			if (activeItem == null)
			{
				args.ReplyWith("You must be holding an item to use this command");
				return;
			}
			if (!args.HasArgs(3))
			{
				args.ReplyWith("Usage: convertownership {username} {reason} {amount}");
				return;
			}
			string @string = args.GetString(0, "");
			string string2 = args.GetString(1, "");
			int @int = args.GetInt(2, 1);
			activeItem.ReduceItemOwnership(@int);
			activeItem.AddItemOwnership(@string, string2, @int);
			args.ReplyWith(string.Format("Converted '{0}' ownership of item to '{1}'", @int, @string));
		}

		// Token: 0x04008606 RID: 34310
		[ReplicatedVar(Help = "Disables all attire limitations, so NPC clothing and invalid overlaps can be equipped")]
		public static bool disableAttireLimitations;

		// Token: 0x04008607 RID: 34311
		private const string LoadoutDirectory = "loadouts";

		// Token: 0x04008608 RID: 34312
		[ServerVar]
		public static bool stackable_item_ownership;

		// Token: 0x0200178B RID: 6027
		public class SavedLoadout
		{
			// Token: 0x06008BDE RID: 35806 RVA: 0x0031FBE4 File Offset: 0x0031DDE4
			public SavedLoadout()
			{
			}

			// Token: 0x06008BDF RID: 35807 RVA: 0x0031FBEC File Offset: 0x0031DDEC
			public SavedLoadout(global::BasePlayer player)
			{
				this.belt = Inventory.SavedLoadout.SaveItems(player.inventory.containerBelt);
				this.wear = Inventory.SavedLoadout.SaveItems(player.inventory.containerWear);
				this.main = Inventory.SavedLoadout.SaveItems(player.inventory.containerMain);
				global::Item backpackWithInventory = player.inventory.GetBackpackWithInventory();
				if (backpackWithInventory != null)
				{
					this.backpack = Inventory.SavedLoadout.SaveItems(backpackWithInventory.contents);
				}
				this.heldItemIndex = Inventory.GetSlotIndex(player);
			}

			// Token: 0x06008BE0 RID: 35808 RVA: 0x0031FC70 File Offset: 0x0031DE70
			public SavedLoadout(global::PlayerInventoryProperties properties)
			{
				this.belt = Inventory.SavedLoadout.SaveItems(properties.belt);
				this.wear = Inventory.SavedLoadout.SaveItems(properties.wear);
				this.main = Inventory.SavedLoadout.SaveItems(properties.main);
				this.heldItemIndex = 0;
			}

			// Token: 0x06008BE1 RID: 35809 RVA: 0x0031FCC0 File Offset: 0x0031DEC0
			private static Inventory.SavedLoadout.SavedItem[] SaveItems(global::ItemContainer itemContainer)
			{
				List<Inventory.SavedLoadout.SavedItem> list = new List<Inventory.SavedLoadout.SavedItem>();
				for (int i = 0; i < itemContainer.capacity; i++)
				{
					global::Item slot = itemContainer.GetSlot(i);
					if (slot != null)
					{
						Inventory.SavedLoadout.SavedItem item = new Inventory.SavedLoadout.SavedItem
						{
							id = slot.info.itemid,
							amount = slot.amount,
							skin = slot.skin,
							blueprintTarget = slot.blueprintTarget
						};
						if (slot.contents != null && slot.contents.itemList != null)
						{
							List<int> list2 = new List<int>();
							foreach (global::Item item2 in slot.contents.itemList)
							{
								list2.Add(item2.info.itemid);
							}
							item.containedItems = list2.ToArray();
						}
						list.Add(item);
					}
				}
				return list.ToArray();
			}

			// Token: 0x06008BE2 RID: 35810 RVA: 0x0031FDCC File Offset: 0x0031DFCC
			private static Inventory.SavedLoadout.SavedItem[] SaveItems(List<global::PlayerInventoryProperties.ItemAmountSkinned> items)
			{
				List<Inventory.SavedLoadout.SavedItem> list = new List<Inventory.SavedLoadout.SavedItem>();
				foreach (global::PlayerInventoryProperties.ItemAmountSkinned itemAmountSkinned in items)
				{
					Inventory.SavedLoadout.SavedItem savedItem = new Inventory.SavedLoadout.SavedItem
					{
						id = itemAmountSkinned.itemid,
						amount = (int)itemAmountSkinned.amount,
						skin = itemAmountSkinned.skinOverride
					};
					if (itemAmountSkinned.blueprint)
					{
						savedItem.blueprintTarget = savedItem.id;
						savedItem.id = global::ItemManager.blueprintBaseDef.itemid;
					}
					list.Add(savedItem);
				}
				return list.ToArray();
			}

			// Token: 0x06008BE3 RID: 35811 RVA: 0x0031FE80 File Offset: 0x0031E080
			public void LoadItemsOnTo(global::BasePlayer player)
			{
				Inventory.SavedLoadout.<>c__DisplayClass11_0 CS$<>8__locals1;
				CS$<>8__locals1.player = player;
				CS$<>8__locals1.<>4__this = this;
				CS$<>8__locals1.player.inventory.containerMain.Clear();
				CS$<>8__locals1.player.inventory.containerBelt.Clear();
				CS$<>8__locals1.player.inventory.containerWear.Clear();
				global::ItemManager.DoRemoves(false);
				this.<LoadItemsOnTo>g__LoadItems|11_0(this.belt, CS$<>8__locals1.player.inventory.containerBelt, ref CS$<>8__locals1);
				this.<LoadItemsOnTo>g__LoadItems|11_0(this.wear, CS$<>8__locals1.player.inventory.containerWear, ref CS$<>8__locals1);
				this.<LoadItemsOnTo>g__LoadItems|11_0(this.main, CS$<>8__locals1.player.inventory.containerMain, ref CS$<>8__locals1);
				if (this.backpack != null && this.backpack.Length != 0)
				{
					global::Item backpackWithInventory = CS$<>8__locals1.player.inventory.GetBackpackWithInventory();
					if (backpackWithInventory != null)
					{
						backpackWithInventory.contents.Clear();
						this.<LoadItemsOnTo>g__LoadItems|11_0(this.backpack, backpackWithInventory.contents, ref CS$<>8__locals1);
					}
				}
				Inventory.EquipItemInSlot(CS$<>8__locals1.player, this.heldItemIndex);
				CS$<>8__locals1.player.inventory.SendSnapshot();
			}

			// Token: 0x06008BE4 RID: 35812 RVA: 0x0031FFA4 File Offset: 0x0031E1A4
			private global::Item LoadItem(Inventory.SavedLoadout.SavedItem item)
			{
				global::Item item2 = global::ItemManager.CreateByItemID(item.id, item.amount, item.skin);
				if (item.blueprintTarget != 0)
				{
					item2.blueprintTarget = item.blueprintTarget;
				}
				if (item.containedItems != null && item.containedItems.Length != 0)
				{
					foreach (int itemID in item.containedItems)
					{
						item2.contents.AddItem(global::ItemManager.FindItemDefinition(itemID), 1, 0UL, global::ItemContainer.LimitStack.Existing);
					}
				}
				return item2;
			}

			// Token: 0x06008BE5 RID: 35813 RVA: 0x00320020 File Offset: 0x0031E220
			[CompilerGenerated]
			private void <LoadItemsOnTo>g__LoadItems|11_0(Inventory.SavedLoadout.SavedItem[] items, global::ItemContainer container, ref Inventory.SavedLoadout.<>c__DisplayClass11_0 A_3)
			{
				foreach (Inventory.SavedLoadout.SavedItem item in items)
				{
					A_3.player.inventory.GiveItem(this.LoadItem(item), container, global::GiveItemOptions.None);
				}
			}

			// Token: 0x04008609 RID: 34313
			public Inventory.SavedLoadout.SavedItem[] belt;

			// Token: 0x0400860A RID: 34314
			public Inventory.SavedLoadout.SavedItem[] wear;

			// Token: 0x0400860B RID: 34315
			public Inventory.SavedLoadout.SavedItem[] main;

			// Token: 0x0400860C RID: 34316
			public Inventory.SavedLoadout.SavedItem[] backpack;

			// Token: 0x0400860D RID: 34317
			public int heldItemIndex;

			// Token: 0x0200178C RID: 6028
			public struct SavedItem
			{
				// Token: 0x0400860E RID: 34318
				public int id;

				// Token: 0x0400860F RID: 34319
				public int amount;

				// Token: 0x04008610 RID: 34320
				public ulong skin;

				// Token: 0x04008611 RID: 34321
				public int[] containedItems;

				// Token: 0x04008612 RID: 34322
				public int blueprintTarget;
			}
		}
	}
}
