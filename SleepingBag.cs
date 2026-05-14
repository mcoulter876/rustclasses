using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ConVar;
using Development.Attributes;
using Facepunch;
using Facepunch.Rust;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using Rust.Safety;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002AF RID: 687
[Development.Attributes.ResetStaticFields]
public class SleepingBag : global::DecayEntity
{
	// Token: 0x06002D1C RID: 11548 RVA: 0x0011DA0C File Offset: 0x0011BC0C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("SleepingBag.OnRpcMessage", 0))
		{
			if (rpc == 3057055788U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - AssignToFriend ");
				}
				using (TimeWarning.New("AssignToFriend", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3057055788U, "AssignToFriend", this, player, 3f))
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
							this.AssignToFriend(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in AssignToFriend", true);
					}
				}
				return true;
			}
			if (rpc == 1335950295U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Rename ");
				}
				using (TimeWarning.New("Rename", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1335950295U, "Rename", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg3 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.Rename(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in Rename", true);
					}
				}
				return true;
			}
			if (rpc == 42669546U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_MakeBed ");
				}
				using (TimeWarning.New("RPC_MakeBed", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(42669546U, "RPC_MakeBed", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg4 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_MakeBed(msg4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in RPC_MakeBed", true);
					}
				}
				return true;
			}
			if (rpc == 393812086U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_MakePublic ");
				}
				using (TimeWarning.New("RPC_MakePublic", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(393812086U, "RPC_MakePublic", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg5 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_MakePublic(msg5);
						}
					}
					catch (Exception exception4)
					{
						Debug.LogException(exception4);
						player.Kick("RPC Error in RPC_MakePublic", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002D1D RID: 11549 RVA: 0x0011DFF8 File Offset: 0x0011C1F8
	public bool IsPublic()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved3);
	}

	// Token: 0x06002D1E RID: 11550 RVA: 0x0011E008 File Offset: 0x0011C208
	private float EvaluatedSecondsBetweenReuses()
	{
		float num = 0f;
		switch (this.RespawnType)
		{
		case RespawnInformation.SpawnOptions.RespawnType.SleepingBag:
		case RespawnInformation.SpawnOptions.RespawnType.BeachTowel:
			num = ConVar.Server.respawnTimeAdditionBag;
			break;
		case RespawnInformation.SpawnOptions.RespawnType.Bed:
		case RespawnInformation.SpawnOptions.RespawnType.Camper:
			num = ConVar.Server.respawnTimeAdditionBed;
			break;
		}
		return this.secondsBetweenReuses + num;
	}

	// Token: 0x17000329 RID: 809
	// (get) Token: 0x06002D1F RID: 11551 RVA: 0x0011E054 File Offset: 0x0011C254
	public virtual float unlockSeconds
	{
		get
		{
			if (this.unlockTime < UnityEngine.Time.realtimeSinceStartup)
			{
				return 0f;
			}
			return this.unlockTime - UnityEngine.Time.realtimeSinceStartup;
		}
	}

	// Token: 0x06002D20 RID: 11552 RVA: 0x0011E078 File Offset: 0x0011C278
	public virtual float GetUnlockSeconds(ulong playerID)
	{
		float num;
		if (this.playerCooldowns.TryGetValue(playerID, out num) && num > this.unlockTime)
		{
			return Mathf.Max(0f, num - UnityEngine.Time.realtimeSinceStartup);
		}
		return this.unlockSeconds;
	}

	// Token: 0x06002D21 RID: 11553 RVA: 0x0011E0B8 File Offset: 0x0011C2B8
	public virtual bool ValidForPlayer(ulong playerID, bool ignoreTimers)
	{
		object obj = Interface.CallHook("OnSleepingBagValidCheck", this, playerID, ignoreTimers);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return this.deployerUserID == playerID && (ignoreTimers || this.unlockTime < UnityEngine.Time.realtimeSinceStartup);
	}

	// Token: 0x06002D22 RID: 11554 RVA: 0x0011E10C File Offset: 0x0011C30C
	public static global::SleepingBag.CanAssignBedResult? CanAssignBed(global::BasePlayer player, global::SleepingBag newBag, ulong targetPlayer, int countOffset = 1, int maxOffset = 0, global::SleepingBag ignore = null)
	{
		int num = ConVar.Server.max_sleeping_bags + maxOffset;
		if (player.IsInTutorial)
		{
			global::SleepingBag.CanAssignBedResult? result = null;
			return result;
		}
		if (num < 0)
		{
			global::SleepingBag.CanAssignBedResult? result = null;
			return result;
		}
		int num2 = countOffset;
		global::BasePlayer basePlayer = global::BasePlayer.FindByID(targetPlayer);
		global::SleepingBag.BagAssignMode bagAssignMode = (global::SleepingBag.BagAssignMode)Mathf.Clamp((basePlayer != null) ? basePlayer.GetInfoInt("client.bagassignmode", 0) : 0, 0, 2);
		int max = num;
		if (player != basePlayer)
		{
			if (bagAssignMode == global::SleepingBag.BagAssignMode.Allowed)
			{
				if (ConVar.Server.fogofwar || !ConVar.Server.mapenabled)
				{
					num--;
				}
			}
			else
			{
				if (bagAssignMode == global::SleepingBag.BagAssignMode.None)
				{
					return new global::SleepingBag.CanAssignBedResult?(new global::SleepingBag.CanAssignBedResult
					{
						Result = global::SleepingBag.BagResultType.BagBlocked
					});
				}
				if (bagAssignMode == global::SleepingBag.BagAssignMode.TeamAndFriendlyContacts && basePlayer != null)
				{
					bool flag = false;
					if (basePlayer.Team != null && basePlayer.Team.members.Contains(player.userID))
					{
						flag = true;
					}
					else
					{
						global::RelationshipManager.PlayerRelationshipInfo relations = global::RelationshipManager.ServerInstance.GetRelationships(targetPlayer).GetRelations(player.userID);
						if (relations != null && relations.type == global::RelationshipManager.RelationshipType.Friend)
						{
							flag = true;
						}
						if (!flag && global::ClanManager.ServerInstance != null && basePlayer.clanId != 0L && basePlayer.clanId == player.clanId)
						{
							flag = true;
						}
					}
					if (!flag)
					{
						return new global::SleepingBag.CanAssignBedResult?(new global::SleepingBag.CanAssignBedResult
						{
							Result = global::SleepingBag.BagResultType.BagBlocked
						});
					}
				}
			}
			if (basePlayer != player && basePlayer != null && basePlayer.IsInTutorial)
			{
				return new global::SleepingBag.CanAssignBedResult?(new global::SleepingBag.CanAssignBedResult
				{
					Result = global::SleepingBag.BagResultType.TargetIsPlayingTutorial
				});
			}
		}
		foreach (global::SleepingBag sleepingBag in global::SleepingBag.sleepingBags)
		{
			if (sleepingBag != ignore && sleepingBag.deployerUserID == targetPlayer)
			{
				num2++;
				if (num2 > num)
				{
					return new global::SleepingBag.CanAssignBedResult?(new global::SleepingBag.CanAssignBedResult
					{
						Count = num2,
						Max = max,
						Result = global::SleepingBag.BagResultType.TooManyBags
					});
				}
			}
		}
		return new global::SleepingBag.CanAssignBedResult?(new global::SleepingBag.CanAssignBedResult
		{
			Count = num2,
			Max = max,
			Result = global::SleepingBag.BagResultType.Ok
		});
	}

	// Token: 0x06002D23 RID: 11555 RVA: 0x0011E350 File Offset: 0x0011C550
	public static global::Planner.CanBuildResult? CanBuildBed(global::BasePlayer player, global::Construction construction)
	{
		GameObject gameObject = global::GameManager.server.FindPrefab(construction.prefabID);
		if (((gameObject != null) ? gameObject.GetComponent<global::BaseEntity>() : null) is global::SleepingBag)
		{
			global::SleepingBag.CanAssignBedResult? canAssignBedResult = global::SleepingBag.CanAssignBed(player, null, player.userID, 1, 0, null);
			if (canAssignBedResult != null)
			{
				if (canAssignBedResult.Value.Result == global::SleepingBag.BagResultType.Ok)
				{
					global::Planner.CanBuildResult value = default(global::Planner.CanBuildResult);
					value.Result = true;
					value.Phrase = global::SleepingBag.bagLimitPhrase;
					string[] array = new string[2];
					int num = 0;
					global::SleepingBag.CanAssignBedResult value2 = canAssignBedResult.Value;
					array[num] = value2.Count.ToString();
					int num2 = 1;
					value2 = canAssignBedResult.Value;
					array[num2] = value2.Max.ToString();
					value.Arguments = array;
					return new global::Planner.CanBuildResult?(value);
				}
				return new global::Planner.CanBuildResult?(new global::Planner.CanBuildResult
				{
					Result = false,
					Phrase = global::SleepingBag.bagLimitReachedPhrase
				});
			}
		}
		return null;
	}

	// Token: 0x06002D24 RID: 11556 RVA: 0x0011E440 File Offset: 0x0011C640
	public static PooledList<global::SleepingBag> FindForPlayer(ulong playerID, bool ignoreTimers = true)
	{
		PooledList<global::SleepingBag> pooledList = Facepunch.Pool.Get<PooledList<global::SleepingBag>>();
		List<global::SleepingBag> list;
		if (global::SleepingBag.bagsPerPlayer.TryGetValue(playerID, out list))
		{
			if (!ignoreTimers)
			{
				using (List<global::SleepingBag>.Enumerator enumerator = list.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						global::SleepingBag sleepingBag = enumerator.Current;
						if (sleepingBag.ValidForPlayer(playerID, ignoreTimers))
						{
							pooledList.Add(sleepingBag);
						}
					}
					goto IL_86;
				}
			}
			foreach (global::SleepingBag item in list)
			{
				pooledList.Add(item);
			}
		}
		IL_86:
		if (!ignoreTimers)
		{
			using (HashSet<global::StaticRespawnArea>.Enumerator enumerator2 = global::StaticRespawnArea.staticRespawnAreas.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					global::StaticRespawnArea staticRespawnArea = enumerator2.Current;
					if (staticRespawnArea.ValidForPlayer(playerID, ignoreTimers))
					{
						pooledList.Add(staticRespawnArea);
					}
				}
				return pooledList;
			}
		}
		foreach (global::StaticRespawnArea item2 in global::StaticRespawnArea.staticRespawnAreas)
		{
			pooledList.Add(item2);
		}
		return pooledList;
	}

	// Token: 0x06002D25 RID: 11557 RVA: 0x0011E588 File Offset: 0x0011C788
	public static void FindForPlayer(ulong playerID, bool ignoreTimers, List<global::SleepingBag> result)
	{
		foreach (global::SleepingBag sleepingBag in global::SleepingBag.sleepingBags)
		{
			if (sleepingBag.ValidForPlayer(playerID, ignoreTimers))
			{
				result.Add(sleepingBag);
			}
		}
	}

	// Token: 0x06002D26 RID: 11558 RVA: 0x0011E5E4 File Offset: 0x0011C7E4
	public static void UpdateMyBags(ulong id)
	{
		List<global::SleepingBag> list;
		if (global::SleepingBag.bagsPerPlayer.TryGetValue(id, out list))
		{
			foreach (global::SleepingBag sleepingBag in list)
			{
				if (!(sleepingBag == null))
				{
					sleepingBag.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
				}
			}
		}
	}

	// Token: 0x06002D27 RID: 11559 RVA: 0x0011E64C File Offset: 0x0011C84C
	public static void UpdateTeamsBags(List<ulong> ids)
	{
		foreach (ulong id in ids)
		{
			global::SleepingBag.UpdateMyBags(id);
		}
	}

	// Token: 0x06002D28 RID: 11560 RVA: 0x0011E698 File Offset: 0x0011C898
	public static bool SpawnPlayer(global::BasePlayer player, NetworkableId sleepingBag)
	{
		bool result;
		using (PooledList<global::SleepingBag> pooledList = global::SleepingBag.FindForPlayer(player.userID, true))
		{
			global::SleepingBag sleepingBag2 = null;
			foreach (global::SleepingBag sleepingBag3 in pooledList)
			{
				if (sleepingBag3.ValidForPlayer(player.userID, false) && sleepingBag3.net.ID == sleepingBag && sleepingBag3.unlockTime < UnityEngine.Time.realtimeSinceStartup)
				{
					sleepingBag2 = sleepingBag3;
					break;
				}
			}
			if (sleepingBag2 == null)
			{
				result = false;
			}
			else
			{
				object obj = Interface.CallHook("OnPlayerRespawn", player, sleepingBag2);
				if (obj is global::SleepingBag)
				{
					sleepingBag2 = (global::SleepingBag)obj;
				}
				global::StaticRespawnArea staticRespawnArea = sleepingBag2 as global::StaticRespawnArea;
				if (staticRespawnArea != null && !staticRespawnArea.IsAuthed(player.userID))
				{
					result = false;
				}
				else if (sleepingBag2.GetRespawnState(player.userID) != RespawnInformation.SpawnOptions.RespawnState.OK)
				{
					result = false;
				}
				else
				{
					Vector3 position;
					Quaternion rotation;
					sleepingBag2.GetSpawnPos(out position, out rotation);
					player.RespawnAt(position, rotation, sleepingBag2);
					sleepingBag2.PostPlayerSpawn(player);
					foreach (global::SleepingBag bag in pooledList)
					{
						global::SleepingBag.SetBagTimer(bag, position, global::SleepingBag.SleepingBagResetReason.Respawned, player);
					}
					if (sleepingBag2.HasFlag(global::BaseEntity.Flags.Reserved14))
					{
						sleepingBag2.Kill(global::BaseNetworkable.DestroyMode.None);
					}
					result = true;
				}
			}
		}
		return result;
	}

	// Token: 0x06002D29 RID: 11561 RVA: 0x0011E854 File Offset: 0x0011CA54
	public static void AddBagForPlayer(global::SleepingBag bag, ulong user, bool networkUpdate = true)
	{
		if (user == 0UL)
		{
			return;
		}
		List<global::SleepingBag> list;
		if (!global::SleepingBag.bagsPerPlayer.TryGetValue(user, out list))
		{
			list = new List<global::SleepingBag>();
			global::SleepingBag.bagsPerPlayer[user] = list;
		}
		if (!list.Contains(bag))
		{
			list.Add(bag);
			if (networkUpdate)
			{
				global::BasePlayer basePlayer = global::RelationshipManager.FindByID(user);
				if (basePlayer == null)
				{
					return;
				}
				basePlayer.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			}
		}
	}

	// Token: 0x06002D2A RID: 11562 RVA: 0x0011E8AC File Offset: 0x0011CAAC
	public static void RemoveBagForPlayer(global::SleepingBag bag, ulong user)
	{
		if (user == 0UL)
		{
			return;
		}
		List<global::SleepingBag> list;
		if (!global::SleepingBag.bagsPerPlayer.TryGetValue(user, out list))
		{
			return;
		}
		if (list.Remove(bag))
		{
			global::BasePlayer basePlayer = global::RelationshipManager.FindByID(user);
			if (basePlayer != null)
			{
				basePlayer.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			}
		}
		if (list.Count == 0)
		{
			global::SleepingBag.bagsPerPlayer.Remove(user);
		}
	}

	// Token: 0x06002D2B RID: 11563 RVA: 0x0011E8FC File Offset: 0x0011CAFC
	public static void OnBagChangedOwnership(global::SleepingBag bag, ulong oldUser)
	{
		if (bag.deployerUserID != oldUser)
		{
			global::SleepingBag.RemoveBagForPlayer(bag, oldUser);
			global::SleepingBag.AddBagForPlayer(bag, bag.deployerUserID, true);
		}
	}

	// Token: 0x06002D2C RID: 11564 RVA: 0x0011E91C File Offset: 0x0011CB1C
	public static void ClearTutorialBagsForPlayer(ulong userId)
	{
		if (userId == 0UL)
		{
			return;
		}
		List<global::SleepingBag> list;
		if (!global::SleepingBag.bagsPerPlayer.TryGetValue(userId, out list))
		{
			return;
		}
		List<global::SleepingBag> list2 = Facepunch.Pool.Get<List<global::SleepingBag>>();
		foreach (global::SleepingBag sleepingBag in global::SleepingBag.bagsPerPlayer[userId])
		{
			if (sleepingBag.net != null && sleepingBag.net.group != null && sleepingBag.net.group.restricted)
			{
				list2.Add(sleepingBag);
			}
		}
		foreach (global::SleepingBag sleepingBag2 in list2)
		{
			sleepingBag2.deployerUserID = 0UL;
			global::SleepingBag.RemoveBagForPlayer(sleepingBag2, userId);
		}
		Facepunch.Pool.FreeUnmanaged<global::SleepingBag>(ref list2);
	}

	// Token: 0x06002D2D RID: 11565 RVA: 0x0011EA00 File Offset: 0x0011CC00
	public static int GetSleepingBagCount(ulong userId)
	{
		if (userId == 0UL)
		{
			return 0;
		}
		List<global::SleepingBag> list;
		if (!global::SleepingBag.bagsPerPlayer.TryGetValue(userId, out list))
		{
			return 0;
		}
		return list.Count;
	}

	// Token: 0x06002D2E RID: 11566 RVA: 0x0011EA2C File Offset: 0x0011CC2C
	public static bool TrySpawnPlayer(global::BasePlayer player, NetworkableId sleepingBag, out string errorMessage)
	{
		if (!player.IsDead())
		{
			errorMessage = "Couldn't spawn - player is not dead!";
			return false;
		}
		if (!player.CanRespawn())
		{
			errorMessage = "You can't respawn again so quickly, wait a while";
			return false;
		}
		if (global::SleepingBag.SpawnPlayer(player, sleepingBag))
		{
			player.MarkRespawn(5f);
			errorMessage = null;
			return true;
		}
		errorMessage = "Couldn't spawn in sleeping bag!";
		return false;
	}

	// Token: 0x1700032A RID: 810
	// (get) Token: 0x06002D2F RID: 11567 RVA: 0x0011EA7C File Offset: 0x0011CC7C
	public bool IsTutorialBag
	{
		get
		{
			return this.net != null && this.net.group != null && this.net.group.restricted;
		}
	}

	// Token: 0x06002D30 RID: 11568 RVA: 0x0011EAA8 File Offset: 0x0011CCA8
	public virtual void SetUnlockTime(float newTime)
	{
		this.unlockTime = newTime;
	}

	// Token: 0x06002D31 RID: 11569 RVA: 0x0011EAB4 File Offset: 0x0011CCB4
	public void SetUnlockTimeForPlayer(ulong player, float time)
	{
		float a;
		this.playerCooldowns.TryGetValue(player, out a);
		this.playerCooldowns[player] = Mathf.Max(a, time);
	}

	// Token: 0x06002D32 RID: 11570 RVA: 0x0011EAE4 File Offset: 0x0011CCE4
	public void ResetUnlockTimeForPlayer(ulong player)
	{
		this.playerCooldowns.Remove(player);
	}

	// Token: 0x06002D33 RID: 11571 RVA: 0x0011EAF4 File Offset: 0x0011CCF4
	public static bool DestroyBag(ulong userID, NetworkableId sleepingBag)
	{
		bool result;
		using (PooledList<global::SleepingBag> pooledList = global::SleepingBag.FindForPlayer(userID, true))
		{
			global::SleepingBag sleepingBag2 = null;
			foreach (global::SleepingBag sleepingBag3 in pooledList)
			{
				if (sleepingBag3.net.ID == sleepingBag)
				{
					sleepingBag2 = sleepingBag3;
					break;
				}
			}
			if (sleepingBag2 == null)
			{
				result = false;
			}
			else if (Interface.CallHook("OnSleepingBagDestroy", sleepingBag2, userID) != null)
			{
				result = false;
			}
			else
			{
				global::SleepingBag.RemoveBagForPlayer(sleepingBag2, sleepingBag2.deployerUserID);
				sleepingBag2.deployerUserID = 0UL;
				if (sleepingBag2.HasFlag(global::BaseEntity.Flags.Reserved14))
				{
					sleepingBag2.Kill(global::BaseNetworkable.DestroyMode.None);
				}
				else
				{
					sleepingBag2.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
				}
				global::BasePlayer basePlayer = global::BasePlayer.FindByID(userID);
				if (basePlayer != null)
				{
					basePlayer.SendRespawnOptions();
					Interface.CallHook("OnSleepingBagDestroyed", sleepingBag2, userID);
					Facepunch.Rust.Analytics.Azure.OnBagUnclaimed(basePlayer, sleepingBag2);
				}
				result = true;
			}
		}
		return result;
	}

	// Token: 0x06002D34 RID: 11572 RVA: 0x0011EC08 File Offset: 0x0011CE08
	public static void ResetTimersForPlayer(global::BasePlayer player)
	{
		using (PooledList<global::SleepingBag> pooledList = global::SleepingBag.FindForPlayer(player.userID, true))
		{
			foreach (global::SleepingBag sleepingBag in pooledList)
			{
				sleepingBag.unlockTime = 0f;
				sleepingBag.ResetUnlockTimeForPlayer(player.userID);
			}
		}
	}

	// Token: 0x06002D35 RID: 11573 RVA: 0x0011EC94 File Offset: 0x0011CE94
	public virtual void GetSpawnPos(out Vector3 pos, out Quaternion rot)
	{
		pos = base.transform.position + this.spawnOffset;
		rot = Quaternion.Euler(0f, base.transform.rotation.eulerAngles.y, 0f);
	}

	// Token: 0x06002D36 RID: 11574 RVA: 0x0011ECEC File Offset: 0x0011CEEC
	public void SetPublic(bool isPublic)
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved3, isPublic, false, true);
	}

	// Token: 0x06002D37 RID: 11575 RVA: 0x0011ECFC File Offset: 0x0011CEFC
	public void SetDeployedBy(global::BasePlayer player)
	{
		if (player == null)
		{
			return;
		}
		if (base.isClient)
		{
			return;
		}
		this.deployerUserID = player.userID;
		global::SleepingBag.SetBagTimer(this, base.transform.position, global::SleepingBag.SleepingBagResetReason.Placed, player);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		this.notifyPlayerOnServerInit = true;
	}

	// Token: 0x06002D38 RID: 11576 RVA: 0x0011ED50 File Offset: 0x0011CF50
	public static void OnPlayerDeath(global::BasePlayer player)
	{
		using (PooledList<global::SleepingBag> pooledList = global::SleepingBag.FindForPlayer(player.userID, true))
		{
			foreach (global::SleepingBag bag in pooledList)
			{
				global::SleepingBag.SetBagTimer(bag, player.transform.position, global::SleepingBag.SleepingBagResetReason.Death, player);
			}
		}
	}

	// Token: 0x06002D39 RID: 11577 RVA: 0x0011EDD0 File Offset: 0x0011CFD0
	public static void SetBagTimer(global::SleepingBag bag, Vector3 position, global::SleepingBag.SleepingBagResetReason reason, global::BasePlayer forPlayer)
	{
		global::BaseGameMode activeGameMode = global::BaseGameMode.GetActiveGameMode(true);
		float? num = null;
		if (activeGameMode != null)
		{
			num = activeGameMode.EvaluateSleepingBagReset(bag, position, reason);
		}
		if (num != null)
		{
			bag.SetUnlockTime(UnityEngine.Time.realtimeSinceStartup + num.Value);
			return;
		}
		if (reason == global::SleepingBag.SleepingBagResetReason.Respawned && Vector3.Distance(position, bag.transform.position) <= ConVar.Server.respawnresetrange)
		{
			if (bag.perPlayerRespawnCooldown)
			{
				bag.SetUnlockTimeForPlayer(forPlayer.userID, UnityEngine.Time.realtimeSinceStartup + bag.EvaluatedSecondsBetweenReuses());
			}
			else
			{
				bag.SetUnlockTime(UnityEngine.Time.realtimeSinceStartup + bag.EvaluatedSecondsBetweenReuses());
			}
			bag.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
		if (reason == global::SleepingBag.SleepingBagResetReason.Placed)
		{
			float realtimeSinceStartup = UnityEngine.Time.realtimeSinceStartup;
			foreach (global::SleepingBag sleepingBag in (from x in global::SleepingBag.sleepingBags
			where x.deployerUserID != 0UL && x.deployerUserID == bag.deployerUserID && x.unlockTime > UnityEngine.Time.realtimeSinceStartup
			select x).ToArray<global::SleepingBag>())
			{
				if (bag.unlockTime > realtimeSinceStartup && Vector3.Distance(sleepingBag.transform.position, position) <= ConVar.Server.respawnresetrange)
				{
					realtimeSinceStartup = bag.unlockTime;
				}
			}
			float num2 = Mathf.Max(realtimeSinceStartup, UnityEngine.Time.realtimeSinceStartup + bag.EvaluatedSecondsBetweenReuses());
			if (forPlayer != null && forPlayer.IsInTutorial)
			{
				num2 = 0f;
			}
			bag.SetUnlockTime(num2);
			bag.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x06002D3A RID: 11578 RVA: 0x0011EF74 File Offset: 0x0011D174
	public override void ServerInit()
	{
		base.ServerInit();
		if (!global::SleepingBag.sleepingBags.Contains(this))
		{
			global::SleepingBag.sleepingBags.Add(this);
			if (this.deployerUserID != 0UL)
			{
				global::SleepingBag.AddBagForPlayer(this, this.deployerUserID, !Rust.Application.isLoadingSave);
			}
		}
		if (this.notifyPlayerOnServerInit)
		{
			this.notifyPlayerOnServerInit = false;
			this.NotifyPlayer(this.deployerUserID);
		}
	}

	// Token: 0x06002D3B RID: 11579 RVA: 0x0011EFD8 File Offset: 0x0011D1D8
	public override void OnPlaced(global::BasePlayer player)
	{
		this.SetDeployedBy(player);
	}

	// Token: 0x06002D3C RID: 11580 RVA: 0x0011EFE4 File Offset: 0x0011D1E4
	public override void OnParentChanging(global::BaseEntity oldParent, global::BaseEntity newParent)
	{
		base.OnParentChanging(oldParent, newParent);
		base.Invoke(new Action(this.DelayedPlayerNotify), 0.1f);
	}

	// Token: 0x06002D3D RID: 11581 RVA: 0x0011F008 File Offset: 0x0011D208
	private void DelayedPlayerNotify()
	{
		this.NotifyPlayer(this.deployerUserID);
	}

	// Token: 0x06002D3E RID: 11582 RVA: 0x0011F018 File Offset: 0x0011D218
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		global::SleepingBag.AddBagForPlayer(this, this.deployerUserID, !Rust.Application.isLoadingSave);
	}

	// Token: 0x06002D3F RID: 11583 RVA: 0x0011F034 File Offset: 0x0011D234
	private void NotifyPlayer(ulong id)
	{
		global::BasePlayer basePlayer = global::BasePlayer.FindByID(id);
		if (basePlayer != null && basePlayer.IsConnected)
		{
			basePlayer.SendRespawnOptions();
		}
	}

	// Token: 0x06002D40 RID: 11584 RVA: 0x0011F060 File Offset: 0x0011D260
	public override void DoServerDestroy()
	{
		base.DoServerDestroy();
		global::SleepingBag.sleepingBags.RemoveAll((global::SleepingBag x) => x == this);
		global::SleepingBag.RemoveBagForPlayer(this, this.deployerUserID);
		this.NotifyPlayer(this.deployerUserID);
	}

	// Token: 0x06002D41 RID: 11585 RVA: 0x0011F098 File Offset: 0x0011D298
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		using (TimeWarning.New("SleepingBag.Save", 0))
		{
			info.msg.sleepingBag = Facepunch.Pool.Get<ProtoBuf.SleepingBag>();
			info.msg.sleepingBag.name = this.niceName;
			if (info.forDisk)
			{
				info.msg.sleepingBag.deployerID = this.deployerUserID;
			}
			else
			{
				info.msg.sleepingBag.clientAssigned = (this.deployerUserID == info.forConnection.userid);
				info.msg.sleepingBag.isAssigned = (this.deployerUserID > 0UL);
			}
			if (global::SleepingBag.UseTeamLabels)
			{
				if (global::RelationshipManager.ServerInstance != null && info.forConnection != null)
				{
					try
					{
						global::RelationshipManager.PlayerTeam playerTeam = global::RelationshipManager.ServerInstance.FindPlayersTeam(this.deployerUserID);
						global::BasePlayer basePlayer = global::BasePlayer.FindAwakeOrSleepingByID(this.deployerUserID);
						if (playerTeam != null || (basePlayer != null && info.forConnection == basePlayer.Connection))
						{
							if (info.forConnection.userid != 0UL && basePlayer != null)
							{
								string displayName = basePlayer.displayName;
								if (this.deployerUserID == info.forConnection.userid)
								{
									info.msg.sleepingBag.teamMemberName = displayName;
								}
								else
								{
									List<ulong> members = playerTeam.members;
									if (members.Count > 0 && members.Contains(info.forConnection.userid))
									{
										info.msg.sleepingBag.teamMemberName = displayName;
									}
									else
									{
										info.msg.sleepingBag.teamMemberName = "";
									}
								}
							}
						}
						else
						{
							info.msg.sleepingBag.teamMemberName = "";
						}
						return;
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						return;
					}
				}
				info.msg.sleepingBag.teamMemberName = "";
			}
		}
	}

	// Token: 0x06002D42 RID: 11586 RVA: 0x0011F2AC File Offset: 0x0011D4AC
	public override bool CanUseNetworkCache(Connection connection)
	{
		return false;
	}

	// Token: 0x06002D43 RID: 11587 RVA: 0x0011F2B0 File Offset: 0x0011D4B0
	public override bool ShouldUseCastNoClipChecks()
	{
		return true;
	}

	// Token: 0x06002D44 RID: 11588 RVA: 0x0011F2B4 File Offset: 0x0011D4B4
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void Rename(global::BaseEntity.RPCMessage msg)
	{
		if (!msg.player.CanInteract())
		{
			return;
		}
		string text = msg.read.String(256, false);
		if (Interface.CallHook("CanRenameBed", msg.player, this, text) != null)
		{
			return;
		}
		text = global::WordFilter.Filter(text);
		if (string.IsNullOrEmpty(text))
		{
			text = "Unnamed Sleeping Bag";
		}
		if (text.Length > 24)
		{
			text = text.Substring(0, 22) + "..";
		}
		this.niceName = text;
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		this.NotifyPlayer(this.deployerUserID);
	}

	// Token: 0x06002D45 RID: 11589 RVA: 0x0011F344 File Offset: 0x0011D544
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void AssignToFriend(global::BaseEntity.RPCMessage msg)
	{
		if (!msg.player.CanInteract())
		{
			return;
		}
		if (this.deployerUserID != msg.player.userID)
		{
			return;
		}
		if (!this.canReassignToFriends)
		{
			return;
		}
		ulong num = msg.read.UInt64();
		if (num == 0UL)
		{
			return;
		}
		if (Interface.CallHook("CanAssignBed", msg.player, this, num) != null)
		{
			return;
		}
		if (ConVar.Server.max_sleeping_bags > 0)
		{
			global::SleepingBag.CanAssignBedResult? canAssignBedResult = global::SleepingBag.CanAssignBed(msg.player, this, num, 1, 0, null);
			if (canAssignBedResult != null)
			{
				global::BasePlayer basePlayer = global::RelationshipManager.FindByID(num);
				if (canAssignBedResult.Value.Result == global::SleepingBag.BagResultType.TooManyBags)
				{
					if (basePlayer == null)
					{
						msg.player.ShowToast(global::GameTip.Styles.Error, this.cannotAssignBedNoPlayerPhrase, false, Array.Empty<string>());
					}
					else
					{
						string playerNameStreamSafe = global::NameHelper.GetPlayerNameStreamSafe(msg.player, basePlayer);
						msg.player.ShowToast(global::GameTip.Styles.Error, this.cannotAssignBedPhrase, false, new string[]
						{
							playerNameStreamSafe
						});
					}
				}
				else if (canAssignBedResult.Value.Result == global::SleepingBag.BagResultType.BagBlocked)
				{
					msg.player.ShowToast(global::GameTip.Styles.Error, this.bedAssigningBlocked, false, Array.Empty<string>());
				}
				else if (canAssignBedResult.Value.Result == global::SleepingBag.BagResultType.TargetIsPlayingTutorial)
				{
					msg.player.ShowToast(global::GameTip.Styles.Error, global::SleepingBag.tutorialPhrase, false, Array.Empty<string>());
				}
				else
				{
					global::SleepingBag.CanAssignBedResult value;
					if (basePlayer != null)
					{
						global::BasePlayer basePlayer2 = basePlayer;
						global::GameTip.Styles style = global::GameTip.Styles.Blue_Long;
						Translate.Phrase phrase = this.assignedBagPhrase;
						bool overlay = false;
						string[] array = new string[2];
						int num2 = 0;
						value = canAssignBedResult.Value;
						array[num2] = value.Count.ToString();
						int num3 = 1;
						value = canAssignBedResult.Value;
						array[num3] = value.Max.ToString();
						basePlayer2.ShowToast(style, phrase, overlay, array);
					}
					global::BasePlayer player = msg.player;
					global::GameTip.Styles style2 = global::GameTip.Styles.Blue_Long;
					Translate.Phrase phrase2 = global::SleepingBag.bagLimitPhrase;
					bool overlay2 = false;
					string[] array2 = new string[2];
					array2[0] = (global::SleepingBag.GetSleepingBagCount(msg.player.userID) - 1).ToString();
					int num4 = 1;
					value = canAssignBedResult.Value;
					array2[num4] = value.Max.ToString();
					player.ShowToast(style2, phrase2, overlay2, array2);
					base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
				}
				if (canAssignBedResult.Value.Result != global::SleepingBag.BagResultType.Ok)
				{
					return;
				}
			}
		}
		ulong num5 = this.deployerUserID;
		this.deployerUserID = num;
		global::SleepingBag.OnBagChangedOwnership(this, num5);
		this.NotifyPlayer(num5);
		this.NotifyPlayer(this.deployerUserID);
		Facepunch.Rust.Analytics.Azure.OnSleepingBagAssigned(msg.player, this, num);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06002D46 RID: 11590 RVA: 0x0011F584 File Offset: 0x0011D784
	[ServerVar]
	public static void AssignToPlayer(ConsoleSystem.Arg arg)
	{
		global::BasePlayer basePlayer = arg.Player();
		NetworkableId entityID = arg.GetEntityID(0, default(NetworkableId));
		global::SleepingBag sleepingBag = global::BaseNetworkable.serverEntities.Find(entityID) as global::SleepingBag;
		ulong num = sleepingBag.deployerUserID;
		sleepingBag.deployerUserID = basePlayer.userID.Get();
		global::SleepingBag.OnBagChangedOwnership(sleepingBag, num);
		sleepingBag.NotifyPlayer(num);
		sleepingBag.NotifyPlayer(sleepingBag.deployerUserID);
		sleepingBag.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06002D47 RID: 11591 RVA: 0x0011F5F4 File Offset: 0x0011D7F4
	[ServerVar]
	public static void ClearFromPlayer(ConsoleSystem.Arg arg)
	{
		NetworkableId entityID = arg.GetEntityID(0, default(NetworkableId));
		global::SleepingBag sleepingBag = global::BaseNetworkable.serverEntities.Find(entityID) as global::SleepingBag;
		ulong num = sleepingBag.deployerUserID;
		sleepingBag.deployerUserID = 0UL;
		global::SleepingBag.RemoveBagForPlayer(sleepingBag, num);
		sleepingBag.NotifyPlayer(num);
		sleepingBag.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06002D48 RID: 11592 RVA: 0x0011F648 File Offset: 0x0011D848
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public virtual void RPC_MakePublic(global::BaseEntity.RPCMessage msg)
	{
		if (!this.canBePublic)
		{
			return;
		}
		if (!msg.player.CanInteract())
		{
			return;
		}
		if (this.deployerUserID != msg.player.userID && !msg.player.CanBuild())
		{
			return;
		}
		bool flag = msg.read.Bit();
		if (flag == this.IsPublic())
		{
			return;
		}
		if (Interface.CallHook("CanSetBedPublic", msg.player, this) != null)
		{
			return;
		}
		this.SetPublic(flag);
		if (!this.IsPublic())
		{
			if (ConVar.Server.max_sleeping_bags > 0)
			{
				global::SleepingBag.CanAssignBedResult? canAssignBedResult = global::SleepingBag.CanAssignBed(msg.player, this, msg.player.userID, 1, 0, this);
				if (canAssignBedResult != null)
				{
					if (canAssignBedResult.Value.Result == global::SleepingBag.BagResultType.Ok)
					{
						global::BasePlayer player = msg.player;
						global::GameTip.Styles style = global::GameTip.Styles.Blue_Long;
						Translate.Phrase phrase = global::SleepingBag.bagLimitPhrase;
						bool overlay = false;
						string[] array = new string[2];
						int num = 0;
						global::SleepingBag.CanAssignBedResult value = canAssignBedResult.Value;
						array[num] = value.Count.ToString();
						int num2 = 1;
						value = canAssignBedResult.Value;
						array[num2] = value.Max.ToString();
						player.ShowToast(style, phrase, overlay, array);
					}
					else
					{
						global::BasePlayer player2 = msg.player;
						global::GameTip.Styles style2 = global::GameTip.Styles.Blue_Long;
						Translate.Phrase phrase2 = this.cannotMakeBedPhrase;
						bool overlay2 = false;
						string[] array2 = new string[2];
						int num3 = 0;
						global::SleepingBag.CanAssignBedResult value = canAssignBedResult.Value;
						array2[num3] = value.Count.ToString();
						int num4 = 1;
						value = canAssignBedResult.Value;
						array2[num4] = value.Max.ToString();
						player2.ShowToast(style2, phrase2, overlay2, array2);
					}
					if (canAssignBedResult.Value.Result != global::SleepingBag.BagResultType.Ok)
					{
						return;
					}
				}
			}
			ulong num5 = this.deployerUserID;
			this.deployerUserID = msg.player.userID;
			global::SleepingBag.OnBagChangedOwnership(this, num5);
			this.NotifyPlayer(num5);
			this.NotifyPlayer(this.deployerUserID);
			Facepunch.Rust.Analytics.Azure.OnSleepingBagAssigned(msg.player, this, this.deployerUserID = msg.player.userID);
		}
		else
		{
			Facepunch.Rust.Analytics.Azure.OnSleepingBagAssigned(msg.player, this, 0UL);
		}
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06002D49 RID: 11593 RVA: 0x0011F828 File Offset: 0x0011DA28
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void RPC_MakeBed(global::BaseEntity.RPCMessage msg)
	{
		if (!this.canBePublic || !this.IsPublic())
		{
			return;
		}
		if (!msg.player.CanInteract())
		{
			return;
		}
		if (ConVar.Server.max_sleeping_bags > 0)
		{
			global::SleepingBag.CanAssignBedResult? canAssignBedResult = global::SleepingBag.CanAssignBed(msg.player, this, msg.player.userID, 1, 0, this);
			if (canAssignBedResult != null)
			{
				if (canAssignBedResult.Value.Result != global::SleepingBag.BagResultType.Ok)
				{
					msg.player.ShowToast(global::GameTip.Styles.Red_Normal, this.cannotMakeBedPhrase, false, Array.Empty<string>());
				}
				else
				{
					global::BasePlayer player = msg.player;
					global::GameTip.Styles style = global::GameTip.Styles.Blue_Long;
					Translate.Phrase phrase = global::SleepingBag.bagLimitPhrase;
					bool overlay = false;
					string[] array = new string[2];
					int num = 0;
					global::SleepingBag.CanAssignBedResult value = canAssignBedResult.Value;
					array[num] = value.Count.ToString();
					int num2 = 1;
					value = canAssignBedResult.Value;
					array[num2] = value.Max.ToString();
					player.ShowToast(style, phrase, overlay, array);
				}
				if (canAssignBedResult.Value.Result != global::SleepingBag.BagResultType.Ok)
				{
					return;
				}
			}
		}
		ulong num3 = this.deployerUserID;
		this.deployerUserID = msg.player.userID;
		global::SleepingBag.OnBagChangedOwnership(this, num3);
		this.NotifyPlayer(num3);
		this.NotifyPlayer(this.deployerUserID);
		Interface.CallHook("OnBedMade", this, msg.player);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06002D4A RID: 11594 RVA: 0x0011F958 File Offset: 0x0011DB58
	protected virtual void PostPlayerSpawn(global::BasePlayer p)
	{
		p.SendRespawnOptions();
		if (ConVar.Debugging.bag_respawn_parenting && base.HasParent())
		{
			global::BaseEntity parentEntity = base.GetParentEntity();
			if (parentEntity is global::PlayerBoat)
			{
				p.SetParent(parentEntity, true, false);
			}
		}
	}

	// Token: 0x06002D4B RID: 11595 RVA: 0x0011F994 File Offset: 0x0011DB94
	public virtual RespawnInformation.SpawnOptions.RespawnState GetRespawnState(ulong userID)
	{
		if (global::WaterLevel.Test(base.transform.position, true, false, null))
		{
			return RespawnInformation.SpawnOptions.RespawnState.Underwater;
		}
		if (global::TriggerNoRespawnZone.InAnyNoRespawnZone(base.transform.position))
		{
			return RespawnInformation.SpawnOptions.RespawnState.InNoRespawnZone;
		}
		return RespawnInformation.SpawnOptions.RespawnState.OK;
	}

	// Token: 0x06002D4C RID: 11596 RVA: 0x0011F9C4 File Offset: 0x0011DBC4
	public virtual bool IsMobile()
	{
		global::BaseEntity parentEntity = base.GetParentEntity();
		return (parentEntity != null && (parentEntity is global::BaseVehicle || parentEntity is global::BoatBuildingBlock)) || this.RespawnType == RespawnInformation.SpawnOptions.RespawnType.Camper;
	}

	// Token: 0x06002D4D RID: 11597 RVA: 0x0011F9FC File Offset: 0x0011DBFC
	public override string Admin_Who()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(base.Admin_Who());
		stringBuilder.AppendLine(string.Format("Assigned bag ID: {0}", this.deployerUserID));
		stringBuilder.AppendLine("Assigned player name: " + ConVar.Admin.GetPlayerName(this.deployerUserID));
		stringBuilder.AppendLine("Bag Name:" + this.niceName);
		return stringBuilder.ToString();
	}

	// Token: 0x06002D4E RID: 11598 RVA: 0x0011FA70 File Offset: 0x0011DC70
	public override void OnDeployableCorpseSpawned(global::BaseEntity corpse)
	{
		base.OnDeployableCorpseSpawned(corpse);
		global::SleepingBag sleepingBag = corpse as global::SleepingBag;
		if (sleepingBag != null)
		{
			sleepingBag.deployerUserID = this.deployerUserID;
			sleepingBag.niceName = this.niceName;
			sleepingBag.SetFlag(global::BaseEntity.Flags.Reserved14, true, false, true);
			global::SleepingBag.AddBagForPlayer(sleepingBag, this.deployerUserID, true);
		}
	}

	// Token: 0x06002D4F RID: 11599 RVA: 0x0011FAC4 File Offset: 0x0011DCC4
	public override bool ShouldDropDeployableCorpse(global::HitInfo info)
	{
		return base.ShouldDropDeployableCorpse(info) && !base.HasFlag(global::BaseEntity.Flags.Reserved14);
	}

	// Token: 0x06002D50 RID: 11600 RVA: 0x0011FAE4 File Offset: 0x0011DCE4
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.sleepingBag != null)
		{
			this.niceName = info.msg.sleepingBag.name;
			if (base.isServer)
			{
				this.deployerUserID = info.msg.sleepingBag.deployerID;
			}
		}
	}

	// Token: 0x06002D51 RID: 11601 RVA: 0x0011FB3C File Offset: 0x0011DD3C
	protected override bool ShouldDisplayPickupOption(global::BasePlayer player)
	{
		return (base.ShouldDisplayPickupOption(player) && Rust.Safety.Check.IsAuthorisedToBuild(player, true, 1f)) || (base.ShouldDisplayPickupOption(player) && player.userID == this.deployerUserID);
	}

	// Token: 0x04001916 RID: 6422
	[ReplicatedVar]
	public static bool UseTeamLabels = true;

	// Token: 0x04001917 RID: 6423
	[NonSerialized]
	public ulong deployerUserID;

	// Token: 0x04001918 RID: 6424
	public GameObject renameDialog;

	// Token: 0x04001919 RID: 6425
	public GameObject assignDialog;

	// Token: 0x0400191A RID: 6426
	public float secondsBetweenReuses = 300f;

	// Token: 0x0400191B RID: 6427
	public bool perPlayerRespawnCooldown;

	// Token: 0x0400191C RID: 6428
	private Dictionary<ulong, float> playerCooldowns = new Dictionary<ulong, float>();

	// Token: 0x0400191D RID: 6429
	public string niceName = "Unnamed Bag";

	// Token: 0x0400191E RID: 6430
	public Vector3 spawnOffset = Vector3.zero;

	// Token: 0x0400191F RID: 6431
	public RespawnInformation.SpawnOptions.RespawnType RespawnType = RespawnInformation.SpawnOptions.RespawnType.SleepingBag;

	// Token: 0x04001920 RID: 6432
	public bool isStatic;

	// Token: 0x04001921 RID: 6433
	public bool canBePublic;

	// Token: 0x04001922 RID: 6434
	public bool canReassignToFriends = true;

	// Token: 0x04001923 RID: 6435
	public const global::BaseEntity.Flags IsPublicFlag = global::BaseEntity.Flags.Reserved3;

	// Token: 0x04001924 RID: 6436
	public const global::BaseEntity.Flags DestroyAfterUseFlag = global::BaseEntity.Flags.Reserved14;

	// Token: 0x04001925 RID: 6437
	public static Translate.Phrase bagLimitPhrase = new Translate.Phrase("bag_limit_update", "You are now at {0}/{1} bags");

	// Token: 0x04001926 RID: 6438
	public static Translate.Phrase bagLimitReachedPhrase = new Translate.Phrase("bag_limit_reached", "You have reached your bag limit!");

	// Token: 0x04001927 RID: 6439
	public static Translate.Phrase teammateBagPhrase = new Translate.Phrase("teammate_bag", "{0}'s bag");

	// Token: 0x04001928 RID: 6440
	public Translate.Phrase assignOtherBagPhrase = new Translate.Phrase("assigned_other_bag_limit", "You have assigned {0} a bag, they are now at {0}/{1} bags");

	// Token: 0x04001929 RID: 6441
	public Translate.Phrase assignedBagPhrase = new Translate.Phrase("assigned_bag_limit", "You have been assigned a bag, you are now at {0}/{1} bags");

	// Token: 0x0400192A RID: 6442
	public Translate.Phrase cannotAssignBedNoPlayerPhrase = new Translate.Phrase("cannot_assign_bag_limit_noplayer", "You cannot assign a bag to this player, they have reached their bag limit!");

	// Token: 0x0400192B RID: 6443
	public Translate.Phrase cannotAssignBedPhrase = new Translate.Phrase("cannot_assign_bag_limit", "You cannot assign {0} a bag, they have reached their bag limit!");

	// Token: 0x0400192C RID: 6444
	public Translate.Phrase cannotMakeBedPhrase = new Translate.Phrase("cannot_make_bed_limit", "You cannot take ownership of the bed, you are at your bag limit");

	// Token: 0x0400192D RID: 6445
	public Translate.Phrase bedAssigningBlocked = new Translate.Phrase("bag_assign_blocked", "That player has blocked bag assignment");

	// Token: 0x0400192E RID: 6446
	public static Translate.Phrase tutorialPhrase = new Translate.Phrase("bag_assign_tutorial", "Cannot assign bags to players mid-tutorial");

	// Token: 0x0400192F RID: 6447
	public float unlockTime;

	// Token: 0x04001930 RID: 6448
	public static List<global::SleepingBag> sleepingBags = new List<global::SleepingBag>();

	// Token: 0x04001931 RID: 6449
	private bool notifyPlayerOnServerInit;

	// Token: 0x04001932 RID: 6450
	private static Dictionary<ulong, List<global::SleepingBag>> bagsPerPlayer = new Dictionary<ulong, List<global::SleepingBag>>();

	// Token: 0x020002B0 RID: 688
	public enum BagAssignMode
	{
		// Token: 0x04001934 RID: 6452
		Allowed,
		// Token: 0x04001935 RID: 6453
		TeamAndFriendlyContacts,
		// Token: 0x04001936 RID: 6454
		None,
		// Token: 0x04001937 RID: 6455
		LAST = 2
	}

	// Token: 0x020002B1 RID: 689
	public enum BagResultType
	{
		// Token: 0x04001939 RID: 6457
		Ok,
		// Token: 0x0400193A RID: 6458
		TooManyBags,
		// Token: 0x0400193B RID: 6459
		BagBlocked,
		// Token: 0x0400193C RID: 6460
		TargetIsPlayingTutorial
	}

	// Token: 0x020002B2 RID: 690
	public struct CanAssignBedResult
	{
		// Token: 0x0400193D RID: 6461
		public global::SleepingBag.BagResultType Result;

		// Token: 0x0400193E RID: 6462
		public int Count;

		// Token: 0x0400193F RID: 6463
		public int Max;
	}

	// Token: 0x020002B3 RID: 691
	public enum SleepingBagResetReason
	{
		// Token: 0x04001941 RID: 6465
		Respawned,
		// Token: 0x04001942 RID: 6466
		Placed,
		// Token: 0x04001943 RID: 6467
		Death
	}
}
