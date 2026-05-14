using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Facepunch;
using ProtoBuf;
using Rust;
using Rust.Ai.Gen2;
using UnityEngine;

namespace ConVar
{
	// Token: 0x02001747 RID: 5959
	[ConsoleSystem.Factory("copypaste")]
	public class CopyPaste : ConsoleSystem
	{
		// Token: 0x060089B6 RID: 35254 RVA: 0x00312FE4 File Offset: 0x003111E4
		private static void PrintPasteNames(StringBuilder builder, string directory)
		{
			if (!Directory.Exists(directory))
			{
				builder.AppendLine("No pastes found");
				return;
			}
			string[] files = Directory.GetFiles(directory, "*.data");
			builder.AppendLine(string.Format("Found {0} pastes", files.Length));
			foreach (string path in from x in files
			orderby x
			select x)
			{
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
				builder.AppendLine(fileNameWithoutExtension);
			}
		}

		// Token: 0x060089B7 RID: 35255 RVA: 0x00313090 File Offset: 0x00311290
		private static void CopyEntities(global::BasePlayer player, List<global::BaseEntity> entities, string name, Vector3 originPos, Quaternion originRot)
		{
			CopyPaste.OrderEntitiesForSave(entities);
			using (CopyPasteEntityInfo copyPasteEntityInfo = Pool.Get<CopyPasteEntityInfo>())
			{
				copyPasteEntityInfo.entities = Pool.Get<List<Entity>>();
				Transform transform = new GameObject("Align").transform;
				transform.position = originPos;
				transform.rotation = originRot;
				foreach (global::BaseEntity baseEntity in entities)
				{
					if (!baseEntity.isClient && baseEntity.enableSaving)
					{
						global::BaseEntity baseEntity2 = baseEntity.parentEntity.Get(true);
						if (baseEntity2 != null && (!entities.Contains(baseEntity2) || !baseEntity2.enableSaving))
						{
							Debug.LogWarning("Skipping " + baseEntity.ShortPrefabName + " as it is parented to an entity not included in the copy (it would become orphaned)");
						}
						else
						{
							CopyPaste.SaveEntity(baseEntity, copyPasteEntityInfo, baseEntity2, transform);
						}
					}
				}
				UnityEngine.Object.Destroy(transform.gameObject);
				global::CopyPasteEntity serverInstance = global::CopyPasteEntity.ServerInstance;
				if (serverInstance != null)
				{
					serverInstance.ClientRPC(global::RpcTarget.Player("RecievePaste", player), name, copyPasteEntityInfo);
				}
			}
		}

		// Token: 0x060089B8 RID: 35256 RVA: 0x003131B0 File Offset: 0x003113B0
		private static List<CopyPaste.EntityWrapper> PrepareEntityProtos(CopyPasteEntityInfo toLoad, CopyPaste.PasteOptions options, bool assignNewUids)
		{
			CopyPaste.<>c__DisplayClass6_0 CS$<>8__locals1 = new CopyPaste.<>c__DisplayClass6_0();
			toLoad = toLoad.Copy();
			HashSet<NetworkableId> hashSet = new HashSet<NetworkableId>();
			for (int i = 0; i < toLoad.entities.Count; i++)
			{
				Entity entity = toLoad.entities[i];
				if (!hashSet.Add(entity.baseNetworkable.uid))
				{
					GameObject gameObject = global::GameManager.server.FindPrefab(entity.baseNetworkable.prefabID);
					global::BaseEntity baseEntity = (gameObject != null) ? gameObject.GetComponent<global::BaseEntity>() : null;
					Debug.LogWarning(string.Format("Skipping entity [{0}/{1}]: duplicate entity in paste, please re-save", entity.baseNetworkable.uid, (baseEntity == null) ? "unknown" : baseEntity.ShortPrefabName));
					toLoad.entities.RemoveAt(i);
					i--;
				}
			}
			Transform transform = new GameObject("Align").transform;
			transform.position = options.Origin;
			transform.rotation = options.PlayerRotation;
			List<CopyPaste.EntityWrapper> list = new List<CopyPaste.EntityWrapper>();
			CS$<>8__locals1.remapping = new Dictionary<ulong, ulong>();
			Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
			if (assignNewUids)
			{
				CS$<>8__locals1.remapping = new Dictionary<ulong, ulong>();
			}
			foreach (Entity entity2 in toLoad.entities)
			{
				if (assignNewUids)
				{
					entity2.InspectUids(new UidInspector<ulong>(CS$<>8__locals1.<PrepareEntityProtos>g__UpdateWithNewUid|0));
				}
				CopyPaste.EntityWrapper item = new CopyPaste.EntityWrapper
				{
					Protobuf = entity2,
					HasParent = (entity2.parent != null && entity2.parent.uid != default(NetworkableId))
				};
				list.Add(item);
				if (entity2.decayEntity != null)
				{
					uint num;
					if (!dictionary.TryGetValue(entity2.decayEntity.buildingID, out num))
					{
						num = global::BuildingManager.server.NewBuildingID();
						dictionary.Add(entity2.decayEntity.buildingID, num);
					}
					entity2.decayEntity.buildingID = num;
				}
			}
			foreach (CopyPaste.EntityWrapper entityWrapper in list)
			{
				entityWrapper.Position = entityWrapper.Protobuf.baseEntity.pos;
				entityWrapper.Rotation = Quaternion.Euler(entityWrapper.Protobuf.baseEntity.rot);
				if (!entityWrapper.HasParent)
				{
					entityWrapper.Protobuf.baseEntity.pos = transform.TransformPoint(entityWrapper.Protobuf.baseEntity.pos);
					entityWrapper.Protobuf.baseEntity.rot = (transform.rotation * Quaternion.Euler(entityWrapper.Protobuf.baseEntity.rot)).eulerAngles;
				}
			}
			if (UnityEngine.Application.isPlaying)
			{
				UnityEngine.Object.Destroy(transform.gameObject);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(transform.gameObject);
			}
			return list;
		}

