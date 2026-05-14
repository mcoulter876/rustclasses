using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Facepunch;
using UnityEngine;

namespace ConVar
{
	// Token: 0x02001763 RID: 5987
	[ConsoleSystem.Factory("entity")]
	public class Entity : ConsoleSystem
	{
		// Token: 0x06008AA0 RID: 35488 RVA: 0x003192A0 File Offset: 0x003174A0
		private static void GetEntityTable(TextTable table, Func<Entity.EntityInfo, bool> filter)
		{
			table.AddColumn("realm");
			table.AddColumn("entity");
			table.AddColumn("group");
			table.AddColumn("parent");
			table.AddColumn("name");
			table.AddColumn("position");
			table.AddColumn("local");
			table.AddColumn("rotation");
			table.AddColumn("local");
			table.AddColumn("status");
			table.AddColumn("invokes");
			foreach (global::BaseNetworkable baseNetworkable in global::BaseNetworkable.serverEntities)
			{
				if (!(baseNetworkable == null))
				{
					Entity.EntityInfo entityInfo = new Entity.EntityInfo(baseNetworkable);
					if (filter(entityInfo))
					{
						table.AddRow(new string[]
						{
							"sv",
							entityInfo.entityID.Value.ToString(),
							entityInfo.groupID.ToString(),
							entityInfo.parentID.Value.ToString(),
							entityInfo.entity.ShortPrefabName,
							entityInfo.entity.transform.position.ToString(),
							entityInfo.entity.transform.localPosition.ToString(),
							entityInfo.entity.transform.rotation.eulerAngles.ToString(),
							entityInfo.entity.transform.localRotation.eulerAngles.ToString(),
							entityInfo.status,
							entityInfo.entity.InvokeString()
						});
					}
				}
			}
		}

		// Token: 0x06008AA1 RID: 35489 RVA: 0x003194A0 File Offset: 0x003176A0
		[ClientVar]
		[ServerVar]
		public static void find_entity(ConsoleSystem.Arg args)
		{
			string filter = args.GetString(0, "");
			using (TextTable textTable = Pool.Get<TextTable>())
			{
				Entity.GetEntityTable(textTable, (Entity.EntityInfo info) => string.IsNullOrEmpty(filter) || info.entity.PrefabName.Contains(filter));
				args.ReplyWith(textTable.ToString());
			}
		}

		// Token: 0x06008AA2 RID: 35490 RVA: 0x00319508 File Offset: 0x00317708
		[ClientVar]
		[ServerVar]
		public static void find_id(ConsoleSystem.Arg args)
		{
			NetworkableId filter = args.GetEntityID(0, default(NetworkableId));
			using (TextTable textTable = Pool.Get<TextTable>())
			{
				Entity.GetEntityTable(textTable, (Entity.EntityInfo info) => info.entityID == filter);
				args.ReplyWith(textTable.ToString());
			}
		}

		// Token: 0x06008AA3 RID: 35491 RVA: 0x00319574 File Offset: 0x00317774
		[ServerVar]
		[ClientVar]
		public static void find_group(ConsoleSystem.Arg args)
		{
			uint filter = args.GetUInt(0, 0U);
			using (TextTable textTable = Pool.Get<TextTable>())
			{
				Entity.GetEntityTable(textTable, (Entity.EntityInfo info) => info.groupID == filter);
				args.ReplyWith(textTable.ToString());
			}
		}

		// Token: 0x06008AA4 RID: 35492 RVA: 0x003195D8 File Offset: 0x003177D8
		[ClientVar]
		[ServerVar]
		public static void find_parent(ConsoleSystem.Arg args)
		{
			NetworkableId filter = args.GetEntityID(0, default(NetworkableId));
			using (TextTable textTable = Pool.Get<TextTable>())
			{
				Entity.GetEntityTable(textTable, (Entity.EntityInfo info) => info.parentID == filter);
				args.ReplyWith(textTable.ToString());
			}
		}

		// Token: 0x06008AA5 RID: 35493 RVA: 0x00319644 File Offset: 0x00317844
		[ServerVar]
		[ClientVar]
		public static void find_status(ConsoleSystem.Arg args)
		{
			string filter = args.GetString(0, "");
			using (TextTable textTable = Pool.Get<TextTable>())
			{
				Entity.GetEntityTable(textTable, (Entity.EntityInfo info) => string.IsNullOrEmpty(filter) || info.status.Contains(filter));
				args.ReplyWith(textTable.ToString());
			}
		}

