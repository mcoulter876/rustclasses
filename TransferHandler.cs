using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ConVar;
using Network;
using ProtoBuf;
using ProtoBuf.Nexus;
using UnityEngine;

namespace Rust.Nexus.Handlers
{
	// Token: 0x020017F3 RID: 6131
	public class TransferHandler : BaseNexusRequestHandler<TransferRequest>
	{
		// Token: 0x06008E88 RID: 36488 RVA: 0x0032A400 File Offset: 0x00328600
		protected override void Handle()
		{
			TransferHandler.UidMapping.Clear();
			base.Request.InspectUids(new UidInspector<ulong>(TransferHandler.<Handle>g__UpdateWithNewUid|7_0));
			TransferHandler.UidToEntity.Clear();
			TransferHandler.PlayerIds.Clear();
			TransferHandler.EntitiesToProtect.Clear();
			foreach (ProtoBuf.Entity entity in base.Request.entities)
			{
				TransferHandler.UidToEntity.Add(entity.baseNetworkable.uid, entity);
				if (entity.basePlayer != null)
				{
					ulong userid = entity.basePlayer.userid;
					TransferHandler.PlayerIds.Add(userid.ToString("G"));
					global::BasePlayer basePlayer = global::BasePlayer.FindByID(userid) ?? global::BasePlayer.FindSleeping(userid);
					if (basePlayer != null)
					{
						if (basePlayer.IsConnected)
						{
							basePlayer.Kick("Player transfer is overwriting you - contact developers!", true);
						}
						basePlayer.Kill(global::BaseNetworkable.DestroyMode.None);
					}
					entity.basePlayer.currentTeam = 0UL;
					global::RelationshipManager.PlayerTeam playerTeam = global::RelationshipManager.ServerInstance.FindPlayersTeam(userid);
					if (playerTeam != null)
					{
						playerTeam.RemovePlayer(userid);
					}
					if ((entity.basePlayer.playerFlags & 16) == 0)
					{
						entity.basePlayer.playerFlags |= 33554432;
					}
					if (entity.basePlayer.loadingTimeout <= 0f || entity.basePlayer.loadingTimeout > ConVar.Nexus.loadingTimeout)
					{
						entity.basePlayer.loadingTimeout = ConVar.Nexus.loadingTimeout;
					}
				}
				if (entity.baseCombat != null && entity.baseNetworkable != null)
				{
					TransferHandler.EntitiesToProtect.Add(entity.baseNetworkable.uid);
				}
			}
			this.RepositionEntitiesFromTransfer();
			TransferHandler.SpawnedPlayers.Clear();
			this.SpawnEntities(TransferHandler.SpawnedPlayers);
			foreach (NetworkableId uid in TransferHandler.EntitiesToProtect)
			{
				global::BaseEntity baseEntity = global::BaseNetworkable.serverEntities.Find(uid) as global::BaseEntity;
				if (baseEntity != null)
				{
					baseEntity.EnableTransferProtection();
				}
			}
			TransferHandler.TeamMapping.Clear();
			foreach (PlayerSecondaryData playerSecondaryData in base.Request.secondaryData)
			{
				global::BasePlayer basePlayer2;
				if (!TransferHandler.SpawnedPlayers.TryGetValue(playerSecondaryData.userId, out basePlayer2))
				{
					Debug.LogError(string.Format("Got secondary data for {0} but they were not spawned in the transfer", playerSecondaryData.userId));
				}
				else
				{
					basePlayer2.LoadSecondaryData(playerSecondaryData);
					if (playerSecondaryData.isTeamLeader && playerSecondaryData.teamId != 0UL && !TransferHandler.TeamMapping.ContainsKey(playerSecondaryData.teamId))
					{
						global::RelationshipManager.PlayerTeam playerTeam2 = global::RelationshipManager.ServerInstance.CreateTeam();
						playerTeam2.teamLeader = basePlayer2.userID;
						playerTeam2.AddPlayer(basePlayer2, false);
						TransferHandler.TeamMapping.Add(playerSecondaryData.teamId, playerTeam2);
					}
				}
			}
			foreach (PlayerSecondaryData playerSecondaryData2 in base.Request.secondaryData)
			{
				global::BasePlayer basePlayer3;
				if (TransferHandler.SpawnedPlayers.TryGetValue(playerSecondaryData2.userId, out basePlayer3) && playerSecondaryData2.teamId != 0UL && !playerSecondaryData2.isTeamLeader)
				{
					global::RelationshipManager.PlayerTeam playerTeam3;
					if (TransferHandler.TeamMapping.TryGetValue(playerSecondaryData2.teamId, out playerTeam3))
					{
						playerTeam3.AddPlayer(basePlayer3, false);
					}
					else
					{
						global::RelationshipManager.PlayerTeam playerTeam4 = global::RelationshipManager.ServerInstance.CreateTeam();
						playerTeam4.teamLeader = basePlayer3.userID;
						playerTeam4.AddPlayer(basePlayer3, false);
						TransferHandler.TeamMapping.Add(playerSecondaryData2.teamId, playerTeam4);
					}
				}
			}
			if (TransferHandler.PlayerIds.Count > 0)
			{
				TransferHandler.CompleteTransfers();
			}
		}

		// Token: 0x06008E89 RID: 36489 RVA: 0x0032A828 File Offset: 0x00328A28
		private static void CompleteTransfers()
		{
			TransferHandler.<CompleteTransfers>d__8 <CompleteTransfers>d__;
			<CompleteTransfers>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<CompleteTransfers>d__.<>1__state = -1;
			<CompleteTransfers>d__.<>t__builder.Start<TransferHandler.<CompleteTransfers>d__8>(ref <CompleteTransfers>d__);
		}