		// Token: 0x060089B9 RID: 35257 RVA: 0x003134C0 File Offset: 0x003116C0
		private static void ApplyAutoSnap(List<global::BaseEntity> entities, CopyPaste.PasteOptions options)
		{
			float num = float.MaxValue;
			float num2 = float.MinValue;
			foreach (global::BaseEntity baseEntity in entities)
			{
				Vector3 position = baseEntity.transform.position;
				if ((baseEntity.parentEntity.Get(true) == null && baseEntity.ShortPrefabName == "foundation") || baseEntity.ShortPrefabName == "foundation.triangle" || baseEntity is global::PlayerBoat)
				{
					float num3 = (!UnityEngine.Application.isPlaying) ? 0f : global::TerrainMeta.HeightMap.GetHeight(position);
					RaycastHit raycastHit;
					if (options.SnapToZero)
					{
						num3 = 0f;
					}
					else if (global::GamePhysics.Trace(new Ray(new Vector3(position.x, num3, position.z) + new Vector3(0f, 100f, 0f), Vector3.down), 0f, out raycastHit, 100f, 8454160, QueryTriggerInteraction.UseGlobal, null))
					{
						num3 = raycastHit.point.y;
					}
					if (position.y > num3)
					{
						num = Mathf.Min(num, position.y - num3);
					}
					if (num3 > position.y)
					{
						num2 = Mathf.Max(num2, num3 - position.y);
					}
				}
			}
			if ((!options.SnapToTerrain && !options.SnapToZero) || (num == 3.4028235E+38f && num2 == -3.4028235E+38f))
			{
				num2 = 0f;
				num = 0f;
			}
			Vector3 vector = new Vector3(0f, (num < num2 || num2 == float.MinValue) ? (num * -1f) : num2, 0f);
			vector += options.HeightOffset;
			if (vector != Vector3.zero)
			{
				foreach (global::BaseEntity baseEntity2 in entities)
				{
					if (baseEntity2.parentEntity.Get(true) == null)
					{
						baseEntity2.transform.position += vector;
					}
					global::IOEntity ioentity = baseEntity2 as global::IOEntity;
					if (ioentity != null)
					{
						if (ioentity.inputs != null)
						{
							global::IOEntity.IOSlot[] array = ioentity.inputs;
							for (int i = 0; i < array.Length; i++)
							{
								array[i].originPosition += vector;
							}
						}
						if (ioentity.outputs != null)
						{
							global::IOEntity.IOSlot[] array = ioentity.outputs;
							for (int i = 0; i < array.Length; i++)
							{
								array[i].originPosition += vector;
							}
						}
					}
				}
			}
		}

