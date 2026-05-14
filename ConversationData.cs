using System;
using ConVar;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000CF2 RID: 3314
[CreateAssetMenu(fileName = "NewConversation", menuName = "Rust/ConversationData", order = 1)]
public class ConversationData : ScriptableObject
{
	// Token: 0x06005E88 RID: 24200 RVA: 0x00217648 File Offset: 0x00215848
	public int GetSpeechNodeIndex(string guid)
	{
		for (int i = 0; i < this.speechNodes.Length; i++)
		{
			if (this.speechNodes[i].Guid == guid)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06005E89 RID: 24201 RVA: 0x00217680 File Offset: 0x00215880
	public int GetControlNodeIndex(string guid)
	{
		for (int i = 0; i < this.controlNodes.Length; i++)
		{
			if (this.controlNodes[i].Guid == guid)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06005E8A RID: 24202 RVA: 0x002176B8 File Offset: 0x002158B8
	public global::ConversationData.AbstractSpeechNodeData GetSpeechNodeData(int index)
	{
		if (index < 0)
		{
			return null;
		}
		if (this.speechNodes != null && index < this.speechNodes.Length)
		{
			return this.speechNodes[index];
		}
		return null;
	}

	// Token: 0x06005E8B RID: 24203 RVA: 0x002176E0 File Offset: 0x002158E0
	public global::ConversationData.AbstractSpeechNodeData GetFirstSpeechNodeFrom(global::BasePlayer player, global::IConversationProvider provider, string guid, out int nodeIndex)
	{
		global::ConversationData.AbstractConversationNodeData nodeData = this.GetNodeData(guid);
		nodeIndex = -1;
		for (;;)
		{
			global::ConversationData.BranchNodeData branchNodeData = nodeData as global::ConversationData.BranchNodeData;
			if (branchNodeData == null)
			{
				break;
			}
			guid = branchNodeData.GetConditionalResultingNode(player, provider);
			nodeData = this.GetNodeData(guid);
		}
		global::ConversationData.AbstractSpeechNodeData abstractSpeechNodeData = nodeData as global::ConversationData.AbstractSpeechNodeData;
		if (abstractSpeechNodeData != null)
		{
			nodeIndex = this.GetSpeechNodeIndex(abstractSpeechNodeData.Guid);
			return abstractSpeechNodeData;
		}
		return null;
	}

	// Token: 0x06005E8C RID: 24204 RVA: 0x00217734 File Offset: 0x00215934
	public bool TryGetNodeData(string nodeGuid, out global::ConversationData.AbstractConversationNodeData nodeData)
	{
		nodeData = this.GetNodeData(nodeGuid);
		return nodeData != null;
	}

	// Token: 0x06005E8D RID: 24205 RVA: 0x00217744 File Offset: 0x00215944
	public global::ConversationData.AbstractConversationNodeData GetNodeData(string nodeGuid)
	{
		if (string.IsNullOrWhiteSpace(nodeGuid))
		{
			return null;
		}
		if (this.entryPoint.Guid == nodeGuid)
		{
			return this.entryPoint;
		}
		foreach (global::ConversationData.AbstractSpeechNodeData abstractSpeechNodeData in this.speechNodes)
		{
			if (abstractSpeechNodeData.Guid == nodeGuid)
			{
				return abstractSpeechNodeData;
			}
		}
		foreach (global::ConversationData.AbstractConversationNodeData abstractConversationNodeData in this.controlNodes)
		{
			if (abstractConversationNodeData.Guid == nodeGuid)
			{
				return abstractConversationNodeData;
			}
		}
		return null;
	}

	// Token: 0x06005E8E RID: 24206 RVA: 0x002177CC File Offset: 0x002159CC
	public void FindAllMissionAssignments(BufferList<global::BaseMission> results)
	{
		foreach (global::ConversationData.AbstractSpeechNodeData abstractSpeechNodeData in this.speechNodes)
		{
			if (!(abstractSpeechNodeData is global::ConversationData.MissionListSpeechNodeData))
			{
				global::ConversationData.ResponseNode[] array2 = null;
				global::ConversationData.SpeechNodeData speechNodeData = abstractSpeechNodeData as global::ConversationData.SpeechNodeData;
				if (speechNodeData != null)
				{
					array2 = speechNodeData.responses;
				}
				else
				{
					global::ConversationData.MissionPreviewSpeechNodeData missionPreviewSpeechNodeData = abstractSpeechNodeData as global::ConversationData.MissionPreviewSpeechNodeData;
					if (missionPreviewSpeechNodeData != null)
					{
						array2 = missionPreviewSpeechNodeData.responses;
					}
				}
				foreach (global::ConversationData.ResponseNode responseNode in array2)
				{
					if (responseNode.actionType == global::ConversationData.ResponseNode.ActionType.AssignMission && responseNode.actionMission != null)
					{
						results.Add(responseNode.actionMission);
					}
				}
			}
		}
	}

	// Token: 0x04004D35 RID: 19765
	public string shortname;

	// Token: 0x04004D36 RID: 19766
	public Sprite providerIcon;

	// Token: 0x04004D37 RID: 19767
	public bool canBeCancelled = true;

	// Token: 0x04004D38 RID: 19768
	public global::ConversationData.EntryNodeData entryPoint;

	// Token: 0x04004D39 RID: 19769
	[SerializeReference]
	public global::ConversationData.AbstractSpeechNodeData[] speechNodes = Array.Empty<global::ConversationData.AbstractSpeechNodeData>();

	// Token: 0x04004D3A RID: 19770
	[SerializeReference]
	public global::ConversationData.AbstractConversationNodeData[] controlNodes = Array.Empty<global::ConversationData.AbstractConversationNodeData>();

	// Token: 0x02000CF3 RID: 3315
	[Serializable]
	public class ResponseNode
	{
		// Token: 0x06005E90 RID: 24208 RVA: 0x00217894 File Offset: 0x00215A94
		public bool PassesConditions(global::BasePlayer player, global::IConversationProvider provider)
		{
			global::ConversationData.ConversationCondition[] array = this.conditions;
			for (int i = 0; i < array.Length; i++)
			{
				if (!array[i].Passes(player, provider))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06005E91 RID: 24209 RVA: 0x002178C8 File Offset: 0x00215AC8
		public string GetFailedSpeechNode(global::BasePlayer player, global::IConversationProvider provider)
		{
			foreach (global::ConversationData.ConversationCondition conversationCondition in this.conditions)
			{
				if (!conversationCondition.Passes(player, provider))
				{
					return conversationCondition.failedSpeechNode;
				}
			}
			return "";
		}

		// Token: 0x06005E92 RID: 24210 RVA: 0x00217904 File Offset: 0x00215B04
		public string GetActionString()
		{
			switch (this.actionType)
			{
			case global::ConversationData.ResponseNode.ActionType.Custom:
				return this.actionString ?? "";
			case global::ConversationData.ResponseNode.ActionType.None:
				return "";
			case global::ConversationData.ResponseNode.ActionType.AssignMission:
				if (!(this.actionMission != null) || string.IsNullOrWhiteSpace(this.actionMission.shortname))
				{
					return "";
				}
				return "assignmission " + this.actionMission.shortname;
			default:
				Debug.LogWarning(string.Format("Cannot get conversation action string! Unhandled action type: {0}", this.actionType));
				return "";
			}
		}

		// Token: 0x04004D3B RID: 19771
		public Translate.Phrase responseTextLocalized;

		// Token: 0x04004D3C RID: 19772
		public global::ConversationData.ConversationCondition[] conditions = Array.Empty<global::ConversationData.ConversationCondition>();

		// Token: 0x04004D3D RID: 19773
		public global::ConversationData.ResponseNode.ActionType actionType;

		// Token: 0x04004D3E RID: 19774
		public string actionString = string.Empty;

		// Token: 0x04004D3F RID: 19775
		public global::BaseMission actionMission;

		// Token: 0x04004D40 RID: 19776
		public string resultingSpeechNode;

		// Token: 0x02000CF4 RID: 3316
		public enum ActionType
		{
			// Token: 0x04004D42 RID: 19778
			Custom,
			// Token: 0x04004D43 RID: 19779
			None,
			// Token: 0x04004D44 RID: 19780
			AssignMission
		}
	}

	// Token: 0x02000CF5 RID: 3317
	[Serializable]
	public abstract class AbstractConversationNodeData : ISerializationCallbackReceiver
	{
		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x06005E94 RID: 24212 RVA: 0x002179C0 File Offset: 0x00215BC0
		// (set) Token: 0x06005E95 RID: 24213 RVA: 0x002179C8 File Offset: 0x00215BC8
		public string Guid { get; private set; }

		// Token: 0x06005E96 RID: 24214 RVA: 0x002179D4 File Offset: 0x00215BD4
		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
			this.GenerateNewGuidIfEmpty();
		}

		// Token: 0x06005E97 RID: 24215 RVA: 0x002179DC File Offset: 0x00215BDC
		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
			this.GenerateNewGuidIfEmpty();
		}

		// Token: 0x06005E98 RID: 24216 RVA: 0x002179E4 File Offset: 0x00215BE4
		public void GenerateNewGuidIfEmpty()
		{
			if (string.IsNullOrWhiteSpace(this.Guid))
			{
				this.Guid = System.Guid.NewGuid().ToString();
			}
		}

		// Token: 0x04004D46 RID: 19782
		public Vector2 nodePosition;
	}

	// Token: 0x02000CF6 RID: 3318
	[Serializable]
	public abstract class AbstractSpeechNodeData : global::ConversationData.AbstractConversationNodeData
	{
		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x06005E9A RID: 24218
		public abstract string StatementTranslated { get; }

		// Token: 0x04004D47 RID: 19783
		public global::ConversationData.ResponseNode[] responses = Array.Empty<global::ConversationData.ResponseNode>();
	}

	// Token: 0x02000CF7 RID: 3319
	[Serializable]
	public abstract class AbstractActionEventNodeData : global::ConversationData.AbstractConversationNodeData
	{
		// Token: 0x04004D48 RID: 19784
		public string resultingNode;
	}

	// Token: 0x02000CF8 RID: 3320
	[Serializable]
	public class EntryNodeData : global::ConversationData.AbstractConversationNodeData
	{
		// Token: 0x04004D49 RID: 19785
		public string resultingNode;
	}

	// Token: 0x02000CF9 RID: 3321
	[Serializable]
	public class SpeechNodeData : global::ConversationData.AbstractSpeechNodeData
	{
		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x06005E9E RID: 24222 RVA: 0x00217A44 File Offset: 0x00215C44
		public override string StatementTranslated
		{
			get
			{
				return this.statement.translated;
			}
		}

		// Token: 0x04004D4A RID: 19786
		public string shortname;

		// Token: 0x04004D4B RID: 19787
		[FormerlySerializedAs("statementLocalized")]
		public Translate.Phrase statement;
	}

	// Token: 0x02000CFA RID: 3322
	[Serializable]
	public class MissionListSpeechNodeData : global::ConversationData.AbstractSpeechNodeData
	{
		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x06005EA0 RID: 24224 RVA: 0x00217A5C File Offset: 0x00215C5C
		public override string StatementTranslated
		{
			get
			{
				return this.statement.translated;
			}
		}

		// Token: 0x04004D4C RID: 19788
		public Translate.Phrase statement;

		// Token: 0x04004D4D RID: 19789
		public global::ConversationData.MissionListNodeOptionData[] resultingNodeOptions = Array.Empty<global::ConversationData.MissionListNodeOptionData>();

		// Token: 0x04004D4E RID: 19790
		[FormerlySerializedAs("resultingNode")]
		public string defaultResultingNode;
	}

	// Token: 0x02000CFB RID: 3323
	[Serializable]
	public class MissionListNodeOptionData
	{
		// Token: 0x04004D4F RID: 19791
		public global::BaseMission selectedMission;

		// Token: 0x04004D50 RID: 19792
		public string resultingNode;
	}

	// Token: 0x02000CFC RID: 3324
	[Serializable]
	public class MissionPreviewSpeechNodeData : global::ConversationData.AbstractSpeechNodeData
	{
		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x06005EA3 RID: 24227 RVA: 0x00217A88 File Offset: 0x00215C88
		public override string StatementTranslated
		{
			get
			{
				return string.Empty;
			}
		}
	}

	// Token: 0x02000CFD RID: 3325
	[Serializable]
	public class BranchNodeData : global::ConversationData.AbstractConversationNodeData
	{
		// Token: 0x06005EA5 RID: 24229 RVA: 0x00217A98 File Offset: 0x00215C98
		public string GetConditionalResultingNode(global::BasePlayer player, global::IConversationProvider provider)
		{
			if (!this.condition.Passes(player, provider))
			{
				return this.falseResultingNode;
			}
			return this.trueResultingNode;
		}

		// Token: 0x04004D51 RID: 19793
		public global::ConversationData.ConversationCondition condition = new global::ConversationData.ConversationCondition();

		// Token: 0x04004D52 RID: 19794
		public string trueResultingNode;

		// Token: 0x04004D53 RID: 19795
		public string falseResultingNode;
	}

	// Token: 0x02000CFE RID: 3326
	[Serializable]
	public class ActionEventOtherPlayerInvokedData : global::ConversationData.AbstractActionEventNodeData
	{
	}

	// Token: 0x02000CFF RID: 3327
	[Serializable]
	public class ActionEventPlayerTooPoorNodeData : global::ConversationData.AbstractActionEventNodeData
	{
	}

	// Token: 0x02000D00 RID: 3328
	[Serializable]
	public class ActionEventMissionCompletedNodeData : global::ConversationData.AbstractActionEventNodeData
	{
		// Token: 0x06005EA9 RID: 24233 RVA: 0x00217ADC File Offset: 0x00215CDC
		public string GetResultingNodeForMission(uint missionId)
		{
			for (int i = 0; i < this.resultingNodeOptions.Length; i++)
			{
				if (missionId == this.resultingNodeOptions[i].selectedMission.id)
				{
					return this.resultingNodeOptions[i].resultingNode;
				}
			}
			return this.resultingNode;
		}

		// Token: 0x04004D54 RID: 19796
		public global::ConversationData.MissionListNodeOptionData[] resultingNodeOptions = Array.Empty<global::ConversationData.MissionListNodeOptionData>();
	}

	// Token: 0x02000D01 RID: 3329
	public class DisplayGraphViewButtonAttribute : PropertyAttribute
	{
	}

	// Token: 0x02000D02 RID: 3330
	[Serializable]
	public class ConversationCondition
	{
		// Token: 0x06005EAC RID: 24236 RVA: 0x00217B44 File Offset: 0x00215D44
		public bool Passes(global::BasePlayer player, global::IConversationProvider provider)
		{
			bool flag = false;
			switch (this.conditionType)
			{
			case global::ConversationData.ConversationCondition.ConditionType.HasHealth:
				flag = (player.health >= this.conditionAmount);
				break;
			case global::ConversationData.ConversationCondition.ConditionType.HasScrap:
				flag = ((long)player.inventory.GetAmount(global::ItemManager.FindItemDefinition("scrap").itemid, false) >= (long)((ulong)this.conditionAmount));
				break;
			case global::ConversationData.ConversationCondition.ConditionType.ProviderBusy:
				flag = provider.ProviderBusy();
				break;
			case global::ConversationData.ConversationCondition.ConditionType.MissionComplete:
				flag = player.HasCompletedMission(this.MissionID());
				break;
			case global::ConversationData.ConversationCondition.ConditionType.MissionAttempted:
				flag = player.HasAttemptedMission(this.MissionID());
				break;
			case global::ConversationData.ConversationCondition.ConditionType.PlayerCanAcceptMission:
				flag = player.Server_CanAcceptMission(provider as global::IMissionProvider, this.MissionID());
				break;
			case global::ConversationData.ConversationCondition.ConditionType.ConVar:
				flag = global::ConversationData.ConversationCondition.GetNPCConvar(this.conditionString);
				break;
			case global::ConversationData.ConversationCondition.ConditionType.ProviderHasMissionAvailable:
			{
				global::IMissionProvider missionProvider = provider as global::IMissionProvider;
				flag = (missionProvider != null && missionProvider.Server_HasMissionAvailable(player));
				break;
			}
			case global::ConversationData.ConversationCondition.ConditionType.PlayerHasAnyMissionActive:
				flag = player.IsAnyMissionActive();
				break;
			case global::ConversationData.ConversationCondition.ConditionType.PlayerHasRecentlyCompletedMission:
			{
				global::IMissionProvider missionProvider2 = provider as global::IMissionProvider;
				flag = (missionProvider2 != null && missionProvider2.HasPlayerRecentlyCompletedMission(player));
				break;
			}
			case global::ConversationData.ConversationCondition.ConditionType.PlayerHasPaidFoodToll:
			{
				global::DeepSeaManager deepSeaManager = global::DeepSeaManager.Get(player.isServer);
				if (deepSeaManager != null)
				{
					flag = deepSeaManager.HasPaidFoodToll(player);
				}
				break;
			}
			case global::ConversationData.ConversationCondition.ConditionType.IsNPCInDeepSea:
				flag = (global::PointEntity<global::DeepSeaManager>.ServerInstance != null && global::DeepSeaManager.IsInsideDeepSea(provider.Entity()));
				break;
			}
			if (!this.inverse)
			{
				return flag;
			}
			return !flag;
		}

		// Token: 0x06005EAD RID: 24237 RVA: 0x00217CB8 File Offset: 0x00215EB8
		private static bool GetNPCConvar(string convarString)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(convarString);
			if (num <= 2288122930U)
			{
				if (num <= 1766602660U)
				{
					if (num != 1254100443U)
					{
						if (num == 1766602660U)
						{
							if (convarString == "vendor_scrap_heli_enabled")
							{
								return ConVar.NPC_ConVars.vendor_scrap_heli_enabled;
							}
						}
					}
					else if (convarString == "vendor_rhib_enabled")
					{
						return ConVar.NPC_ConVars.vendor_rhib_enabled;
					}
				}
				else if (num != 2054382233U)
				{
					if (num == 2288122930U)
					{
						if (convarString == "vendor_sub_solo_enabled")
						{
							return ConVar.NPC_ConVars.vendor_sub_solo_enabled;
						}
					}
				}
				else if (convarString == "vendor_hab_enabled")
				{
					return ConVar.NPC_ConVars.vendor_hab_enabled;
				}
			}
			else if (num <= 3017992204U)
			{
				if (num != 2650625576U)
				{
					if (num == 3017992204U)
					{
						if (convarString == "vendor_minicopter_enabled")
						{
							return ConVar.NPC_ConVars.vendor_minicopter_enabled;
						}
					}
				}
				else if (convarString == "vendor_rowboat_enabled")
				{
					return ConVar.NPC_ConVars.vendor_rowboat_enabled;
				}
			}
			else if (num != 3283068395U)
			{
				if (num == 3737668675U)
				{
					if (convarString == "vendor_attack_heli_enabled")
					{
						return ConVar.NPC_ConVars.vendor_attack_heli_enabled;
					}
				}
			}
			else if (convarString == "vendor_sub_duo_enabled")
			{
				return ConVar.NPC_ConVars.vendor_sub_duo_enabled;
			}
			return false;
		}

		// Token: 0x06005EAE RID: 24238 RVA: 0x00217DF0 File Offset: 0x00215FF0
		private uint MissionID()
		{
			if (!(this.conditionMission != null))
			{
				return this.conditionAmount;
			}
			return this.conditionMission.id;
		}

		// Token: 0x04004D55 RID: 19797
		public global::ConversationData.ConversationCondition.ConditionType conditionType;

		// Token: 0x04004D56 RID: 19798
		public uint conditionAmount;

		// Token: 0x04004D57 RID: 19799
		public string conditionString = "";

		// Token: 0x04004D58 RID: 19800
		public global::BaseMission conditionMission;

		// Token: 0x04004D59 RID: 19801
		public bool inverse;

		// Token: 0x04004D5A RID: 19802
		public string failedSpeechNode;

		// Token: 0x02000D03 RID: 3331
		public enum ConditionType
		{
			// Token: 0x04004D5C RID: 19804
			None,
			// Token: 0x04004D5D RID: 19805
			HasHealth,
			// Token: 0x04004D5E RID: 19806
			HasScrap,
			// Token: 0x04004D5F RID: 19807
			ProviderBusy,
			// Token: 0x04004D60 RID: 19808
			MissionComplete,
			// Token: 0x04004D61 RID: 19809
			MissionAttempted,
			// Token: 0x04004D62 RID: 19810
			PlayerCanAcceptMission,
			// Token: 0x04004D63 RID: 19811
			ConVar,
			// Token: 0x04004D64 RID: 19812
			ProviderHasMissionAvailable,
			// Token: 0x04004D65 RID: 19813
			PlayerHasAnyMissionActive,
			// Token: 0x04004D66 RID: 19814
			PlayerHasRecentlyCompletedMission,
			// Token: 0x04004D67 RID: 19815
			PlayerHasPaidFoodToll,
			// Token: 0x04004D68 RID: 19816
			IsNPCInDeepSea
		}
	}
}