		// Token: 0x06008AA6 RID: 35494 RVA: 0x003196AC File Offset: 0x003178AC
		[ClientVar]
		[ServerVar]
		public static void find_radius(ConsoleSystem.Arg args)
		{
			global::BasePlayer player = args.Player();
			if (player == null)
			{
				return;
			}
			uint filter = args.GetUInt(0, 10U);
			using (TextTable textTable = Pool.Get<TextTable>())
			{
				Entity.GetEntityTable(textTable, (Entity.EntityInfo info) => Vector3.Distance(info.entity.transform.position, player.transform.position) <= filter);
				args.ReplyWith(textTable.ToString());
			}
		}

		// Token: 0x06008AA7 RID: 35495 RVA: 0x0031972C File Offset: 0x0031792C
		[ClientVar]
		[ServerVar]
		public static void find_self(ConsoleSystem.Arg args)
		{
			global::BasePlayer basePlayer = args.Player();
			if (basePlayer == null)
			{
				return;
			}
			if (basePlayer.net == null)
			{
				return;
			}
			NetworkableId filter = basePlayer.net.ID;
			using (TextTable textTable = Pool.Get<TextTable>())
			{
				Entity.GetEntityTable(textTable, (Entity.EntityInfo info) => info.entityID == filter);
				args.ReplyWith(textTable.ToString());
			}
		}

		// Token: 0x06008AA8 RID: 35496 RVA: 0x003197AC File Offset: 0x003179AC
		[ServerVar]
		public static void debug_toggle(ConsoleSystem.Arg args)
		{
			NetworkableId entityID = args.GetEntityID(0, default(NetworkableId));
			if (!entityID.IsValid)
			{
				return;
			}
			global::BaseEntity baseEntity = global::BaseNetworkable.serverEntities.Find(entityID) as global::BaseEntity;
			if (baseEntity == null)
			{
				return;
			}
			baseEntity.SetFlag(global::BaseEntity.Flags.Debugging, !baseEntity.IsDebugging(), false, true);
			if (baseEntity.IsDebugging())
			{
				baseEntity.OnDebugStart();
			}
			string str = "Debugging for ";
			NetworkableId id = baseEntity.net.ID;
			args.ReplyWith(str + id.ToString() + " " + (baseEntity.IsDebugging() ? "enabled" : "disabled"));
		}

		// Token: 0x06008AA9 RID: 35497 RVA: 0x00319854 File Offset: 0x00317A54
		[ServerVar]
		public static void nudge(ConsoleSystem.Arg args)
		{
			NetworkableId entityID = args.GetEntityID(0, default(NetworkableId));
			if (!entityID.IsValid)
			{
				return;
			}
			global::BaseEntity baseEntity = global::BaseNetworkable.serverEntities.Find(entityID) as global::BaseEntity;
			if (baseEntity == null)
			{
				return;
			}
			baseEntity.BroadcastMessage("DebugNudge", SendMessageOptions.DontRequireReceiver);
		}

		// Token: 0x06008AAA RID: 35498 RVA: 0x003198A4 File Offset: 0x00317AA4
		public static Entity.EntitySpawnRequest GetSpawnEntityFromName(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				return new Entity.EntitySpawnRequest
				{
					Error = "No entity name provided"
				};
			}
			string[] array = (from x in global::GameManifest.Current.entities
			where Path.GetFileNameWithoutExtension(x).Contains(name, CompareOptions.IgnoreCase)
			select x.ToLower()).ToArray<string>();
			if (array.Length == 0)
			{
				return new Entity.EntitySpawnRequest
				{
					Error = "Entity type not found"
				};
			}
			if (array.Length > 1)
			{
				string text = array.FirstOrDefault((string x) => string.Compare(Path.GetFileNameWithoutExtension(x), name, StringComparison.OrdinalIgnoreCase) == 0);
				if (text == null)
				{
					return new Entity.EntitySpawnRequest
					{
						Error = "Unknown entity - could be:\n\n" + string.Join("\n", array.Select(new Func<string, string>(Path.GetFileNameWithoutExtension)).ToArray<string>())
					};
				}
				array[0] = text;
			}
			return new Entity.EntitySpawnRequest
			{
				PrefabName = array[0]
			};
		}