		// Token: 0x060089BA RID: 35258 RVA: 0x003137AC File Offset: 0x003119AC
		public static List<global::BaseEntity> PasteEntitiesInternal(CopyPasteEntityInfo toLoad, CopyPaste.PasteOptions options)
		{
			List<CopyPaste.EntityWrapper> list = CopyPaste.PrepareEntityProtos(toLoad, options, true);
			List<global::BaseEntity> list2 = new List<global::BaseEntity>();
			foreach (CopyPaste.EntityWrapper entityWrapper in list)
			{
				if (CopyPaste.CanPrefabBePasted(entityWrapper.Protobuf.baseNetworkable.prefabID, options))
				{
					entityWrapper.Entity = global::GameManager.server.CreateEntity(global::StringPool.Get(entityWrapper.Protobuf.baseNetworkable.prefabID), entityWrapper.Protobuf.baseEntity.pos, Quaternion.Euler(entityWrapper.Protobuf.baseEntity.rot), true);
					if (entityWrapper.Protobuf.basePlayer != null && entityWrapper.Protobuf.basePlayer.userid > 10000000UL)
					{
						ulong userid = (ulong)(10000000L + (long)UnityEngine.Random.Range(1, int.MaxValue));
						entityWrapper.Protobuf.basePlayer.userid = userid;
					}
					entityWrapper.Entity.InitLoad(entityWrapper.Protobuf.baseNetworkable.uid);
					entityWrapper.Entity.PreServerLoad();
					list2.Add(entityWrapper.Entity);
				}
			}
			list.RemoveAll((CopyPaste.EntityWrapper x) => x.Entity == null);
			for (int i = 0; i < list.Count; i++)
			{
				CopyPaste.EntityWrapper entityWrapper2 = list[i];
				global::BaseNetworkable.LoadInfo info = default(global::BaseNetworkable.LoadInfo);
				info.fromDisk = true;
				info.fromCopy = true;
				info.msg = entityWrapper2.Protobuf;
				try
				{
					entityWrapper2.Entity.Spawn();
					bool flag = false;
					if (!flag && entityWrapper2.Protobuf.parent != null && entityWrapper2.Protobuf.parent.uid != default(NetworkableId))
					{
						global::BaseEntity baseEntity = global::BaseNetworkable.serverEntities.Find(entityWrapper2.Protobuf.parent.uid) as global::BaseEntity;
						if (baseEntity == null || baseEntity.net == null)
						{
							flag = true;
						}
					}
					if (flag)
					{
						entityWrapper2.Entity.Kill(global::BaseNetworkable.DestroyMode.None);
						list.RemoveAt(i);
						i--;
					}
					else
					{
						entityWrapper2.Entity.Load(info);
					}
				}
				catch (Exception exception)
				{
					string str = "Failed to spawn entity '";
					global::BaseEntity entity = entityWrapper2.Entity;
					Debug.LogError(str + ((entity != null) ? entity.PrefabName : null) + "' while pasting");
					Debug.LogException(exception);
					try
					{
						entityWrapper2.Entity.Kill(global::BaseNetworkable.DestroyMode.None);
					}
					catch
					{
					}
				}
			}
			CopyPaste.ApplyAutoSnap(list2, options);
			foreach (CopyPaste.EntityWrapper entityWrapper3 in list)
			{
				entityWrapper3.Entity.PostServerLoad();
				entityWrapper3.Entity.UpdateNetworkGroup();
			}
			foreach (CopyPaste.EntityWrapper entityWrapper4 in list)
			{
				entityWrapper4.Entity.RefreshEntityLinks();
			}
			foreach (CopyPaste.EntityWrapper entityWrapper5 in list)
			{
				global::BuildingBlock buildingBlock = entityWrapper5.Entity as global::BuildingBlock;
				if (buildingBlock != null)
				{
					buildingBlock.UpdateSkin(true);
				}
			}
			return (from x in list
			select x.Entity into x
			where x != null
			select x).ToList<global::BaseEntity>();
		}

