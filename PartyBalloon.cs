using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch;
using Network;
using ntw.CurvedTextMeshPro;
using Rust.UI;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000260 RID: 608
public class PartyBalloon : global::BaseCombatEntity
{
	// Token: 0x060027B8 RID: 10168 RVA: 0x000FADA0 File Offset: 0x000F8FA0
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("PartyBalloon.OnRpcMessage", 0))
		{
			if (rpc == 1887711985U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - LockBalloon ");
				}
				using (TimeWarning.New("LockBalloon", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(1887711985U, "LockBalloon", this, player, 3f, false))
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
							this.LockBalloon(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in LockBalloon", true);
					}
				}
				return true;
			}
			if (rpc == 473707823U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_ConfigureBalloon ");
				}
				using (TimeWarning.New("RPC_ConfigureBalloon", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(473707823U, "RPC_ConfigureBalloon", this, player, 2UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(473707823U, "RPC_ConfigureBalloon", this, player, 3f))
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
							this.RPC_ConfigureBalloon(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in RPC_ConfigureBalloon", true);
					}
				}
				return true;
			}
			if (rpc == 2622659557U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - UnLockBalloon ");
				}
				using (TimeWarning.New("UnLockBalloon", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2622659557U, "UnLockBalloon", this, player, 3f, false))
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
							this.UnLockBalloon(msg4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in UnLockBalloon", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x170002AC RID: 684
	// (get) Token: 0x060027B9 RID: 10169 RVA: 0x000FB240 File Offset: 0x000F9440
	// (set) Token: 0x060027BA RID: 10170 RVA: 0x000FB248 File Offset: 0x000F9448
	[global::Sync(Autosave = true)]
	public string BalloonText
	{
		[CompilerGenerated]
		get
		{
			return this.__sync_BalloonText;
		}
		[CompilerGenerated]
		set
		{
			if (this.IsSyncVarEqual<string>(this.__sync_BalloonText, value))
			{
				return;
			}
			this.__sync_BalloonText = value;
			byte nameID = this.__GetWeaverID("BalloonText");
			base.QueueSyncVar(nameID);
		}
	}

	// Token: 0x170002AD RID: 685
	// (get) Token: 0x060027BB RID: 10171 RVA: 0x000FB28C File Offset: 0x000F948C
	// (set) Token: 0x060027BC RID: 10172 RVA: 0x000FB294 File Offset: 0x000F9494
	[global::Sync(Autosave = true)]
	public Color BalloonColour
	{
		[CompilerGenerated]
		get
		{
			return this.__sync_BalloonColour;
		}
		[CompilerGenerated]
		set
		{
			if (this.IsSyncVarEqual<Color>(this.__sync_BalloonColour, value))
			{
				return;
			}
			this.__sync_BalloonColour = value;
			byte nameID = this.__GetWeaverID("BalloonColour");
			base.QueueSyncVar(nameID);
		}
	}

	// Token: 0x170002AE RID: 686
	// (get) Token: 0x060027BD RID: 10173 RVA: 0x000FB2D8 File Offset: 0x000F94D8
	// (set) Token: 0x060027BE RID: 10174 RVA: 0x000FB2E0 File Offset: 0x000F94E0
	[global::Sync(Autosave = true)]
	public Color TextColour
	{
		[CompilerGenerated]
		get
		{
			return this.__sync_TextColour;
		}
		[CompilerGenerated]
		set
		{
			if (this.IsSyncVarEqual<Color>(this.__sync_TextColour, value))
			{
				return;
			}
			this.__sync_TextColour = value;
			byte nameID = this.__GetWeaverID("TextColour");
			base.QueueSyncVar(nameID);
		}
	}

	// Token: 0x060027BF RID: 10175 RVA: 0x000FB324 File Offset: 0x000F9524
	public virtual bool CanUpdateBalloon(global::BasePlayer player)
	{
		return player.IsAdmin || player.IsDeveloper || (player.CanBuild() && (!base.IsLocked() || player.userID == base.OwnerID));
	}

	// Token: 0x060027C0 RID: 10176 RVA: 0x000FB360 File Offset: 0x000F9560
	public bool CanUnlockBalloon(global::BasePlayer player)
	{
		return base.IsLocked() && this.CanUpdateBalloon(player);
	}

	// Token: 0x060027C1 RID: 10177 RVA: 0x000FB374 File Offset: 0x000F9574
	public bool CanLockBalloon(global::BasePlayer player)
	{
		return !base.IsLocked() && this.CanUpdateBalloon(player);
	}

	// Token: 0x060027C2 RID: 10178 RVA: 0x000FB388 File Offset: 0x000F9588
	public override void ServerInit()
	{
		base.ServerInit();
		this.BalloonColour = Color.white;
		this.TextColour = Color.white;
	}

	// Token: 0x060027C3 RID: 10179 RVA: 0x000FB3A8 File Offset: 0x000F95A8
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(2UL)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void RPC_ConfigureBalloon(global::BaseEntity.RPCMessage msg)
	{
		string balloonText = msg.read.String(256, false);
		Color balloonColour = msg.read.Color();
		Color textColour = msg.read.Color();
		this.SetBalloonText(balloonText);
		this.SetBalloonColour(balloonColour);
		this.SetTextColour(textColour);
	}

	// Token: 0x060027C4 RID: 10180 RVA: 0x000FB3F4 File Offset: 0x000F95F4
	public void SetBalloonText(string text)
	{
		this.BalloonText = text;
	}

	// Token: 0x060027C5 RID: 10181 RVA: 0x000FB400 File Offset: 0x000F9600
	public void SetBalloonColour(Color colour)
	{
		this.BalloonColour = colour;
	}

	// Token: 0x060027C6 RID: 10182 RVA: 0x000FB40C File Offset: 0x000F960C
	public void SetTextColour(Color colour)
	{
		this.TextColour = colour;
	}

	// Token: 0x060027C7 RID: 10183 RVA: 0x000FB418 File Offset: 0x000F9618
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void LockBalloon(global::BaseEntity.RPCMessage msg)
	{
		if (!msg.player.CanInteract())
		{
			return;
		}
		if (!this.CanUpdateBalloon(msg.player))
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Locked, true, false, true);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		base.OwnerID = msg.player.userID;
	}

	// Token: 0x060027C8 RID: 10184 RVA: 0x000FB46C File Offset: 0x000F966C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void UnLockBalloon(global::BaseEntity.RPCMessage msg)
	{
		if (!msg.player.CanInteract())
		{
			return;
		}
		if (!this.CanUnlockBalloon(msg.player))
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Locked, false, false, true);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x060027C9 RID: 10185 RVA: 0x000FB4A0 File Offset: 0x000F96A0
	protected override bool WriteSyncVar(byte id, NetWrite writer)
	{
		switch (id)
		{
		case 0:
			if (ConVar.Global.developer > 2)
			{
				string str = "SyncVar Writing: BalloonText for ";
				NetworkableId id2 = this.net.ID;
				Debug.Log(str + id2.ToString());
			}
			base.SyncVarNetWrite<string>(writer, this.__sync_BalloonText);
			return true;
		case 1:
			if (ConVar.Global.developer > 2)
			{
				string str2 = "SyncVar Writing: BalloonColour for ";
				NetworkableId id2 = this.net.ID;
				Debug.Log(str2 + id2.ToString());
			}
			base.SyncVarNetWrite<Color>(writer, this.__sync_BalloonColour);
			return true;
		case 2:
			if (ConVar.Global.developer > 2)
			{
				string str3 = "SyncVar Writing: TextColour for ";
				NetworkableId id2 = this.net.ID;
				Debug.Log(str3 + id2.ToString());
			}
			base.SyncVarNetWrite<Color>(writer, this.__sync_TextColour);
			return true;
		default:
			return base.WriteSyncVar(id, writer);
		}
	}

	// Token: 0x060027CA RID: 10186 RVA: 0x000FB58C File Offset: 0x000F978C
	protected override bool OnSyncVar(byte id, NetRead reader, bool fromAutoSave = false)
	{
		switch (id)
		{
		case 0:
			try
			{
				string _sync_BalloonText = this.__sync_BalloonText;
				string _sync_BalloonText2 = reader.String(256, false);
				this.__sync_BalloonText = _sync_BalloonText2;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
			return true;
		case 1:
			try
			{
				Color _sync_BalloonColour = this.__sync_BalloonColour;
				Color _sync_BalloonColour2 = reader.Color();
				this.__sync_BalloonColour = _sync_BalloonColour2;
			}
			catch (Exception exception2)
			{
				Debug.LogException(exception2);
			}
			return true;
		case 2:
			try
			{
				Color _sync_TextColour = this.__sync_TextColour;
				Color _sync_TextColour2 = reader.Color();
				this.__sync_TextColour = _sync_TextColour2;
			}
			catch (Exception exception3)
			{
				Debug.LogException(exception3);
			}
			return true;
		default:
			return base.OnSyncVar(id, reader, fromAutoSave);
		}
	}

	// Token: 0x060027CB RID: 10187 RVA: 0x000FB650 File Offset: 0x000F9850
	private byte __GetWeaverID(string propertyName)
	{
		if (propertyName == "BalloonText")
		{
			return 0;
		}
		if (propertyName == "BalloonColour")
		{
			return 1;
		}
		if (!(propertyName == "TextColour"))
		{
			return byte.MaxValue;
		}
		return 2;
	}

	// Token: 0x060027CC RID: 10188 RVA: 0x000FB688 File Offset: 0x000F9888
	protected override void WriteAutoSaveSyncVars(NetWrite writer)
	{
		base.WriteAutoSaveSyncVars(writer);
		this.WriteSyncVar(0, writer);
		this.WriteSyncVar(1, writer);
		this.WriteSyncVar(2, writer);
	}

	// Token: 0x060027CD RID: 10189 RVA: 0x000FB6AC File Offset: 0x000F98AC
	protected override void ReadAutoSaveSyncVars(NetRead reader)
	{
		base.ReadAutoSaveSyncVars(reader);
		this.OnSyncVar(0, reader, true);
		this.OnSyncVar(1, reader, true);
		this.OnSyncVar(2, reader, true);
	}

	// Token: 0x060027CE RID: 10190 RVA: 0x000FB6D4 File Offset: 0x000F98D4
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

	// Token: 0x060027CF RID: 10191 RVA: 0x000FB780 File Offset: 0x000F9980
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

	// Token: 0x060027D0 RID: 10192 RVA: 0x000FB7E8 File Offset: 0x000F99E8
	protected override void ResetSyncVars()
	{
		base.ResetSyncVars();
		this.__sync_BalloonText = null;
		this.__sync_BalloonColour = default(Color);
		this.__sync_TextColour = default(Color);
	}

	// Token: 0x060027D1 RID: 10193 RVA: 0x000FB810 File Offset: 0x000F9A10
	protected override bool ShouldInvalidateCache(byte id)
	{
		switch (id)
		{
		case 0:
			return true;
		case 1:
			return true;
		case 2:
			return true;
		default:
			return base.ShouldInvalidateCache(id);
		}
	}

	// Token: 0x04001597 RID: 5527
	[Header("Party Balloon Dependencies")]
	public RustText balloonTextComponent;

	// Token: 0x04001598 RID: 5528
	public RustText backsideBalloonTextComponent;

	// Token: 0x04001599 RID: 5529
	public TextProOnACircle textProOnACircleComponent;

	// Token: 0x0400159A RID: 5530
	public TextProOnACircle backsideTextProOnACircleComponent;

	// Token: 0x0400159B RID: 5531
	public global::GameObjectRef configureBalloonDialog;

	// Token: 0x0400159C RID: 5532
	public List<Renderer> balloonRenderers;

	// Token: 0x0400159D RID: 5533
	[Header("Party Balloon Text Settings")]
	public int arcRadCharactersLimit = 20;

	// Token: 0x0400159E RID: 5534
	public int minArcDegrees = 12;

	// Token: 0x0400159F RID: 5535
	public int maxArcDegrees = 37;

	// Token: 0x040015A0 RID: 5536
	public int textLinesLimit = 4;

	// Token: 0x040015A1 RID: 5537
	public float minLineHeight = 10f;

	// Token: 0x040015A2 RID: 5538
	public float maxLineHeight = 30f;

	// Token: 0x040015A3 RID: 5539
	public float fontSizeDivider = 1f;

	// Token: 0x040015A4 RID: 5540
	[Header("Party Balloon FX")]
	public global::GameObjectRef partyBalloonPopFX;

	// Token: 0x040015A8 RID: 5544
	private static readonly int COLOR = Shader.PropertyToID("_Color");

	// Token: 0x040015A9 RID: 5545
	private string __sync_BalloonText;

	// Token: 0x040015AA RID: 5546
	private Color __sync_BalloonColour;

	// Token: 0x040015AB RID: 5547
	private Color __sync_TextColour;
}
