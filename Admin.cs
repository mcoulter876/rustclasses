using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Facepunch;
using Facepunch.Extend;
using Facepunch.Math;
using Network;
using Newtonsoft.Json;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Scripting;

namespace ConVar
{
	// Token: 0x0200171D RID: 5917
	[ConsoleSystem.Factory("global")]
	public class Admin : ConsoleSystem
	{
		// Token: 0x060088CB RID: 35019 RVA: 0x0030ABA4 File Offset: 0x00308DA4
		[ServerVar(Help = "Print out currently connected clients")]
		public static void status(ConsoleSystem.Arg arg)
		{
			string @string = arg.GetString(0, "");
			if (@string == "--json")
			{
				@string = arg.GetString(1, "");
			}
			bool flag = arg.HasArg("--json", false);
			string str = string.Empty;
			if (!flag && @string.Length == 0)
			{
				str = str + "hostname: " + ConVar.Server.hostname + "\n";
				str = str + "version : " + 2621.ToString() + " secure (secure mode enabled, connected to Steam3)\n";
				str = str + "map     : " + ConVar.Server.level + "\n";
				str += string.Format("players : {0} ({1} max) ({2} queued) ({3} joining)\n\n", new object[]
				{
					global::BasePlayer.activePlayerList.Count<global::BasePlayer>(),
					ConVar.Server.maxplayers,
					SingletonComponent<global::ServerMgr>.Instance.connectionQueue.Queued,
					SingletonComponent<global::ServerMgr>.Instance.connectionQueue.Joining
				});
			}
			using (TextTable textTable = Pool.Get<TextTable>())
			{
				textTable.ShouldPadColumns = !flag;
				textTable.AddColumn("id");
				textTable.AddColumn("name");
				textTable.AddColumn("ping");
				textTable.AddColumn("connected");
				textTable.AddColumn("addr");
				textTable.AddColumn("owner");
				textTable.AddColumn("violation");
				textTable.AddColumn("kicks");
				textTable.AddColumn("entityId");
				foreach (global::BasePlayer basePlayer in global::BasePlayer.activePlayerList)
				{
					try
					{
						if (basePlayer.IsValid())
						{
							string userIDString = basePlayer.UserIDString;
							if (basePlayer.net.connection == null)
							{
								textTable.AddRow(new string[]
								{
									userIDString,
									"NO CONNECTION"
								});
							}
							else
							{
								string text = basePlayer.net.connection.ownerid.ToString();
								string text2 = basePlayer.displayName.QuoteSafe();
								string text3 = Net.sv.GetAveragePing(basePlayer.net.connection).ToString();
								string text4 = basePlayer.net.connection.ipaddress;
								string text5 = basePlayer.net.ID.Value.ToString();
								string text6 = basePlayer.violationLevel.ToString("0.0");
								string text7 = basePlayer.GetAntiHackKicks().ToString();
								if (!arg.IsAdmin && !arg.IsRcon)
								{
									text4 = "xx.xxx.xx.xxx";
								}
								string text8 = basePlayer.net.connection.GetSecondsConnected().ToString() + "s";
								if (@string.Length <= 0 || text2.Contains(@string, CompareOptions.IgnoreCase) || userIDString.Contains(@string) || text.Contains(@string) || text4.Contains(@string))
								{
									textTable.AddRow(new string[]
									{
										userIDString,
										text2,
										text3,
										text8,
										text4,
										(text == userIDString) ? string.Empty : text,
										text6,
										text7,
										text5
									});
								}
							}
						}
					}
					catch (Exception ex)
					{
						textTable.AddRow(new string[]
						{
							basePlayer.UserIDString,
							ex.Message.QuoteSafe()
						});
					}
				}
				if (flag)
				{
					arg.ReplyWith(textTable.ToJson(true));
				}
				else
				{
					arg.ReplyWith(str + textTable.ToString());
				}
			}
		}

		// Token: 0x060088CC RID: 35020 RVA: 0x0030AF94 File Offset: 0x00309194
		[ServerVar(Help = "Print out stats of currently connected clients")]
		public static void stats(ConsoleSystem.Arg arg)
		{
			bool flag = arg.HasArg("--json", false);
			using (TextTable textTable = Pool.Get<TextTable>())
			{
				textTable.ShouldPadColumns = !flag;
				textTable.AddColumn("id");
				textTable.AddColumn("name");
				textTable.AddColumn("time");
				textTable.AddColumn("kills");
				textTable.AddColumn("deaths");
				textTable.AddColumn("suicides");
				textTable.AddColumn("player");
				textTable.AddColumn("building");
				textTable.AddColumn("entity");
				ulong @uint = arg.GetUInt64(0, 0UL);
				if (@uint == 0UL)
				{
					string @string = arg.GetString(0, "");
					using (ListHashSet<global::BasePlayer>.Enumerator enumerator = global::BasePlayer.activePlayerList.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							global::BasePlayer basePlayer = enumerator.Current;
							try
							{
								if (basePlayer.IsValid())
								{
									string text = basePlayer.displayName.QuoteSafe();
									if (@string.Length <= 0 || text.Contains(@string, CompareOptions.IgnoreCase))
									{
										Admin.<stats>g__addRow|2_0(basePlayer.userID, text, textTable);
									}
								}
							}
							catch (Exception ex)
							{
								textTable.AddRow(new string[]
								{
									basePlayer.UserIDString,
									ex.Message.QuoteSafe()
								});
							}
						}
						goto IL_16A;
					}
				}
				string name = "N/A";
				global::BasePlayer basePlayer2 = global::BasePlayer.FindByID(@uint);
				if (basePlayer2)
				{
					name = basePlayer2.displayName.QuoteSafe();
				}
				Admin.<stats>g__addRow|2_0(@uint, name, textTable);
				IL_16A:
				arg.ReplyWith(flag ? textTable.ToJson(true) : textTable.ToString());
			}
		}

		// Token: 0x060088CD RID: 35021 RVA: 0x0030B17C File Offset: 0x0030937C
		[ServerVar(Help = "upgrade_radius 'grade' 'radius'")]
		public static void upgrade_radius(ConsoleSystem.Arg arg)
		{
			if (!arg.HasArgs(2))
			{
				arg.ReplyWith("Format is 'upgrade_radius {grade} {radius}'");
				return;
			}
			Admin.SkinRadiusInternal(arg, true);
		}

		// Token: 0x060088CE RID: 35022 RVA: 0x0030B19C File Offset: 0x0030939C
		[ServerVar(Help = "<grade>")]
		public static void upgrade_looking(ConsoleSystem.Arg arg)
		{
			if (!arg.HasArgs(1))
			{
				arg.ReplyWith("Format is 'upgrade_looking {grade}'");
				return;
			}
			Admin.SkinRaycastInternal(arg, true);
		}

		// Token: 0x060088CF RID: 35023 RVA: 0x0030B1BC File Offset: 0x003093BC
		[ServerVar(Help = "skin_radius 'skin' 'radius'")]
		public static void skin_radius(ConsoleSystem.Arg arg)
		{
			if (!arg.HasArgs(2))
			{
				arg.ReplyWith("Format is 'skin_radius {skin} {radius}'");
				return;
			}
			Admin.SkinRadiusInternal(arg, false);
		}

		// Token: 0x060088D0 RID: 35024 RVA: 0x0030B1DC File Offset: 0x003093DC
		[ServerVar(Help = "<skin>")]
		public static void skin_looking(ConsoleSystem.Arg arg)
		{
			if (!arg.HasArgs(1))
			{
				arg.ReplyWith("Format is 'skin_looking <skin>'");
				return;
			}
			Admin.SkinRaycastInternal(arg, false);
		}

		// Token: 0x060088D1 RID: 35025 RVA: 0x0030B1FC File Offset: 0x003093FC
		[ServerVar(Help = "<name/id> <radius> | Use print_wallpaper_skins for a list | 0 -> default, -1 -> random")]
		public static void add_wallpaper_radius(ConsoleSystem.Arg arg)
		{
			if (!arg.HasArgs(2))
			{
				arg.ReplyWith("Format is 'add_wallpaper_radius {skin} {radius}' | Use print_wallpaper_skins for a list | 0 -> default, -1 -> random");
				return;
			}
			Admin.wallpaper_radius_internal(arg, true);
		}

		// Token: 0x060088D2 RID: 35026 RVA: 0x0030B21C File Offset: 0x0030941C
		[ServerVar(Help = "<name/id> <radius> | Use print_wallpaper_skins for a list | 0 -> default, -1 -> random")]
		public static void change_wallpaper_radius(ConsoleSystem.Arg arg)
		{
			if (!arg.HasArgs(2))
			{
				arg.ReplyWith("Format is 'change_wallpaper_radius {skin} {radius}' | Use print_wallpaper_skins for a list | 0 -> default, -1 -> random");
				return;
			}
			Admin.wallpaper_radius_internal(arg, false);
		}

		// Token: 0x060088D3 RID: 35027 RVA: 0x0030B23C File Offset: 0x0030943C
		[ServerVar(Help = "clear_wallpaper_radius <radius>")]
		public static void clear_wallpaper_radius(ConsoleSystem.Arg arg)
		{
			if (!arg.HasArgs(1))
			{
				arg.ReplyWith("Format is 'clear_wallpaper_radius {radius}'");
				return;
			}
			Admin.RunInRadius<global::BuildingBlock>(arg.GetFloat(0, 0f), arg.Player(), delegate(global::BuildingBlock block)
			{
				if (block.HasWallpaper())
				{
					block.RemoveWallpaper(0);
					block.RemoveWallpaper(1);
				}
			}, null, 2097152);
		}

		// Token: 0x060088D4 RID: 35028 RVA: 0x0030B29C File Offset: 0x0030949C
		public static global::BuildingGrade FindBuildingSkin(string name, out string error)
		{
			error = null;
			IEnumerable<global::BuildingGrade> source = from x in global::PrefabAttribute.server.FindAll<global::ConstructionGrade>(2194854973U)
			select x.gradeBase;
			uint num = <PrivateImplementationDetails>.ComputeStringHash(name);
			global::BuildingGrade buildingGrade;
			if (num > 1553450707U)
			{
				if (num <= 2939597809U)
				{
					if (num <= 2377118072U)
					{
						if (num != 2226448744U)
						{
							if (num != 2231973519U)
							{
								if (num != 2377118072U)
								{
									goto IL_64A;
								}
								if (!(name == "container"))
								{
									goto IL_64A;
								}
								goto IL_526;
							}
							else if (!(name == "brutalist"))
							{
								goto IL_64A;
							}
						}
						else
						{
							if (!(name == "wood"))
							{
								goto IL_64A;
							}
							goto IL_44F;
						}
					}
					else if (num <= 2697986656U)
					{
						if (num != 2630706691U)
						{
							if (num != 2697986656U)
							{
								goto IL_64A;
							}
							if (!(name == "armoured"))
							{
								goto IL_64A;
							}
							goto IL_4D0;
						}
						else
						{
							if (!(name == "sheetmetal"))
							{
								goto IL_64A;
							}
							goto IL_4A5;
						}
					}
					else if (num != 2709983224U)
					{
						if (num != 2939597809U)
						{
							goto IL_64A;
						}
						if (!(name == "brutal"))
						{
							goto IL_64A;
						}
					}
					else
					{
						if (!(name == "twig"))
						{
							goto IL_64A;
						}
						goto IL_424;
					}
					buildingGrade = source.FirstOrDefault((global::BuildingGrade x) => x.name == "brutalist");
					goto IL_653;
				}
				if (num <= 3266114112U)
				{
					if (num != 3051889091U)
					{
						if (num != 3167593822U)
						{
							if (num != 3266114112U)
							{
								goto IL_64A;
							}
							if (!(name == "frontier"))
							{
								goto IL_64A;
							}
						}
						else if (!(name == "legacy"))
						{
							goto IL_64A;
						}
						buildingGrade = source.FirstOrDefault((global::BuildingGrade x) => x.name == "frontier");
						goto IL_653;
					}
					if (!(name == "shipping"))
					{
						goto IL_64A;
					}
				}
				else if (num <= 3612782300U)
				{
					if (num != 3357104378U)
					{
						if (num != 3612782300U)
						{
							goto IL_64A;
						}
						if (!(name == "metal"))
						{
							goto IL_64A;
						}
						goto IL_4A5;
					}
					else
					{
						if (!(name == "stone"))
						{
							goto IL_64A;
						}
						goto IL_47A;
					}
				}
				else if (num != 4042198052U)
				{
					if (num != 4174649966U)
					{
						goto IL_64A;
					}
					if (!(name == "shippingcontainer"))
					{
						goto IL_64A;
					}
				}
				else
				{
					if (!(name == "jungle"))
					{
						goto IL_64A;
					}
					goto IL_5A7;
				}
				IL_526:
				buildingGrade = source.FirstOrDefault((global::BuildingGrade x) => x.name == "shipping_container");
				goto IL_653;
			}
			if (num > 822911587U)
			{
				if (num <= 894689925U)
				{
					if (num != 873244444U)
					{
						if (num != 890022063U)
						{
							if (num != 894689925U)
							{
								goto IL_64A;
							}
							if (!(name == "space"))
							{
								goto IL_64A;
							}
						}
						else
						{
							if (!(name == "0"))
							{
								goto IL_64A;
							}
							goto IL_424;
						}
					}
					else
					{
						if (!(name == "1"))
						{
							goto IL_64A;
						}
						goto IL_44F;
					}
				}
				else if (num <= 923577301U)
				{
					if (num != 906799682U)
					{
						if (num != 923577301U)
						{
							goto IL_64A;
						}
						if (!(name == "2"))
						{
							goto IL_64A;
						}
						goto IL_47A;
					}
					else
					{
						if (!(name == "3"))
						{
							goto IL_64A;
						}
						goto IL_4A5;
					}
				}
				else if (num != 1388707653U)
				{
					if (num != 1553450707U)
					{
						goto IL_64A;
					}
					if (!(name == "spacestation"))
					{
						goto IL_64A;
					}
				}
				else
				{
					if (!(name == "armored"))
					{
						goto IL_64A;
					}
					goto IL_4D0;
				}
				buildingGrade = source.FirstOrDefault((global::BuildingGrade x) => x.name == "space_station");
				goto IL_653;
			}
			if (num <= 215566298U)
			{
				if (num != 126679824U)
				{
					if (num != 194419885U)
					{
						if (num != 215566298U)
						{
							goto IL_64A;
						}
						if (!(name == "brick"))
						{
							goto IL_64A;
						}
						buildingGrade = source.FirstOrDefault((global::BuildingGrade x) => x.name == "brick");
						goto IL_653;
					}
					else
					{
						if (!(name == "hqm"))
						{
							goto IL_64A;
						}
						goto IL_4D0;
					}
				}
				else
				{
					if (!(name == "adobe"))
					{
						goto IL_64A;
					}
					buildingGrade = source.FirstOrDefault((global::BuildingGrade x) => x.name == "adobe");
					goto IL_653;
				}
			}
			else if (num != 360378830U)
			{
				if (num != 591178541U)
				{
					if (num != 822911587U)
					{
						goto IL_64A;
					}
					if (!(name == "4"))
					{
						goto IL_64A;
					}
					goto IL_4D0;
				}
				else
				{
					if (!(name == "gingerbread"))
					{
						goto IL_64A;
					}
					buildingGrade = source.FirstOrDefault((global::BuildingGrade x) => x.name == "gingerbread");
					goto IL_653;
				}
			}
			else
			{
				if (!(name == "jungleruin"))
				{
					goto IL_64A;
				}
				goto IL_5A7;
			}
			IL_424:
			buildingGrade = source.FirstOrDefault((global::BuildingGrade x) => x.name == "twigs");
			goto IL_653;
			IL_44F:
			buildingGrade = source.FirstOrDefault((global::BuildingGrade x) => x.name == "wood");
			goto IL_653;
			IL_47A:
			buildingGrade = source.FirstOrDefault((global::BuildingGrade x) => x.name == "stone");
			goto IL_653;
			IL_4A5:
			buildingGrade = source.FirstOrDefault((global::BuildingGrade x) => x.name == "metal");
			goto IL_653;
			IL_4D0:
			buildingGrade = source.FirstOrDefault((global::BuildingGrade x) => x.name == "toptier");
			goto IL_653;
			IL_5A7:
			buildingGrade = source.FirstOrDefault((global::BuildingGrade x) => x.name == "jungle");
			goto IL_653;
			IL_64A:
			error = "Valid skins are:\ntwig\nwood | frontier | gingerbread\nstone | adobe | brick | brutalist | jungle\nmetal | shipping\nhqm | space";
			return null;
			IL_653:
			if (buildingGrade == null)
			{
				error = "Unable to find skin object for '" + name + "'";
			}
			return buildingGrade;
		}