		// Token: 0x060089BB RID: 35259 RVA: 0x00313B8C File Offset: 0x00311D8C
		public static List<global::BaseEntity> PasteEntitiesEditMode(CopyPasteEntityInfo toLoad, CopyPaste.PasteOptions options)
		{
			List<CopyPaste.EntityWrapper> list = CopyPaste.PrepareEntityProtos(toLoad, options, false);
			List<global::BaseEntity> list2 = new List<global::BaseEntity>();
			foreach (CopyPaste.EntityWrapper entityWrapper in list)
			{
				if (CopyPaste.CanPrefabBePasted(entityWrapper.Protobuf.baseNetworkable.prefabID, options))
				{
					string strPrefab = global::StringPool.Get(entityWrapper.Protobuf.baseNetworkable.prefabID);
					entityWrapper.Entity = global::GameManager.server.CreateEntity(strPrefab, entityWrapper.Protobuf.baseEntity.pos, Quaternion.Euler(entityWrapper.Protobuf.baseEntity.rot), true);
					if (entityWrapper.Entity != null)
					{
						list2.Add(entityWrapper.Entity);
					}
				}
			}
			list.RemoveAll((CopyPaste.EntityWrapper x) => x.Entity == null);
			CopyPaste.ApplyAutoSnap(list2, options);
			foreach (global::BaseEntity baseEntity in list2)
			{
				baseEntity.RefreshEntityLinks();
			}
			return list2;
		}

		// Token: 0x060089BC RID: 35260 RVA: 0x00313CD4 File Offset: 0x00311ED4
		public static CopyPasteEntityInfo LoadFileFromBundles(string fullPath)
		{
			global::CopyPasteDataAsset copyPasteDataAsset = FileSystem.Load<global::CopyPasteDataAsset>(fullPath, true);
			if (copyPasteDataAsset == null)
			{
				Debug.LogWarning("Missing file: " + fullPath);
				return null;
			}
			return CopyPasteEntityInfo.Deserialize(copyPasteDataAsset.GetData());
		}

		// Token: 0x060089BD RID: 35261 RVA: 0x00313D10 File Offset: 0x00311F10
		private static void SaveEntity(global::BaseEntity baseEntity, CopyPasteEntityInfo toSave, global::BaseEntity parent, Transform alignObject)
		{
			global::BaseNetworkable.SaveInfo saveInfo = new global::BaseNetworkable.SaveInfo
			{
				forDisk = true,
				msg = Pool.Get<Entity>()
			};
			baseEntity.Save(saveInfo);
			if (parent == null)
			{
				saveInfo.msg.baseEntity.pos = alignObject.InverseTransformPoint(saveInfo.msg.baseEntity.pos);
				alignObject.rotation * baseEntity.transform.rotation;
				saveInfo.msg.baseEntity.rot = (Quaternion.Inverse(alignObject.transform.rotation) * baseEntity.transform.rotation).eulerAngles;
			}
			toSave.entities.Add(saveInfo.msg);
		}

		// Token: 0x060089BE RID: 35262 RVA: 0x00313DD0 File Offset: 0x00311FD0
		private static void GetEntitiesLookingAt(Vector3 originPoint, Vector3 direction, List<global::BaseEntity> entityList)
		{
			entityList.Clear();
			global::BuildingBlock buildingBlock = global::GamePhysics.TraceRealmEntity(global::GamePhysics.Realm.Server, new Ray(originPoint, direction), 0f, 100f, 136315136, QueryTriggerInteraction.UseGlobal, null) as global::BuildingBlock;
			if (buildingBlock == null)
			{
				return;
			}
			global::BuildingManager.Building building = buildingBlock.GetBuilding();
			ListHashSet<global::DecayEntity> listHashSet = (building != null) ? building.decayEntities : null;
			if (listHashSet == null)
			{
				return;
			}
			global::BaseEntity rootParentEntity = buildingBlock.GetRootParentEntity();
			if (rootParentEntity is global::PlayerBoat)
			{
				entityList.Add(rootParentEntity);
				return;
			}
			entityList.AddRange(listHashSet);
		}

		// Token: 0x060089BF RID: 35263 RVA: 0x00313E48 File Offset: 0x00312048
		private static void GetEntitiesInRadius(Vector3 originPoint, float radius, List<global::BaseEntity> entityList)
		{
			if (radius <= 0f)
			{
				return;
			}
			List<global::BaseEntity> list = Pool.Get<List<global::BaseEntity>>();
			global::Vis.Entities<global::BaseEntity>(originPoint, radius, list, -1, QueryTriggerInteraction.Collide);
			foreach (global::BaseEntity baseEntity in list)
			{
				if (!baseEntity.isClient)
				{
					entityList.Add(baseEntity);
				}
			}
			Pool.FreeUnmanaged<global::BaseEntity>(ref list);
		}

