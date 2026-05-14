using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Facepunch.Extend;
using Facepunch.Rust;
using Oxide.Core;
using Rust;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000C7D RID: 3197
[CreateAssetMenu(menuName = "Rust/Missions/Base Mission")]
public class BaseMission : global::BaseScriptableObject
{
	// Token: 0x06005C7B RID: 23675 RVA: 0x0020B5D0 File Offset: 0x002097D0
	public static Translate.Phrase GetPhraseForFailureReason(global::BaseMission.MissionFailReason reason)
	{
		switch (reason)
		{
		case global::BaseMission.MissionFailReason.TimeOut:
			return global::BaseMission.missionFailedReason_Timeout;
		case global::BaseMission.MissionFailReason.Disconnect:
			return global::BaseMission.missionFailedReason_Disconnect;
		case global::BaseMission.MissionFailReason.ResetPlayerState:
			return global::BaseMission.missionFailedReason_PlayerStateReset;
		case global::BaseMission.MissionFailReason.Abandon:
			return global::BaseMission.missionFailedReason_Abandon;
		case global::BaseMission.MissionFailReason.ObjectiveFailed:
			return global::BaseMission.missionFailedReason_ObjectiveFailed;
		case global::BaseMission.MissionFailReason.DeepSeaClosed:
			return global::BaseMission.missionFailedReason_DeepSeaClosed;
		default:
			return string.Format("Unhandled reason: {0}", reason);
		}
	}

	// Token: 0x17000732 RID: 1842
	// (get) Token: 0x06005C7C RID: 23676 RVA: 0x0020B638 File Offset: 0x00209838
	public uint id
	{
		get
		{
			if (this.previousShortname != this.shortname)
			{
				this.previousShortname = this.shortname;
				this._id = this.shortname.ManifestHash();
			}
			return this._id;
		}
	}

	// Token: 0x06005C7D RID: 23677 RVA: 0x0020B670 File Offset: 0x00209870
	public static void PlayerDisconnected(global::BasePlayer player)
	{
		if (player.IsNpc)
		{
			return;
		}
		global::BaseMission.MissionInstance missionInstance;
		if (!player.TryGetActiveMissionInstance(out missionInstance))
		{
			return;
		}
		global::BaseMission mission = missionInstance.GetMission();
		if (mission.spawnMissionEntityDefinitions.Length != 0)
		{
			mission.MissionFailed(missionInstance, player, global::BaseMission.MissionFailReason.Disconnect, true);
		}
	}

	// Token: 0x17000733 RID: 1843
	// (get) Token: 0x06005C7E RID: 23678 RVA: 0x0020B6AC File Offset: 0x002098AC
	public bool isRepeatable
	{
		get
		{
			return this.repeatDelaySecondsSuccess >= 0 || this.repeatDelaySecondsFailed >= 0;
		}
	}