		// Token: 0x060088D5 RID: 35029 RVA: 0x0030B918 File Offset: 0x00309B18
		private static IEnumerable<global::BuildingBlock> SearchRadius(Vector3 position, float radius)
		{
			List<global::BuildingBlock> list = new List<global::BuildingBlock>();
			global::Vis.Entities<global::BuildingBlock>(position, radius, list, 2097152, QueryTriggerInteraction.Collide);
			return list;
		}

		// Token: 0x060088D6 RID: 35030 RVA: 0x0030B93C File Offset: 0x00309B3C
		private static IEnumerable<global::BuildingBlock> SearchLookingAt(Vector3 position, Vector3 direction, float maxDistance)
		{
			global::BuildingBlock buildingBlock = global::GamePhysics.TraceRealmEntity(global::GamePhysics.Realm.Server, new Ray(position, direction), 0f, maxDistance, 10485760, QueryTriggerInteraction.Ignore, null) as global::BuildingBlock;
			if (buildingBlock == null)
			{
				return Array.Empty<global::BuildingBlock>();
			}
			global::BuildingManager.Building building = buildingBlock.GetBuilding();
			if (building == null)
			{
				return null;
			}
			return building.buildingBlocks;
		}

		// Token: 0x060088D7 RID: 35031 RVA: 0x0030B98C File Offset: 0x00309B8C
		private static void SkinRadiusInternal(ConsoleSystem.Arg arg, bool changeAnyGrade)
		{
			IEnumerable<global::BuildingBlock> blocks = Admin.SearchRadius(arg.Player().transform.position, arg.GetFloat(1, 0f));
			Admin.ApplySkinInternal(arg, changeAnyGrade, blocks);
		}

		// Token: 0x060088D8 RID: 35032 RVA: 0x0030B9C4 File Offset: 0x00309BC4
		private static void SkinRaycastInternal(ConsoleSystem.Arg arg, bool changeAnyGrade)
		{
			global::BasePlayer basePlayer = arg.Player();
			IEnumerable<global::BuildingBlock> blocks = Admin.SearchLookingAt(basePlayer.eyes.position, basePlayer.eyes.BodyForward(), 100f);
			Admin.ApplySkinInternal(arg, changeAnyGrade, blocks);
		}

		// Token: 0x060088D9 RID: 35033 RVA: 0x0030BA04 File Offset: 0x00309C04
		private static void ApplySkinInternal(ConsoleSystem.Arg arg, bool changeAnyGrade, IEnumerable<global::BuildingBlock> blocks)
		{
			if (arg.Player() == null)
			{
				arg.ReplyWith("This must be called from the client");
				return;
			}
			arg.GetFloat(1, 0f);
			string @string = arg.GetString(0, "");
			string strValue;
			global::BuildingGrade buildingGrade = Admin.FindBuildingSkin(@string, out strValue);
			if (buildingGrade == null)
			{
				arg.ReplyWith(strValue);
				return;
			}
			if (!buildingGrade.enabledInStandalone)
			{
				arg.ReplyWith("Skin " + @string + " is not enabled in standalone yet");
				return;
			}
			if (blocks == null || blocks.Count<global::BuildingBlock>() == 0)
			{
				arg.ReplyWith("No building blocks found");
				return;
			}
			foreach (global::BuildingBlock buildingBlock in blocks)
			{
				if (buildingBlock.grade == buildingGrade.type || changeAnyGrade)
				{
					buildingBlock.ChangeGradeAndSkin(buildingGrade.type, buildingGrade.skin, false, true);
				}
			}
		}