		// Token: 0x060089C0 RID: 35264 RVA: 0x00313EC0 File Offset: 0x003120C0
		private static void GetEntitiesInBounds(Bounds bounds, List<global::BaseEntity> entityList)
		{
			OBB bounds2 = new OBB(bounds);
			List<global::BaseEntity> list = Pool.Get<List<global::BaseEntity>>();
			global::Vis.Entities<global::BaseEntity>(bounds2, list, -1, QueryTriggerInteraction.Collide);
			foreach (global::BaseEntity baseEntity in list)
			{
				if (!baseEntity.isClient)
				{
					entityList.Add(baseEntity);
				}
			}
			Pool.FreeUnmanaged<global::BaseEntity>(ref list);
		}

		// Token: 0x060089C1 RID: 35265 RVA: 0x00313F34 File Offset: 0x00312134
		private static bool CanPrefabBePasted(uint prefabId, CopyPaste.PasteOptions options)
		{
			GameObject gameObject = global::GameManager.server.FindPrefab(prefabId);
			if (gameObject == null)
			{
				return false;
			}
			global::BaseEntity component = gameObject.GetComponent<global::BaseEntity>();
			if (component == null)
			{
				return false;
			}
			if (options.FoundationsOnly && component.ShortPrefabName != "foundation" && component.ShortPrefabName != "foundation.triangle")
			{
				return false;
			}
			if (options.BuildingBlocksOnly && !(component is global::BuildingBlock))
			{
				return false;
			}
			if (component is global::DecayEntity && !(component is global::BuildingBlock) && !options.Deployables)
			{
				return false;
			}
			global::BasePlayer basePlayer = component as global::BasePlayer;
			return (basePlayer == null || basePlayer.IsNpc || options.Players) && !(component is global::PointEntity) && !(component is global::RelationshipManager) && ((!(component is global::ResourceEntity) && !(component is global::BushEntity)) || options.Resources) && ((!(component is global::BaseNpc) && !(component is global::RidableHorse)) || options.NPCs) && (!(component is global::BaseVehicle) || component is global::RidableHorse || options.Vehicles);
		}

		// Token: 0x060089C2 RID: 35266 RVA: 0x00314044 File Offset: 0x00312244
		private static void OrderEntitiesForSave(List<global::BaseEntity> entities)
		{
			CopyPaste.<>c__DisplayClass16_0 CS$<>8__locals1;
			CS$<>8__locals1.entities = entities;
			List<global::BaseEntity> list = Pool.Get<List<global::BaseEntity>>();
			list.AddRange(CS$<>8__locals1.entities);
			CS$<>8__locals1.entities.Clear();
			CS$<>8__locals1.hash = new HashSet<global::BaseEntity>();
			foreach (global::BaseEntity current in from x in list
			orderby x.net.ID.Value
			select x)
			{
				CopyPaste.<OrderEntitiesForSave>g__AddRecursive|16_0(current, ref CS$<>8__locals1);
			}
			Pool.FreeUnmanaged<global::BaseEntity>(ref list);
		}

		// Token: 0x060089C3 RID: 35267 RVA: 0x003140E8 File Offset: 0x003122E8
		[ServerVar(Name = "copybox_sv")]
		public static void copybox_sv(ConsoleSystem.Arg args)
		{
			if (!args.HasArgs(3))
			{
				args.ReplyWith("Missing args: copybox_sv <name> <center> <size> <rotation>");
				return;
			}
			string @string = args.GetString(0, "");
			Vector3 vector = args.GetVector3(1, default(Vector3));
			Vector3 vector2 = args.GetVector3(2, default(Vector3));
			Quaternion originRot = Quaternion.Euler(args.GetVector3(3, default(Vector3)));
			Bounds bounds = new Bounds(vector, vector2);
			List<global::BaseEntity> list = Pool.GetList<global::BaseEntity>();
			CopyPaste.GetEntitiesInBounds(bounds, list);
			CopyPaste.CopyEntities(args.Player(), list, @string, vector, originRot);
			Pool.FreeList<global::BaseEntity>(ref list);
		}

		// Token: 0x060089C4 RID: 35268 RVA: 0x00314180 File Offset: 0x00312380
		public static void copyboat_sv(ConsoleSystem.Arg args)
		{
		}