		// Token: 0x06008AAB RID: 35499 RVA: 0x003199B4 File Offset: 0x00317BB4
		[ServerVar(Name = "spawn")]
		public static string svspawn(string name, Vector3 pos, Vector3 dir, int forceUp = 1)
		{
			global::BasePlayer arg = ConsoleSystem.CurrentArgs.Player();
			Entity.EntitySpawnRequest spawnEntityFromName = Entity.GetSpawnEntityFromName(name);
			if (!spawnEntityFromName.Valid)
			{
				return spawnEntityFromName.Error;
			}
			bool flag = forceUp == 1;
			global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(spawnEntityFromName.PrefabName, pos, flag ? Quaternion.LookRotation(dir, Vector3.up) : Quaternion.Euler(dir), true);
			if (baseEntity == null)
			{
				Debug.Log(string.Format("{0} failed to spawn \"{1}\" (tried to spawn \"{2}\")", arg, spawnEntityFromName.PrefabName, name));
				return "Couldn't spawn " + name;
			}
			global::BasePlayer basePlayer = baseEntity as global::BasePlayer;
			if (basePlayer != null)
			{
				if (flag)
				{
					basePlayer.OverrideViewAngles(Quaternion.LookRotation(dir, Vector3.up).eulerAngles);
				}
				else
				{
					basePlayer.OverrideViewAngles(dir);
				}
			}
			baseEntity.Spawn();
			global::EntityParentSettings entityParentSettings;
			if (baseEntity.TryGetComponent<global::EntityParentSettings>(out entityParentSettings))
			{
				entityParentSettings.TryDetachChildren(baseEntity);
			}
			baseEntity.UpdateNetworkGroup();
			Debug.Log(string.Format("{0} spawned \"{1}\" at {2}", arg, baseEntity, pos));
			string str = "spawned ";
			global::BaseEntity baseEntity2 = baseEntity;
			string str2 = (baseEntity2 != null) ? baseEntity2.ToString() : null;
			string str3 = " at ";
			Vector3 vector = pos;
			return str + str2 + str3 + vector.ToString();
		}

		// Token: 0x06008AAC RID: 35500 RVA: 0x00319AD8 File Offset: 0x00317CD8
		[ServerVar(Name = "spawnitem")]
		public static string svspawnitem(string name, Vector3 pos)
		{
			global::BasePlayer basePlayer = ConsoleSystem.CurrentArgs.Player();
			if (string.IsNullOrEmpty(name))
			{
				return "No entity name provided";
			}
			string[] array = (from x in global::ItemManager.itemList
			select x.shortname into x
			where x.Contains(name, CompareOptions.IgnoreCase)
			select x).ToArray<string>();
			if (array.Length == 0)
			{
				return "Entity type not found";
			}
			if (array.Length > 1)
			{
				string text = array.FirstOrDefault((string x) => string.Compare(x, name, StringComparison.OrdinalIgnoreCase) == 0);
				if (text == null)
				{
					Debug.Log(string.Format("{0} failed to spawn \"{1}\"", basePlayer, name));
					return "Unknown entity - could be:\n\n" + string.Join("\n", array);
				}
				array[0] = text;
			}
			global::Item item = global::ItemManager.CreateByName(array[0], 1, 0UL);
			if (item == null)
			{
				Debug.Log(string.Format("{0} failed to spawn \"{1}\" (tried to spawnitem \"{2}\")", basePlayer, array[0], name));
				return "Couldn't spawn " + name;
			}
			if (item != null)
			{
				item.SetItemOwnership(basePlayer, global::ItemOwnershipPhrases.SpawnedPhrase);
			}
			global::BaseEntity arg = item.CreateWorldObject(pos, default(Quaternion), null, 0U);
			Debug.Log(string.Format("{0} spawned \"{1}\" at {2} (via spawnitem)", basePlayer, arg, pos));
			string str = "spawned ";
			global::Item item2 = item;
			string str2 = (item2 != null) ? item2.ToString() : null;
			string str3 = " at ";
			Vector3 vector = pos;
			return str + str2 + str3 + vector.ToString();
		}