		// Token: 0x06008E8A RID: 36490 RVA: 0x0032A858 File Offset: 0x00328A58
		private void RepositionEntitiesFromTransfer()
		{
			ProtoBuf.Entity entity = base.Request.entities[0];
			Vector3 pos = entity.baseEntity.pos;
			Quaternion rotation = Quaternion.Euler(entity.baseEntity.rot);
			ValueTuple<Vector3, Quaternion, bool> valueTuple = global::ZoneController.Instance.ChooseTransferDestination(base.FromZone.Key, base.Request.method, base.Request.from, base.Request.to, pos, rotation);
			Vector3 item = valueTuple.Item1;
			Quaternion item2 = valueTuple.Item2;
			if (valueTuple.Item3)
			{
				item.y = pos.y;
			}
			Vector3 b = item - pos;
			Quaternion rhs = Quaternion.Inverse(rotation) * item2;
			foreach (ProtoBuf.Entity entity2 in base.Request.entities)
			{
				if (entity2.baseEntity != null)
				{
					if (entity2.parent != null && entity2.parent.uid.IsValid)
					{
						ProtoBuf.Entity entity3;
						if (!TransferHandler.UidToEntity.TryGetValue(entity2.parent.uid, out entity3))
						{
							Debug.LogError(string.Format("Transferred entity (ID={0}) has a parent set but it wasn't found in the transfer! The parent is required to correctly restore this entity's position!", entity2.baseNetworkable.uid));
						}
						if (entity2.baseEntity.pos.magnitude > 100f)
						{
							Debug.LogError(string.Format("Transferred entity (ID={0}) has a valid parent (ID={1}) but its position ({2}) doesn't seem to be in local space! This will probably not work properly!", entity2.baseNetworkable.uid, entity2.parent.uid, entity2.baseEntity.pos));
						}
					}
					else
					{
						entity2.baseEntity.pos += b;
						entity2.baseEntity.rot = (Quaternion.Euler(entity2.baseEntity.rot) * rhs).eulerAngles;
					}
				}
			}
		}

		// Token: 0x06008E8B RID: 36491 RVA: 0x0032AA68 File Offset: 0x00328C68
		private void SpawnEntities(Dictionary<ulong, global::BasePlayer> players)
		{
			Application.isLoadingSave = true;
			try
			{
				TransferHandler.EntityToSpawn.Clear();
				foreach (ProtoBuf.Entity entity in base.Request.entities)
				{
					global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(global::StringPool.Get(entity.baseNetworkable.prefabID), entity.baseEntity.pos, Quaternion.Euler(entity.baseEntity.rot), true);
					if (baseEntity != null)
					{
						baseEntity.InitLoad(entity.baseNetworkable.uid);
						baseEntity.PreServerLoad();
						TransferHandler.EntityToSpawn.Add(baseEntity, entity);
					}
				}
				foreach (KeyValuePair<global::BaseEntity, ProtoBuf.Entity> keyValuePair in TransferHandler.EntityToSpawn)
				{
					global::BaseEntity key = keyValuePair.Key;
					if (!(key == null))
					{
						key.Spawn();
						key.Load(new global::BaseNetworkable.LoadInfo
						{
							fromDisk = true,
							fromTransfer = true,
							msg = keyValuePair.Value
						});
					}
				}
				foreach (KeyValuePair<global::BaseEntity, ProtoBuf.Entity> keyValuePair2 in TransferHandler.EntityToSpawn)
				{
					global::BaseEntity key2 = keyValuePair2.Key;
					if (!(key2 == null))
					{
						key2.UpdateNetworkGroup();
						key2.PostServerLoad();
						global::BasePlayer basePlayer = key2 as global::BasePlayer;
						if (basePlayer != null)
						{
							players[basePlayer.userID] = basePlayer;
						}
					}
				}
			}
			finally
			{
				Application.isLoadingSave = false;
			}
		}

		// Token: 0x06008E8E RID: 36494 RVA: 0x0032ACCC File Offset: 0x00328ECC
		[CompilerGenerated]
		internal static void <Handle>g__UpdateWithNewUid|7_0(UidType type, ref ulong prevUid)
		{
			if (type == UidType.Clear)
			{
				prevUid = 0UL;
				return;
			}
			if (prevUid == 0UL)
			{
				return;
			}
			ulong num;
			if (!TransferHandler.UidMapping.TryGetValue(prevUid, out num))
			{
				num = Network.Net.sv.TakeUID();
				TransferHandler.UidMapping.Add(prevUid, num);
			}
			prevUid = num;
		}

		// Token: 0x04008833 RID: 34867
		private static readonly Dictionary<ulong, ulong> UidMapping = new Dictionary<ulong, ulong>();

		// Token: 0x04008834 RID: 34868
		private static readonly Dictionary<NetworkableId, ProtoBuf.Entity> UidToEntity = new Dictionary<NetworkableId, ProtoBuf.Entity>();

		// Token: 0x04008835 RID: 34869
		private static readonly Dictionary<global::BaseEntity, ProtoBuf.Entity> EntityToSpawn = new Dictionary<global::BaseEntity, ProtoBuf.Entity>();

		// Token: 0x04008836 RID: 34870
		private static readonly Dictionary<ulong, global::BasePlayer> SpawnedPlayers = new Dictionary<ulong, global::BasePlayer>();

		// Token: 0x04008837 RID: 34871
		private static readonly List<string> PlayerIds = new List<string>();

		// Token: 0x04008838 RID: 34872
		private static readonly List<NetworkableId> EntitiesToProtect = new List<NetworkableId>();

		// Token: 0x04008839 RID: 34873
		private static readonly Dictionary<ulong, global::RelationshipManager.PlayerTeam> TeamMapping = new Dictionary<ulong, global::RelationshipManager.PlayerTeam>();
	}
}