		// Token: 0x060089C5 RID: 35269 RVA: 0x00314184 File Offset: 0x00312384
		public static List<global::BaseEntity> PasteEntities(CopyPasteEntityInfo data, CopyPaste.PasteOptions options, ulong steamId)
		{
			List<global::BaseEntity> list;
			try
			{
				Rust.Application.isLoadingSave = true;
				Rust.Application.isLoading = true;
				list = CopyPaste.PasteEntitiesInternal(data, options);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				return new List<global::BaseEntity>();
			}
			finally
			{
				Rust.Application.isLoadingSave = false;
				Rust.Application.isLoading = false;
			}
			foreach (global::BaseEntity baseEntity in list)
			{
				if (!(baseEntity == null))
				{
					global::StabilityEntity stabilityEntity = baseEntity as global::StabilityEntity;
					if (stabilityEntity != null)
					{
						stabilityEntity.UpdateStability(0);
					}
				}
			}
			CopyPaste.playerHistory.AddToHistory(steamId, list);
			return list;
		}

		// Token: 0x060089C6 RID: 35270 RVA: 0x00314240 File Offset: 0x00312440
		[ServerVar]
		public static void undopaste_sv(ConsoleSystem.Arg args)
		{
			global::BasePlayer basePlayer = args.Player();
			ulong steamId = (basePlayer != null) ? basePlayer.userID : 0UL;
			PasteResult pasteResult = CopyPaste.playerHistory.Undo(steamId);
			if (pasteResult == null)
			{
				args.ReplyWith("History empty");
				return;
			}
			foreach (global::BaseEntity baseEntity in pasteResult.Entities)
			{
				baseEntity.Kill(global::BaseNetworkable.DestroyMode.None);
			}
		}

		// Token: 0x060089C7 RID: 35271 RVA: 0x003142CC File Offset: 0x003124CC
		[ServerVar]
		public static void copyradius_sv(ConsoleSystem.Arg args)
		{
			string @string = args.GetString(0, "");
			Vector3 vector = args.GetVector3(1, default(Vector3));
			float @float = args.GetFloat(2, 0f);
			Quaternion originRot = Quaternion.Euler(args.GetVector3(3, default(Vector3)));
			List<global::BaseEntity> list = Pool.Get<List<global::BaseEntity>>();
			if (@float <= 0f)
			{
				args.ReplyWith("Invalid radius: must be greater than zero");
				return;
			}
			CopyPaste.GetEntitiesInRadius(vector, @float, list);
			CopyPaste.CopyEntities(args.Player(), list, @string, vector, originRot);
			Pool.FreeUnmanaged<global::BaseEntity>(ref list);
		}

		// Token: 0x060089C8 RID: 35272 RVA: 0x00314358 File Offset: 0x00312558
		[ServerVar]
		public static void copybuilding_sv(ConsoleSystem.Arg args)
		{
			string @string = args.GetString(0, "");
			Vector3 vector = args.GetVector3(1, default(Vector3));
			Vector3 vector2 = args.GetVector3(2, default(Vector3));
			Quaternion originRot = Quaternion.Euler(args.GetVector3(3, default(Vector3)));
			List<global::BaseEntity> list = Pool.Get<List<global::BaseEntity>>();
			CopyPaste.GetEntitiesLookingAt(vector, vector2, list);
			CopyPaste.CopyEntities(args.Player(), list, @string, vector, originRot);
			Pool.FreeUnmanaged<global::BaseEntity>(ref list);
		}

		// Token: 0x060089C9 RID: 35273 RVA: 0x003143D4 File Offset: 0x003125D4
		[ServerVar]
		public static void printselection_sv(ConsoleSystem.Arg args)
		{
			List<global::BaseEntity> list = Pool.Get<List<global::BaseEntity>>();
			Vector3 vector = args.GetVector3(0, default(Vector3));
			Vector3 vector2 = args.GetVector3(1, default(Vector3));
			args.GetVector3(2, default(Vector3));
			CopyPaste.GetEntitiesInBounds(new Bounds(vector, vector2), list);
			StringBuilder stringBuilder = new StringBuilder();
			if (list.Count == 0)
			{
				stringBuilder.AppendLine("Empty");
			}
			else
			{
				foreach (global::BaseEntity baseEntity in list)
				{
					if (!baseEntity.isClient)
					{
						stringBuilder.AppendLine(baseEntity.name);
					}
				}
			}
			Pool.FreeUnmanaged<global::BaseEntity>(ref list);
			args.ReplyWith(stringBuilder.ToString());
		}