		// Token: 0x06008AAD RID: 35501 RVA: 0x00319C50 File Offset: 0x00317E50
		[ServerVar(Name = "spawngrid")]
		public static string svspawngrid(string name, int width = 5, int height = 5, int spacing = 5)
		{
			global::BasePlayer basePlayer = ConsoleSystem.CurrentArgs.Player();
			Entity.EntitySpawnRequest spawnEntityFromName = Entity.GetSpawnEntityFromName(name);
			if (!spawnEntityFromName.Valid)
			{
				return spawnEntityFromName.Error;
			}
			Quaternion rotation = basePlayer.transform.rotation;
			rotation.eulerAngles = new Vector3(0f, rotation.eulerAngles.y, 0f);
			Matrix4x4 matrix4x = Matrix4x4.TRS(basePlayer.transform.position, basePlayer.transform.rotation, Vector3.one);
			for (int i = 0; i < width; i++)
			{
				for (int j = 0; j < height; j++)
				{
					Vector3 pos = matrix4x.MultiplyPoint(new Vector3((float)(i * spacing), 0f, (float)(j * spacing)));
					global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(spawnEntityFromName.PrefabName, pos, rotation, true);
					if (baseEntity == null)
					{
						Debug.Log(string.Format("{0} failed to spawn \"{1}\" (tried to spawn \"{2}\")", basePlayer, spawnEntityFromName.PrefabName, name));
						return "Couldn't spawn " + name;
					}
					baseEntity.Spawn();
				}
			}
			Debug.Log(string.Format("{0} spawned ({1}) ", basePlayer, width * height) + spawnEntityFromName.PrefabName);
			return string.Format("spawned ({0}) ", width * height) + spawnEntityFromName.PrefabName;
		}

		// Token: 0x06008AAE RID: 35502 RVA: 0x00319D98 File Offset: 0x00317F98
		[ServerVar]
		public static void spawnlootfrom(ConsoleSystem.Arg args)
		{
			global::BasePlayer basePlayer = args.Player();
			string @string = args.GetString(0, string.Empty);
			int @int = args.GetInt(1, 1);
			Vector3 vector = args.GetVector3(1, basePlayer ? basePlayer.CenterPoint() : Vector3.zero);
			if (string.IsNullOrEmpty(@string))
			{
				return;
			}
			global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(@string, vector, default(Quaternion), true);
			if (baseEntity == null)
			{
				return;
			}
			baseEntity.Spawn();
			basePlayer.ChatMessage(string.Concat(new string[]
			{
				"Contents of ",
				@string,
				" spawned ",
				@int.ToString(),
				" times"
			}));
			global::LootContainer component = baseEntity.GetComponent<global::LootContainer>();
			if (component != null)
			{
				for (int i = 0; i < @int * component.maxDefinitionsToSpawn; i++)
				{
					component.lootDefinition.SpawnIntoContainer(basePlayer.inventory.containerMain, default(global::ItemOwnershipShare), null);
				}
			}
			baseEntity.Kill(global::BaseNetworkable.DestroyMode.None);
		}

		// Token: 0x06008AAF RID: 35503 RVA: 0x00319EA0 File Offset: 0x003180A0
		public static int DeleteBy(ulong id)
		{
			List<ulong> list = Pool.Get<List<ulong>>();
			list.Add(id);
			int result = Entity.DeleteBy(list);
			Pool.FreeUnmanaged<ulong>(ref list);
			return result;
		}

		// Token: 0x06008AB0 RID: 35504 RVA: 0x00319EC8 File Offset: 0x003180C8
		[ServerVar(Help = "Destroy all entities created by provided users (separate users by space)")]
		public static int DeleteBy(ConsoleSystem.Arg arg)
		{
			if (!arg.HasArgs(1))
			{
				return 0;
			}
			List<ulong> list = Pool.Get<List<ulong>>();
			string[] args = arg.Args;
			for (int i = 0; i < args.Length; i++)
			{
				ulong item;
				if (ulong.TryParse(args[i], out item))
				{
					list.Add(item);
				}
			}
			int result = Entity.DeleteBy(list);
			Pool.FreeUnmanaged<ulong>(ref list);
			return result;
		}

		// Token: 0x06008AB1 RID: 35505 RVA: 0x00319F1C File Offset: 0x0031811C
		private static int DeleteBy(List<ulong> ids)
		{
			int num = 0;
			foreach (global::BaseNetworkable baseNetworkable in global::BaseNetworkable.serverEntities)
			{
				global::BaseEntity baseEntity = (global::BaseEntity)baseNetworkable;
				if (!(baseEntity == null))
				{
					bool flag = false;
					foreach (ulong num2 in ids)
					{
						if (baseEntity.OwnerID == num2)
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						baseEntity.Invoke(new Action(baseEntity.KillMessage), (float)num * 0.2f);
						num++;
					}
				}
			}
			return num;
		}

