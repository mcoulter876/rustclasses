using System;
using ConVar;
using Network;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200023E RID: 574
public class MissionSlowUseObject : global::BaseEntity
{
	// Token: 0x0600259E RID: 9630 RVA: 0x000EB034 File Offset: 0x000E9234
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("MissionSlowUseObject.OnRpcMessage", 0))
		{
			if (rpc == 2005407348U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ServerUse ");
				}
				using (TimeWarning.New("ServerUse", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2005407348U, "ServerUse", this, player, 3f))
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
							this.ServerUse(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in ServerUse", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x0600259F RID: 9631 RVA: 0x000EB1E8 File Offset: 0x000E93E8
	public bool CanPlayerUse(global::BasePlayer player)
	{
		global::BaseMission.MissionInstance missionInstance;
		if (player.TryGetActiveMissionInstance(out missionInstance))
		{
			global::BaseMission.MissionObjectiveEntry[] objectives = missionInstance.GetMission().objectives;
			for (int i = 0; i < objectives.Length; i++)
			{
				global::MissionObjective objective = objectives[i].objective;
				global::MissionObjective_ActivateLongUseObject missionObjective_ActivateLongUseObject = objective as global::MissionObjective_ActivateLongUseObject;
				if (missionObjective_ActivateLongUseObject != null && !objective.IsCompleted(i, missionInstance) && objective.CanProgress(i, missionInstance) && missionObjective_ActivateLongUseObject.RequiredEntity.prefabID == this.prefabID)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x060025A0 RID: 9632 RVA: 0x000EB25C File Offset: 0x000E945C
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	private void ServerUse(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (this.CanPlayerUse(player))
		{
			player.ProcessMissionEvent(global::BaseMission.MissionEventType.LONG_USE_OBJECT, this.net.ID, 1f);
		}
	}

	// Token: 0x040013F6 RID: 5110
	public float InteractTime = 5f;
}