	// Token: 0x06005C7F RID: 23679 RVA: 0x0020B6C8 File Offset: 0x002098C8
	private void OnEnable()
	{
		global::BaseMission.PositionGenerator[] array = this.positionGenerators;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].CacheDistanceValues();
		}
	}

	// Token: 0x06005C80 RID: 23680 RVA: 0x0020B6F4 File Offset: 0x002098F4
	public bool TryGetPositionGenerator(string identifier, out global::BaseMission.PositionGenerator positionGenerator)
	{
		if (this.positionGeneratorMap == null)
		{
			this.positionGeneratorMap = new Dictionary<string, global::BaseMission.PositionGenerator>();
			foreach (global::BaseMission.PositionGenerator positionGenerator2 in this.positionGenerators)
			{
				this.positionGeneratorMap.Add(positionGenerator2.identifier, positionGenerator2);
			}
		}
		positionGenerator = null;
		return this.positionGeneratorMap.TryGetValue(identifier, out positionGenerator);
	}

	// Token: 0x06005C81 RID: 23681 RVA: 0x0020B750 File Offset: 0x00209950
	public List<global::BaseMission.RewardsList> GetRewardChoices()
	{
		if (ConVar.Server.Era == Era.None)
		{
			return this.defaultRewardChoices;
		}
		if (this.eraSpecificRewardChoices != null)
		{
			foreach (global::BaseMission.EraSpecificRewards eraSpecificRewards in this.eraSpecificRewardChoices)
			{
				if (eraSpecificRewards.eras != null)
				{
					foreach (Era era in eraSpecificRewards.eras)
					{
						if ((era == ConVar.Server.Era || era == Era.Any) && eraSpecificRewards.rewardChoices != null)
						{
							return eraSpecificRewards.rewardChoices;
						}
					}
				}
			}
		}
		return this.defaultRewardChoices;
	}

	// Token: 0x06005C82 RID: 23682 RVA: 0x0020B800 File Offset: 0x00209A00
	public bool HasRewards()
	{
		List<global::BaseMission.RewardsList> rewardChoices = this.GetRewardChoices();
		for (int i = 0; i < rewardChoices.Count; i++)
		{
			if (rewardChoices[i].rewards.Count > 0)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06005C83 RID: 23683 RVA: 0x0020B83C File Offset: 0x00209A3C
	public bool TryGetRewardsForChoice(int choice, out List<global::BaseMission.MissionReward> rewards)
	{
		rewards = null;
		if (ConVar.Server.Era == Era.None)
		{
			return this.TryGetDefaultRewardsForChoice(choice, out rewards);
		}
		if (this.eraSpecificRewardChoices != null)
		{
			foreach (global::BaseMission.EraSpecificRewards eraSpecificRewards in this.eraSpecificRewardChoices)
			{
				if (eraSpecificRewards.eras != null)
				{
					Era[] eras = eraSpecificRewards.eras;
					int i = 0;
					while (i < eras.Length)
					{
						Era era = eras[i];
						if ((era == ConVar.Server.Era || era == Era.Any) && eraSpecificRewards.rewardChoices != null)
						{
							if (choice < 0 || choice >= eraSpecificRewards.rewardChoices.Count)
							{
								Debug.LogError(string.Format("Cannot retrieve {0} era mission rewards from mission {1} for choice ({2}) as this is out of bounds of choices count ({3})", new object[]
								{
									era,
									base.name,
									choice,
									eraSpecificRewards.rewardChoices.Count
								}), this);
								return false;
							}
							rewards = eraSpecificRewards.rewardChoices[choice].rewards;
							return rewards != null && rewards.Count > 0;
						}
						else
						{
							i++;
						}
					}
				}
			}
		}
		return this.TryGetDefaultRewardsForChoice(choice, out rewards);
	}

	// Token: 0x06005C84 RID: 23684 RVA: 0x0020B984 File Offset: 0x00209B84
	private bool TryGetDefaultRewardsForChoice(int choice, out List<global::BaseMission.MissionReward> rewards)
	{
		rewards = null;
		if (this.defaultRewardChoices == null || this.defaultRewardChoices.Count == 0)
		{
			return false;
		}
		if (choice < 0 || choice >= this.defaultRewardChoices.Count)
		{
			Debug.LogError(string.Format("Cannot retrieve mission rewards from mission {0} for choice ({1}) as this is out of bounds of choices count ({2})", base.name, choice, this.defaultRewardChoices.Count), this);
			return false;
		}
		rewards = this.defaultRewardChoices[choice].rewards;
		return rewards != null && rewards.Count > 0;
	}

	// Token: 0x06005C85 RID: 23685 RVA: 0x0020BA10 File Offset: 0x00209C10
	public void Server_UpdateMissionValidState(NetworkableId providerNetId, out bool isValid)
	{
		using (TimeWarning.New("BaseMission.Server_IsMissionValid", 0))
		{
			global::BaseMission.MissionIdentifierData missionIdentifierData = new global::BaseMission.MissionIdentifierData(this, providerNetId);
			global::BaseMission.validStatesToProcess.Remove(missionIdentifierData);
			global::BaseMission.MissionValidStateData missionValidStateData;
			if (global::BaseMission.server_missionInstanceValidStates.TryGetValue(missionIdentifierData, out missionValidStateData))
			{
				if (missionValidStateData.lastUpdateFrame == UnityEngine.Time.frameCount)
				{
					isValid = missionValidStateData.isValid;
					return;
				}
				Facepunch.Pool.Free<global::BaseMission.MissionInstance>(ref missionValidStateData.missionInstance);
			}
			global::BaseMission.MissionInstance missionInstance = Facepunch.Pool.Get<global::BaseMission.MissionInstance>();
			missionInstance.providerID = new NetworkableId(providerNetId.Value);
			missionInstance.missionID = this.id;
			missionInstance.status = global::BaseMission.MissionStatus.Pending;
			global::BaseMission.server_missionInstanceValidStates[missionIdentifierData] = new global::BaseMission.MissionValidStateData(missionInstance, false, UnityEngine.Time.frameCount);
			isValid = false;
			if (global::BaseMission.missionsenabled)
			{
				using (TimeWarning.New("BaseMission.Server_IsMissionValid - gamemode", 0))
				{
					global::BaseGameMode activeGameMode = global::BaseGameMode.GetActiveGameMode(true);
					if (activeGameMode != null)
					{
						if (activeGameMode.HasBlockedMission(this))
						{
							return;
						}
						if (this.requiredGameModeTags.Length != 0 && !activeGameMode.HasAnyGameModeTag(this.requiredGameModeTags))
						{
							return;
						}
					}
				}
				using (TimeWarning.New("BaseMission.Server_IsMissionValid - positionGenerators", 0))
				{
					foreach (global::BaseMission.PositionGenerator positionGenerator in this.positionGenerators)
					{
						Vector3 vector;
						if (!positionGenerator.TryGetPosition(missionInstance, out vector, 0))
						{
							global::BaseMission.blockedPoints.Remove(missionInstance);
							return;
						}
						missionInstance.missionPoints.Add(positionGenerator.identifier, vector);
						if (positionGenerator.positionsAreExclusive)
						{
							global::BaseMission.AddPositionBlocker(missionInstance, vector);
						}
					}
				}
				using (TimeWarning.New("BaseMission.Server_IsMissionValid - objectives", 0))
				{
					for (int j = 0; j < this.objectives.Length; j++)
					{
						if (!this.objectives[j].Get().IsObjectiveValid(j, missionInstance))
						{
							global::BaseMission.blockedPoints.Remove(missionInstance);
							return;
						}
					}
				}
				global::BaseMission.server_missionInstanceValidStates[missionIdentifierData] = new global::BaseMission.MissionValidStateData(missionInstance, true, UnityEngine.Time.frameCount);
				isValid = true;
			}
		}
	}

	// Token: 0x06005C86 RID: 23686 RVA: 0x0020BC80 File Offset: 0x00209E80
	public static void AddPositionBlocker(global::BaseMission.MissionInstance missionInstance, Vector3 point)
	{
		if (missionInstance.status != global::BaseMission.MissionStatus.Pending && !missionInstance.IsActive())
		{
			Debug.LogError(string.Format("Cannot add point {0} for mission {1} to blocked points due to status being: {2}", point, missionInstance.GetMission().name, missionInstance.status), missionInstance.GetMission());
			return;
		}
		ListHashSet<Vector3> listHashSet;
		if (!global::BaseMission.blockedPoints.TryGetValue(missionInstance, out listHashSet) || listHashSet == null)
		{
			global::BaseMission.blockedPoints[missionInstance] = Facepunch.Pool.Get<ListHashSet<Vector3>>();
		}
		global::BaseMission.blockedPoints[missionInstance].TryAdd(point);
	}

	// Token: 0x06005C87 RID: 23687 RVA: 0x0020BD04 File Offset: 0x00209F04
	public static void RemovePositionBlockers(global::BaseMission.MissionInstance missionInstance)
	{
		ListHashSet<Vector3> listHashSet;
		if (!global::BaseMission.blockedPoints.TryGetValue(missionInstance, out listHashSet))
		{
			return;
		}
		Facepunch.Pool.FreeUnmanaged<Vector3>(ref listHashSet);
		global::BaseMission.blockedPoints.Remove(missionInstance);
	}

	// Token: 0x06005C88 RID: 23688 RVA: 0x0020BD34 File Offset: 0x00209F34
	public static void DoMissionEffect(string effectString, global::BasePlayer assignee)
	{
		global::Effect effect = new global::Effect();
		effect.Init(global::Effect.Type.Generic, assignee, global::StringPool.Get("head"), Vector3.zero, Vector3.forward, null);
		effect.pooledString = effectString;
		global::EffectNetwork.Send(effect, assignee.net.connection);
	}

	// Token: 0x06005C89 RID: 23689 RVA: 0x0020BD70 File Offset: 0x00209F70
	public virtual void MissionStart(global::BaseMission.MissionInstance instance, global::BasePlayer assignee)
	{
		if (Interface.CallHook("OnMissionStart", this, instance, assignee) != null)
		{
			return;
		}
		for (int i = 0; i < this.objectives.Length; i++)
		{
			this.objectives[i].Get().MissionStarted(i, instance, assignee);
		}
		if (this.acceptEffect.isValid)
		{
			global::BaseMission.DoMissionEffect(this.acceptEffect.resourcePath, assignee);
		}
		foreach (global::BaseMission.MissionEntityEntry missionEntityEntry in this.spawnMissionEntityDefinitions)
		{
			if (missionEntityEntry.spawnOnMissionStart)
			{
				instance.GetSpawnedMissionEntity(missionEntityEntry.identifier, assignee);
			}
		}
		Interface.CallHook("OnMissionStarted", this, instance, assignee);
	}

	// Token: 0x06005C8A RID: 23690 RVA: 0x0020BE14 File Offset: 0x0020A014
	public void CheckObjectives(global::BaseMission.MissionInstance instance, global::BasePlayer assignee)
	{
		if (instance.status != global::BaseMission.MissionStatus.Active)
		{
			return;
		}
		bool flag = true;
		for (int i = 0; i < this.objectives.Length; i++)
		{
			if (instance.objectiveStatuses[i].failed && this.objectives[i].isRequired)
			{
				this.MissionFailed(instance, assignee, global::BaseMission.MissionFailReason.ObjectiveFailed, true);
				break;
			}
			if (flag && this.objectives[i].isRequired && (!instance.objectiveStatuses[i].completed || instance.objectiveStatuses[i].failed))
			{
				flag = false;
			}
		}
		if (flag)
		{
			this.MissionSuccess(instance, assignee);
		}
	}

	// Token: 0x06005C8B RID: 23691 RVA: 0x0020BEB4 File Offset: 0x0020A0B4
	public virtual void ServerThink(global::BaseMission.MissionInstance instance, global::BasePlayer assignee, float timeSinceLastThink)
	{
		for (int i = 0; i < this.objectives.Length; i++)
		{
			this.objectives[i].Get().ServerThink(i, instance, assignee, timeSinceLastThink);
		}
		this.CheckObjectives(instance, assignee);
		assignee.SaveMissionsIfDirty();
	}

	// Token: 0x06005C8C RID: 23692 RVA: 0x0020BEF8 File Offset: 0x0020A0F8
	public virtual void MissionSuccess(global::BaseMission.MissionInstance instance, global::BasePlayer assignee)
	{
		instance.status = global::BaseMission.MissionStatus.Accomplished;
		this.MissionEnded(instance, assignee);
		this.MissionComplete(instance, assignee);
		Interface.CallHook("OnMissionSucceeded", this, instance, assignee);
	}

	// Token: 0x06005C8D RID: 23693 RVA: 0x0020BF20 File Offset: 0x0020A120
	public virtual void MissionComplete(global::BaseMission.MissionInstance instance, global::BasePlayer assignee)
	{
		global::BaseMission.DoMissionEffect(this.victoryEffect.resourcePath, assignee);
		if (!instance.GetMission().completeSilently)
		{
			assignee.ChatMessage("You have completed the mission : " + this.missionName.english);
		}
		global::BaseMission mission = instance.GetMission();
		if (mission != null)
		{
			if (mission.GetRewardChoices().Count == 1)
			{
				this.DispenseRewards(instance, assignee, 0);
			}
			for (int i = 0; i < this.objectives.Length; i++)
			{
				global::BaseMission.MissionObjectiveEntry missionObjectiveEntry = this.objectives[i];
				global::BaseMission.MissionInstance.ObjectiveStatus objectiveStatus = instance.objectiveStatuses[i];
				if (!missionObjectiveEntry.isRequired && missionObjectiveEntry.bonusRewards != null && !objectiveStatus.failed)
				{
					foreach (global::BaseMission.MissionBonusReward missionBonusReward in missionObjectiveEntry.bonusRewards)
					{
						if (missionBonusReward.isIncremental && objectiveStatus.progressCurrent > 0f && objectiveStatus.progressTarget > 0f)
						{
							int num = Mathf.FloorToInt(objectiveStatus.progressCurrent);
							for (int j = 0; j < num; j++)
							{
								this.DispenseReward(assignee, missionBonusReward);
							}
						}
						else if (instance.objectiveStatuses[i].completed)
						{
							this.DispenseReward(assignee, missionBonusReward);
						}
					}
				}
			}
		}
		Facepunch.Rust.Analytics.Azure.OnMissionComplete(assignee, this, null);
		instance.status = global::BaseMission.MissionStatus.Completed;
		assignee.SetActiveMissionIndex(-1);
		assignee.MissionsDirty(true);
		if (this.followupMission != null)
		{
			global::IMissionProvider missionProvider = instance.GetMissionProvider();
			if (missionProvider == null)
			{
				Debug.LogError("Failed to retrieve mission provider on instance for mission " + instance.GetMission().name);
			}
			else
			{
				assignee.RegisterFollowupMission(this.followupMission, missionProvider);
			}
		}
		if (GameInfo.HasAchievements && mission != null && !(mission is global::TutorialMission))
		{
			assignee.stats.Add("missions_completed", 1, global::Stats.All);
			assignee.stats.Save(true);
		}
		if (assignee.IsInTutorial)
		{
			global::TutorialIsland currentTutorialIsland = assignee.GetCurrentTutorialIsland();
			if (currentTutorialIsland != null && currentTutorialIsland.FinalMission == this)
			{
				currentTutorialIsland.StartEndingCinematic(assignee);
			}
		}
		if (!this.completeSilently)
		{
			assignee.ClientRPC(global::RpcTarget.Player("Client_MissionComplete", assignee), this.id);
		}
	}

	// Token: 0x06005C8E RID: 23694 RVA: 0x0020C17C File Offset: 0x0020A37C
	public virtual void DispenseRewards(global::BaseMission.MissionInstance instance, global::BasePlayer assignee, int choice)
	{
		global::BaseMission.MissionStatus status = instance.status;
		bool flag = status == global::BaseMission.MissionStatus.Accomplished || status == global::BaseMission.MissionStatus.Completed;
		if (instance.hasDispensedRewards || !flag)
		{
			return;
		}
		instance.hasDispensedRewards = true;
		assignee.MissionsDirty(false);
		List<global::BaseMission.MissionReward> list;
		if (!this.TryGetRewardsForChoice(choice, out list))
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			global::BaseMission.MissionReward reward = list[i];
			this.DispenseReward(assignee, reward);
		}
	}

	// Token: 0x06005C8F RID: 23695 RVA: 0x0020C1EC File Offset: 0x0020A3EC
	private void DispenseReward(global::BasePlayer assignee, global::BaseMission.MissionReward reward)
	{
		global::BaseMission.RewardType rewardType = reward.RewardType;
		if (rewardType == global::BaseMission.RewardType.Item)
		{
			this.GiveItemReward(assignee, reward.Item);
			return;
		}
		if (rewardType != global::BaseMission.RewardType.Other)
		{
			return;
		}
		if (reward.NonItem.RewardType == global::BaseMission.NonItemRewardType.SafeZoneRespawnUnlock)
		{
			using (HashSet<global::StaticRespawnArea>.Enumerator enumerator = global::StaticRespawnArea.staticRespawnAreas.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					enumerator.Current.Authorize(assignee.userID);
					assignee.SendRespawnOptions();
				}
			}
		}
	}

	// Token: 0x06005C90 RID: 23696 RVA: 0x0020C27C File Offset: 0x0020A47C
	private void GiveItemReward(global::BasePlayer player, global::ItemAmount reward)
	{
		if (reward.itemDef == null || reward.amount == 0f)
		{
			Debug.LogError("BIG REWARD SCREWUP, NULL ITEM DEF");
			return;
		}
		if (!reward.itemDef.IsAllowed(EraRestriction.Mission))
		{
			Debug.LogError(string.Format("Blocking mission reward '{0}' not allowed in era '{1}'", reward.itemDef.shortname, ConVar.Server.Era));
			return;
		}
		global::Item item = reward.isBP ? global::ItemManager.Create(global::ItemManager.blueprintBaseDef, Mathf.CeilToInt(reward.amount), 0UL, true) : global::ItemManager.Create(reward.itemDef, Mathf.CeilToInt(reward.amount), 0UL, true);
		if (item != null)
		{
			if (reward.isBP)
			{
				item.blueprintTarget = reward.itemDef.itemid;
			}
			int num = item.MaxStackable();
			if (num > 0)
			{
				while (item.amount > num)
				{
					global::Item item2 = item.SplitItem(item.MaxStackable());
					if (item2 == null)
					{
						break;
					}
					item2.SetItemOwnership(player, global::ItemOwnershipPhrases.MissionRewardPhrase);
					player.GiveItem(item2, global::BaseEntity.GiveItemReason.PickedUp, global::GiveItemOptions.None);
				}
			}
			item.SetItemOwnership(player, global::ItemOwnershipPhrases.MissionRewardPhrase);
			player.GiveItem(item, global::BaseEntity.GiveItemReason.PickedUp, global::GiveItemOptions.None);
		}
	}

	// Token: 0x06005C91 RID: 23697 RVA: 0x0020C38C File Offset: 0x0020A58C
	public virtual void MissionFailed(global::BaseMission.MissionInstance instance, global::BasePlayer assignee, global::BaseMission.MissionFailReason failReason, bool saveImmediately = true)
	{
		if (!instance.GetMission().completeSilently)
		{
			assignee.Server_SendMissionFailed(instance.missionID, failReason);
			if (failReason != global::BaseMission.MissionFailReason.ResetPlayerState)
			{
				global::BaseMission.DoMissionEffect(this.failedEffect.resourcePath, assignee);
			}
		}
		Facepunch.Rust.Analytics.Azure.OnMissionComplete(assignee, this, new global::BaseMission.MissionFailReason?(failReason));
		instance.status = global::BaseMission.MissionStatus.Failed;
		this.MissionEnded(instance, assignee);
		Interface.CallHook("OnMissionFailed", this, instance, assignee, failReason);
		assignee.MissionsDirty(saveImmediately);
	}

	// Token: 0x06005C92 RID: 23698 RVA: 0x0020C400 File Offset: 0x0020A600
	public virtual void MissionEnded(global::BaseMission.MissionInstance instance, global::BasePlayer assignee)
	{
		instance.endTimeUtcSeconds = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		if (instance.spawnedMissionEntities != null)
		{
			List<global::MissionEntity> list = Facepunch.Pool.Get<List<global::MissionEntity>>();
			foreach (global::MissionEntity missionEntity in instance.spawnedMissionEntities.Values)
			{
				if (!(missionEntity == null))
				{
					list.Add(missionEntity);
				}
			}
			for (int i = 0; i < list.Count; i++)
			{
				list[i].MissionEnded(assignee, instance);
			}
			Facepunch.Pool.FreeUnmanaged<global::MissionEntity>(ref list);
		}
		global::BaseMission.RemovePositionBlockers(instance);
		assignee.SetActiveMissionIndex(-1);
	}

	// Token: 0x06005C93 RID: 23699 RVA: 0x0020C4BC File Offset: 0x0020A6BC
	public void OnObjectiveCompleted(int objectiveIndex, global::BaseMission.MissionInstance instance, global::BasePlayer playerFor)
	{
		if (objectiveIndex < 0 || objectiveIndex >= this.objectives.Length)
		{
			Debug.LogError(string.Format("Objective index {0} is invalid, mission {1} has {2} objectives", objectiveIndex, base.name, this.objectives.Length));
			return;
		}
		global::BaseMission.MissionObjectiveEntry missionObjectiveEntry = this.objectives[objectiveIndex];
		if (missionObjectiveEntry.autoCompleteOtherObjectives.Length != 0)
		{
			for (int i = 0; i < missionObjectiveEntry.autoCompleteOtherObjectives.Length; i++)
			{
				int num = missionObjectiveEntry.autoCompleteOtherObjectives[i];
				global::BaseMission.MissionObjectiveEntry missionObjectiveEntry2 = this.objectives[num];
				global::BaseMission.MissionInstance.ObjectiveStatus objectiveStatus = instance.objectiveStatuses[num];
				objectiveStatus.blockReset = true;
				if (!objectiveStatus.completed)
				{
					missionObjectiveEntry2.objective.CompleteObjective(num, instance, playerFor);
				}
			}
		}
		this.CheckObjectives(instance, playerFor);
	}

	// Token: 0x06005C94 RID: 23700 RVA: 0x0020C568 File Offset: 0x0020A768
	public void OnObjectiveFailed(int objectiveIndex, global::BaseMission.MissionInstance instance, global::BasePlayer playerFor)
	{
		this.CheckObjectives(instance, playerFor);
	}

	// Token: 0x06005C95 RID: 23701 RVA: 0x0020C574 File Offset: 0x0020A774
	public static bool AssignMission(global::BasePlayer assignee, global::IMissionProvider provider, global::BaseMission mission)
	{
		if (!global::BaseMission.missionsenabled)
		{
			return false;
		}
		if (!assignee.Server_CanAcceptMission(provider.ProviderID(), mission))
		{
			return false;
		}
		object obj = Interface.CallHook("CanAssignMission", assignee, mission, provider);
		if (obj is bool)
		{
			return (bool)obj;
		}
		global::BaseMission.MissionValidStateData missionValidStateData;
		if (!global::BaseMission.server_missionInstanceValidStates.TryGetValue(new global::BaseMission.MissionIdentifierData(mission, provider.ProviderID()), out missionValidStateData))
		{
			return false;
		}
		global::BaseMission.MissionInstance missionInstance = null;
		int num = -1;
		for (int i = 0; i < assignee.acceptedMissions.Count; i++)
		{
			global::BaseMission.MissionInstance missionInstance2 = assignee.acceptedMissions[i];
			if (mission.id == missionInstance2.missionID)
			{
				num = i;
				break;
			}
		}
		int activeMissionIndex;
		if (num >= 0)
		{
			missionInstance = assignee.acceptedMissions[num];
			activeMissionIndex = num;
			missionInstance.Reset();
		}
		else
		{
			missionInstance = Facepunch.Pool.Get<global::BaseMission.MissionInstance>();
			activeMissionIndex = assignee.acceptedMissions.Count;
			assignee.acceptedMissions.Add(missionInstance);
		}
		missionInstance.missionID = mission.id;
		missionInstance.startTimeUtcSeconds = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		missionInstance.providerID = provider.ProviderID();
		missionInstance.status = global::BaseMission.MissionStatus.Active;
		foreach (KeyValuePair<string, Vector3> keyValuePair in missionValidStateData.missionInstance.missionPoints)
		{
			string key = keyValuePair.Key;
			Vector3 value = keyValuePair.Value;
			missionInstance.missionPoints.Add(key, value);
			global::BaseMission.PositionGenerator positionGenerator;
			if (mission.TryGetPositionGenerator(key, out positionGenerator) && positionGenerator.positionsAreExclusive)
			{
				global::BaseMission.AddPositionBlocker(missionInstance, value);
			}
		}
		bool flag;
		mission.Server_UpdateMissionValidState(provider.ProviderID(), out flag);
		for (int j = 0; j < mission.objectives.Length; j++)
		{
			global::BaseMission.MissionInstance.ObjectiveStatus element = Facepunch.Pool.Get<global::BaseMission.MissionInstance.ObjectiveStatus>();
			missionInstance.objectiveStatuses.Add(element);
		}
		if (missionInstance.objectiveStatuses.Count != mission.objectives.Length)
		{
			Debug.LogError(string.Format("New mission instance for {0} has {1} objective statuses but mission has {2} objectives", mission.name, missionInstance.objectiveStatuses.Count, mission.objectives.Length), mission);
		}
		mission.MissionStart(missionInstance, assignee);
		assignee.SetActiveMissionIndex(activeMissionIndex);
		assignee.MissionsDirty(true);
		Interface.CallHook("OnMissionAssigned", mission, provider, assignee);
		return true;
	}

	// Token: 0x04004AD7 RID: 19159
	public static readonly Translate.Phrase missionFailedPhrase = new Translate.Phrase("missionfailed.message", "You have failed the mission: {0}. Reason: {1}");

	// Token: 0x04004AD8 RID: 19160
	public static readonly Translate.Phrase missionFailedReason_Timeout = new Translate.Phrase("missionfailed.reason.timeout", "Mission timeout");

	// Token: 0x04004AD9 RID: 19161
	public static readonly Translate.Phrase missionFailedReason_Disconnect = new Translate.Phrase("missionfailed.reason.disconnect", "Disconnected");

	// Token: 0x04004ADA RID: 19162
	public static readonly Translate.Phrase missionFailedReason_PlayerStateReset = new Translate.Phrase("missionfailed.reason.playerstatereset", "Player state reset");

	// Token: 0x04004ADB RID: 19163
	public static readonly Translate.Phrase missionFailedReason_Abandon = new Translate.Phrase("missionfailed.reason.abandon", "Mission abandoned");

	// Token: 0x04004ADC RID: 19164
	public static readonly Translate.Phrase missionFailedReason_ObjectiveFailed = new Translate.Phrase("missionfailed.reason.objectivefailed", "Objective failed");

	// Token: 0x04004ADD RID: 19165
	public static readonly Translate.Phrase missionFailedReason_DeepSeaClosed = new Translate.Phrase("missionfailed.reason.deepseaclosed", "Deep sea closed");

	// Token: 0x04004ADE RID: 19166
	[ServerVar]
	public static bool missionsenabled = true;

	// Token: 0x04004ADF RID: 19167
	public static Dictionary<global::BaseMission.MissionIdentifierData, global::BaseMission.MissionValidStateData> server_missionInstanceValidStates = new Dictionary<global::BaseMission.MissionIdentifierData, global::BaseMission.MissionValidStateData>();

	// Token: 0x04004AE0 RID: 19168
	public string shortname;

	// Token: 0x04004AE1 RID: 19169
	private uint _id;

	// Token: 0x04004AE2 RID: 19170
	private string previousShortname;

	// Token: 0x04004AE3 RID: 19171
	public Translate.Phrase missionName;

	// Token: 0x04004AE4 RID: 19172
	public Translate.Phrase missionDesc;

	// Token: 0x04004AE5 RID: 19173
	public bool canBeAbandoned = true;

	// Token: 0x04004AE6 RID: 19174
	public bool completeSilently;

	// Token: 0x04004AE7 RID: 19175
	public string[] requiredGameModeTags = Array.Empty<string>();

	// Token: 0x04004AE8 RID: 19176
	public global::BaseMission.MissionObjectiveEntry[] objectives;

	// Token: 0x04004AE9 RID: 19177
	public static Dictionary<global::BaseMission.MissionInstance, ListHashSet<Vector3>> blockedPoints = new Dictionary<global::BaseMission.MissionInstance, ListHashSet<Vector3>>();

	// Token: 0x04004AEA RID: 19178
	public global::GameObjectRef acceptEffect;

	// Token: 0x04004AEB RID: 19179
	public global::GameObjectRef failedEffect;

	// Token: 0x04004AEC RID: 19180
	public global::GameObjectRef victoryEffect;

	// Token: 0x04004AED RID: 19181
	public global::BaseMission followupMission;

	// Token: 0x04004AEE RID: 19182
	public int repeatDelaySecondsSuccess = -1;

	// Token: 0x04004AEF RID: 19183
	public int repeatDelaySecondsFailed = -1;

	// Token: 0x04004AF0 RID: 19184
	public int timeLimitSeconds;

	// Token: 0x04004AF1 RID: 19185
	[FormerlySerializedAs("hideStagesNotStarted")]
	public bool hideObjectivesNotStarted;

	// Token: 0x04004AF2 RID: 19186
	[FormerlySerializedAs("acceptDependancies")]
	public global::BaseMission.MissionDependancy[] prerequisiteMissions;

	// Token: 0x04004AF3 RID: 19187
	[FormerlySerializedAs("missionEntities")]
	public global::BaseMission.MissionEntityEntry[] spawnMissionEntityDefinitions;

	// Token: 0x04004AF4 RID: 19188
	public global::BaseMission.PositionGenerator[] positionGenerators;

	// Token: 0x04004AF5 RID: 19189
	private Dictionary<string, global::BaseMission.PositionGenerator> positionGeneratorMap;

	// Token: 0x04004AF6 RID: 19190
	public List<global::BaseMission.RewardsList> defaultRewardChoices = new List<global::BaseMission.RewardsList>();

	// Token: 0x04004AF7 RID: 19191
	public List<global::BaseMission.EraSpecificRewards> eraSpecificRewardChoices = new List<global::BaseMission.EraSpecificRewards>();

	// Token: 0x04004AF8 RID: 19192
	[ServerVar(Help = "How long per frame (ms) to spend processing which missions are valid", Saved = true, ShowInAdminUI = true)]
	public static float missionValidStateWorkQueueBudget = 0.1f;

	// Token: 0x04004AF9 RID: 19193
	public static global::BaseMission.UpdateMissionValidStateWorkQueue updateMissionValidStateWorkQueue = new global::BaseMission.UpdateMissionValidStateWorkQueue();

	// Token: 0x04004AFA RID: 19194
	public static ListHashSet<global::BaseMission.MissionIdentifierData> validStatesToProcess = new ListHashSet<global::BaseMission.MissionIdentifierData>();

	// Token: 0x02000C7E RID: 3198
	public class MissionInstance : Facepunch.Pool.IPooled
	{
		// Token: 0x06005C98 RID: 23704 RVA: 0x0020C8C4 File Offset: 0x0020AAC4
		public global::IMissionProvider GetMissionProvider()
		{
			if (this._cachedProvider == null)
			{
				this._cachedProvider = (global::BaseNetworkable.serverEntities.Find(this.providerID) as global::IMissionProvider);
			}
			return this._cachedProvider;
		}

		// Token: 0x06005C99 RID: 23705 RVA: 0x0020C8F0 File Offset: 0x0020AAF0
		public global::BaseMission GetMission()
		{
			global::BaseMission cachedMission;
			using (TimeWarning.New("MissionInstance.GetMission", 0))
			{
				if (this._cachedMission == null)
				{
					this._cachedMission = global::MissionManifest.GetFromID(this.missionID);
				}
				cachedMission = this._cachedMission;
			}
			return cachedMission;
		}

		// Token: 0x06005C9A RID: 23706 RVA: 0x0020C94C File Offset: 0x0020AB4C
		public bool NeedsPlayerInput()
		{
			return this.playerInputCounter > 0;
		}

		// Token: 0x06005C9B RID: 23707 RVA: 0x0020C958 File Offset: 0x0020AB58
		public void EnablePlayerInput()
		{
			this.playerInputCounter++;
		}

		// Token: 0x06005C9C RID: 23708 RVA: 0x0020C968 File Offset: 0x0020AB68
		public void DisablePlayerInput()
		{
			this.playerInputCounter--;
			if (this.playerInputCounter < 0)
			{
				this.playerInputCounter = 0;
			}
		}

		// Token: 0x06005C9D RID: 23709 RVA: 0x0020C988 File Offset: 0x0020AB88
		public virtual void ProcessMissionEvent(global::BasePlayer playerFor, global::BaseMission.MissionEventType type, global::BaseMission.MissionEventPayload payload, float amount)
		{
			if (this.status != global::BaseMission.MissionStatus.Active)
			{
				return;
			}
			global::BaseMission mission = this.GetMission();
			for (int i = 0; i < mission.objectives.Length; i++)
			{
				mission.objectives[i].objective.ProcessMissionEvent(playerFor, this, i, type, payload, amount);
			}
		}

		// Token: 0x06005C9E RID: 23710 RVA: 0x0020C9D4 File Offset: 0x0020ABD4
		public void ServerThink(global::BasePlayer assignee, float timeSinceLastThink)
		{
			global::BaseMission.MissionStatus missionStatus = this.status;
			if (missionStatus == global::BaseMission.MissionStatus.Undefined || missionStatus == global::BaseMission.MissionStatus.Failed || missionStatus == global::BaseMission.MissionStatus.Completed)
			{
				return;
			}
			global::BaseMission mission = this.GetMission();
			this.timePassed = (float)(DateTimeOffset.UtcNow.ToUnixTimeSeconds() - this.startTimeUtcSeconds) * ConVar.Time.missiontimerscale;
			mission.ServerThink(this, assignee, timeSinceLastThink);
			if (mission.timeLimitSeconds > 0 && this.timePassed >= (float)mission.timeLimitSeconds)
			{
				mission.MissionFailed(this, assignee, global::BaseMission.MissionFailReason.TimeOut, true);
			}
		}

		// Token: 0x06005C9F RID: 23711 RVA: 0x0020CA48 File Offset: 0x0020AC48
		public bool TryGetMissionPoint(string identifier, out Vector3 point, int depth = 0)
		{
			bool result;
			using (TimeWarning.New("MissionInstance.TryGetMissionPoint", 0))
			{
				if (identifier == null)
				{
					identifier = string.Empty;
				}
				if (this.missionPoints.TryGetValue(identifier, out point))
				{
					result = true;
				}
				else
				{
					global::BaseMission mission = this.GetMission();
					point = Vector3.zero;
					global::BaseMission.PositionGenerator positionGenerator;
					if (!mission.TryGetPositionGenerator(identifier, out positionGenerator))
					{
						Debug.LogError(string.Concat(new string[]
						{
							"Failure in TryGetMissionPoint on mission instance for ",
							this.GetMission().name,
							", cannot find position generator for '",
							identifier,
							"'"
						}), this.GetMission());
						result = false;
					}
					else if (!positionGenerator.TryGetPosition(this, out point, depth))
					{
						result = false;
					}
					else
					{
						this.missionPoints.Add(identifier, point);
						if (positionGenerator.positionsAreExclusive)
						{
							global::BaseMission.AddPositionBlocker(this, point);
						}
						result = true;
					}
				}
			}
			return result;
		}

		// Token: 0x06005CA0 RID: 23712 RVA: 0x0020CB34 File Offset: 0x0020AD34
		public global::MissionEntity GetSpawnedMissionEntity(string identifier, global::BasePlayer playerFor)
		{
			if (identifier == null)
			{
				identifier = "";
			}
			global::MissionEntity missionEntity = null;
			if (this.spawnedMissionEntities.TryGetValue(identifier, out missionEntity))
			{
				return missionEntity;
			}
			global::BaseMission.MissionEntityEntry missionEntityEntry = this.GetMission().spawnMissionEntityDefinitions.FindWith((global::BaseMission.MissionEntityEntry e) => e.identifier, identifier, null);
			Vector3 pos;
			if (missionEntityEntry == null)
			{
				Debug.LogError(string.Format("Cannot spawn mission entity, identifier '{0}' not found in mission ID {1}", identifier, this.missionID));
				missionEntity = null;
			}
			else if (!missionEntityEntry.entityRef.isValid)
			{
				Debug.LogError(string.Format("Cannot spawn mission entity, identifier '{0}' has no entity set in mission ID {1}", identifier, this.missionID));
				missionEntity = null;
			}
			else if (this.TryGetMissionPoint(missionEntityEntry.spawnPositionToUse, out pos, 0))
			{
				global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(missionEntityEntry.entityRef.resourcePath, pos, Quaternion.identity, true);
				global::MissionEntity missionEntity2;
				missionEntity = (baseEntity.gameObject.TryGetComponent<global::MissionEntity>(out missionEntity2) ? missionEntity2 : baseEntity.gameObject.AddComponent<global::MissionEntity>());
				missionEntity.Setup(playerFor, this, identifier, missionEntityEntry.cleanupOnMissionSuccess, missionEntityEntry.cleanupOnMissionFailed);
				baseEntity.Spawn();
				global::LootContainer lootContainer = baseEntity as global::LootContainer;
				if (lootContainer != null && missionEntityEntry.overrideLootOnItem != null && missionEntityEntry.overrideLootOnItem.Length != 0)
				{
					lootContainer.inventory.Clear();
					foreach (global::ItemAmount itemAmount in missionEntityEntry.overrideLootOnItem)
					{
						lootContainer.inventory.AddItem(itemAmount.itemDef, (int)itemAmount.amount, 0UL, global::ItemContainer.LimitStack.Existing);
					}
				}
			}
			if (missionEntity != null)
			{
				this.spawnedMissionEntities.Add(identifier, missionEntity);
				missionEntity.MissionStarted(playerFor, this);
			}
			return missionEntity;
		}

		// Token: 0x06005CA1 RID: 23713 RVA: 0x0020CCD8 File Offset: 0x0020AED8
		public void PostServerLoad(global::BasePlayer player)
		{
			global::BaseMission mission = this.GetMission();
			for (int i = 0; i < mission.objectives.Length; i++)
			{
				if (i >= 0 && i < this.objectiveStatuses.Count)
				{
					mission.objectives[i].objective.PostServerLoad(i, this, player);
				}
			}
		}

		// Token: 0x06005CA2 RID: 23714 RVA: 0x0020CD28 File Offset: 0x0020AF28
		void Facepunch.Pool.IPooled.EnterPool()
		{
			this.Reset();
		}

		// Token: 0x06005CA3 RID: 23715 RVA: 0x0020CD30 File Offset: 0x0020AF30
		void Facepunch.Pool.IPooled.LeavePool()
		{
		}

		// Token: 0x06005CA4 RID: 23716 RVA: 0x0020CD34 File Offset: 0x0020AF34
		public void Reset()
		{
			global::BaseMission.RemovePositionBlockers(this);
			this.providerID = default(NetworkableId);
			this.missionID = 0U;
			this.status = global::BaseMission.MissionStatus.Undefined;
			this.startTimeUtcSeconds = long.MinValue;
			this.endTimeUtcSeconds = long.MinValue;
			this._cachedMission = null;
			this._cachedProvider = null;
			this.timePassed = 0f;
			this.missionPoints.Clear();
			this.spawnedMissionEntities.Clear();
			this.persistentMissionEntities.Clear();
			for (int i = 0; i < this.objectiveStatuses.Count; i++)
			{
				global::BaseMission.MissionInstance.ObjectiveStatus objectiveStatus = this.objectiveStatuses[i];
				Facepunch.Pool.Free<global::BaseMission.MissionInstance.ObjectiveStatus>(ref objectiveStatus);
			}
			this.objectiveStatuses.Clear();
			this.hasDispensedRewards = false;
		}

		// Token: 0x06005CA5 RID: 23717 RVA: 0x0020CDF8 File Offset: 0x0020AFF8
		public bool IsActive()
		{
			global::BaseMission.MissionStatus missionStatus = this.status;
			return missionStatus == global::BaseMission.MissionStatus.Accomplished || missionStatus == global::BaseMission.MissionStatus.Active;
		}

		// Token: 0x06005CA6 RID: 23718 RVA: 0x0020CE20 File Offset: 0x0020B020
		public bool TryGetTotalRequiredRewardItemSlots(out int requiredSlots)
		{
			requiredSlots = 0;
			global::BaseMission mission = this.GetMission();
			int count = this.objectiveStatuses.Count;
			int num = mission.objectives.Length;
			if (count != num)
			{
				Debug.LogError(string.Format("Mission instance for mission {0} contains data for {1} objectives but mission has {2} objectives", mission.name, count, num), mission);
				return false;
			}
			int num2 = 0;
			for (int i = 0; i < num; i++)
			{
				global::BaseMission.MissionObjectiveEntry missionObjectiveEntry = mission.objectives[i];
				if (missionObjectiveEntry.bonusRewards != null)
				{
					global::BaseMission.MissionInstance.ObjectiveStatus objectiveStatus = this.objectiveStatuses[i];
					if (!missionObjectiveEntry.isRequired && objectiveStatus.completed)
					{
						foreach (global::BaseMission.MissionBonusReward missionBonusReward in missionObjectiveEntry.bonusRewards)
						{
							if (missionBonusReward.RewardType == global::BaseMission.RewardType.Item)
							{
								num2 += missionBonusReward.GetRequiredInventorySlots();
							}
						}
					}
				}
			}
			int num3 = 0;
			List<global::BaseMission.MissionReward> list;
			mission.TryGetRewardsForChoice(0, out list);
			if (list != null)
			{
				foreach (global::BaseMission.MissionReward missionReward in list)
				{
					if (missionReward.RewardType == global::BaseMission.RewardType.Item)
					{
						num3 += missionReward.GetRequiredInventorySlots();
					}
				}
			}
			requiredSlots = num3 + num2;
			return true;
		}

		// Token: 0x04004AFB RID: 19195
		private global::IMissionProvider _cachedProvider;

		// Token: 0x04004AFC RID: 19196
		private global::BaseMission _cachedMission;

		// Token: 0x04004AFD RID: 19197
		public NetworkableId providerID;

		// Token: 0x04004AFE RID: 19198
		public uint missionID;

		// Token: 0x04004AFF RID: 19199
		public global::BaseMission.MissionStatus status;

		// Token: 0x04004B00 RID: 19200
		public long startTimeUtcSeconds;

		// Token: 0x04004B01 RID: 19201
		public long endTimeUtcSeconds;

		// Token: 0x04004B02 RID: 19202
		public float timePassed;

		// Token: 0x04004B03 RID: 19203
		public Dictionary<string, Vector3> missionPoints = new Dictionary<string, Vector3>();

		// Token: 0x04004B04 RID: 19204
		public Dictionary<string, global::MissionEntity> spawnedMissionEntities = new Dictionary<string, global::MissionEntity>();

		// Token: 0x04004B05 RID: 19205
		public ListHashSet<global::BaseEntity> persistentMissionEntities = new ListHashSet<global::BaseEntity>();

		// Token: 0x04004B06 RID: 19206
		public bool hasDispensedRewards;

		// Token: 0x04004B07 RID: 19207
		private int playerInputCounter;

		// Token: 0x04004B08 RID: 19208
		public BufferList<global::BaseMission.MissionInstance.ObjectiveStatus> objectiveStatuses = new BufferList<global::BaseMission.MissionInstance.ObjectiveStatus>();

		// Token: 0x02000C7F RID: 3199
		[Serializable]
		public class ObjectiveStatus : Facepunch.Pool.IPooled
		{
			// Token: 0x06005CA8 RID: 23720 RVA: 0x0020CFB0 File Offset: 0x0020B1B0
			void Facepunch.Pool.IPooled.EnterPool()
			{
				this.Reset();
			}

			// Token: 0x06005CA9 RID: 23721 RVA: 0x0020CFB8 File Offset: 0x0020B1B8
			void Facepunch.Pool.IPooled.LeavePool()
			{
			}

			// Token: 0x06005CAA RID: 23722 RVA: 0x0020CFBC File Offset: 0x0020B1BC
			public void Reset()
			{
				this.started = false;
				this.softCompleted = false;
				this.blockReset = false;
				this.completed = false;
				this.failed = false;
				this.progressTarget = 0f;
				this.progressCurrent = 0f;
				this.worldLocation = default(Vector3);
				this.sinceLastThink = default(RealTimeSince);
			}

			// Token: 0x06005CAB RID: 23723 RVA: 0x0020D01C File Offset: 0x0020B21C
			public bool IsObjectiveActive()
			{
				return this.started && !this.completed && !this.failed;
			}

			// Token: 0x06005CAC RID: 23724 RVA: 0x0020D03C File Offset: 0x0020B23C
			public bool IsWorldPositionValid()
			{
				return this.worldLocation != default(Vector3);
			}

			// Token: 0x04004B09 RID: 19209
			public bool started;

			// Token: 0x04004B0A RID: 19210
			public bool softCompleted;

			// Token: 0x04004B0B RID: 19211
			public bool blockReset;

			// Token: 0x04004B0C RID: 19212
			public bool completed;

			// Token: 0x04004B0D RID: 19213
			public bool failed;

			// Token: 0x04004B0E RID: 19214
			public float progressTarget;

			// Token: 0x04004B0F RID: 19215
			public float progressCurrent;

			// Token: 0x04004B10 RID: 19216
			public Vector3 worldLocation;

			// Token: 0x04004B11 RID: 19217
			public RealTimeSince sinceLastThink;
		}
	}

	// Token: 0x02000C81 RID: 3201
	[Serializable]
	public class PositionGenerator
	{
		// Token: 0x06005CB1 RID: 23729 RVA: 0x0020D084 File Offset: 0x0020B284
		public void CacheDistanceValues()
		{
			this.minDistForMovePoint_2x = this.minDistForMovePoint * 2f;
			this.maxDistForMovePoint_2x = this.maxDistForMovePoint * 2f;
			this.minDistForMovePoint_sqr = this.minDistForMovePoint * this.minDistForMovePoint;
			this.maxDistForMovePoint_sqr = this.maxDistForMovePoint * this.maxDistForMovePoint;
			this.maxDistForMovePoint_2x_sqr = this.maxDistForMovePoint_2x * this.maxDistForMovePoint_2x;
		}

		// Token: 0x06005CB2 RID: 23730 RVA: 0x0020D0F0 File Offset: 0x0020B2F0
		public bool TryGetPosition(global::BaseMission.MissionInstance instance, out Vector3 outPosition, int depth = 0)
		{
			bool result;
			using (TimeWarning.New("PositionGenerator.TryGetPosition", 0))
			{
				if (depth > 10)
				{
					Debug.Log(string.Format("Exceeded max depth while calculating position, mission: {0} missionID: {1}, identifier: {2}", instance.GetMission().name, instance.missionID, this.identifier));
					outPosition = Vector3.zero;
					result = false;
				}
				else
				{
					Vector3 vector;
					bool flag = this.TryGetRelativeToPosition(instance, depth, out vector);
					outPosition = vector;
					if (flag)
					{
						switch (this.positionType)
						{
						case global::BaseMission.PositionGenerator.PositionType.MissionPoint:
						{
							List<Vector3> list = Facepunch.Pool.Get<List<Vector3>>();
							bool missionPoints = global::MissionPoint.GetMissionPoints(ref list, vector, this.minDistForMovePoint_sqr, this.maxDistForMovePoint_sqr, (int)this.Flags, (int)this.ExclusionFlags);
							if (!missionPoints && this.allowDoubleDistanceIfNoOptionsAreFound)
							{
								list.Clear();
								missionPoints = global::MissionPoint.GetMissionPoints(ref list, vector, this.minDistForMovePoint_sqr, this.maxDistForMovePoint_2x_sqr, (int)this.Flags, (int)this.ExclusionFlags);
							}
							if (missionPoints)
							{
								outPosition = list[UnityEngine.Random.Range(0, list.Count)];
							}
							Facepunch.Pool.FreeUnmanaged<Vector3>(ref list);
							return missionPoints;
						}
						case global::BaseMission.PositionGenerator.PositionType.WorldPositionGenerator:
							if (this.worldPositionGenerator != null)
							{
								for (int i = 0; i < 10; i++)
								{
									Vector3 wishPosition;
									Vector3 vector2;
									if (this.worldPositionGenerator.TrySample(vector, this.minDistForMovePoint, this.maxDistForMovePoint, this.minDistForMovePoint_2x, this.maxDistForMovePoint_2x, true, out wishPosition) && global::BaseMission.PositionGenerator.TryAlignToGround(wishPosition, out vector2))
									{
										outPosition = vector2;
										return true;
									}
								}
								return false;
							}
							break;
						case global::BaseMission.PositionGenerator.PositionType.DungeonPoint:
							outPosition = global::DynamicDungeon.GetNextDungeonPoint();
							return true;
						case global::BaseMission.PositionGenerator.PositionType.Radius:
							IL_1BB:
							for (int j = 0; j < 10; j++)
							{
								Vector3 onUnitSphere = UnityEngine.Random.onUnitSphere;
								onUnitSphere.y = 0f;
								onUnitSphere.Normalize();
								Vector3 vector3 = vector + onUnitSphere * UnityEngine.Random.Range(this.minDistForMovePoint, this.maxDistForMovePoint);
								vector3.y = global::WaterLevel.GetWaterOrTerrainSurface(vector3, false, false, null);
								Vector3 vector4;
								if (global::BaseMission.PositionGenerator.TryAlignToGround(vector3, out vector4))
								{
									outPosition = vector4;
									return true;
								}
							}
							return false;
						case global::BaseMission.PositionGenerator.PositionType.UnderwaterLab:
						{
							List<global::DungeonBaseInfo> dungeonBaseEntrances = global::TerrainMeta.Path.DungeonBaseEntrances;
							if (dungeonBaseEntrances.Count > 0)
							{
								int index = UnityEngine.Random.Range(0, dungeonBaseEntrances.Count);
								outPosition = dungeonBaseEntrances[index].transform.position;
								return true;
							}
							return false;
						}
						case global::BaseMission.PositionGenerator.PositionType.UnderwaterLabWithBoomboxes:
						{
							List<global::DungeonBaseInfo> dungeonBaseEntrances2 = global::TerrainMeta.Path.DungeonBaseEntrances;
							int count = dungeonBaseEntrances2.Count;
							if (count <= 0)
							{
								return false;
							}
							global::BaseMission mission = instance.GetMission();
							if (mission == null)
							{
								Debug.LogError(string.Format("Failed to retrieve mission from mission instance with ID {0}", instance.missionID));
								return false;
							}
							global::MissionObjective_UnderwaterLabsBoomboxBonus missionObjective_UnderwaterLabsBoomboxBonus = null;
							for (int k = 0; k < mission.objectives.Length; k++)
							{
								global::MissionObjective_UnderwaterLabsBoomboxBonus missionObjective_UnderwaterLabsBoomboxBonus2 = mission.objectives[k].Get() as global::MissionObjective_UnderwaterLabsBoomboxBonus;
								if (missionObjective_UnderwaterLabsBoomboxBonus2 != null)
								{
									missionObjective_UnderwaterLabsBoomboxBonus = missionObjective_UnderwaterLabsBoomboxBonus2;
									break;
								}
							}
							if (missionObjective_UnderwaterLabsBoomboxBonus == null)
							{
								Debug.LogError("Failed to find lab boombox objective in mission " + mission.name, mission);
								return false;
							}
							int num = 0;
							if (string.IsNullOrWhiteSpace(missionObjective_UnderwaterLabsBoomboxBonus.requireProximityToPosition))
							{
								using (TimeWarning.New("PositionGenerator.TryGetPosition.UnderwaterLabWithBoomboxes.GetValidLabDistanceIrrespective", 0))
								{
									for (int l = 0; l < global::DeployableBoomBox.ServerStaticInstances.Count; l++)
									{
										global::DeployableBoomBox deployableBoomBox = global::DeployableBoomBox.ServerStaticInstances[l];
										if (!(deployableBoomBox == null))
										{
											if (global::EnvironmentManager.Check(deployableBoomBox.transform.position, global::EnvironmentType.UnderwaterLab, 0.01f))
											{
												num++;
											}
											if (num >= 2)
											{
												int index2 = UnityEngine.Random.Range(0, count);
												outPosition = dungeonBaseEntrances2[index2].transform.position;
												return true;
											}
										}
									}
									goto IL_53E;
								}
							}
							using (TimeWarning.New("PositionGenerator.TryGetPosition.UnderwaterLabWithBoomboxes.GetValidLab", 0))
							{
								ListHashSet<Vector3> listHashSet = Facepunch.Pool.Get<ListHashSet<Vector3>>();
								for (int m = 0; m < count; m++)
								{
									listHashSet.Add(dungeonBaseEntrances2[m].transform.position);
								}
								while (listHashSet.Count > 0)
								{
									int num2 = UnityEngine.Random.Range(0, listHashSet.Count);
									Vector3 position = dungeonBaseEntrances2[num2].transform.position;
									for (int n = 0; n < global::DeployableBoomBox.ServerStaticInstances.Count; n++)
									{
										using (TimeWarning.New("PositionGenerator.TryGetPosition.UnderwaterLabWithBoomboxes.CheckBoombox", 0))
										{
											global::DeployableBoomBox deployableBoomBox2 = global::DeployableBoomBox.ServerStaticInstances[n];
											if (!(deployableBoomBox2 == null))
											{
												Vector3 position2 = deployableBoomBox2.transform.position;
												float sqrMinimumDistanceToMissionPoint = missionObjective_UnderwaterLabsBoomboxBonus.sqrMinimumDistanceToMissionPoint;
												if (Vector3.SqrMagnitude(position - position2) <= sqrMinimumDistanceToMissionPoint)
												{
													if (global::EnvironmentManager.Check(deployableBoomBox2.transform.position, global::EnvironmentType.UnderwaterLab, 0.01f))
													{
														num++;
													}
													if (num >= 2)
													{
														outPosition = position;
														Facepunch.Pool.FreeUnmanaged<Vector3>(ref listHashSet);
														return true;
													}
												}
											}
										}
									}
									num = 0;
									listHashSet.RemoveAt(num2);
								}
								Facepunch.Pool.FreeUnmanaged<Vector3>(ref listHashSet);
							}
							IL_53E:
							return false;
						}
						}
						Debug.LogError(string.Format("Unhandled position generator type ({0}), defaulting to use {1}", this.positionType, global::BaseMission.PositionGenerator.PositionType.Radius));
						goto IL_1BB;
					}
					Debug.LogError("Failed to get relative to position for mission " + instance.GetMission().name, instance.GetMission());
					result = false;
				}
			}
			return result;
		}

		// Token: 0x06005CB3 RID: 23731 RVA: 0x0020D6D4 File Offset: 0x0020B8D4
		private bool TryGetRelativeToPosition(global::BaseMission.MissionInstance instance, int depth, out Vector3 point)
		{
			bool result;
			using (TimeWarning.New("PositionGenerator.TryGetRelativeToPosition", 0))
			{
				global::BaseMission.PositionGenerator.RelativeType relativeType = this.relativeTo;
				if (relativeType != global::BaseMission.PositionGenerator.RelativeType.Provider)
				{
					if (relativeType == global::BaseMission.PositionGenerator.RelativeType.Position && instance.TryGetMissionPoint(this.centerOnPositionIdentifier, out point, depth + 1))
					{
						return true;
					}
				}
				else
				{
					global::IMissionProvider missionProvider = instance.GetMissionProvider();
					if (missionProvider != null)
					{
						point = missionProvider.ProviderPosition();
						return true;
					}
				}
				point = Vector3.zero;
				Debug.LogError(string.Format("Failed to get point for {0} {1}, outputting {2} as a fallback", "RelativeType", this.relativeTo, point));
				result = false;
			}
			return result;
		}

		// Token: 0x06005CB4 RID: 23732 RVA: 0x0020D780 File Offset: 0x0020B980
		private static bool TryAlignToGround(Vector3 wishPosition, out Vector3 correctedPosition)
		{
			bool result;
			using (TimeWarning.New("WorldPositionGenerator.TryAlignToGround", 0))
			{
				Vector3 origin = wishPosition.WithY(wishPosition.y + 50f);
				RaycastHit hit;
				if (!UnityEngine.Physics.Raycast(new Ray(origin, Vector3.down), out hit, 50f, 1218652417, QueryTriggerInteraction.Ignore))
				{
					correctedPosition = wishPosition;
					result = true;
				}
				else if (hit.GetEntity() != null)
				{
					correctedPosition = wishPosition;
					result = false;
				}
				else
				{
					correctedPosition = hit.point;
					result = true;
				}
			}
			return result;
		}

		// Token: 0x04004B14 RID: 19220
		public string identifier;

		// Token: 0x04004B15 RID: 19221
		public float minDistForMovePoint;

		// Token: 0x04004B16 RID: 19222
		public float maxDistForMovePoint = 25f;

		// Token: 0x04004B17 RID: 19223
		public bool allowDoubleDistanceIfNoOptionsAreFound;

		// Token: 0x04004B18 RID: 19224
		public bool positionsAreExclusive = true;

		// Token: 0x04004B19 RID: 19225
		public global::BaseMission.PositionGenerator.RelativeType relativeTo;

		// Token: 0x04004B1A RID: 19226
		public global::BaseMission.PositionGenerator.PositionType positionType;

		// Token: 0x04004B1B RID: 19227
		[global::BaseMission.PositionGenerator.PositionPointAttribute]
		public string centerOnPositionIdentifier = "";

		// Token: 0x04004B1C RID: 19228
		[global::InspectorFlags]
		public global::MissionPoint.MissionPointEnum Flags = (global::MissionPoint.MissionPointEnum)(-1);

		// Token: 0x04004B1D RID: 19229
		[global::InspectorFlags]
		public global::MissionPoint.MissionPointEnum ExclusionFlags;

		// Token: 0x04004B1E RID: 19230
		public global::WorldPositionGenerator worldPositionGenerator;

		// Token: 0x04004B1F RID: 19231
		private float minDistForMovePoint_2x;

		// Token: 0x04004B20 RID: 19232
		private float maxDistForMovePoint_2x;

		// Token: 0x04004B21 RID: 19233
		private float minDistForMovePoint_sqr;

		// Token: 0x04004B22 RID: 19234
		private float maxDistForMovePoint_sqr;

		// Token: 0x04004B23 RID: 19235
		private float maxDistForMovePoint_2x_sqr;

		// Token: 0x02000C82 RID: 3202
		public enum RelativeType
		{
			// Token: 0x04004B25 RID: 19237
			Player,
			// Token: 0x04004B26 RID: 19238
			Provider,
			// Token: 0x04004B27 RID: 19239
			Position
		}

		// Token: 0x02000C83 RID: 3203
		public enum PositionType
		{
			// Token: 0x04004B29 RID: 19241
			MissionPoint,
			// Token: 0x04004B2A RID: 19242
			WorldPositionGenerator,
			// Token: 0x04004B2B RID: 19243
			DungeonPoint,
			// Token: 0x04004B2C RID: 19244
			Radius,
			// Token: 0x04004B2D RID: 19245
			UnderwaterLab,
			// Token: 0x04004B2E RID: 19246
			UnderwaterLabWithBoomboxes
		}

		// Token: 0x02000C84 RID: 3204
		public class PositionPointAttribute : PropertyAttribute
		{
		}
	}

	// Token: 0x02000C85 RID: 3205
	[Serializable]
	public class MissionDependancy
	{
		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x06005CB7 RID: 23735 RVA: 0x0020D850 File Offset: 0x0020BA50
		public uint missionID
		{
			get
			{
				if (!(this.mission == null))
				{
					return this.mission.id;
				}
				return 0U;
			}
		}

		// Token: 0x04004B2F RID: 19247
		[FormerlySerializedAs("targetMission")]
		public global::BaseMission mission;

		// Token: 0x04004B30 RID: 19248
		[FormerlySerializedAs("targetMissionDesiredStatus")]
		[FilteredEnum(0, 4)]
		public global::BaseMission.MissionStatus desiredStatus;
	}

	// Token: 0x02000C86 RID: 3206
	public enum MissionStatus
	{
		// Token: 0x04004B32 RID: 19250
		Undefined,
		// Token: 0x04004B33 RID: 19251
		Active,
		// Token: 0x04004B34 RID: 19252
		Accomplished,
		// Token: 0x04004B35 RID: 19253
		Failed,
		// Token: 0x04004B36 RID: 19254
		Completed,
		// Token: 0x04004B37 RID: 19255
		Pending
	}

	// Token: 0x02000C87 RID: 3207
	public enum MissionEventType
	{
		// Token: 0x04004B39 RID: 19257
		CUSTOM,
		// Token: 0x04004B3A RID: 19258
		HARVEST,
		// Token: 0x04004B3B RID: 19259
		CONVERSATION,
		// Token: 0x04004B3C RID: 19260
		KILL_ENTITY,
		// Token: 0x04004B3D RID: 19261
		ACQUIRE_ITEM,
		// Token: 0x04004B3E RID: 19262
		FREE_CRATE,
		// Token: 0x04004B3F RID: 19263
		MOUNT_ENTITY,
		// Token: 0x04004B40 RID: 19264
		HURT_ENTITY,
		// Token: 0x04004B41 RID: 19265
		PLAYER_TICK,
		// Token: 0x04004B42 RID: 19266
		CRAFT_ITEM,
		// Token: 0x04004B43 RID: 19267
		DEPLOY,
		// Token: 0x04004B44 RID: 19268
		HEAL,
		// Token: 0x04004B45 RID: 19269
		CLOTHINGCHANGED,
		// Token: 0x04004B46 RID: 19270
		STARTOVEN,
		// Token: 0x04004B47 RID: 19271
		CONSUME,
		// Token: 0x04004B48 RID: 19272
		ACQUITE_ITEM_STACK,
		// Token: 0x04004B49 RID: 19273
		OPEN_STORAGE,
		// Token: 0x04004B4A RID: 19274
		COOK,
		// Token: 0x04004B4B RID: 19275
		ENTER_TRIGGER,
		// Token: 0x04004B4C RID: 19276
		UPGRADE_BUILDING_GRADE,
		// Token: 0x04004B4D RID: 19277
		RESPAWN,
		// Token: 0x04004B4E RID: 19278
		METAL_DETECTOR_FIND,
		// Token: 0x04004B4F RID: 19279
		LONG_USE_OBJECT,
		// Token: 0x04004B50 RID: 19280
		PLAY_BOOMBOX
	}

	// Token: 0x02000C88 RID: 3208
	[Serializable]
	public class MissionObjectiveEntry
	{
		// Token: 0x06005CB9 RID: 23737 RVA: 0x0020D878 File Offset: 0x0020BA78
		public global::MissionObjective Get()
		{
			return this.objective;
		}

		// Token: 0x04004B51 RID: 19281
		public Translate.Phrase description;

		// Token: 0x04004B52 RID: 19282
		public bool startAfterPriorObjectives;

		// Token: 0x04004B53 RID: 19283
		public int[] startAfterCompletedObjectives;

		// Token: 0x04004B54 RID: 19284
		public int[] autoCompleteOtherObjectives;

		// Token: 0x04004B55 RID: 19285
		public bool onlyProgressIfStarted = true;

		// Token: 0x04004B56 RID: 19286
		public bool isRequired = true;

		// Token: 0x04004B57 RID: 19287
		public global::MissionObjective objective;

		// Token: 0x04004B58 RID: 19288
		public string[] requiredEntities;

		// Token: 0x04004B59 RID: 19289
		public List<global::BaseMission.MissionBonusReward> bonusRewards;
	}

	// Token: 0x02000C89 RID: 3209
	public struct MissionEventPayload
	{
		// Token: 0x04004B5A RID: 19290
		public NetworkableId NetworkIdentifier;

		// Token: 0x04004B5B RID: 19291
		public uint UintIdentifier;

		// Token: 0x04004B5C RID: 19292
		public int IntIdentifier;

		// Token: 0x04004B5D RID: 19293
		public Vector3 WorldPosition;

		// Token: 0x04004B5E RID: 19294
		public string StringIdentifier;
	}

	// Token: 0x02000C8A RID: 3210
	public struct MissionIdentifierData : IEquatable<global::BaseMission.MissionIdentifierData>
	{
		// Token: 0x06005CBB RID: 23739 RVA: 0x0020D898 File Offset: 0x0020BA98
		public MissionIdentifierData(global::BaseMission mission, NetworkableId missionProviderNetId)
		{
			this.mission = mission;
			this.missionProviderNetId = missionProviderNetId;
		}

		// Token: 0x06005CBC RID: 23740 RVA: 0x0020D8A8 File Offset: 0x0020BAA8
		public bool Equals(global::BaseMission.MissionIdentifierData other)
		{
			return this.mission.id == other.mission.id && this.missionProviderNetId == other.missionProviderNetId;
		}

		// Token: 0x06005CBD RID: 23741 RVA: 0x0020D8D8 File Offset: 0x0020BAD8
		public override bool Equals(object obj)
		{
			if (obj is global::BaseMission.MissionIdentifierData)
			{
				global::BaseMission.MissionIdentifierData other = (global::BaseMission.MissionIdentifierData)obj;
				return this.Equals(other);
			}
			return false;
		}

		// Token: 0x06005CBE RID: 23742 RVA: 0x0020D900 File Offset: 0x0020BB00
		public override int GetHashCode()
		{
			return HashCode.Combine<uint, ulong>(this.mission.id, this.missionProviderNetId.Value);
		}

		// Token: 0x04004B5F RID: 19295
		public global::BaseMission mission;

		// Token: 0x04004B60 RID: 19296
		public NetworkableId missionProviderNetId;
	}

	// Token: 0x02000C8B RID: 3211
	public struct MissionValidStateData
	{
		// Token: 0x06005CBF RID: 23743 RVA: 0x0020D920 File Offset: 0x0020BB20
		public MissionValidStateData(global::BaseMission.MissionInstance missionInstance, bool isValid, int lastUpdateFrame)
		{
			this.missionInstance = missionInstance;
			this.isValid = isValid;
			this.lastUpdateFrame = lastUpdateFrame;
		}

		// Token: 0x04004B61 RID: 19297
		public global::BaseMission.MissionInstance missionInstance;

		// Token: 0x04004B62 RID: 19298
		public bool isValid;

		// Token: 0x04004B63 RID: 19299
		public int lastUpdateFrame;
	}

	// Token: 0x02000C8C RID: 3212
	[Serializable]
	public class MissionEntityEntry
	{
		// Token: 0x04004B64 RID: 19300
		[FormerlySerializedAs("entityIdentifier")]
		public string identifier;

		// Token: 0x04004B65 RID: 19301
		public global::GameObjectRef entityRef;

		// Token: 0x04004B66 RID: 19302
		[global::BaseMission.PositionGenerator.PositionPointAttribute]
		public string spawnPositionToUse;

		// Token: 0x04004B67 RID: 19303
		public bool spawnOnMissionStart = true;

		// Token: 0x04004B68 RID: 19304
		public bool cleanupOnMissionFailed;

		// Token: 0x04004B69 RID: 19305
		public bool cleanupOnMissionSuccess;

		// Token: 0x04004B6A RID: 19306
		public global::ItemAmount[] overrideLootOnItem;
	}

	// Token: 0x02000C8D RID: 3213
	[Serializable]
	public class MissionReward
	{
		// Token: 0x06005CC1 RID: 23745 RVA: 0x0020D948 File Offset: 0x0020BB48
		public int GetRequiredInventorySlots()
		{
			return Mathf.CeilToInt(this.Item.GetAmount() / (float)this.Item.itemDef.stackable);
		}

		// Token: 0x04004B6B RID: 19307
		public global::BaseMission.RewardType RewardType;

		// Token: 0x04004B6C RID: 19308
		public global::ItemAmount Item;

		// Token: 0x04004B6D RID: 19309
		public global::BaseMission.NonItemReward NonItem;
	}

	// Token: 0x02000C8E RID: 3214
	[Serializable]
	public class MissionBonusReward : global::BaseMission.MissionReward
	{
		// Token: 0x04004B6E RID: 19310
		[Tooltip("If enabled, this reward will be dispensed for each amount the player got towards the target. Otherwise, this reward will only be dispensed once if the objective is fully complete.\nExample: if player achieved 2/3 for this bonus objective, then this reward will be dispensed 2 times.")]
		public bool isIncremental;
	}

	// Token: 0x02000C8F RID: 3215
	[Serializable]
	public class RewardsList
	{
		// Token: 0x04004B6F RID: 19311
		public List<global::BaseMission.MissionReward> rewards = new List<global::BaseMission.MissionReward>();
	}

	// Token: 0x02000C90 RID: 3216
	[Serializable]
	public class EraSpecificRewards
	{
		// Token: 0x04004B70 RID: 19312
		public Era[] eras;

		// Token: 0x04004B71 RID: 19313
		public List<global::BaseMission.RewardsList> rewardChoices = new List<global::BaseMission.RewardsList>();
	}

	// Token: 0x02000C91 RID: 3217
	[Serializable]
	public class NonItemReward
	{
		// Token: 0x04004B72 RID: 19314
		public Translate.Phrase DisplayPhrase;

		// Token: 0x04004B73 RID: 19315
		public Sprite DisplaySprite;

		// Token: 0x04004B74 RID: 19316
		public global::BaseMission.NonItemRewardType RewardType;
	}

	// Token: 0x02000C92 RID: 3218
	public enum NonItemRewardType
	{
		// Token: 0x04004B76 RID: 19318
		None,
		// Token: 0x04004B77 RID: 19319
		SafeZoneRespawnUnlock
	}

	// Token: 0x02000C93 RID: 3219
	public enum RewardType
	{
		// Token: 0x04004B79 RID: 19321
		Item,
		// Token: 0x04004B7A RID: 19322
		Other
	}

	// Token: 0x02000C94 RID: 3220
	public enum MissionFailReason
	{
		// Token: 0x04004B7C RID: 19324
		TimeOut,
		// Token: 0x04004B7D RID: 19325
		Disconnect,
		// Token: 0x04004B7E RID: 19326
		ResetPlayerState,
		// Token: 0x04004B7F RID: 19327
		Abandon,
		// Token: 0x04004B80 RID: 19328
		ObjectiveFailed,
		// Token: 0x04004B81 RID: 19329
		DeepSeaClosed
	}

	// Token: 0x02000C95 RID: 3221
	public class UpdateMissionValidStateWorkQueue : ObjectWorkQueue<global::BaseMission.MissionIdentifierData>
	{
		// Token: 0x06005CC7 RID: 23751 RVA: 0x0020D9AC File Offset: 0x0020BBAC
		protected override void RunJob(global::BaseMission.MissionIdentifierData missionIdentifierData)
		{
			bool flag;
			missionIdentifierData.mission.Server_UpdateMissionValidState(missionIdentifierData.missionProviderNetId, out flag);
		}
	}
}