		// Token: 0x06008AB2 RID: 35506 RVA: 0x00319FE4 File Offset: 0x003181E4
		[ServerVar(Help = "Destroy all entities created by users in the provided text block (can use with copied results from ent auth)")]
		public static void DeleteByTextBlock(ConsoleSystem.Arg arg)
		{
			if (arg.Args.Length != 1)
			{
				arg.ReplyWith("Invalid arguments, provide a text block surrounded by \" and listing player id's at the start of each line");
				return;
			}
			MatchCollection matchCollection = Regex.Matches(arg.GetString(0, ""), "^\\b\\d{17}", RegexOptions.Multiline);
			List<ulong> list = Pool.Get<List<ulong>>();
			using (IEnumerator enumerator = matchCollection.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ulong item;
					if (ulong.TryParse(((Match)enumerator.Current).Value, out item))
					{
						list.Add(item);
					}
				}
			}
			int num = Entity.DeleteBy(list);
			Pool.FreeUnmanaged<ulong>(ref list);
			arg.ReplyWith(string.Format("Destroyed {0} entities", num));
		}

		// Token: 0x06008AB3 RID: 35507 RVA: 0x0031A0A0 File Offset: 0x003182A0
		[ServerVar]
		public static void set_battery_charge(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null)
			{
				return;
			}
			if (!arg.HasArgs(1))
			{
				arg.ReplyWith("Usage: set_battery_charge <charge>");
				return;
			}
			float @float = arg.GetFloat(0, 0f);
			global::ElectricBattery electricBattery = global::GamePhysics.TraceRealmEntity(global::GamePhysics.Realm.Server, basePlayer.eyes.HeadRay(), 0f, 5f, -5, QueryTriggerInteraction.UseGlobal, null) as global::ElectricBattery;
			if (electricBattery == null)
			{
				arg.ReplyWith("Not looking at battery");
				return;
			}
			electricBattery.SetCharge(@float);
			arg.ReplyWith(string.Format("Set battery charge to {0}", @float));
		}

		// Token: 0x06008AB4 RID: 35508 RVA: 0x0031A138 File Offset: 0x00318338
		[ServerVar(EditorOnly = true)]
		public static void test_pooling(ConsoleSystem.Arg args)
		{
		}

		// Token: 0x02001764 RID: 5988
		private struct EntityInfo
		{
			// Token: 0x06008AB6 RID: 35510 RVA: 0x0031A144 File Offset: 0x00318344
			public EntityInfo(global::BaseNetworkable src)
			{
				this.entity = src;
				global::BaseEntity baseEntity = this.entity as global::BaseEntity;
				global::BaseEntity x = (baseEntity != null) ? baseEntity.GetParentEntity() : null;
				this.entityID = ((this.entity != null && this.entity.net != null) ? this.entity.net.ID : default(NetworkableId));
				this.groupID = ((this.entity != null && this.entity.net != null && this.entity.net.group != null) ? this.entity.net.group.ID : 0U);
				this.parentID = ((baseEntity != null) ? baseEntity.parentEntity.uid : default(NetworkableId));
				if (!(baseEntity != null) || !baseEntity.parentEntity.uid.IsValid)
				{
					this.status = string.Empty;
					return;
				}
				if (x == null)
				{
					this.status = "orphan";
					return;
				}
				this.status = "child";
			}

			// Token: 0x04008584 RID: 34180
			public global::BaseNetworkable entity;

			// Token: 0x04008585 RID: 34181
			public NetworkableId entityID;

			// Token: 0x04008586 RID: 34182
			public uint groupID;

			// Token: 0x04008587 RID: 34183
			public NetworkableId parentID;

			// Token: 0x04008588 RID: 34184
			public string status;
		}

		// Token: 0x02001765 RID: 5989
		public struct EntitySpawnRequest
		{
			// Token: 0x17000C95 RID: 3221
			// (get) Token: 0x06008AB7 RID: 35511 RVA: 0x0031A270 File Offset: 0x00318470
			public bool Valid
			{
				get
				{
					return string.IsNullOrEmpty(this.Error);
				}
			}

			// Token: 0x04008589 RID: 34185
			public string PrefabName;

			// Token: 0x0400858A RID: 34186
			public string Error;
		}
	}
}
