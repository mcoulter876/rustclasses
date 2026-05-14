using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ConVar;
using Network;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001CE RID: 462
public class DigitSendCodeLock : global::CodeLock
{
	// Token: 0x06001FE0 RID: 8160 RVA: 0x000C5720 File Offset: 0x000C3920
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("DigitSendCodeLock.OnRpcMessage", 0))
		{
			if (rpc == 3077276815U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - OnDigitEntered ");
				}
				using (TimeWarning.New("OnDigitEntered", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3077276815U, "OnDigitEntered", this, player, 4UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(3077276815U, "OnDigitEntered", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.OnDigitEntered(rpc2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in OnDigitEntered", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x170001E8 RID: 488
	// (get) Token: 0x06001FE1 RID: 8161 RVA: 0x000C58F0 File Offset: 0x000C3AF0
	// (set) Token: 0x06001FE2 RID: 8162 RVA: 0x000C58F8 File Offset: 0x000C3AF8
	[global::Sync]
	private int digitsInputted
	{
		[CompilerGenerated]
		get
		{
			return this.__sync_digitsInputted;
		}
		[CompilerGenerated]
		set
		{
			if (this.IsSyncVarEqual<int>(this.__sync_digitsInputted, value))
			{
				return;
			}
			this.__sync_digitsInputted = value;
			byte nameID = this.__GetWeaverID("digitsInputted");
			base.QueueSyncVar(nameID);
		}
	}

	// Token: 0x06001FE3 RID: 8163 RVA: 0x000C593C File Offset: 0x000C3B3C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(4UL)]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	private void OnDigitEntered(global::BaseEntity.RPCMessage rpc)
	{
		int digitsInputted = (int)rpc.read.Int16();
		this.digitsInputted = digitsInputted;
	}

	// Token: 0x06001FE4 RID: 8164 RVA: 0x000C595C File Offset: 0x000C3B5C
	protected override bool WriteSyncVar(byte id, NetWrite writer)
	{
		if (id == 0)
		{
			if (ConVar.Global.developer > 2)
			{
				string str = "SyncVar Writing: digitsInputted for ";
				NetworkableId id2 = this.net.ID;
				Debug.Log(str + id2.ToString());
			}
			base.SyncVarNetWrite<int>(writer, this.__sync_digitsInputted);
			return true;
		}
		return base.WriteSyncVar(id, writer);
	}

	// Token: 0x06001FE5 RID: 8165 RVA: 0x000C59B4 File Offset: 0x000C3BB4
	protected override bool OnSyncVar(byte id, NetRead reader, bool fromAutoSave = false)
	{
		if (id == 0)
		{
			try
			{
				int _sync_digitsInputted = this.__sync_digitsInputted;
				int _sync_digitsInputted2 = reader.Int32();
				this.__sync_digitsInputted = _sync_digitsInputted2;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
			return true;
		}
		return base.OnSyncVar(id, reader, fromAutoSave);
	}

	// Token: 0x06001FE6 RID: 8166 RVA: 0x000C5A04 File Offset: 0x000C3C04
	private byte __GetWeaverID(string propertyName)
	{
		if (propertyName == "digitsInputted")
		{
			return 0;
		}
		return byte.MaxValue;
	}

	// Token: 0x06001FE7 RID: 8167 RVA: 0x000C5A1C File Offset: 0x000C3C1C
	protected override void WriteAutoSaveSyncVars(NetWrite writer)
	{
		base.WriteAutoSaveSyncVars(writer);
	}

	// Token: 0x06001FE8 RID: 8168 RVA: 0x000C5A28 File Offset: 0x000C3C28
	protected override void ReadAutoSaveSyncVars(NetRead reader)
	{
		base.ReadAutoSaveSyncVars(reader);
	}

	// Token: 0x06001FE9 RID: 8169 RVA: 0x000C5A34 File Offset: 0x000C3C34
	protected override bool AutoSaveSyncVars(global::BaseNetworkable.SaveInfo save)
	{
		base.AutoSaveSyncVars(save);
		return true;
	}

	// Token: 0x06001FEA RID: 8170 RVA: 0x000C5A40 File Offset: 0x000C3C40
	protected override bool AutoLoadSyncVars(global::BaseNetworkable.LoadInfo load)
	{
		base.AutoLoadSyncVars(load);
		return true;
	}

	// Token: 0x06001FEB RID: 8171 RVA: 0x000C5A4C File Offset: 0x000C3C4C
	protected override void ResetSyncVars()
	{
		base.ResetSyncVars();
		this.__sync_digitsInputted = 0;
	}

	// Token: 0x06001FEC RID: 8172 RVA: 0x000C5A5C File Offset: 0x000C3C5C
	protected override bool ShouldInvalidateCache(byte id)
	{
		return id == 0 || base.ShouldInvalidateCache(id);
	}

	// Token: 0x04000F90 RID: 3984
	public ParticleSystem digitsViewParticleSystem;

	// Token: 0x04000F91 RID: 3985
	public List<Transform> digitsParticleAnchorsFront;

	// Token: 0x04000F92 RID: 3986
	public List<Transform> digitsParticleAnchorsBack;

	// Token: 0x04000F93 RID: 3987
	private int __sync_digitsInputted;
}