		// Token: 0x060088DA RID: 35034 RVA: 0x0030BAF4 File Offset: 0x00309CF4
		private static void wallpaper_radius_internal(ConsoleSystem.Arg arg, bool addIfMissing)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null)
			{
				arg.ReplyWith("This must be called from the client");
				return;
			}
			float @float = arg.GetFloat(1, 0f);
			string @string = arg.GetString(0, "");
			int skinIdParsed = -1;
			if (!int.TryParse(@string, out skinIdParsed))
			{
				skinIdParsed = -1;
			}
			bool flag = false;
			string foundSkinName = "";
			foreach (global::ItemSkinDirectory.Skin skin in global::WallpaperSettings.WallpaperItemDef.skins.Concat(global::WallpaperSettings.FlooringItemDef.skins).Concat(global::WallpaperSettings.CeilingItemDef.skins))
			{
				if (skinIdParsed != -1 && skin.id == skinIdParsed)
				{
					flag = true;
					foundSkinName = skin.invItem.displayName.english.Trim();
					break;
				}
				if (skinIdParsed == -1 && (skin.invItem.displayName.english.Contains(@string, StringComparison.InvariantCultureIgnoreCase) || skin.invItem.name.Contains(@string, StringComparison.InvariantCultureIgnoreCase)))
				{
					flag = true;
					foundSkinName = skin.invItem.displayName.english.Trim();
					skinIdParsed = skin.id;
					break;
				}
			}
			if (skinIdParsed == 0)
			{
				flag = true;
			}
			if (!flag && skinIdParsed != -1)
			{
				arg.ReplyWith("Invalid skin");
				return;
			}
			Func<global::ItemSkinDirectory.Skin, bool> <>9__1;
			Admin.RunInRadius<global::BuildingBlock>(@float, basePlayer, delegate(global::BuildingBlock block)
			{
				bool flag2 = block.HasWallpaper();
				bool flag3 = flag2;
				if (addIfMissing && !flag2)
				{
					flag3 = global::WallpaperPlanner.Settings.CanUseWallpaper(block);
				}
				if (block.HasWallpaper() || flag3)
				{
					if (skinIdParsed == -1)
					{
						arg.ReplyWith("Applying random wallpaper");
						for (int i = 0; i < 2; i++)
						{
							global::ItemDefinition wallpaperItem = global::WallpaperPlanner.Settings.GetWallpaperItem(block, i);
							if (wallpaperItem != null)
							{
								int id = wallpaperItem.skins.GetRandom<global::ItemSkinDirectory.Skin>().id;
								block.SetWallpaper((ulong)((long)id), i, 0f);
							}
						}
					}
					else if (skinIdParsed == 0)
					{
						arg.ReplyWith("Applying default wallpaper");
						block.SetWallpaper(0UL, 0, 0f);
						block.SetWallpaper(0UL, 1, 0f);
					}
					else
					{
						arg.ReplyWith("Applying '" + foundSkinName + "' wallpaper to compatible blocks");
						for (int j = 0; j < 2; j++)
						{
							global::ItemDefinition wallpaperItem2 = global::WallpaperPlanner.Settings.GetWallpaperItem(block, j);
							if (wallpaperItem2 != null)
							{
								IEnumerable<global::ItemSkinDirectory.Skin> skins = wallpaperItem2.skins;
								Func<global::ItemSkinDirectory.Skin, bool> predicate;
								if ((predicate = <>9__1) == null)
								{
									predicate = (<>9__1 = ((global::ItemSkinDirectory.Skin x) => x.id == skinIdParsed));
								}
								if (skins.Any(predicate))
								{
									block.SetWallpaper((ulong)((long)skinIdParsed), j, 0f);
								}
							}
						}
					}
					block.CheckWallpaper();
				}
			}, null, 2097152);
		}

		// Token: 0x060088DB RID: 35035 RVA: 0x0030BCD8 File Offset: 0x00309ED8
		[ServerVar(Help = "Lists all wallpaper skins")]
		public static void print_wallpaper_skins(ConsoleSystem.Arg arg)
		{
			using (TextTable textTable = Pool.Get<TextTable>())
			{
				textTable.AddColumns(new string[]
				{
					"Id",
					"Type",
					"Name"
				});
				foreach (global::ItemSkinDirectory.Skin skin in global::WallpaperSettings.WallpaperItemDef.skins)
				{
					TextTable textTable2 = textTable;
					string[] array = new string[3];
					int num = 0;
					int id = skin.id;
					array[num] = id.ToString();
					array[1] = "Wall";
					array[2] = skin.invItem.displayName.english.Trim();
					textTable2.AddRow(array);
				}
				foreach (global::ItemSkinDirectory.Skin skin2 in global::WallpaperSettings.FlooringItemDef.skins)
				{
					TextTable textTable3 = textTable;
					string[] array2 = new string[3];
					int num2 = 0;
					int id = skin2.id;
					array2[num2] = id.ToString();
					array2[1] = "Floor";
					array2[2] = skin2.invItem.displayName.english.Trim();
					textTable3.AddRow(array2);
				}
				foreach (global::ItemSkinDirectory.Skin skin3 in global::WallpaperSettings.CeilingItemDef.skins)
				{
					TextTable textTable4 = textTable;
					string[] array3 = new string[3];
					int num3 = 0;
					int id = skin3.id;
					array3[num3] = id.ToString();
					array3[1] = "Ceiling";
					array3[2] = skin3.invItem.displayName.english.Trim();
					textTable4.AddRow(array3);
				}
				arg.ReplyWith(textTable.ToString());
			}
		}

		// Token: 0x060088DC RID: 35036 RVA: 0x0030BE68 File Offset: 0x0030A068
		[ServerVar(Help = "<gene string> - Applies the given genes (e.g. \"YYYGGG\") to the clone/seed in your hands")]
		public static void applygenes(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null)
			{
				arg.ReplyWith("Must be called from a player");
				return;
			}
			global::Item activeItem = basePlayer.GetActiveItem();
			global::ItemModDeployable itemModDeployable;
			if (activeItem == null || !activeItem.info.TryGetComponent<global::ItemModDeployable>(out itemModDeployable) || itemModDeployable.entityPrefab.Get().GetComponent<global::GrowableEntity>() == null)
			{
				arg.ReplyWith("Not holding a growable item");
				return;
			}
			string text = arg.GetString(0, "YYYGGG").ToUpper();
			if (text.Length == 6)
			{
				if (!text.Any((char x) => !"XGHWY".Contains(x)))
				{
					if (activeItem.instanceData == null)
					{
						activeItem.instanceData = new ProtoBuf.Item.InstanceData
						{
							ShouldPool = false,
							dataInt = global::GrowableGeneEncoding.EncodeGeneStringToInt(text)
						};
					}
					else
					{
						activeItem.instanceData.dataInt = global::GrowableGeneEncoding.EncodeGeneStringToInt(text);
					}
					activeItem.MarkDirty();
					arg.ReplyWith("Applied genes to the held item");
					return;
				}
			}
			arg.ReplyWith("Invalid gene string");
		}

		// Token: 0x060088DD RID: 35037 RVA: 0x0030BF68 File Offset: 0x0030A168
		[ServerVar(Help = "Kills all bee swarms")]
		public static void killbees(ConsoleSystem.Arg arg)
		{
			int num = 0;
			global::BeeSwarmMaster[] array = global::BaseEntity.Util.FindAll<global::BeeSwarmMaster>();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].AdminKill();
				num++;
			}
			global::BeeSwarmAI[] array2 = global::BaseEntity.Util.FindAll<global::BeeSwarmAI>();
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].AdminKill();
				num++;
			}
			arg.ReplyWith(string.Format("Killed {0} bee swarms", num));
		}

		// Token: 0x060088DE RID: 35038 RVA: 0x0030BFD0 File Offset: 0x0030A1D0
		[ServerVar]
		public static void killplayer(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.GetPlayerOrSleeper(0);
			if (!basePlayer)
			{
				basePlayer = global::BasePlayer.FindBotClosestMatch(arg.GetString(0, ""));
			}
			if (!basePlayer)
			{
				arg.ReplyWith("Player not found");
				return;
			}
			basePlayer.Hurt(1000f, Rust.DamageType.Suicide, basePlayer, false);
		}

		// Token: 0x060088DF RID: 35039 RVA: 0x0030C024 File Offset: 0x0030A224
		[ServerVar]
		public static void killallplayers(ConsoleSystem.Arg arg)
		{
			global::BasePlayer[] array = global::BaseEntity.Util.FindAll<global::BasePlayer>();
			int num = 0;
			foreach (global::BasePlayer basePlayer in array)
			{
				if (!basePlayer.IsNpc)
				{
					basePlayer.Hurt(1000f, Rust.DamageType.Suicide, basePlayer, false);
					num++;
				}
			}
			arg.ReplyWith(string.Format("Killed {0} players", num));
		}

		// Token: 0x060088E0 RID: 35040 RVA: 0x0030C07C File Offset: 0x0030A27C
		[ServerVar]
		public static void injureplayer(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.GetPlayerOrSleeper(0);
			if (!basePlayer)
			{
				basePlayer = global::BasePlayer.FindBotClosestMatch(arg.GetString(0, ""));
			}
			if (!basePlayer)
			{
				arg.ReplyWith("Player not found");
				return;
			}
			Global.InjurePlayer(basePlayer);
		}

		// Token: 0x060088E1 RID: 35041 RVA: 0x0030C0C8 File Offset: 0x0030A2C8
		[ServerVar]
		public static void recoverplayer(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.GetPlayerOrSleeper(0);
			if (!basePlayer)
			{
				basePlayer = global::BasePlayer.FindBotClosestMatch(arg.GetString(0, ""));
			}
			if (!basePlayer)
			{
				arg.ReplyWith("Player not found");
				return;
			}
			Global.RecoverPlayer(basePlayer);
		}

		// Token: 0x060088E2 RID: 35042 RVA: 0x0030C114 File Offset: 0x0030A314
		[ServerVar]
		public static void kick(ConsoleSystem.Arg arg)
		{
			global::BasePlayer player = arg.GetPlayer(0);
			if (!player || player.net == null || player.net.connection == null)
			{
				arg.ReplyWith("Player not found");
				return;
			}
			string @string = arg.GetString(1, "no reason given");
			arg.ReplyWith("Kicked: " + player.displayName);
			Chat.Broadcast(string.Concat(new string[]
			{
				"Kicking ",
				player.displayName,
				" (",
				@string,
				")"
			}), "SERVER", "#eee", 0UL);
			player.Kick("Kicked: " + arg.GetString(1, "No Reason Given"), false);
		}

		// Token: 0x060088E3 RID: 35043 RVA: 0x0030C1D4 File Offset: 0x0030A3D4
		[ServerVar]
		public static void skick(ConsoleSystem.Arg arg)
		{
			global::BasePlayer player = arg.GetPlayer(0);
			if (!player || player.net == null || player.net.connection == null)
			{
				arg.ReplyWith("Player not found");
				return;
			}
			string @string = arg.GetString(1, "no reason given");
			arg.ReplyWith("Kicked: " + player.displayName);
			Chat.Record(new Chat.ChatEntry
			{
				Channel = Chat.ChatChannel.Server,
				Message = string.Concat(new string[]
				{
					"(SILENT) Kicking ",
					player.displayName,
					" (",
					@string,
					")"
				}),
				UserId = "0",
				Username = "SERVER",
				Color = "#eee",
				Time = Epoch.Current
			});
			player.Kick("Kicked: " + arg.GetString(1, "No Reason Given"), false);
		}

		// Token: 0x060088E4 RID: 35044 RVA: 0x0030C2D0 File Offset: 0x0030A4D0
		[ServerVar]
		public static void kickall(ConsoleSystem.Arg arg)
		{
			global::BasePlayer[] array = global::BasePlayer.activePlayerList.ToArray<global::BasePlayer>();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Kick("Kicked: " + arg.GetString(0, "No Reason Given"), true);
			}
		}

		// Token: 0x060088E5 RID: 35045 RVA: 0x0030C318 File Offset: 0x0030A518
		[ServerVar(Help = "ban <player> <reason> [optional duration]")]
		public static void ban(ConsoleSystem.Arg arg)
		{
			global::BasePlayer player = arg.GetPlayer(0);
			if (!player || player.net == null || player.net.connection == null)
			{
				arg.ReplyWith("Player not found");
				return;
			}
			global::ServerUsers.User user = global::ServerUsers.Get(player.userID);
			if (user != null && user.group == global::ServerUsers.UserGroup.Banned)
			{
				arg.ReplyWith(string.Format("User {0} is already banned", player.userID.Get()));
				return;
			}
			string @string = arg.GetString(1, "No Reason Given");
			long expiry;
			string text;
			if (!Admin.TryGetBanExpiry(arg, 2, out expiry, out text))
			{
				return;
			}
			global::ServerUsers.Set(player.userID, global::ServerUsers.UserGroup.Banned, player.displayName, @string, expiry);
			string text2 = "";
			if (player.IsConnected && player.net.connection.ownerid != 0UL && player.net.connection.ownerid != player.net.connection.userid)
			{
				text2 += string.Format(" and also banned ownerid {0}", player.net.connection.ownerid);
				global::ServerUsers.Set(player.net.connection.ownerid, global::ServerUsers.UserGroup.Banned, player.displayName, arg.GetString(1, string.Format("Family share owner of {0}", player.net.connection.userid)), -1L);
			}
			global::ServerUsers.Save();
			arg.ReplyWith(string.Format("Kickbanned User{0}: {1} - {2}{3}", new object[]
			{
				text,
				player.userID.Get(),
				player.displayName,
				text2
			}));
			Chat.Broadcast(string.Concat(new string[]
			{
				"Kickbanning ",
				player.displayName,
				text,
				" (",
				@string,
				")"
			}), "SERVER", "#eee", 0UL);
			Net.sv.Kick(player.net.connection, "Banned" + text + ": " + @string, false);
		}

		// Token: 0x060088E6 RID: 35046 RVA: 0x0030C52C File Offset: 0x0030A72C
		[ServerVar]
		public static void moderatorid(ConsoleSystem.Arg arg)
		{
			ulong @uint = arg.GetUInt64(0, 0UL);
			string @string = arg.GetString(1, "unnamed");
			string string2 = arg.GetString(2, "no reason");
			if (@uint < 70000000000000000UL)
			{
				arg.ReplyWith("This doesn't appear to be a 64bit steamid: " + @uint.ToString());
				return;
			}
			global::ServerUsers.User user = global::ServerUsers.Get(@uint);
			if (user != null && user.group == global::ServerUsers.UserGroup.Moderator)
			{
				arg.ReplyWith("User " + @uint.ToString() + " is already a Moderator");
				return;
			}
			global::ServerUsers.Set(@uint, global::ServerUsers.UserGroup.Moderator, @string, string2, -1L);
			global::ServerUsers.Save();
			global::BasePlayer basePlayer = global::BasePlayer.FindByID(@uint);
			if (basePlayer != null)
			{
				basePlayer.SetPlayerFlag(global::BasePlayer.PlayerFlags.IsAdmin, true);
				basePlayer.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			}
			arg.ReplyWith("Added moderator " + @string + ", steamid " + @uint.ToString());
		}

		// Token: 0x060088E7 RID: 35047 RVA: 0x0030C604 File Offset: 0x0030A804
		[ServerVar]
		public static void ownerid(ConsoleSystem.Arg arg)
		{
			ulong @uint = arg.GetUInt64(0, 0UL);
			string @string = arg.GetString(1, "unnamed");
			string string2 = arg.GetString(2, "no reason");
			if (@uint < 70000000000000000UL)
			{
				arg.ReplyWith("This doesn't appear to be a 64bit steamid: " + @uint.ToString());
				return;
			}
			if (arg.Connection != null && arg.Connection.authLevel < 2U)
			{
				arg.ReplyWith("Moderators cannot run ownerid");
				return;
			}
			global::ServerUsers.User user = global::ServerUsers.Get(@uint);
			if (user != null && user.group == global::ServerUsers.UserGroup.Owner)
			{
				arg.ReplyWith("User " + @uint.ToString() + " is already an Owner");
				return;
			}
			global::ServerUsers.Set(@uint, global::ServerUsers.UserGroup.Owner, @string, string2, -1L);
			global::ServerUsers.Save();
			global::BasePlayer basePlayer = global::BasePlayer.FindByID(@uint);
			if (basePlayer != null)
			{
				basePlayer.SetPlayerFlag(global::BasePlayer.PlayerFlags.IsAdmin, true);
				basePlayer.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			}
			arg.ReplyWith("Added owner " + @string + ", steamid " + @uint.ToString());
		}

		// Token: 0x060088E8 RID: 35048 RVA: 0x0030C6FC File Offset: 0x0030A8FC
		[ServerVar]
		public static void removemoderator(ConsoleSystem.Arg arg)
		{
			ulong @uint = arg.GetUInt64(0, 0UL);
			if (@uint < 70000000000000000UL)
			{
				arg.ReplyWith("This doesn't appear to be a 64bit steamid: " + @uint.ToString());
				return;
			}
			global::ServerUsers.User user = global::ServerUsers.Get(@uint);
			if (user == null || user.group != global::ServerUsers.UserGroup.Moderator)
			{
				arg.ReplyWith("User " + @uint.ToString() + " isn't a moderator");
				return;
			}
			global::ServerUsers.Remove(@uint);
			global::ServerUsers.Save();
			global::BasePlayer basePlayer = global::BasePlayer.FindByID(@uint);
			if (basePlayer != null)
			{
				basePlayer.SetPlayerFlag(global::BasePlayer.PlayerFlags.IsAdmin, false);
				basePlayer.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			}
			arg.ReplyWith("Removed Moderator: " + @uint.ToString());
		}

		// Token: 0x060088E9 RID: 35049 RVA: 0x0030C7A8 File Offset: 0x0030A9A8
		[ServerVar]
		public static void removeowner(ConsoleSystem.Arg arg)
		{
			ulong @uint = arg.GetUInt64(0, 0UL);
			if (@uint < 70000000000000000UL)
			{
				arg.ReplyWith("This doesn't appear to be a 64bit steamid: " + @uint.ToString());
				return;
			}
			global::ServerUsers.User user = global::ServerUsers.Get(@uint);
			if (user == null || user.group != global::ServerUsers.UserGroup.Owner)
			{
				arg.ReplyWith("User " + @uint.ToString() + " isn't an owner");
				return;
			}
			global::ServerUsers.Remove(@uint);
			global::ServerUsers.Save();
			global::BasePlayer basePlayer = global::BasePlayer.FindByID(@uint);
			if (basePlayer != null)
			{
				basePlayer.SetPlayerFlag(global::BasePlayer.PlayerFlags.IsAdmin, false);
				basePlayer.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			}
			arg.ReplyWith("Removed Owner: " + @uint.ToString());
		}

		// Token: 0x060088EA RID: 35050 RVA: 0x0030C854 File Offset: 0x0030AA54
		[ServerVar(Help = "banid <steamid> <username> <reason> [optional duration]")]
		public static void banid(ConsoleSystem.Arg arg)
		{
			ulong @uint = arg.GetUInt64(0, 0UL);
			string text = arg.GetString(1, "unnamed");
			string @string = arg.GetString(2, "no reason");
			if (@uint < 70000000000000000UL)
			{
				arg.ReplyWith("This doesn't appear to be a 64bit steamid: " + @uint.ToString());
				return;
			}
			global::ServerUsers.User user = global::ServerUsers.Get(@uint);
			if (user != null && user.group == global::ServerUsers.UserGroup.Banned)
			{
				arg.ReplyWith("User " + @uint.ToString() + " is already banned");
				return;
			}
			long expiry;
			string text2;
			if (!Admin.TryGetBanExpiry(arg, 3, out expiry, out text2))
			{
				return;
			}
			string text3 = "";
			global::BasePlayer basePlayer = global::BasePlayer.FindByID(@uint);
			if (basePlayer != null && basePlayer.IsConnected)
			{
				text = basePlayer.displayName;
				if (basePlayer.IsConnected && basePlayer.net.connection.ownerid != 0UL && basePlayer.net.connection.ownerid != basePlayer.net.connection.userid)
				{
					text3 += string.Format(" and also banned ownerid {0}", basePlayer.net.connection.ownerid);
					global::ServerUsers.Set(basePlayer.net.connection.ownerid, global::ServerUsers.UserGroup.Banned, basePlayer.displayName, arg.GetString(1, string.Format("Family share owner of {0}", basePlayer.net.connection.userid)), expiry);
				}
				Chat.Broadcast(string.Concat(new string[]
				{
					"Kickbanning ",
					basePlayer.displayName,
					text2,
					" (",
					@string,
					")"
				}), "SERVER", "#eee", 0UL);
				Net.sv.Kick(basePlayer.net.connection, "Banned" + text2 + ": " + @string, false);
			}
			global::ServerUsers.Set(@uint, global::ServerUsers.UserGroup.Banned, text, @string, expiry);
			arg.ReplyWith(string.Format("Banned User{0}: {1} - \"{2}\" for \"{3}\"{4}", new object[]
			{
				text2,
				@uint,
				text,
				@string,
				text3
			}));
		}

		// Token: 0x060088EB RID: 35051 RVA: 0x0030CA7C File Offset: 0x0030AC7C
		private static bool TryGetBanExpiry(ConsoleSystem.Arg arg, int n, out long expiry, out string durationSuffix)
		{
			expiry = arg.GetTimestamp(n, -1L);
			durationSuffix = null;
			int num = Epoch.Current;
			if (expiry > 0L && expiry <= (long)num)
			{
				arg.ReplyWith("Expiry time is in the past");
				return false;
			}
			durationSuffix = ((expiry > 0L) ? (" for " + (expiry - (long)num).FormatSecondsLong()) : "");
			return true;
		}

		// Token: 0x060088EC RID: 35052 RVA: 0x0030CADC File Offset: 0x0030ACDC
		[ServerVar]
		public static void unban(ConsoleSystem.Arg arg)
		{
			ulong @uint = arg.GetUInt64(0, 0UL);
			if (@uint < 70000000000000000UL)
			{
				arg.ReplyWith(string.Format("This doesn't appear to be a 64bit steamid: {0}", @uint));
				return;
			}
			global::ServerUsers.User user = global::ServerUsers.Get(@uint);
			if (user == null || user.group != global::ServerUsers.UserGroup.Banned)
			{
				arg.ReplyWith(string.Format("User {0} isn't banned", @uint));
				return;
			}
			global::ServerUsers.Remove(@uint);
			arg.ReplyWith("Unbanned User: " + @uint.ToString());
		}

		// Token: 0x060088ED RID: 35053 RVA: 0x0030CB60 File Offset: 0x0030AD60
		[ServerVar]
		public static void skipqueue(ConsoleSystem.Arg arg)
		{
			ulong @uint = arg.GetUInt64(0, 0UL);
			if (@uint < 70000000000000000UL)
			{
				arg.ReplyWith("This doesn't appear to be a 64bit steamid: " + @uint.ToString());
				return;
			}
			SingletonComponent<global::ServerMgr>.Instance.connectionQueue.SkipQueue(@uint);
		}

		// Token: 0x060088EE RID: 35054 RVA: 0x0030CBAC File Offset: 0x0030ADAC
		[ServerVar(Help = "Adds skip queue permissions to a SteamID")]
		public static void skipqueueid(ConsoleSystem.Arg arg)
		{
			ulong @uint = arg.GetUInt64(0, 0UL);
			string @string = arg.GetString(1, "unnamed");
			string string2 = arg.GetString(2, "no reason");
			if (@uint < 70000000000000000UL)
			{
				arg.ReplyWith("This doesn't appear to be a 64bit steamid: " + @uint.ToString());
				return;
			}
			global::ServerUsers.User user = global::ServerUsers.Get(@uint);
			if (user != null && (user.group == global::ServerUsers.UserGroup.Owner || user.group == global::ServerUsers.UserGroup.Moderator || user.group == global::ServerUsers.UserGroup.SkipQueue))
			{
				arg.ReplyWith(string.Format("User {0} will already skip the queue ({1})", @uint, user.group));
				return;
			}
			if (user != null && user.group == global::ServerUsers.UserGroup.Banned)
			{
				arg.ReplyWith(string.Format("User {0} is banned", @uint));
				return;
			}
			global::ServerUsers.Set(@uint, global::ServerUsers.UserGroup.SkipQueue, @string, string2, -1L);
			arg.ReplyWith(string.Format("Added skip queue permission for {0} ({1})", @string, @uint));
		}

		// Token: 0x060088EF RID: 35055 RVA: 0x0030CC90 File Offset: 0x0030AE90
		[ServerVar(Help = "Removes skip queue permission from a SteamID")]
		public static void removeskipqueue(ConsoleSystem.Arg arg)
		{
			ulong @uint = arg.GetUInt64(0, 0UL);
			if (@uint < 70000000000000000UL)
			{
				arg.ReplyWith("This doesn't appear to be a 64bit steamid: " + @uint.ToString());
				return;
			}
			global::ServerUsers.User user = global::ServerUsers.Get(@uint);
			if (user != null && (user.group == global::ServerUsers.UserGroup.Owner || user.group == global::ServerUsers.UserGroup.Moderator))
			{
				arg.ReplyWith(string.Format("User is a {0}, cannot remove skip queue permission with this command", user.group));
				return;
			}
			if (user == null || user.group != global::ServerUsers.UserGroup.SkipQueue)
			{
				arg.ReplyWith("User does not have skip queue permission");
				return;
			}
			global::ServerUsers.Remove(@uint);
			arg.ReplyWith("Removed skip queue permission: " + @uint.ToString());
		}

		// Token: 0x060088F0 RID: 35056 RVA: 0x0030CD38 File Offset: 0x0030AF38
		[ServerVar(Help = "Print out currently connected clients etc")]
		public static void players(ConsoleSystem.Arg arg)
		{
			bool flag = arg.HasArg("--json", false);
			using (TextTable textTable = Pool.Get<TextTable>())
			{
				textTable.ShouldPadColumns = !flag;
				textTable.ResizeColumns(5);
				textTable.AddColumn("id");
				textTable.AddColumn("name");
				textTable.AddColumn("ping");
				textTable.AddColumn("updt");
				textTable.AddColumn("dist");
				textTable.AddColumn("enId");
				textTable.ResizeRows(global::BasePlayer.activePlayerList.Count);
				foreach (global::BasePlayer basePlayer in global::BasePlayer.activePlayerList)
				{
					string userIDString = basePlayer.UserIDString;
					textTable.AddValue(userIDString);
					string text = basePlayer.displayName;
					if (text.Length >= 14)
					{
						text = text.Substring(0, 14) + "..";
					}
					textTable.AddValue(text);
					int averagePing = Net.sv.GetAveragePing(basePlayer.net.connection);
					textTable.AddValue(averagePing);
					int queuedUpdateCount = basePlayer.GetQueuedUpdateCount(global::BasePlayer.NetworkQueue.Update);
					textTable.AddValue(queuedUpdateCount);
					int queuedUpdateCount2 = basePlayer.GetQueuedUpdateCount(global::BasePlayer.NetworkQueue.UpdateDistance);
					textTable.AddValue(queuedUpdateCount2);
					ulong value = basePlayer.net.ID.Value;
					textTable.AddValue(value);
				}
				arg.ReplyWith(flag ? textTable.ToJson(false) : textTable.ToString());
			}
		}

		// Token: 0x060088F1 RID: 35057 RVA: 0x0030CEE4 File Offset: 0x0030B0E4
		[ServerVar(Help = "Sends a message in chat")]
		public static void say(ConsoleSystem.Arg arg)
		{
			Chat.Broadcast(arg.FullString, "SERVER", "#eee", 0UL);
		}

		// Token: 0x060088F2 RID: 35058 RVA: 0x0030CF00 File Offset: 0x0030B100
		[ServerVar(Help = "Show user info for players on server.")]
		public static void users(ConsoleSystem.Arg arg)
		{
			string text = "<slot:userid:\"name\">\n";
			int num = 0;
			foreach (global::BasePlayer basePlayer in global::BasePlayer.activePlayerList)
			{
				text = string.Concat(new string[]
				{
					text,
					basePlayer.userID.Get().ToString(),
					":\"",
					basePlayer.displayName,
					"\"\n"
				});
				num++;
			}
			text = text + num.ToString() + "users\n";
			arg.ReplyWith(text);
		}

		// Token: 0x060088F3 RID: 35059 RVA: 0x0030CFB4 File Offset: 0x0030B1B4
		[ServerVar(Help = "Show user info for players on server.")]
		public static void sleepingusers(ConsoleSystem.Arg arg)
		{
			string text = "<slot:userid:\"name\">\n";
			int num = 0;
			foreach (global::BasePlayer basePlayer in global::BasePlayer.sleepingPlayerList)
			{
				text += string.Format("{0}:{1}\n", basePlayer.userID.Get(), basePlayer.displayName);
				num++;
			}
			text += string.Format("{0} sleeping users\n", num);
			arg.ReplyWith(text);
		}

		// Token: 0x060088F4 RID: 35060 RVA: 0x0030D050 File Offset: 0x0030B250
		[ServerVar(Help = "Show user info for sleeping players on server in range of the player.")]
		public static void sleepingusersinrange(ConsoleSystem.Arg arg)
		{
			global::BasePlayer fromPlayer = arg.Player();
			if (fromPlayer == null)
			{
				return;
			}
			if (fromPlayer.IsSpectating() && fromPlayer.SpectatingTarget != null)
			{
				fromPlayer = fromPlayer.SpectatingTarget;
			}
			float range = arg.GetFloat(0, 0f);
			string text = "<slot:userid:\"name\">\n";
			int num = 0;
			List<global::BasePlayer> list = Pool.Get<List<global::BasePlayer>>();
			foreach (global::BasePlayer item in global::BasePlayer.sleepingPlayerList)
			{
				list.Add(item);
			}
			list.RemoveAll((global::BasePlayer p) => p.Distance2D(fromPlayer) > range);
			list.Sort(delegate(global::BasePlayer player, global::BasePlayer basePlayer)
			{
				if (player.Distance2D(fromPlayer) >= basePlayer.Distance2D(fromPlayer))
				{
					return 1;
				}
				return -1;
			});
			foreach (global::BasePlayer basePlayer2 in list)
			{
				text += string.Format("{0}:{1}:{2}m\n", basePlayer2.userID.Get(), basePlayer2.displayName, basePlayer2.Distance2D(fromPlayer));
				num++;
			}
			Pool.FreeUnmanaged<global::BasePlayer>(ref list);
			text += string.Format("{0} sleeping users within {1}m\n", num, range);
			arg.ReplyWith(text);
		}

		// Token: 0x060088F5 RID: 35061 RVA: 0x0030D1E4 File Offset: 0x0030B3E4
		[ServerVar(Help = "Show user info for players on server in range of the player.")]
		public static void usersinrange(ConsoleSystem.Arg arg)
		{
			global::BasePlayer fromPlayer = arg.Player();
			if (fromPlayer == null)
			{
				return;
			}
			if (fromPlayer.IsSpectating() && fromPlayer.SpectatingTarget != null)
			{
				fromPlayer = fromPlayer.SpectatingTarget;
			}
			float range = arg.GetFloat(0, 0f);
			string text = "<slot:userid:\"name\">\n";
			int num = 0;
			List<global::BasePlayer> list = Pool.Get<List<global::BasePlayer>>();
			foreach (global::BasePlayer item in global::BasePlayer.activePlayerList)
			{
				list.Add(item);
			}
			list.RemoveAll((global::BasePlayer p) => p.Distance2D(fromPlayer) > range);
			list.Sort(delegate(global::BasePlayer player, global::BasePlayer basePlayer)
			{
				if (player.Distance2D(fromPlayer) >= basePlayer.Distance2D(fromPlayer))
				{
					return 1;
				}
				return -1;
			});
			foreach (global::BasePlayer basePlayer2 in list)
			{
				text += string.Format("{0}:{1}:{2}m\n", basePlayer2.userID.Get(), basePlayer2.displayName, basePlayer2.Distance2D(fromPlayer));
				num++;
			}
			Pool.FreeUnmanaged<global::BasePlayer>(ref list);
			text += string.Format("{0} users within {1}m\n", num, range);
			arg.ReplyWith(text);
		}

		// Token: 0x060088F6 RID: 35062 RVA: 0x0030D378 File Offset: 0x0030B578
		[ServerVar(Help = "Show user info for players on server in range of the supplied player (eg. Jim 50)")]
		public static void usersinrangeofplayer(ConsoleSystem.Arg arg)
		{
			global::BasePlayer targetPlayer = arg.GetPlayerOrSleeper(0);
			if (targetPlayer == null)
			{
				return;
			}
			float range = arg.GetFloat(1, 0f);
			string text = "<slot:userid:\"name\">\n";
			int num = 0;
			List<global::BasePlayer> list = Pool.Get<List<global::BasePlayer>>();
			foreach (global::BasePlayer item in global::BasePlayer.activePlayerList)
			{
				list.Add(item);
			}
			list.RemoveAll((global::BasePlayer p) => p.Distance2D(targetPlayer) > range);
			list.Sort(delegate(global::BasePlayer player, global::BasePlayer basePlayer)
			{
				if (player.Distance2D(targetPlayer) >= basePlayer.Distance2D(targetPlayer))
				{
					return 1;
				}
				return -1;
			});
			foreach (global::BasePlayer basePlayer2 in list)
			{
				text += string.Format("{0}:{1}:{2}m\n", basePlayer2.userID.Get(), basePlayer2.displayName, basePlayer2.Distance2D(targetPlayer));
				num++;
			}
			Pool.FreeUnmanaged<global::BasePlayer>(ref list);
			text += string.Format("{0} users within {1}m of {2}\n", num, range, targetPlayer.displayName);
			arg.ReplyWith(text);
		}

		// Token: 0x060088F7 RID: 35063 RVA: 0x0030D4E8 File Offset: 0x0030B6E8
		[ServerVar(Help = "List of banned users (sourceds compat)")]
		public static void banlist(ConsoleSystem.Arg arg)
		{
			arg.ReplyWith(global::ServerUsers.BanListString(false));
		}

		// Token: 0x060088F8 RID: 35064 RVA: 0x0030D4F8 File Offset: 0x0030B6F8
		[ServerVar(Help = "List of banned users - shows reasons and usernames")]
		public static void banlistex(ConsoleSystem.Arg arg)
		{
			arg.ReplyWith(global::ServerUsers.BanListStringEx());
		}

		// Token: 0x060088F9 RID: 35065 RVA: 0x0030D508 File Offset: 0x0030B708
		[ServerVar(Help = "List of banned users, by ID (sourceds compat)")]
		public static void listid(ConsoleSystem.Arg arg)
		{
			arg.ReplyWith(global::ServerUsers.BanListString(true));
		}

		// Token: 0x060088FA RID: 35066 RVA: 0x0030D518 File Offset: 0x0030B718
		[ServerVar]
		public static void mute(ConsoleSystem.Arg arg)
		{
			global::BasePlayer playerOrSleeper = arg.GetPlayerOrSleeper(0);
			if (!playerOrSleeper || playerOrSleeper.net == null || playerOrSleeper.net.connection == null)
			{
				arg.ReplyWith("Player not found");
				return;
			}
			long timestamp = arg.GetTimestamp(1, 0L);
			if (timestamp > 0L)
			{
				playerOrSleeper.State.chatMuteExpiryTimestamp = (double)timestamp;
				string str = (timestamp - DateTimeOffset.UtcNow.ToUnixTimeSeconds()).FormatSecondsLong();
				playerOrSleeper.ChatMessage("You have been muted for " + str);
			}
			else
			{
				playerOrSleeper.ChatMessage("You have been permanently muted");
			}
			playerOrSleeper.State.chatMuted = true;
			playerOrSleeper.SetPlayerFlag(global::BasePlayer.PlayerFlags.ChatMute, true);
		}

		// Token: 0x060088FB RID: 35067 RVA: 0x0030D5C0 File Offset: 0x0030B7C0
		[ServerVar]
		public static void unmute(ConsoleSystem.Arg arg)
		{
			global::BasePlayer playerOrSleeper = arg.GetPlayerOrSleeper(0);
			if (!playerOrSleeper || playerOrSleeper.net == null || playerOrSleeper.net.connection == null)
			{
				arg.ReplyWith("Player not found");
				return;
			}
			playerOrSleeper.State.chatMuted = false;
			playerOrSleeper.State.chatMuteExpiryTimestamp = 0.0;
			playerOrSleeper.SetPlayerFlag(global::BasePlayer.PlayerFlags.ChatMute, false);
			playerOrSleeper.ChatMessage("You have been unmuted");
		}

		// Token: 0x060088FC RID: 35068 RVA: 0x0030D638 File Offset: 0x0030B838
		[ServerVar(Help = "Print a list of currently muted players")]
		public static void mutelist(ConsoleSystem.Arg arg)
		{
			var obj = from x in global::BasePlayer.allPlayerList
			where x.HasPlayerFlag(global::BasePlayer.PlayerFlags.ChatMute)
			select new
			{
				SteamId = x.UserIDString,
				Name = x.displayName
			};
			arg.ReplyWith(obj);
		}

		// Token: 0x060088FD RID: 35069 RVA: 0x0030D69C File Offset: 0x0030B89C
		[ServerVar]
		public static void clientperf(ConsoleSystem.Arg arg)
		{
			string @string = arg.GetString(0, "legacy");
			int @int = arg.GetInt(1, UnityEngine.Random.Range(int.MinValue, int.MaxValue));
			foreach (global::BasePlayer basePlayer in global::BasePlayer.activePlayerList)
			{
				basePlayer.ClientRPC(global::RpcTarget.Player("GetPerformanceReport", basePlayer), @string, @int);
			}
		}

		// Token: 0x060088FE RID: 35070 RVA: 0x0030D720 File Offset: 0x0030B920
		[ServerVar(Help = "Get information about all the cars in the world")]
		public static void carstats(ConsoleSystem.Arg arg)
		{
			HashSet<global::ModularCar> allCarsList = global::ModularCar.allCarsList;
			using (TextTable textTable = Pool.Get<TextTable>())
			{
				textTable.AddColumn("id");
				textTable.AddColumn("sockets");
				textTable.AddColumn("modules");
				textTable.AddColumn("complete");
				textTable.AddColumn("engine");
				textTable.AddColumn("health");
				textTable.AddColumn("location");
				int count = allCarsList.Count;
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				foreach (global::ModularCar modularCar in allCarsList)
				{
					string text = modularCar.net.ID.ToString();
					string text2 = modularCar.TotalSockets.ToString();
					string text3 = modularCar.NumAttachedModules.ToString();
					string text4;
					if (modularCar.IsComplete())
					{
						text4 = "Complete";
						num++;
					}
					else
					{
						text4 = "Partial";
					}
					string text5;
					if (modularCar.HasAnyWorkingEngines())
					{
						text5 = "Working";
						num2++;
					}
					else
					{
						text5 = "Broken";
					}
					string text6;
					if (modularCar.TotalMaxHealth() == 0f)
					{
						text6 = "0";
					}
					else
					{
						text6 = string.Format("{0:0%}", modularCar.TotalHealth() / modularCar.TotalMaxHealth());
					}
					string text7;
					if (modularCar.IsOutside())
					{
						text7 = "Outside";
					}
					else
					{
						text7 = "Inside";
						num3++;
					}
					textTable.AddRow(new string[]
					{
						text,
						text2,
						text3,
						text4,
						text5,
						text6,
						text7
					});
				}
				string text8 = "";
				if (count == 1)
				{
					text8 += "\nThe world contains 1 modular car.";
				}
				else
				{
					text8 += string.Format("\nThe world contains {0} modular cars.", count);
				}
				if (num == 1)
				{
					text8 += string.Format("\n1 ({0:0%}) is in a completed state.", 1f / (float)count);
				}
				else
				{
					text8 += string.Format("\n{0} ({1:0%}) are in a completed state.", num, (float)num / (float)count);
				}
				if (num2 == 1)
				{
					text8 += string.Format("\n1 ({0:0%}) is driveable.", 1f / (float)count);
				}
				else
				{
					text8 += string.Format("\n{0} ({1:0%}) are driveable.", num2, (float)num2 / (float)count);
				}
				if (num3 == 1)
				{
					text8 += string.Format("\n1 ({0:0%}) is sheltered indoors.", 1f / (float)count);
				}
				else
				{
					text8 += string.Format("\n{0} ({1:0%}) are sheltered indoors.", num3, (float)num3 / (float)count);
				}
				arg.ReplyWith(textTable.ToString() + text8);
			}
		}

		// Token: 0x060088FF RID: 35071 RVA: 0x0030DA30 File Offset: 0x0030BC30
		[ServerVar]
		public static string teaminfo(ConsoleSystem.Arg arg)
		{
			global::BasePlayer playerOrSleeper = arg.GetPlayerOrSleeper(0);
			ulong num = (playerOrSleeper != null) ? playerOrSleeper.userID : 0UL;
			if (num == 0UL)
			{
				num = arg.GetULong(0, 0UL);
			}
			if (!SingletonComponent<global::ServerMgr>.Instance.persistance.DoesPlayerExist(num))
			{
				return "Player not found";
			}
			global::RelationshipManager.PlayerTeam playerTeam = global::RelationshipManager.ServerInstance.FindPlayersTeam(num);
			if (playerTeam == null)
			{
				return "Player is not in a team";
			}
			bool flag = arg.HasArg("--json", false);
			string result;
			using (TextTable textTable = Pool.Get<TextTable>())
			{
				textTable.ShouldPadColumns = !flag;
				textTable.ResizeColumns(4);
				textTable.AddColumn("steamID");
				textTable.AddColumn("username");
				textTable.AddColumn("online");
				textTable.AddColumn("leader");
				textTable.ResizeRows(playerTeam.members.Count);
				using (List<ulong>.Enumerator enumerator = playerTeam.members.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						ulong memberId = enumerator.Current;
						bool flag2 = Net.sv.connections.FirstOrDefault((Connection c) => c.connected && c.userid == memberId) != null;
						textTable.AddValue(memberId);
						textTable.AddValue(Admin.GetPlayerName(memberId));
						textTable.AddValue(flag2 ? "x" : "");
						textTable.AddValue((memberId == playerTeam.teamLeader) ? "x" : "");
					}
				}
				result = (flag ? textTable.ToJson(true) : string.Format("ID: {0}\n\n{1}", playerTeam.teamID, textTable));
			}
			return result;
		}

		// Token: 0x06008900 RID: 35072 RVA: 0x0030DC18 File Offset: 0x0030BE18
		[ServerVar]
		public static void authradius(ConsoleSystem.Arg arg)
		{
			float @float = arg.GetFloat(0, -1f);
			if (@float < 0f)
			{
				arg.ReplyWith("Format is 'authradius {radius} [user]'");
				return;
			}
			List<global::BasePlayer> list = Pool.Get<List<global::BasePlayer>>();
			list.Add(arg.GetPlayer(1) ?? arg.Player());
			Admin.SetAuthInRadius(list[0], list, @float, true);
			Pool.FreeUnmanaged<global::BasePlayer>(ref list);
		}

		// Token: 0x06008901 RID: 35073 RVA: 0x0030DC7C File Offset: 0x0030BE7C
		[ServerVar]
		public static void authradius_multi(ConsoleSystem.Arg arg)
		{
			float @float = arg.GetFloat(0, -1f);
			if (@float < 0f)
			{
				arg.ReplyWith("Format is 'authradius {radius} [user, user, ...]'");
				return;
			}
			Admin.SetAuthInRadius(arg.Player(), arg.GetPlayerArgs(1), @float, true);
		}

		// Token: 0x06008902 RID: 35074 RVA: 0x0030DCC0 File Offset: 0x0030BEC0
		[ServerVar]
		public static void authradius_radius(ConsoleSystem.Arg arg)
		{
			Admin.run_authradius_radius(arg, true);
		}

		// Token: 0x06008903 RID: 35075 RVA: 0x0030DCCC File Offset: 0x0030BECC
		[ServerVar]
		public static void deauthradius_radius(ConsoleSystem.Arg arg)
		{
			Admin.run_authradius_radius(arg, false);
		}

		// Token: 0x06008904 RID: 35076 RVA: 0x0030DCD8 File Offset: 0x0030BED8
		private static void run_authradius_radius(ConsoleSystem.Arg arg, bool authFlag)
		{
			float @float = arg.GetFloat(0, -1f);
			float float2 = arg.GetFloat(1, -1f);
			if (@float < 0f || float2 < 0f)
			{
				arg.ReplyWith("Format is 'authradius_radius {playerRadius, authRadius }'");
				return;
			}
			global::BasePlayer basePlayer = arg.Player();
			List<global::BasePlayer> list = Pool.Get<List<global::BasePlayer>>();
			global::Vis.Entities<global::BasePlayer>(basePlayer.transform.position, @float, list, 131072, QueryTriggerInteraction.Collide);
			for (int i = list.Count - 1; i >= 0; i--)
			{
				global::BasePlayer basePlayer2 = list[i];
				if (basePlayer2 == null)
				{
					list.RemoveAt(i);
				}
				else if (basePlayer2.isClient || Vector3.Distance(basePlayer2.transform.position, basePlayer.transform.position) > @float)
				{
					list.Remove(basePlayer2);
				}
			}
			Admin.SetAuthInRadius(basePlayer, list, float2, authFlag);
			Pool.FreeUnmanaged<global::BasePlayer>(ref list);
		}

		// Token: 0x06008905 RID: 35077 RVA: 0x0030DDB8 File Offset: 0x0030BFB8
		[ServerVar]
		public static void deauthradius(ConsoleSystem.Arg arg)
		{
			float @float = arg.GetFloat(0, -1f);
			if (@float < 0f)
			{
				arg.ReplyWith("Format is 'deauthradius {radius} [user]'");
				return;
			}
			List<global::BasePlayer> list = new List<global::BasePlayer>();
			list.Add(arg.GetPlayer(1) ?? arg.Player());
			Admin.SetAuthInRadius(list[0], list, @float, false);
		}

		// Token: 0x06008906 RID: 35078 RVA: 0x0030DE14 File Offset: 0x0030C014
		[ServerVar]
		public static void deauthradius_multi(ConsoleSystem.Arg arg)
		{
			float @float = arg.GetFloat(0, -1f);
			if (@float < 0f)
			{
				arg.ReplyWith("Format is 'deauthradius {radius} [user, user, ...]'");
				return;
			}
			Admin.SetAuthInRadius(arg.Player(), arg.GetPlayerArgs(1), @float, false);
		}

		// Token: 0x06008907 RID: 35079 RVA: 0x0030DE58 File Offset: 0x0030C058
		private static void SetAuthInRadius(global::BasePlayer radiusTargetPlayer, List<global::BasePlayer> players, float radius, bool auth)
		{
			if (players == null)
			{
				return;
			}
			if (players.Count == 0)
			{
				players.Add(radiusTargetPlayer);
			}
			List<global::BaseEntity> list = new List<global::BaseEntity>();
			global::Vis.Entities<global::BaseEntity>(radiusTargetPlayer.transform.position, radius, list, -1, QueryTriggerInteraction.Collide);
			int num = 0;
			foreach (global::BaseEntity baseEntity in list)
			{
				if (baseEntity.isServer)
				{
					bool flag = true;
					foreach (global::BasePlayer basePlayer in players)
					{
						bool flag2 = Admin.SetUserAuthorized(baseEntity, basePlayer.userID, auth);
						if (!flag2)
						{
							flag2 = Admin.SetUserAuthorized(baseEntity.GetSlot(global::BaseEntity.Slot.Lock), basePlayer.userID, auth);
						}
						if (flag)
						{
							num += (flag2 ? 1 : 0);
							flag = false;
						}
					}
				}
			}
			Debug.Log(string.Concat(new string[]
			{
				"Set auth: ",
				auth.ToString(),
				" on ",
				players.Count.ToString(),
				" players, for ",
				num.ToString(),
				" entities."
			}));
		}

		// Token: 0x06008908 RID: 35080 RVA: 0x0030DFB4 File Offset: 0x0030C1B4
		private static bool SetUserAuthorized(global::BaseEntity entity, ulong userId, bool state)
		{
			if (entity == null)
			{
				return false;
			}
			global::CodeLock codeLock = entity as global::CodeLock;
			if (codeLock != null)
			{
				if (state)
				{
					codeLock.whitelistPlayers.Add(userId);
				}
				else
				{
					codeLock.whitelistPlayers.Remove(userId);
					codeLock.guestPlayers.Remove(userId);
				}
				codeLock.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			}
			else
			{
				global::AutoTurret autoTurret = entity as global::AutoTurret;
				if (autoTurret != null)
				{
					if (state)
					{
						autoTurret.authorizedPlayers.Add(userId);
					}
					else
					{
						autoTurret.authorizedPlayers.Remove(userId);
					}
					autoTurret.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
				}
				else
				{
					global::BuildingPrivlidge buildingPrivlidge = entity as global::BuildingPrivlidge;
					if (buildingPrivlidge != null)
					{
						if (state)
						{
							buildingPrivlidge.authorizedPlayers.Add(userId);
						}
						else
						{
							buildingPrivlidge.authorizedPlayers.Remove(userId);
						}
						if (entity.GetSlot(global::BaseEntity.Slot.Lock).IsValid())
						{
							Admin.SetUserAuthorized(entity.GetSlot(global::BaseEntity.Slot.Lock), userId, state);
						}
						buildingPrivlidge.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
					}
					else
					{
						global::Tugboat tugboat = entity as global::Tugboat;
						if (tugboat != null)
						{
							global::VehiclePrivilege componentInChildren = tugboat.GetComponentInChildren<global::VehiclePrivilege>();
							if (componentInChildren != null)
							{
								if (state)
								{
									componentInChildren.authorizedPlayers.Add(userId);
								}
								else
								{
									componentInChildren.authorizedPlayers.Remove(userId);
								}
								componentInChildren.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
							}
						}
						else
						{
							global::PlayerBoat playerBoat = entity as global::PlayerBoat;
							if (playerBoat != null)
							{
								global::PlayerBoatPrivilege privilege = playerBoat.GetSteeringWheel().Privilege;
								if (privilege != null)
								{
									if (state)
									{
										privilege.authorizedPlayers.Add(userId);
									}
									else
									{
										privilege.authorizedPlayers.Remove(userId);
									}
									privilege.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
								}
							}
							else
							{
								global::ModularCar modularCar = entity as global::ModularCar;
								if (modularCar == null)
								{
									return false;
								}
								if (state)
								{
									modularCar.CarLock.TryAddPlayer(userId);
								}
								else
								{
									modularCar.CarLock.TryRemovePlayer(userId);
								}
								modularCar.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
							}
						}
					}
				}
			}
			return true;
		}

		// Token: 0x06008909 RID: 35081 RVA: 0x0030E16C File Offset: 0x0030C36C
		[ServerVar]
		public static void entid(ConsoleSystem.Arg arg)
		{
			global::BaseEntity baseEntity = global::BaseNetworkable.serverEntities.Find(arg.GetEntityID(1, default(NetworkableId))) as global::BaseEntity;
			if (baseEntity == null)
			{
				return;
			}
			if (baseEntity is global::BasePlayer)
			{
				return;
			}
			if (baseEntity is global::PointEntity)
			{
				return;
			}
			string @string = arg.GetString(0, "");
			if (arg.Player() != null)
			{
				Debug.Log(string.Concat(new string[]
				{
					"[ENTCMD] ",
					arg.Player().displayName,
					"/",
					arg.Player().userID.Get().ToString(),
					" used *",
					@string,
					"* on ent: ",
					baseEntity.name
				}));
			}
			uint num = <PrivateImplementationDetails>.ComputeStringHash(@string);
			if (num <= 2181671270U)
			{
				if (num <= 1449533269U)
				{
					if (num <= 720644751U)
					{
						if (num != 693242804U)
						{
							if (num == 720644751U)
							{
								if (@string == "who")
								{
									arg.ReplyWith(baseEntity.Admin_Who());
									return;
								}
							}
						}
						else if (@string == "repair")
						{
							Admin.RunInRadius<global::BaseCombatEntity>(arg.GetFloat(2, 0f), baseEntity, delegate(global::BaseCombatEntity entity)
							{
								if (entity.repair.enabled)
								{
									entity.SetHealth(entity.MaxHealth());
								}
							}, null, 2097152);
							return;
						}
					}
					else if (num != 1326753129U)
					{
						if (num == 1449533269U)
						{
							if (@string == "unlock")
							{
								baseEntity.SetFlag(global::BaseEntity.Flags.Locked, false, false, true);
								return;
							}
						}
					}
					else if (@string == "maxhp")
					{
						global::BaseCombatEntity baseCombatEntity = baseEntity as global::BaseCombatEntity;
						if (baseCombatEntity == null)
						{
							arg.ReplyWith("Entity doesn't support max health!");
							return;
						}
						float @float = arg.GetFloat(2, 0f);
						baseCombatEntity.OverrideMaxHealth(@float, true, true);
						if (@float <= 0f)
						{
							arg.ReplyWith(string.Format("Removed max health override from {0}", baseEntity));
							return;
						}
						arg.ReplyWith(string.Format("Set max health to {0}", @float));
						return;
					}
				}
				else if (num <= 2004391066U)
				{
					if (num != 1483009432U)
					{
						if (num == 2004391066U)
						{
							if (@string == "settime")
							{
								int @int = arg.GetInt(2, -1);
								if (@int == -1)
								{
									arg.ReplyWith("Time not provided");
									return;
								}
								global::WipeLaptopEntity wipeLaptopEntity = baseEntity as global::WipeLaptopEntity;
								if (wipeLaptopEntity != null)
								{
									wipeLaptopEntity.SetTimeLeft(@int);
									arg.ReplyWith(string.Format("Set time left to {0}", @int));
									return;
								}
								arg.ReplyWith("Not looking at a laptop");
								return;
							}
						}
					}
					else if (@string == "debug")
					{
						baseEntity.SetFlag(global::BaseEntity.Flags.Debugging, true, false, true);
						return;
					}
				}
				else if (num != 2152183181U)
				{
					if (num == 2181671270U)
					{
						if (@string == "dronetax")
						{
							List<global::MarketTerminal> list = new List<global::MarketTerminal>();
							global::Marketplace marketplace = baseEntity as global::Marketplace;
							if (marketplace != null)
							{
								list.AddRange(from x in marketplace.terminalEntities
								select x.Get(true) into x
								where x != null
								select x);
							}
							else
							{
								global::MarketTerminal marketTerminal = baseEntity as global::MarketTerminal;
								if (marketTerminal == null)
								{
									arg.ReplyWith("Entity is not a market terminal!");
									return;
								}
								list.Add(marketTerminal);
							}
							foreach (global::MarketTerminal marketTerminal2 in list)
							{
								string string2 = arg.GetString(2, "");
								int num2;
								if (int.TryParse(string2, out num2) && num2 > 0)
								{
									marketTerminal2.deliveryFeeAmount = num2;
									marketTerminal2.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
									arg.ReplyWith(string.Format("Set drone tax to '{0}'", num2));
								}
								else
								{
									global::ItemDefinition itemDefinition = global::ItemManager.FindDefinitionByPartialName(string2);
									if (itemDefinition != null)
									{
										marketTerminal2.deliveryFeeCurrency = itemDefinition;
										marketTerminal2.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
										arg.ReplyWith("Set drone tax item to '" + itemDefinition.shortname + "'");
									}
									else
									{
										arg.ReplyWith("'" + string2 + "' is not a tax amount or valid item!");
									}
								}
							}
							return;
						}
					}
				}
				else if (@string == "undebug")
				{
					baseEntity.SetFlag(global::BaseEntity.Flags.Debugging, false, false, true);
					return;
				}
			}
			else if (num <= 3008443898U)
			{
				if (num <= 2382367150U)
				{
					if (num != 2190941297U)
					{
						if (num == 2382367150U)
						{
							if (@string == "setgrade")
							{
								string text;
								global::BuildingGrade buildingGrade = Admin.FindBuildingSkin(arg.GetString(2, ""), out text);
								arg.ReplyWith(Admin.ChangeGrade(baseEntity, 0, 0, buildingGrade.type, buildingGrade.skin, arg.GetFloat(3, 0f)));
								return;
							}
						}
					}
					else if (@string == "scale")
					{
						string string3 = arg.GetString(2, "");
						if (string.IsNullOrEmpty(string3))
						{
							arg.ReplyWith(string.Format("Scale: {0}", baseEntity.transform.localScale));
							return;
						}
						if (string3 == "default")
						{
							baseEntity.networkEntityScale = false;
							baseEntity.transform.localScale = Vector3.one;
							baseEntity.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
							arg.ReplyWith("Reset scale");
							return;
						}
						Vector3 vector = Vector3.one;
						float num3;
						if (float.TryParse(string3, out num3))
						{
							vector = new Vector3(num3, num3, num3);
						}
						else
						{
							vector = Vector3Ex.Parse(string3);
							if (vector == Vector3.zero)
							{
								arg.ReplyWith(string3 + " is not a valid scale");
								return;
							}
						}
						baseEntity.networkEntityScale = true;
						baseEntity.transform.localScale = vector;
						baseEntity.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
						arg.ReplyWith(string.Format("Set scale to {0}", baseEntity.transform.localScale));
						return;
					}
				}
				else if (num != 2503977039U)
				{
					if (num == 3008443898U)
					{
						if (@string == "image")
						{
							global::ISignage signage = baseEntity as global::ISignage;
							if (signage == null)
							{
								arg.ReplyWith("Entity is not a sign");
								return;
							}
							uint[] textureCRCs = signage.GetTextureCRCs();
							StringBuilder stringBuilder = new StringBuilder();
							stringBuilder.AppendLine(string.Format("{0} Image CRCs", textureCRCs.Length));
							foreach (uint num4 in textureCRCs)
							{
								stringBuilder.AppendLine(num4.ToString());
							}
							arg.ReplyWith(stringBuilder.ToString());
							return;
						}
					}
				}
				else if (@string == "auth")
				{
					arg.ReplyWith(Admin.AuthList(baseEntity));
					return;
				}
			}
			else if (num <= 3700935799U)
			{
				if (num != 3306112409U)
				{
					if (num == 3700935799U)
					{
						if (@string == "upgrade")
						{
							arg.ReplyWith(Admin.ChangeGrade(baseEntity, arg.GetInt(2, 1), 0, global::BuildingGrade.Enum.None, 0UL, arg.GetFloat(3, 0f)));
							return;
						}
					}
				}
				else if (@string == "kill")
				{
					baseEntity.AdminKill();
					return;
				}
			}
			else if (num != 3846680516U)
			{
				if (num == 4010637378U)
				{
					if (@string == "lock")
					{
						baseEntity.SetFlag(global::BaseEntity.Flags.Locked, true, false, true);
						return;
					}
				}
			}
			else if (@string == "downgrade")
			{
				arg.ReplyWith(Admin.ChangeGrade(baseEntity, 0, arg.GetInt(2, 1), global::BuildingGrade.Enum.None, 0UL, arg.GetFloat(3, 0f)));
				return;
			}
			arg.ReplyWith("Unknown command");
		}

		// Token: 0x0600890A RID: 35082 RVA: 0x0030E970 File Offset: 0x0030CB70
		private static string AuthList(global::BaseEntity ent)
		{
			global::BuildingPrivlidge buildingPrivlidge = ent as global::BuildingPrivlidge;
			global::AutoTurret autoTurret;
			global::CodeLock codeLock;
			List<ulong> list;
			if (buildingPrivlidge == null)
			{
				autoTurret = (ent as global::AutoTurret);
				if (autoTurret == null)
				{
					codeLock = (ent as global::CodeLock);
					if (codeLock != null)
					{
						goto IL_FA;
					}
					global::KeyLock keyLock = ent as global::KeyLock;
					if (keyLock != null)
					{
						list = new List<ulong>
						{
							keyLock.OwnerID
						};
						goto IL_1E9;
					}
					global::LegacyShelter legacyShelter = ent as global::LegacyShelter;
					if (legacyShelter != null)
					{
						list = new List<ulong>
						{
							legacyShelter.OwnerID
						};
						goto IL_1E9;
					}
					global::BaseVehicleModule baseVehicleModule = ent as global::BaseVehicleModule;
					if (baseVehicleModule == null)
					{
						global::Tugboat tugboat = ent as global::Tugboat;
						global::SteeringWheel steeringWheel;
						if (tugboat == null)
						{
							steeringWheel = (ent as global::SteeringWheel);
							if (steeringWheel == null)
							{
								goto IL_1E3;
							}
						}
						else
						{
							list = new List<ulong>();
							global::VehiclePrivilege componentInChildren = tugboat.GetComponentInChildren<global::VehiclePrivilege>();
							if (!(componentInChildren != null))
							{
								goto IL_1E9;
							}
							using (HashSet<ulong>.Enumerator enumerator = componentInChildren.authorizedPlayers.GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									ulong item = enumerator.Current;
									list.Add(item);
								}
								goto IL_1E9;
							}
						}
						list = new List<ulong>();
						global::PlayerBoatPrivilege componentInChildren2 = steeringWheel.GetComponentInChildren<global::PlayerBoatPrivilege>();
						if (!(componentInChildren2 != null))
						{
							goto IL_1E9;
						}
						using (HashSet<ulong>.Enumerator enumerator = componentInChildren2.authorizedPlayers.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								ulong item2 = enumerator.Current;
								list.Add(item2);
							}
							goto IL_1E9;
						}
						IL_1E3:
						return "Entity has no auth list";
					}
					return Admin.CodeLockAuthList(baseVehicleModule);
				}
			}
			else
			{
				list = new List<ulong>();
				using (HashSet<ulong>.Enumerator enumerator = buildingPrivlidge.authorizedPlayers.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						ulong item3 = enumerator.Current;
						list.Add(item3);
					}
					goto IL_1E9;
				}
			}
			list = new List<ulong>();
			using (HashSet<ulong>.Enumerator enumerator = autoTurret.authorizedPlayers.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ulong item4 = enumerator.Current;
					list.Add(item4);
				}
				goto IL_1E9;
			}
			IL_FA:
			return Admin.CodeLockAuthList(codeLock);
			IL_1E9:
			if (list == null || list.Count == 0)
			{
				return "Nobody is authed to this entity";
			}
			string result;
			using (TextTable textTable = Pool.Get<TextTable>())
			{
				textTable.AddColumn("steamID");
				textTable.AddColumn("username");
				foreach (ulong steamId in list)
				{
					textTable.AddRow(new string[]
					{
						steamId.ToString(),
						Admin.GetPlayerName(steamId)
					});
				}
				result = textTable.ToString();
			}
			return result;
		}

		// Token: 0x0600890B RID: 35083 RVA: 0x0030EC44 File Offset: 0x0030CE44
		private static string CodeLockAuthList(global::CodeLock codeLock)
		{
			if (codeLock.whitelistPlayers.Count == 0 && codeLock.guestPlayers.Count == 0)
			{
				return "Nobody is authed to this entity";
			}
			string result;
			using (TextTable textTable = Pool.Get<TextTable>())
			{
				textTable.AddColumn("steamID");
				textTable.AddColumn("username");
				textTable.AddColumn("isGuest");
				foreach (ulong steamId in codeLock.whitelistPlayers)
				{
					textTable.AddRow(new string[]
					{
						steamId.ToString(),
						Admin.GetPlayerName(steamId),
						""
					});
				}
				foreach (ulong steamId2 in codeLock.guestPlayers)
				{
					textTable.AddRow(new string[]
					{
						steamId2.ToString(),
						Admin.GetPlayerName(steamId2),
						"x"
					});
				}
				result = textTable.ToString();
			}
			return result;
		}

		// Token: 0x0600890C RID: 35084 RVA: 0x0030ED84 File Offset: 0x0030CF84
		private static string CodeLockAuthList(global::BaseVehicleModule vehicleModule)
		{
			if (!vehicleModule.IsOnAVehicle)
			{
				return "Nobody is authed to this entity";
			}
			global::ModularCar modularCar = vehicleModule.Vehicle as global::ModularCar;
			if (modularCar == null || !modularCar.IsLockable || modularCar.CarLock.WhitelistPlayers.Count == 0)
			{
				return "Nobody is authed to this entity";
			}
			string result;
			using (TextTable textTable = Pool.Get<TextTable>())
			{
				textTable.AddColumn("steamID");
				textTable.AddColumn("username");
				foreach (ulong steamId in modularCar.CarLock.WhitelistPlayers)
				{
					textTable.AddRow(new string[]
					{
						steamId.ToString(),
						Admin.GetPlayerName(steamId)
					});
				}
				result = textTable.ToString();
			}
			return result;
		}

		// Token: 0x0600890D RID: 35085 RVA: 0x0030EE70 File Offset: 0x0030D070
		public static string GetPlayerName(ulong steamId)
		{
			global::BasePlayer basePlayer = global::BasePlayer.allPlayerList.FirstOrDefault((global::BasePlayer p) => p.userID == steamId);
			string result;
			if (!(basePlayer != null))
			{
				if ((result = SingletonComponent<global::ServerMgr>.Instance.persistance.GetPlayerName(steamId)) == null)
				{
					return "[unknown]";
				}
			}
			else
			{
				result = basePlayer.displayName;
			}
			return result;
		}

		// Token: 0x0600890E RID: 35086 RVA: 0x0030EED0 File Offset: 0x0030D0D0
		public static string ChangeGrade(global::BaseEntity entity, int increaseBy = 0, int decreaseBy = 0, global::BuildingGrade.Enum targetGrade = global::BuildingGrade.Enum.None, ulong skin = 0UL, float radius = 0f)
		{
			if (entity as global::BuildingBlock == null)
			{
				return string.Format("'{0}' is not a building block", entity);
			}
			Admin.RunInRadius<global::BuildingBlock>(radius, entity, delegate(global::BuildingBlock block)
			{
				global::BuildingGrade.Enum @enum = block.grade;
				if (targetGrade > global::BuildingGrade.Enum.None && targetGrade < global::BuildingGrade.Enum.Count)
				{
					@enum = targetGrade;
				}
				else
				{
					@enum = (global::BuildingGrade.Enum)Mathf.Min((int)(@enum + increaseBy), 4);
					@enum = (global::BuildingGrade.Enum)Mathf.Max(@enum - (global::BuildingGrade.Enum)decreaseBy, 0);
				}
				if (@enum != block.grade)
				{
					block.ChangeGradeAndSkin(targetGrade, skin, false, true);
				}
			}, null, 2097152);
			int count = Pool.Get<List<global::BuildingBlock>>().Count;
			return string.Format("Upgraded/downgraded '{0}' building block(s)", count);
		}

		// Token: 0x0600890F RID: 35087 RVA: 0x0030EF50 File Offset: 0x0030D150
		private static bool RunInRadius<T>(float radius, global::BaseEntity initial, Action<T> callback, Func<T, bool> filter = null, int layerMask = 2097152) where T : global::BaseEntity
		{
			List<T> list = Pool.Get<List<T>>();
			radius = Mathf.Clamp(radius, 0f, 200f);
			if (radius > 0f)
			{
				global::Vis.Entities<T>(initial.transform.position, radius, list, layerMask, QueryTriggerInteraction.Collide);
			}
			else
			{
				T t = initial as T;
				if (t != null)
				{
					list.Add(t);
				}
			}
			foreach (T obj in list)
			{
				try
				{
					callback(obj);
				}
				catch (Exception arg)
				{
					Debug.LogError(string.Format("Exception while running callback in radius: {0}", arg));
					Pool.FreeUnmanaged<T>(ref list);
					return false;
				}
			}
			Pool.FreeUnmanaged<T>(ref list);
			return true;
		}

		// Token: 0x06008910 RID: 35088 RVA: 0x0030F028 File Offset: 0x0030D228
		[ServerVar(Help = "Get a list of players")]
		public static Admin.PlayerInfo[] playerlist()
		{
			return (from x in global::BasePlayer.activePlayerList
			select new Admin.PlayerInfo
			{
				SteamID = x.UserIDString,
				OwnerSteamID = x.OwnerID.ToString(),
				DisplayName = x.displayName,
				Ping = Net.sv.GetAveragePing(x.net.connection),
				Address = x.net.connection.ipaddress,
				EntityId = x.net.ID.Value,
				ConnectedSeconds = (int)x.net.connection.GetSecondsConnected(),
				ViolationLevel = x.violationLevel,
				Health = x.Health()
			}).ToArray<Admin.PlayerInfo>();
		}

		// Token: 0x06008911 RID: 35089 RVA: 0x0030F058 File Offset: 0x0030D258
		[ServerVar(Help = "Get a list of player's IDs")]
		public static Admin.PlayerIDInfo[] playerlistids()
		{
			return (from x in global::BasePlayer.activePlayerList
			select new Admin.PlayerIDInfo
			{
				SteamID = x.UserIDString,
				OwnerSteamID = x.OwnerID.ToString(),
				DisplayName = x.displayName,
				Address = x.net.connection.ipaddress,
				EntityId = x.net.ID.Value
			}).ToArray<Admin.PlayerIDInfo>();
		}

		// Token: 0x06008912 RID: 35090 RVA: 0x0030F088 File Offset: 0x0030D288
		[ServerVar(Help = "List of banned users")]
		public static global::ServerUsers.User[] Bans()
		{
			return global::ServerUsers.GetAll(global::ServerUsers.UserGroup.Banned).ToArray<global::ServerUsers.User>();
		}

		// Token: 0x06008913 RID: 35091 RVA: 0x0030F098 File Offset: 0x0030D298
		[ServerVar(Help = "Get a list of information about the server")]
		public static Admin.ServerInfoOutput ServerInfo()
		{
			return new Admin.ServerInfoOutput
			{
				Hostname = ConVar.Server.hostname,
				MaxPlayers = ConVar.Server.maxplayers,
				Players = global::BasePlayer.activePlayerList.Count,
				Queued = SingletonComponent<global::ServerMgr>.Instance.connectionQueue.Queued,
				Joining = SingletonComponent<global::ServerMgr>.Instance.connectionQueue.Joining,
				ReservedSlots = SingletonComponent<global::ServerMgr>.Instance.connectionQueue.ReservedCount,
				EntityCount = global::BaseNetworkable.serverEntities.Count,
				GameTime = ((TOD_Sky.Instance != null) ? TOD_Sky.Instance.Cycle.DateTime.ToString() : DateTime.UtcNow.ToString()),
				Uptime = (int)Time.realtimeSinceStartup,
				Map = ConVar.Server.level,
				Framerate = (float)global::Performance.report.frameRate,
				Memory = (int)global::Performance.report.memoryAllocations,
				MemoryUsageSystem = (int)global::Performance.report.memoryUsageSystem,
				Collections = (int)global::Performance.report.memoryCollections,
				NetworkIn = ((Net.sv == null) ? 0 : ((int)Net.sv.GetStat(null, BaseNetwork.StatTypeLong.BytesReceived_LastSecond))),
				NetworkOut = ((Net.sv == null) ? 0 : ((int)Net.sv.GetStat(null, BaseNetwork.StatTypeLong.BytesSent_LastSecond))),
				Restarting = SingletonComponent<global::ServerMgr>.Instance.Restarting,
				SaveCreatedTime = global::SaveRestore.SaveCreatedTime.ToString(),
				Version = 2621,
				Protocol = Protocol.printable
			};
		}

		// Token: 0x06008914 RID: 35092 RVA: 0x0030F23C File Offset: 0x0030D43C
		[ServerVar(Help = "Get information about this build")]
		public static BuildInfo BuildInfo()
		{
			return Facepunch.BuildInfo.Current;
		}

		// Token: 0x06008915 RID: 35093 RVA: 0x0030F244 File Offset: 0x0030D444
		[ServerVar]
		public static void AdminUI_FullRefresh(ConsoleSystem.Arg arg)
		{
			Admin.AdminUI_RequestPlayerList(arg);
			Admin.AdminUI_RequestServerInfo(arg);
			Admin.AdminUI_RequestServerConvars(arg);
			Admin.AdminUI_RequestUGCList(arg);
		}

		// Token: 0x06008916 RID: 35094 RVA: 0x0030F260 File Offset: 0x0030D460
		[ServerVar]
		public static void AdminUI_RequestPlayerList(ConsoleSystem.Arg arg)
		{
			if (!Admin.allowAdminUI)
			{
				return;
			}
			global::ConsoleNetwork.SendClientCommand(arg.Connection, "AdminUI_ReceivePlayerList", new object[]
			{
				JsonConvert.SerializeObject(Admin.playerlist())
			});
		}

		// Token: 0x06008917 RID: 35095 RVA: 0x0030F290 File Offset: 0x0030D490
		[ServerVar]
		public static void AdminUI_RequestServerInfo(ConsoleSystem.Arg arg)
		{
			if (!Admin.allowAdminUI)
			{
				return;
			}
			global::ConsoleNetwork.SendClientCommand(arg.Connection, "AdminUI_ReceiveServerInfo", new object[]
			{
				JsonConvert.SerializeObject(Admin.ServerInfo())
			});
		}

		// Token: 0x06008918 RID: 35096 RVA: 0x0030F2C4 File Offset: 0x0030D4C4
		[ServerVar]
		public static void AdminUI_RequestServerConvars(ConsoleSystem.Arg arg)
		{
			if (!Admin.allowAdminUI)
			{
				return;
			}
			List<Admin.ServerConvarInfo> list = Pool.Get<List<Admin.ServerConvarInfo>>();
			foreach (ConsoleSystem.Command command in ConsoleSystem.Index.All)
			{
				if (command.Server && command.Variable && command.ServerAdmin && command.ShowInAdminUI && !command.RconOnly)
				{
					List<Admin.ServerConvarInfo> list2 = list;
					Admin.ServerConvarInfo item = default(Admin.ServerConvarInfo);
					item.FullName = command.FullName;
					Func<string> getOveride = command.GetOveride;
					item.Value = ((getOveride != null) ? getOveride() : null);
					item.Help = command.Description;
					list2.Add(item);
				}
			}
			global::ConsoleNetwork.SendClientCommand(arg.Connection, "AdminUI_ReceiveCommands", new object[]
			{
				JsonConvert.SerializeObject(list)
			});
			Pool.FreeUnmanaged<Admin.ServerConvarInfo>(ref list);
		}

		// Token: 0x06008919 RID: 35097 RVA: 0x0030F388 File Offset: 0x0030D588
		[ServerVar]
		public static void AdminUI_RequestUGCList(ConsoleSystem.Arg arg)
		{
			if (!Admin.allowAdminUI)
			{
				return;
			}
			List<Admin.ServerUGCInfo> list = Pool.Get<List<Admin.ServerUGCInfo>>();
			foreach (global::BaseNetworkable baseNetworkable in global::BaseNetworkable.serverEntities)
			{
				if (!baseNetworkable.IsUnityNull<global::BaseNetworkable>())
				{
					uint[] array = null;
					ulong[] playerIds = null;
					global::UGCType ugctype = global::UGCType.ImageJpg;
					string text = string.Empty;
					global::IUGCBrowserEntity iugcbrowserEntity;
					if (baseNetworkable.TryGetComponent<global::IUGCBrowserEntity>(out iugcbrowserEntity))
					{
						if (iugcbrowserEntity.UgcEntity == null)
						{
							continue;
						}
						array = iugcbrowserEntity.GetContentCRCs;
						playerIds = iugcbrowserEntity.EditingHistory.ToArray();
						ugctype = iugcbrowserEntity.ContentType;
						text = iugcbrowserEntity.ContentString;
					}
					bool flag = false;
					if (array != null)
					{
						uint[] array2 = array;
						for (int i = 0; i < array2.Length; i++)
						{
							if (array2[i] != 0U)
							{
								flag = true;
								break;
							}
						}
					}
					if (ugctype == global::UGCType.PatternBoomer)
					{
						flag = true;
						global::PatternFirework patternFirework = iugcbrowserEntity as global::PatternFirework;
						if (patternFirework != null && patternFirework.Design == null)
						{
							flag = false;
						}
					}
					if (ugctype == global::UGCType.VendingMachine && !string.IsNullOrEmpty(text))
					{
						flag = true;
					}
					if (flag)
					{
						list.Add(new Admin.ServerUGCInfo
						{
							entityId = baseNetworkable.net.ID.Value,
							crcs = array,
							contentType = ugctype,
							entityPrefabID = baseNetworkable.prefabID,
							shortPrefabName = baseNetworkable.ShortPrefabName,
							playerIds = playerIds,
							contentString = text
						});
					}
				}
			}
			global::ConsoleNetwork.SendClientCommand(arg.Connection, "AdminUI_ReceiveUGCList", new object[]
			{
				JsonConvert.SerializeObject(list)
			});
			Pool.FreeUnmanaged<Admin.ServerUGCInfo>(ref list);
		}

		// Token: 0x0600891A RID: 35098 RVA: 0x0030F548 File Offset: 0x0030D748
		[ServerVar]
		public static void AdminUI_RequestUGCContent(ConsoleSystem.Arg arg)
		{
			if (!Admin.allowAdminUI || arg.Player() == null)
			{
				return;
			}
			uint @uint = arg.GetUInt(0, 0U);
			NetworkableId entityID = arg.GetEntityID(1, default(NetworkableId));
			global::FileStorage.Type @int = (global::FileStorage.Type)arg.GetInt(2, 0);
			uint uint2 = arg.GetUInt(3, 0U);
			byte[] array = global::FileStorage.server.Get(@uint, @int, entityID, uint2);
			if (array == null)
			{
				return;
			}
			SendInfo sendInfo = new SendInfo(arg.Connection)
			{
				channel = 2,
				method = SendMethod.Reliable
			};
			arg.Player().ClientRPC(global::RpcTarget.SendInfo("AdminReceivedUGC", sendInfo), @uint, (uint)array.Length, array, uint2, (byte)@int);
		}

		// Token: 0x0600891B RID: 35099 RVA: 0x0030F5F0 File Offset: 0x0030D7F0
		[ServerVar]
		public static void AdminUI_DeleteUGCContent(ConsoleSystem.Arg arg)
		{
			if (!Admin.allowAdminUI)
			{
				return;
			}
			NetworkableId entityID = arg.GetEntityID(0, default(NetworkableId));
			global::BaseNetworkable baseNetworkable = global::BaseNetworkable.serverEntities.Find(entityID);
			if (baseNetworkable != null)
			{
				global::FileStorage.server.RemoveAllByEntity(entityID);
				global::IUGCBrowserEntity iugcbrowserEntity;
				if (baseNetworkable.TryGetComponent<global::IUGCBrowserEntity>(out iugcbrowserEntity))
				{
					iugcbrowserEntity.ClearContent();
				}
			}
		}

		// Token: 0x0600891C RID: 35100 RVA: 0x0030F648 File Offset: 0x0030D848
		[ServerVar]
		public static void AdminUI_RequestFireworkPattern(ConsoleSystem.Arg arg)
		{
			if (!Admin.allowAdminUI)
			{
				return;
			}
			NetworkableId entityID = arg.GetEntityID(0, default(NetworkableId));
			global::BaseNetworkable baseNetworkable = global::BaseNetworkable.serverEntities.Find(entityID);
			if (baseNetworkable != null)
			{
				global::PatternFirework patternFirework = baseNetworkable as global::PatternFirework;
				if (patternFirework != null && patternFirework.Design != null)
				{
					SendInfo sendInfo = new SendInfo(arg.Connection)
					{
						channel = 2,
						method = SendMethod.Reliable
					};
					arg.Player().ClientRPC(global::RpcTarget.SendInfo("AdminReceivedPatternFirework", sendInfo), entityID, patternFirework.Design.ToProtoBytes());
				}
			}
		}

		// Token: 0x0600891D RID: 35101 RVA: 0x0030F6DC File Offset: 0x0030D8DC
		[ServerVar]
		public static void clearugcentity(ConsoleSystem.Arg arg)
		{
			NetworkableId entityID = arg.GetEntityID(0, default(NetworkableId));
			global::BaseNetworkable baseNetworkable = global::BaseNetworkable.serverEntities.Find(entityID);
			global::IUGCBrowserEntity iugcbrowserEntity;
			if (baseNetworkable != null && baseNetworkable.TryGetComponent<global::IUGCBrowserEntity>(out iugcbrowserEntity))
			{
				iugcbrowserEntity.ClearContent();
				arg.ReplyWith(string.Format("Cleared content on {0}/{1}", baseNetworkable.ShortPrefabName, entityID));
				return;
			}
			arg.ReplyWith(string.Format("Could not find UGC entity with id {0}", entityID));
		}

		// Token: 0x0600891E RID: 35102 RVA: 0x0030F754 File Offset: 0x0030D954
		[ServerVar]
		public static void clearugcentitiesinrange(ConsoleSystem.Arg arg)
		{
			Vector3 vector = arg.GetVector3(0, default(Vector3));
			float @float = arg.GetFloat(1, 0f);
			int num = 0;
			foreach (global::BaseNetworkable baseNetworkable in global::BaseNetworkable.serverEntities)
			{
				global::IUGCBrowserEntity iugcbrowserEntity;
				if (baseNetworkable.TryGetComponent<global::IUGCBrowserEntity>(out iugcbrowserEntity) && Vector3.Distance(baseNetworkable.transform.position, vector) <= @float)
				{
					iugcbrowserEntity.ClearContent();
					num++;
				}
			}
			arg.ReplyWith(string.Format("Cleared {0} UGC entities within {1}m of {2}", num, @float, vector));
		}

		// Token: 0x0600891F RID: 35103 RVA: 0x0030F810 File Offset: 0x0030DA10
		[ServerVar]
		public static void clearVendingMachineNamesContaining(ConsoleSystem.Arg arg)
		{
			string @string = arg.GetString(0, "");
			int num = 0;
			using (BufferList<global::BaseNetworkable>.Enumerator enumerator = global::BaseNetworkable.serverEntities.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					global::IUGCBrowserEntity iugcbrowserEntity;
					if (enumerator.Current.TryGetComponent<global::IUGCBrowserEntity>(out iugcbrowserEntity) && iugcbrowserEntity.ContentType == global::UGCType.VendingMachine && iugcbrowserEntity.ContentString.Contains(@string, CompareOptions.IgnoreCase | CompareOptions.IgnoreSymbols))
					{
						iugcbrowserEntity.ClearContent();
						num++;
					}
				}
			}
			arg.ReplyWith(string.Format("Cleared {0} vending machines containing {1}", num, @string));
		}

		// Token: 0x06008920 RID: 35104 RVA: 0x0030F8AC File Offset: 0x0030DAAC
		[ServerVar]
		public static void clearUGCByPlayer(ConsoleSystem.Arg arg)
		{
			global::BasePlayer playerOrSleeper = arg.GetPlayerOrSleeper(0);
			ulong num = (playerOrSleeper == null) ? arg.GetULong(0, 0UL) : playerOrSleeper.userID.Get();
			int num2 = 0;
			using (BufferList<global::BaseNetworkable>.Enumerator enumerator = global::BaseNetworkable.serverEntities.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					global::IUGCBrowserEntity iugcbrowserEntity;
					if (enumerator.Current.TryGetComponent<global::IUGCBrowserEntity>(out iugcbrowserEntity) && iugcbrowserEntity.EditingHistory.Contains(num))
					{
						iugcbrowserEntity.ClearContent();
						num2++;
					}
				}
			}
			arg.ReplyWith(string.Format("Cleared {0} UGC entities modified by {1}", num2, (playerOrSleeper != null) ? playerOrSleeper.displayName : num));
		}

		// Token: 0x06008921 RID: 35105 RVA: 0x0030F970 File Offset: 0x0030DB70
		[ServerVar]
		public static void getugcinfo(ConsoleSystem.Arg arg)
		{
			NetworkableId entityID = arg.GetEntityID(0, default(NetworkableId));
			global::BaseNetworkable baseNetworkable = global::BaseNetworkable.serverEntities.Find(entityID);
			global::IUGCBrowserEntity iugcbrowserEntity;
			if (baseNetworkable != null && baseNetworkable.TryGetComponent<global::IUGCBrowserEntity>(out iugcbrowserEntity) && iugcbrowserEntity.UgcEntity != null)
			{
				Admin.ServerUGCInfo serverUGCInfo = new Admin.ServerUGCInfo(iugcbrowserEntity);
				arg.ReplyWith(JsonConvert.SerializeObject(serverUGCInfo));
				return;
			}
			arg.ReplyWith(string.Format("Invalid entity id: {0}", entityID));
		}

		// Token: 0x06008922 RID: 35106 RVA: 0x0030F9EC File Offset: 0x0030DBEC
		[ServerVar(Help = "Returns all entities that the provided player is authed to (TC's, locks, etc), supports --json")]
		public static void authcount(ConsoleSystem.Arg arg)
		{
			global::BasePlayer playerOrSleeper = arg.GetPlayerOrSleeper(0);
			ulong num = (playerOrSleeper != null) ? playerOrSleeper.userID : 0UL;
			if (num == 0UL)
			{
				num = arg.GetULong(0, 0UL);
			}
			if (!SingletonComponent<global::ServerMgr>.Instance.persistance.DoesPlayerExist(num))
			{
				arg.ReplyWith("Please provide a valid player, unable to find '" + arg.GetString(0, "") + "'");
				return;
			}
			string playerName = SingletonComponent<global::ServerMgr>.Instance.persistance.GetPlayerName(num);
			string text = arg.GetString(1, "");
			if (text == "--json")
			{
				text = string.Empty;
			}
			List<Admin.EntityAssociation> list = Pool.Get<List<Admin.EntityAssociation>>();
			Admin.FindEntityAssociationsForPlayer(num, false, true, text, list);
			bool flag = arg.HasArg("--json", false);
			using (TextTable textTable = Pool.Get<TextTable>())
			{
				textTable.ShouldPadColumns = !flag;
				textTable.AddColumns(new string[]
				{
					"Prefab name",
					"Position",
					"ID",
					"Type"
				});
				foreach (Admin.EntityAssociation entityAssociation in list)
				{
					textTable.AddRow(new string[]
					{
						entityAssociation.TargetEntity.ShortPrefabName,
						entityAssociation.TargetEntity.transform.position.ToString(),
						entityAssociation.TargetEntity.net.ID.ToString(),
						entityAssociation.AssociationType.ToString()
					});
				}
				Pool.FreeUnmanaged<Admin.EntityAssociation>(ref list);
				if (flag)
				{
					arg.ReplyWith(textTable.ToJson(true));
				}
				else
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.AppendLine("Found entities " + playerName + " is authed to");
					stringBuilder.AppendLine(textTable.ToString());
					arg.ReplyWith(stringBuilder.ToString());
				}
			}
		}

		// Token: 0x06008923 RID: 35107 RVA: 0x0030FC24 File Offset: 0x0030DE24
		[ServerVar(Help = "Returns all entities that the provided player has placed, supports --json")]
		public static void entcount(ConsoleSystem.Arg arg)
		{
			global::BasePlayer playerOrSleeper = arg.GetPlayerOrSleeper(0);
			ulong num = (playerOrSleeper != null) ? playerOrSleeper.userID : 0UL;
			if (num == 0UL)
			{
				num = arg.GetULong(0, 0UL);
			}
			if (!SingletonComponent<global::ServerMgr>.Instance.persistance.DoesPlayerExist(num))
			{
				arg.ReplyWith("Please provide a valid player, unable to find '" + arg.GetString(0, "") + "'");
				return;
			}
			string playerName = SingletonComponent<global::ServerMgr>.Instance.persistance.GetPlayerName(num);
			string text = arg.GetString(1, "");
			if (text == "--json")
			{
				text = string.Empty;
			}
			List<Admin.EntityAssociation> list = Pool.Get<List<Admin.EntityAssociation>>();
			Admin.FindEntityAssociationsForPlayer(num, true, false, text, list);
			bool flag = arg.HasArg("--json", false);
			using (TextTable textTable = Pool.Get<TextTable>())
			{
				textTable.ShouldPadColumns = !flag;
				textTable.AddColumns(new string[]
				{
					"Prefab name",
					"Position",
					"ID"
				});
				foreach (Admin.EntityAssociation entityAssociation in list)
				{
					textTable.AddRow(new string[]
					{
						entityAssociation.TargetEntity.ShortPrefabName,
						entityAssociation.TargetEntity.transform.position.ToString(),
						entityAssociation.TargetEntity.net.ID.ToString()
					});
				}
				Pool.FreeUnmanaged<Admin.EntityAssociation>(ref list);
				if (flag)
				{
					arg.ReplyWith(textTable.ToJson(true));
				}
				else
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.AppendLine("Found entities associated with " + playerName);
					stringBuilder.AppendLine(textTable.ToString());
					arg.ReplyWith(stringBuilder.ToString());
				}
			}
		}

		// Token: 0x06008924 RID: 35108 RVA: 0x0030FE38 File Offset: 0x0030E038
		private static void FindEntityAssociationsForPlayer(ulong steamId, bool useOwnerId, bool useAuth, string filter, List<Admin.EntityAssociation> results)
		{
			results.Clear();
			foreach (global::BaseNetworkable baseNetworkable in global::BaseNetworkable.serverEntities)
			{
				Admin.EntityAssociationType entityAssociationType = Admin.EntityAssociationType.Owner;
				global::BaseEntity baseEntity = baseNetworkable as global::BaseEntity;
				if (baseEntity != null)
				{
					bool flag = false;
					if (useOwnerId && baseEntity.OwnerID == steamId)
					{
						flag = true;
					}
					if (useAuth && !flag)
					{
						if (!flag)
						{
							global::BuildingPrivlidge buildingPrivlidge = baseEntity as global::BuildingPrivlidge;
							if (buildingPrivlidge != null && buildingPrivlidge.IsAuthed(steamId))
							{
								flag = true;
							}
						}
						if (!flag)
						{
							global::SimplePrivilege simplePrivilege = baseEntity as global::SimplePrivilege;
							if (simplePrivilege != null && simplePrivilege.IsAuthed(steamId))
							{
								flag = true;
							}
						}
						if (flag)
						{
							goto IL_A6;
						}
						global::KeyLock keyLock = baseEntity as global::KeyLock;
						if (keyLock == null || keyLock.OwnerID != steamId)
						{
							goto IL_A6;
						}
						flag = true;
						IL_DA:
						if (!flag)
						{
							global::ModularCar modularCar = baseEntity as global::ModularCar;
							if (modularCar != null && modularCar.IsLockable && modularCar.CarLock.HasLockPermission(steamId))
							{
								flag = true;
							}
						}
						if (!flag)
						{
							global::AutoTurret autoTurret = baseEntity as global::AutoTurret;
							if (autoTurret != null && autoTurret.IsAuthed(steamId))
							{
								flag = true;
							}
						}
						if (flag && entityAssociationType == Admin.EntityAssociationType.Owner)
						{
							entityAssociationType = Admin.EntityAssociationType.Auth;
							goto IL_12B;
						}
						goto IL_12B;
						IL_A6:
						global::CodeLock codeLock = baseEntity as global::CodeLock;
						if (codeLock == null)
						{
							goto IL_DA;
						}
						if (codeLock.whitelistPlayers.Contains(steamId))
						{
							flag = true;
							goto IL_DA;
						}
						if (codeLock.guestPlayers.Contains(steamId))
						{
							flag = true;
							entityAssociationType = Admin.EntityAssociationType.LockGuest;
							goto IL_DA;
						}
						goto IL_DA;
					}
					IL_12B:
					if (flag && !string.IsNullOrEmpty(filter) && !baseNetworkable.ShortPrefabName.Contains(filter, CompareOptions.IgnoreCase))
					{
						flag = false;
					}
					if (flag)
					{
						results.Add(new Admin.EntityAssociation
						{
							TargetEntity = baseEntity,
							AssociationType = entityAssociationType
						});
					}
				}
			}
		}

		// Token: 0x06008927 RID: 35111 RVA: 0x0030FFFC File Offset: 0x0030E1FC
		[CompilerGenerated]
		internal static void <stats>g__addRow|2_0(ulong id, string name, TextTable table)
		{
			global::ServerStatistics.Storage storage = global::ServerStatistics.Get(id);
			string text = TimeSpan.FromSeconds((double)storage.Get("time")).ToShortString();
			string text2 = storage.Get("kill_player").ToString();
			string text3 = (storage.Get("deaths") - storage.Get("death_suicide")).ToString();
			string text4 = storage.Get("death_suicide").ToString();
			string str = storage.Get("hit_player_direct_los").ToString();
			string str2 = storage.Get("hit_player_indirect_los").ToString();
			string str3 = storage.Get("hit_building_direct_los").ToString();
			string str4 = storage.Get("hit_building_indirect_los").ToString();
			string str5 = storage.Get("hit_entity_direct_los").ToString();
			string str6 = storage.Get("hit_entity_indirect_los").ToString();
			table.AddRow(new string[]
			{
				id.ToString(),
				name,
				text,
				text2,
				text3,
				text4,
				str + " / " + str2,
				str3 + " / " + str4,
				str5 + " / " + str6
			});
		}

		// Token: 0x04008387 RID: 33671
		[ReplicatedVar(Help = "Controls whether the in-game admin UI is displayed to admins")]
		public static bool allowAdminUI = true;

		// Token: 0x0200171E RID: 5918
		private enum ChangeGradeMode
		{
			// Token: 0x04008389 RID: 33673
			Upgrade,
			// Token: 0x0400838A RID: 33674
			Downgrade
		}

		// Token: 0x0200171F RID: 5919
		[Preserve]
		[JsonModel]
		public struct PlayerInfo
		{
			// Token: 0x0400838B RID: 33675
			public string SteamID;

			// Token: 0x0400838C RID: 33676
			public string OwnerSteamID;

			// Token: 0x0400838D RID: 33677
			public string DisplayName;

			// Token: 0x0400838E RID: 33678
			public int Ping;

			// Token: 0x0400838F RID: 33679
			public string Address;

			// Token: 0x04008390 RID: 33680
			public ulong EntityId;

			// Token: 0x04008391 RID: 33681
			public int ConnectedSeconds;

			// Token: 0x04008392 RID: 33682
			public float ViolationLevel;

			// Token: 0x04008393 RID: 33683
			public float CurrentLevel;

			// Token: 0x04008394 RID: 33684
			public float UnspentXp;

			// Token: 0x04008395 RID: 33685
			public float Health;
		}

		// Token: 0x02001720 RID: 5920
		[Preserve]
		[JsonModel]
		public struct PlayerIDInfo
		{
			// Token: 0x04008396 RID: 33686
			public string SteamID;

			// Token: 0x04008397 RID: 33687
			public string OwnerSteamID;

			// Token: 0x04008398 RID: 33688
			public string DisplayName;

			// Token: 0x04008399 RID: 33689
			public string Address;

			// Token: 0x0400839A RID: 33690
			public ulong EntityId;
		}

		// Token: 0x02001721 RID: 5921
		[Preserve]
		[JsonModel]
		public struct ServerInfoOutput
		{
			// Token: 0x0400839B RID: 33691
			public string Hostname;

			// Token: 0x0400839C RID: 33692
			public int MaxPlayers;

			// Token: 0x0400839D RID: 33693
			public int Players;

			// Token: 0x0400839E RID: 33694
			public int Queued;

			// Token: 0x0400839F RID: 33695
			public int Joining;

			// Token: 0x040083A0 RID: 33696
			public int ReservedSlots;

			// Token: 0x040083A1 RID: 33697
			public int EntityCount;

			// Token: 0x040083A2 RID: 33698
			public string GameTime;

			// Token: 0x040083A3 RID: 33699
			public int Uptime;

			// Token: 0x040083A4 RID: 33700
			public string Map;

			// Token: 0x040083A5 RID: 33701
			public float Framerate;

			// Token: 0x040083A6 RID: 33702
			public int Memory;

			// Token: 0x040083A7 RID: 33703
			public int MemoryUsageSystem;

			// Token: 0x040083A8 RID: 33704
			public int Collections;

			// Token: 0x040083A9 RID: 33705
			public int NetworkIn;

			// Token: 0x040083AA RID: 33706
			public int NetworkOut;

			// Token: 0x040083AB RID: 33707
			public bool Restarting;

			// Token: 0x040083AC RID: 33708
			public string SaveCreatedTime;

			// Token: 0x040083AD RID: 33709
			public int Version;

			// Token: 0x040083AE RID: 33710
			public string Protocol;
		}

		// Token: 0x02001722 RID: 5922
		[JsonModel]
		[Preserve]
		public struct ServerConvarInfo
		{
			// Token: 0x040083AF RID: 33711
			public string FullName;

			// Token: 0x040083B0 RID: 33712
			public string Value;

			// Token: 0x040083B1 RID: 33713
			public string Help;
		}

		// Token: 0x02001723 RID: 5923
		[JsonModel]
		[Preserve]
		public struct ServerUGCInfo
		{
			// Token: 0x06008928 RID: 35112 RVA: 0x00310158 File Offset: 0x0030E358
			public ServerUGCInfo(global::IUGCBrowserEntity fromEntity)
			{
				this.entityId = fromEntity.UgcEntity.net.ID.Value;
				this.crcs = fromEntity.GetContentCRCs;
				this.contentType = fromEntity.ContentType;
				this.entityPrefabID = fromEntity.UgcEntity.prefabID;
				this.shortPrefabName = fromEntity.UgcEntity.ShortPrefabName;
				this.playerIds = fromEntity.EditingHistory.ToArray();
				this.contentString = fromEntity.ContentString;
			}

			// Token: 0x040083B2 RID: 33714
			public ulong entityId;

			// Token: 0x040083B3 RID: 33715
			public uint[] crcs;

			// Token: 0x040083B4 RID: 33716
			public global::UGCType contentType;

			// Token: 0x040083B5 RID: 33717
			public uint entityPrefabID;

			// Token: 0x040083B6 RID: 33718
			public string shortPrefabName;

			// Token: 0x040083B7 RID: 33719
			public ulong[] playerIds;

			// Token: 0x040083B8 RID: 33720
			public string contentString;
		}

		// Token: 0x02001724 RID: 5924
		private struct EntityAssociation
		{
			// Token: 0x040083B9 RID: 33721
			public global::BaseEntity TargetEntity;

			// Token: 0x040083BA RID: 33722
			public Admin.EntityAssociationType AssociationType;
		}

		// Token: 0x02001725 RID: 5925
		private enum EntityAssociationType
		{
			// Token: 0x040083BC RID: 33724
			Owner,
			// Token: 0x040083BD RID: 33725
			Auth,
			// Token: 0x040083BE RID: 33726
			LockGuest
		}
	}
}