		// Token: 0x060089CA RID: 35274 RVA: 0x003144AC File Offset: 0x003126AC
		private static string GetLegacyServerDirectory()
		{
			return ConVar.Server.GetServerFolder("copypaste");
		}

		// Token: 0x060089CB RID: 35275 RVA: 0x003144B8 File Offset: 0x003126B8
		private static string GetLegacyServerPath(string name)
		{
			return CopyPaste.GetLegacyServerDirectory() + "/" + name + ".data";
		}

		// Token: 0x060089CC RID: 35276 RVA: 0x003144D0 File Offset: 0x003126D0
		[ServerVar]
		public static void download_paste(ConsoleSystem.Arg arg)
		{
			if (!arg.HasArgs(1))
			{
				arg.ReplyWith("Missing args: download_paste <name>");
				return;
			}
			string @string = arg.GetString(0, "");
			string legacyServerPath = CopyPaste.GetLegacyServerPath(arg.GetString(0, ""));
			if (!File.Exists(legacyServerPath))
			{
				arg.ReplyWith("Paste '" + @string + "' not found");
				return;
			}
			using (CopyPasteEntityInfo copyPasteEntityInfo = CopyPasteEntityInfo.Deserialize(File.ReadAllBytes(legacyServerPath)))
			{
				global::CopyPasteEntity.ServerInstance.ClientRPC(global::RpcTarget.Player("RecievePaste", arg.Connection), @string, copyPasteEntityInfo);
			}
		}

		// Token: 0x060089CD RID: 35277 RVA: 0x00314574 File Offset: 0x00312774
		[ServerVar]
		public static void list_pastes_sv(ConsoleSystem.Arg arg)
		{
			StringBuilder stringBuilder = new StringBuilder();
			CopyPaste.PrintPasteNames(stringBuilder, CopyPaste.GetLegacyServerDirectory());
			arg.ReplyWith(stringBuilder.ToString());
		}

		// Token: 0x060089CE RID: 35278 RVA: 0x003145A0 File Offset: 0x003127A0
		[ServerVar]
		public static void killbox_sv(ConsoleSystem.Arg args)
		{
			Vector3 vector = args.GetVector3(0, default(Vector3));
			Vector3 vector2 = args.GetVector3(1, default(Vector3));
			CopyPaste.PasteOptions options = new CopyPaste.PasteOptions(args);
			Bounds bounds = new Bounds(vector, vector2);
			List<global::BaseEntity> list = Pool.Get<List<global::BaseEntity>>();
			CopyPaste.GetEntitiesInBounds(bounds, list);
			foreach (global::BaseEntity baseEntity in list)
			{
				if (!baseEntity.isClient && CopyPaste.CanPrefabBePasted(baseEntity.prefabID, options))
				{
					global::BasePlayer basePlayer = baseEntity as global::BasePlayer;
					if (basePlayer == null || basePlayer.IsNpcPlayer())
					{
						baseEntity.Kill(global::BaseNetworkable.DestroyMode.None);
					}
				}
			}
			Pool.FreeUnmanaged<global::BaseEntity>(ref list);
		}

		// Token: 0x060089CF RID: 35279 RVA: 0x00314664 File Offset: 0x00312864
		private static Quaternion GetPlayerRotation(global::BasePlayer ply)
		{
			Vector3 forward = ply.eyes.BodyForward();
			forward.y = 0f;
			return Quaternion.LookRotation(forward, Vector3.up);
		}

		// Token: 0x060089D2 RID: 35282 RVA: 0x003146A8 File Offset: 0x003128A8
		[CompilerGenerated]
		internal static void <OrderEntitiesForSave>g__AddRecursive|16_0(global::BaseEntity current, ref CopyPaste.<>c__DisplayClass16_0 A_1)
		{
			if (!A_1.hash.Add(current))
			{
				return;
			}
			A_1.entities.Add(current);
			if (current.children == null)
			{
				return;
			}
			foreach (global::BaseEntity current2 in current.children)
			{
				CopyPaste.<OrderEntitiesForSave>g__AddRecursive|16_0(current2, ref A_1);
			}
		}

		// Token: 0x040084D6 RID: 34006
		private const string ClipboardFileName = "clipboard";

		// Token: 0x040084D7 RID: 34007
		private const string OverwriteFlag = "--overwrite";

