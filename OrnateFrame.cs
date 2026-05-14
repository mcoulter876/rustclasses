using System;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch;
using Network;
using TMPro;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200025C RID: 604
public class OrnateFrame : global::PhotoFrame
{
	// Token: 0x0600277B RID: 10107 RVA: 0x000F9C0C File Offset: 0x000F7E0C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("OrnateFrame.OnRpcMessage", 0))
		{
			if (rpc == 3398916869U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_ConfigureFrame ");
				}
				using (TimeWarning.New("RPC_ConfigureFrame", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3398916869U, "RPC_ConfigureFrame", this, player, 2UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3398916869U, "RPC_ConfigureFrame", this, player, 3f))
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
							this.RPC_ConfigureFrame(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_ConfigureFrame", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x170002A4 RID: 676
	// (get) Token: 0x0600277C RID: 10108 RVA: 0x000F9DDC File Offset: 0x000F7FDC
	// (set) Token: 0x0600277D RID: 10109 RVA: 0x000F9DE4 File Offset: 0x000F7FE4
	[global::Sync(Autosave = true)]
	public string FrameText
	{
		[CompilerGenerated]
		get
		{
			return this.__sync_FrameText;
		}
		[CompilerGenerated]
		set
		{
			if (this.IsSyncVarEqual<string>(this.__sync_FrameText, value))
			{
				return;
			}
			this.__sync_FrameText = value;
			byte nameID = this.__GetWeaverID("FrameText");
			base.QueueSyncVar(nameID);
		}
	}

	// Token: 0x170002A5 RID: 677
	// (get) Token: 0x0600277E RID: 10110 RVA: 0x000F9E28 File Offset: 0x000F8028
	// (set) Token: 0x0600277F RID: 10111 RVA: 0x000F9E30 File Offset: 0x000F8030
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

	// Token: 0x06002780 RID: 10112 RVA: 0x000F9E74 File Offset: 0x000F8074
	public virtual bool CanUpdateFrame(global::BasePlayer player)
	{
		return player.IsAdmin || player.IsDeveloper || (player.CanBuild() && (!base.IsLocked() || player.userID == base.OwnerID));
	}

	// Token: 0x06002781 RID: 10113 RVA: 0x000F9EB0 File Offset: 0x000F80B0
	public override void ServerInit()
	{
		base.ServerInit();
		this.TextColour = Color.black;
	}

	// Token: 0x06002782 RID: 10114 RVA: 0x000F9EC4 File Offset: 0x000F80C4
	[global::BaseEntity.RPC_Server.CallsPerSecond(2UL)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void RPC_ConfigureFrame(global::BaseEntity.RPCMessage msg)
	{
		string frameText = msg.read.String(256, false);
		Color textColour = msg.read.Color();
		this.SetFrameText(frameText);
		this.SetTextColour(textColour);
	}

	// Token: 0x06002783 RID: 10115 RVA: 0x000F9F00 File Offset: 0x000F8100
	public void SetFrameText(string text)
	{
		this.FrameText = text;
	}

	// Token: 0x06002784 RID: 10116 RVA: 0x000F9F0C File Offset: 0x000F810C
	public void SetTextColour(Color colour)
	{
		this.TextColour = colour;
	}

	// Token: 0x06002785 RID: 10117 RVA: 0x000F9F18 File Offset: 0x000F8118
	protected override bool WriteSyncVar(byte id, NetWrite writer)
	{
		if (id == 1)
		{
			if (ConVar.Global.developer > 2)
			{
				string str = "SyncVar Writing: FrameText for ";
				NetworkableId id2 = this.net.ID;
				Debug.Log(str + id2.ToString());
			}
			base.SyncVarNetWrite<string>(writer, this.__sync_FrameText);
			return true;
		}
		if (id != 2)
		{
			return base.WriteSyncVar(id, writer);
		}
		if (ConVar.Global.developer > 2)
		{
			string str2 = "SyncVar Writing: TextColour for ";
			NetworkableId id2 = this.net.ID;
			Debug.Log(str2 + id2.ToString());
		}
		base.SyncVarNetWrite<Color>(writer, this.__sync_TextColour);
		return true;
	}

	// Token: 0x06002786 RID: 10118 RVA: 0x000F9FB8 File Offset: 0x000F81B8
	protected override bool OnSyncVar(byte id, NetRead reader, bool fromAutoSave = false)
	{
		if (id == 1)
		{
			try
			{
				string _sync_FrameText = this.__sync_FrameText;
				string _sync_FrameText2 = reader.String(256, false);
				this.__sync_FrameText = _sync_FrameText2;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
			return true;
		}
		if (id != 2)
		{
			return base.OnSyncVar(id, reader, fromAutoSave);
		}
		try
		{
			Color _sync_TextColour = this.__sync_TextColour;
			Color _sync_TextColour2 = reader.Color();
			this.__sync_TextColour = _sync_TextColour2;
		}
		catch (Exception exception2)
		{
			Debug.LogException(exception2);
		}
		return true;
	}

	// Token: 0x06002787 RID: 10119 RVA: 0x000FA040 File Offset: 0x000F8240
	private byte __GetWeaverID(string propertyName)
	{
		if (propertyName == "FrameText")
		{
			return 1;
		}
		if (!(propertyName == "TextColour"))
		{
			return byte.MaxValue;
		}
		return 2;
	}

	// Token: 0x06002788 RID: 10120 RVA: 0x000FA068 File Offset: 0x000F8268
	protected override void WriteAutoSaveSyncVars(NetWrite writer)
	{
		base.WriteAutoSaveSyncVars(writer);
		this.WriteSyncVar(1, writer);
		this.WriteSyncVar(2, writer);
	}

	// Token: 0x06002789 RID: 10121 RVA: 0x000FA084 File Offset: 0x000F8284
	protected override void ReadAutoSaveSyncVars(NetRead reader)
	{
		base.ReadAutoSaveSyncVars(reader);
		this.OnSyncVar(1, reader, true);
		this.OnSyncVar(2, reader, true);
	}

	// Token: 0x0600278A RID: 10122 RVA: 0x000FA0A4 File Offset: 0x000F82A4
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

	// Token: 0x0600278B RID: 10123 RVA: 0x000FA150 File Offset: 0x000F8350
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

	// Token: 0x0600278C RID: 10124 RVA: 0x000FA1B8 File Offset: 0x000F83B8
	protected override void ResetSyncVars()
	{
		base.ResetSyncVars();
		this.__sync_FrameText = null;
		this.__sync_TextColour = default(Color);
	}

	// Token: 0x0600278D RID: 10125 RVA: 0x000FA1D4 File Offset: 0x000F83D4
	protected override bool ShouldInvalidateCache(byte id)
	{
		return id == 1 || id == 2 || base.ShouldInvalidateCache(id);
	}

	// Token: 0x04001583 RID: 5507
	[Header("Ornate Frame Dependencies")]
	public TextMeshPro frameTextComponent;

	// Token: 0x04001584 RID: 5508
	public global::GameObjectRef configureFrameDialog;

	// Token: 0x04001587 RID: 5511
	private string __sync_FrameText;

	// Token: 0x04001588 RID: 5512
	private Color __sync_TextColour;
}
