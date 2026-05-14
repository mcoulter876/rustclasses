using System;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch;
using Network;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002AD RID: 685
public class SingleUseMissionStorageContainer : global::LootContainer
{
	// Token: 0x06002D00 RID: 11520 RVA: 0x0011D320 File Offset: 0x0011B520
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("SingleUseMissionStorageContainer.OnRpcMessage", 0))
		{
			if (rpc == 2761122970U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_UpdateNoteText ");
				}
				using (TimeWarning.New("Server_UpdateNoteText", 0))
				{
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
							this.Server_UpdateNoteText(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in Server_UpdateNoteText", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000326 RID: 806
	// (get) Token: 0x06002D01 RID: 11521 RVA: 0x0011D454 File Offset: 0x0011B654
	// (set) Token: 0x06002D02 RID: 11522 RVA: 0x0011D45C File Offset: 0x0011B65C
	[global::Sync(Autosave = true, Pack = false)]
	private ulong permittedUserId
	{
		[CompilerGenerated]
		get
		{
			return this.__sync_permittedUserId;
		}
		[CompilerGenerated]
		set
		{
			if (this.IsSyncVarEqual<ulong>(this.__sync_permittedUserId, value))
			{
				return;
			}
			this.__sync_permittedUserId = value;
			byte nameID = this.__GetWeaverID("permittedUserId");
			base.SV_SyncVarSend(nameID);
		}
	}

	// Token: 0x17000327 RID: 807
	// (get) Token: 0x06002D03 RID: 11523 RVA: 0x0011D4A0 File Offset: 0x0011B6A0
	private Action action_DestroyNoLoot
	{
		get
		{
			if (this._action_DestroyNoLoot == null)
			{
				this._action_DestroyNoLoot = new Action(this.Cleanup_NoLoot);
			}
			return this._action_DestroyNoLoot;
		}
	}

	// Token: 0x17000328 RID: 808
	// (get) Token: 0x06002D04 RID: 11524 RVA: 0x0011D4C4 File Offset: 0x0011B6C4
	private Action action_CheckShouldDisablePlayerRepulse
	{
		get
		{
			this._action_CheckShouldDisablePlayerRepulse = new Action(this.CheckShouldDisablePlayerRepulse);
			return this._action_CheckShouldDisablePlayerRepulse;
		}
	}

	// Token: 0x06002D05 RID: 11525 RVA: 0x0011D4E0 File Offset: 0x0011B6E0
	public override void ServerInit()
	{
		base.ServerInit();
		this.ResetCleanupTimer();
		this.StartPlayerRepulseCountdown();
	}

	// Token: 0x06002D06 RID: 11526 RVA: 0x0011D4F4 File Offset: 0x0011B6F4
	private void ResetCleanupTimer()
	{
		base.CancelInvoke(this.action_DestroyNoLoot);
		base.Invoke(this.action_DestroyNoLoot, 60f);
	}

	// Token: 0x06002D07 RID: 11527 RVA: 0x0011D514 File Offset: 0x0011B714
	private void StartPlayerRepulseCountdown()
	{
		this.mainCollider.enabled = false;
		this.playerForcer.enabled = true;
		base.InvokeRepeatingFixedTime(this.action_CheckShouldDisablePlayerRepulse);
	}

	// Token: 0x06002D08 RID: 11528 RVA: 0x0011D53C File Offset: 0x0011B73C
	private void CheckShouldDisablePlayerRepulse()
	{
		if (this.noOfTicks < 10)
		{
			this.noOfTicks++;
			return;
		}
		this.mainCollider.enabled = true;
		this.playerForcer.enabled = false;
		base.CancelInvokeFixedTime(this.action_CheckShouldDisablePlayerRepulse);
	}

	// Token: 0x06002D09 RID: 11529 RVA: 0x0011D57C File Offset: 0x0011B77C
	public void PermitUserId(ulong userId)
	{
		if (!base.isServer)
		{
			return;
		}
		if (this.permittedUserId != 0UL)
		{
			Debug.LogError(string.Format("Tried to permit user {0} to {1} but {2} has already been assigned", userId, base.name, this.permittedUserId));
			return;
		}
		this.permittedUserId = userId;
	}

	// Token: 0x06002D0A RID: 11530 RVA: 0x0011D5C8 File Offset: 0x0011B7C8
	public override bool CanBeLooted(global::BasePlayer player)
	{
		return player.userID == this.permittedUserId && base.CanBeLooted(player);
	}

	// Token: 0x06002D0B RID: 11531 RVA: 0x0011D5E8 File Offset: 0x0011B7E8
	public override void PlayerStoppedLooting(global::BasePlayer player)
	{
		if (player.userID == this.permittedUserId)
		{
			this.Cleanup_DropItems();
		}
	}

	// Token: 0x06002D0C RID: 11532 RVA: 0x0011D604 File Offset: 0x0011B804
	public override void OnKilled()
	{
		base.OnKilled();
		global::BasePlayer basePlayer;
		if (this.permittedUserId != 0UL && global::BasePlayer.TryFindByID(this.permittedUserId, out basePlayer))
		{
			global::BaseMission.MissionEventPayload payload = new global::BaseMission.MissionEventPayload
			{
				UintIdentifier = this.prefabID
			};
			basePlayer.ProcessMissionEvent(global::BaseMission.MissionEventType.KILL_ENTITY, payload, 0f);
		}
	}

	// Token: 0x06002D0D RID: 11533 RVA: 0x0011D654 File Offset: 0x0011B854
	private void Cleanup_NoLoot()
	{
		base.inventory.Clear();
		base.Kill(global::BaseNetworkable.DestroyMode.Gib);
	}

	// Token: 0x06002D0E RID: 11534 RVA: 0x0011D668 File Offset: 0x0011B868
	private void Cleanup_DropItems()
	{
		this.DropItems(null);
		base.Kill(global::BaseNetworkable.DestroyMode.Gib);
	}

	// Token: 0x06002D0F RID: 11535 RVA: 0x0011D678 File Offset: 0x0011B878
	[global::BaseEntity.RPC_Server]
	private void Server_UpdateNoteText(global::BaseEntity.RPCMessage msg)
	{
		global::Item slot = base.inventory.GetSlot(0);
		if (slot == null)
		{
			return;
		}
		slot.text = msg.read.String(256, false);
		slot.MarkDirty();
	}

	// Token: 0x06002D10 RID: 11536 RVA: 0x0011D6B4 File Offset: 0x0011B8B4
	private bool HasValidMission(global::BasePlayer player, out global::BaseMission.MissionInstance activeMissionInstance, out int activeObjectiveIndex)
	{
		activeMissionInstance = null;
		activeObjectiveIndex = -1;
		if (player == null)
		{
			return false;
		}
		if (!player.TryGetActiveMissionInstance(out activeMissionInstance))
		{
			return false;
		}
		global::BaseMission mission = activeMissionInstance.GetMission();
		int count = activeMissionInstance.objectiveStatuses.Count;
		int num = mission.objectives.Length;
		if (count != num)
		{
			Debug.LogError(string.Format("Mission instance for mission {0} contains data for {1} objectives but mission has {2} objectives", mission.name, count, num), mission);
			return false;
		}
		for (int i = 0; i < this.validMissions.Length; i++)
		{
			global::SingleUseMissionStorageContainer.MissionEntry missionEntry = this.validMissions[i];
			if (!(mission != missionEntry.mission))
			{
				for (int j = 0; j < activeMissionInstance.objectiveStatuses.Count; j++)
				{
					global::BaseMission.MissionInstance.ObjectiveStatus objectiveStatus = activeMissionInstance.objectiveStatuses[j];
					global::MissionObjective objective = mission.objectives[j].objective;
					if (objectiveStatus.IsObjectiveActive())
					{
						for (int k = 0; k < missionEntry.objectives.Length; k++)
						{
							if (objective == missionEntry.objectives[k])
							{
								activeObjectiveIndex = j;
								return true;
							}
						}
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06002D11 RID: 11537 RVA: 0x0011D7C8 File Offset: 0x0011B9C8
	protected override bool WriteSyncVar(byte id, NetWrite writer)
	{
		if (id == 0)
		{
			if (ConVar.Global.developer > 2)
			{
				string str = "SyncVar Writing: permittedUserId for ";
				NetworkableId id2 = this.net.ID;
				Debug.Log(str + id2.ToString());
			}
			base.SyncVarNetWrite<ulong>(writer, this.__sync_permittedUserId);
			return true;
		}
		return base.WriteSyncVar(id, writer);
	}

	// Token: 0x06002D12 RID: 11538 RVA: 0x0011D820 File Offset: 0x0011BA20
	protected override bool OnSyncVar(byte id, NetRead reader, bool fromAutoSave = false)
	{
		if (id == 0)
		{
			try
			{
				ulong _sync_permittedUserId = this.__sync_permittedUserId;
				ulong _sync_permittedUserId2 = reader.UInt64();
				this.__sync_permittedUserId = _sync_permittedUserId2;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
			return true;
		}
		return base.OnSyncVar(id, reader, fromAutoSave);
	}

	// Token: 0x06002D13 RID: 11539 RVA: 0x0011D870 File Offset: 0x0011BA70
	private byte __GetWeaverID(string propertyName)
	{
		if (propertyName == "permittedUserId")
		{
			return 0;
		}
		return byte.MaxValue;
	}

	// Token: 0x06002D14 RID: 11540 RVA: 0x0011D888 File Offset: 0x0011BA88
	protected override void WriteAutoSaveSyncVars(NetWrite writer)
	{
		base.WriteAutoSaveSyncVars(writer);
		this.WriteSyncVar(0, writer);
	}

	// Token: 0x06002D15 RID: 11541 RVA: 0x0011D89C File Offset: 0x0011BA9C
	protected override void ReadAutoSaveSyncVars(NetRead reader)
	{
		base.ReadAutoSaveSyncVars(reader);
		this.OnSyncVar(0, reader, true);
	}

	// Token: 0x06002D16 RID: 11542 RVA: 0x0011D8B0 File Offset: 0x0011BAB0
	protected override bool AutoSaveSyncVars(global::BaseNetworkable.SaveInfo save)
	{
		base.AutoSaveSyncVars(save);
		NetWrite netWrite = Network.Net.sv.StartWrite();
		this.WriteAutoSaveSyncVars(netWrite);
		ValueTuple<byte[], int> buffer = netWrite.GetBuffer();
		byte[] item = buffer.Item1;
		int item2 = buffer.Item2;
		if (this._autosaveBuffer == null)
		{
			this._autosaveBuffer = global::BaseEntity._autosaveBufferPool.Rent(item2);
		}
		if (this._autosaveBuffer.Length < item2)
		{
			global::BaseEntity._autosaveBufferPool.Return(this._autosaveBuffer);
			this._autosaveBuffer = global::BaseEntity._autosaveBufferPool.Rent(item2);
		}
		Buffer.BlockCopy(item, 0, this._autosaveBuffer, 0, item2);
		save.msg.baseEntity.syncVars = this._autosaveBuffer;
		Facepunch.Pool.Free<NetWrite>(ref netWrite);
		return true;
	}

	// Token: 0x06002D17 RID: 11543 RVA: 0x0011D95C File Offset: 0x0011BB5C
	protected override bool AutoLoadSyncVars(global::BaseNetworkable.LoadInfo load)
	{
		base.AutoLoadSyncVars(load);
		if (load.msg.baseEntity != null && load.msg.baseEntity.syncVars != null)
		{
			NetRead netRead = Facepunch.Pool.Get<NetRead>();
			netRead.Init(load.msg.baseEntity.syncVars.AsSpan<byte>());
			this.ReadAutoSaveSyncVars(netRead);
			Facepunch.Pool.Free<NetRead>(ref netRead);
		}
		return true;
	}

	// Token: 0x06002D18 RID: 11544 RVA: 0x0011D9C4 File Offset: 0x0011BBC4
	protected override void ResetSyncVars()
	{
		base.ResetSyncVars();
		this.__sync_permittedUserId = 0UL;
	}

	// Token: 0x06002D19 RID: 11545 RVA: 0x0011D9D4 File Offset: 0x0011BBD4
	protected override bool ShouldInvalidateCache(byte id)
	{
		return id == 0 || base.ShouldInvalidateCache(id);
	}

	// Token: 0x0400190A RID: 6410
	[Header("Mission settings")]
	public global::SingleUseMissionStorageContainer.MissionEntry[] validMissions = Array.Empty<global::SingleUseMissionStorageContainer.MissionEntry>();

	// Token: 0x0400190B RID: 6411
	[Header("Physics")]
	public Collider mainCollider;

	// Token: 0x0400190C RID: 6412
	public global::TriggerPlayerForce playerForcer;

	// Token: 0x0400190E RID: 6414
	private const float TIMEOUT_DURATION = 60f;

	// Token: 0x0400190F RID: 6415
	private Action _action_DestroyNoLoot;

	// Token: 0x04001910 RID: 6416
	private Action _action_CheckShouldDisablePlayerRepulse;

	// Token: 0x04001911 RID: 6417
	private int noOfTicks;

	// Token: 0x04001912 RID: 6418
	private const int ticksUntilDisablePlayerRepulse = 10;

	// Token: 0x04001913 RID: 6419
	private ulong __sync_permittedUserId;

	// Token: 0x020002AE RID: 686
	[Serializable]
	public class MissionEntry
	{
		// Token: 0x04001914 RID: 6420
		public global::BaseMission mission;

		// Token: 0x04001915 RID: 6421
		public global::MissionObjective[] objectives = Array.Empty<global::MissionObjective>();
	}
}