		// Token: 0x040084D8 RID: 34008
		private static CopyPasteHistoryManager playerHistory = new CopyPasteHistoryManager();

		// Token: 0x02001748 RID: 5960
		private class EntityWrapper
		{
			// Token: 0x040084D9 RID: 34009
			public global::BaseEntity Entity;

			// Token: 0x040084DA RID: 34010
			public Entity Protobuf;

			// Token: 0x040084DB RID: 34011
			public Vector3 Position;

			// Token: 0x040084DC RID: 34012
			public Quaternion Rotation;

			// Token: 0x040084DD RID: 34013
			public bool HasParent;
		}

		// Token: 0x02001749 RID: 5961
		public class PasteOptions
		{
			// Token: 0x060089D4 RID: 35284 RVA: 0x00314728 File Offset: 0x00312928
			public PasteOptions(ConsoleSystem.Arg arg)
			{
				this.Resources = arg.HasArg("--resources", true);
				this.NPCs = arg.HasArg("--npcs", true);
				this.Vehicles = arg.HasArg("--vehicles", true);
				this.Deployables = arg.HasArg("--deployables", true);
				this.FoundationsOnly = arg.HasArg("--foundations-only", true);
				this.BuildingBlocksOnly = arg.HasArg("--building-only", true);
				this.SnapToTerrain = arg.HasArg("--autosnap-terrain", true);
				this.SnapToZero = arg.HasArg("--autosnap-zero", true);
				this.Players = arg.HasArg("--players", true);
			}

			// Token: 0x060089D5 RID: 35285 RVA: 0x003147E0 File Offset: 0x003129E0
			public PasteOptions(PasteRequest request)
			{
				this.Resources = request.resources;
				this.NPCs = request.npcs;
				this.Vehicles = request.vehicles;
				this.Deployables = request.deployables;
				this.FoundationsOnly = request.foundationsOnly;
				this.BuildingBlocksOnly = request.buildingBlocksOnly;
				this.SnapToTerrain = request.snapToTerrain;
				this.SnapToZero = request.snapToZero;
				this.Players = request.players;
				this.Origin = request.origin;
				this.PlayerRotation = Quaternion.Euler(request.playerRotation);
				this.HeightOffset = request.heightOffset;
			}

			// Token: 0x060089D6 RID: 35286 RVA: 0x00314888 File Offset: 0x00312A88
			public PasteOptions()
			{
			}

			// Token: 0x040084DE RID: 34014
			public const string Argument_NPCs = "--npcs";

			// Token: 0x040084DF RID: 34015
			public const string Argument_Resources = "--resources";

			// Token: 0x040084E0 RID: 34016
			public const string Argument_Vehicles = "--vehicles";

			// Token: 0x040084E1 RID: 34017
			public const string Argument_Deployables = "--deployables";

			// Token: 0x040084E2 RID: 34018
			public const string Argument_FoundationsOnly = "--foundations-only";

			// Token: 0x040084E3 RID: 34019
			public const string Argument_BuildingBlocksOnly = "--building-only";

			// Token: 0x040084E4 RID: 34020
			public const string Argument_SnapToTerrain = "--autosnap-terrain";

			// Token: 0x040084E5 RID: 34021
			public const string Argument_SnapToZeroHeight = "--autosnap-zero";

			// Token: 0x040084E6 RID: 34022
			public const string Argument_PastePlayers = "--players";

			// Token: 0x040084E7 RID: 34023
			public bool Resources;

			// Token: 0x040084E8 RID: 34024
			public bool NPCs;

			// Token: 0x040084E9 RID: 34025
			public bool Vehicles;

			// Token: 0x040084EA RID: 34026
			public bool Deployables;

			// Token: 0x040084EB RID: 34027
			public bool FoundationsOnly;

			// Token: 0x040084EC RID: 34028
			public bool BuildingBlocksOnly;

			// Token: 0x040084ED RID: 34029
			public bool SnapToTerrain;

			// Token: 0x040084EE RID: 34030
			public bool SnapToZero;

			// Token: 0x040084EF RID: 34031
			public bool Players;

			// Token: 0x040084F0 RID: 34032
			public Vector3 Origin;

			// Token: 0x040084F1 RID: 34033
			public Quaternion PlayerRotation;

			// Token: 0x040084F2 RID: 34034
			public Vector3 HeightOffset;
		}
	}
}
