using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002A9 RID: 681
public class ShutterFrame : global::PhotoFrame, global::IFlagNotify
{
	// Token: 0x06002C88 RID: 11400 RVA: 0x0011AC6C File Offset: 0x00118E6C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("ShutterFrame.OnRpcMessage", 0))
		{
			if (rpc == 3472018092U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_ToggleShutter ");
				}
				using (TimeWarning.New("RPC_ToggleShutter", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3472018092U, "RPC_ToggleShutter", this, player, 2UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3472018092U, "RPC_ToggleShutter", this, player, 6f))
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
							this.RPC_ToggleShutter(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_ToggleShutter", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000317 RID: 791
	// (get) Token: 0x06002C89 RID: 11401 RVA: 0x0011AE3C File Offset: 0x0011903C
	// (set) Token: 0x06002C8A RID: 11402 RVA: 0x0011AE44 File Offset: 0x00119044
	[global::Sync(Autosave = true)]
	public bool IsShutterOpen
	{
		[CompilerGenerated]
		get
		{
			return this.__sync_IsShutterOpen;
		}
		[CompilerGenerated]
		set
		{
			if (this.IsSyncVarEqual<bool>(this.__sync_IsShutterOpen, value))
			{
				return;
			}
			this.__sync_IsShutterOpen = value;
			byte nameID = this.__GetWeaverID("IsShutterOpen");
			base.QueueSyncVar(nameID);
		}
	}

	// Token: 0x06002C8B RID: 11403 RVA: 0x0011AE88 File Offset: 0x00119088
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.simpleUID != null)
		{
			this.spawnedIo.uid = info.msg.simpleUID.uid;
		}
	}

	// Token: 0x06002C8C RID: 11404 RVA: 0x0011AEBC File Offset: 0x001190BC
	public virtual bool CanUpdateFrame(global::BasePlayer player)
	{
		return player.IsAdmin || player.IsDeveloper || (player.CanBuild() && (!base.IsLocked() || player.userID == base.OwnerID));
	}

	// Token: 0x06002C8D RID: 11405 RVA: 0x0011AEF8 File Offset: 0x001190F8
	public override void ServerInit()
	{
		base.ServerInit();
		if (!Rust.Application.isLoadingSave)
		{
			this.SpawnIOEnt();
		}
	}

	// Token: 0x06002C8E RID: 11406 RVA: 0x0011AF10 File Offset: 0x00119110
	private void SpawnIOEnt()
	{
		if (this.IoEntity.isValid && this.IoEntityAnchor != null)
		{
			global::IOEntity ioentity = global::GameManager.server.CreateEntity(this.IoEntity.resourcePath, this.IoEntityAnchor.position, this.IoEntityAnchor.rotation, true) as global::IOEntity;
			ioentity.SetParent(this, true, false);
			this.spawnedIo.Set(ioentity);
			ioentity.Spawn();
		}
	}

	// Token: 0x06002C8F RID: 11407 RVA: 0x0011AF88 File Offset: 0x00119188
	public void OnFlagToggled(bool state)
	{
		if (base.isServer && this.IsShutterOpen != !state)
		{
			this.IsShutterOpen = !state;
		}
	}

	// Token: 0x06002C90 RID: 11408 RVA: 0x0011AFA8 File Offset: 0x001191A8
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(2UL)]
	[global::BaseEntity.RPC_Server.IsVisible(6f)]
	public void RPC_ToggleShutter(global::BaseEntity.RPCMessage msg)
	{
		this.IsShutterOpen = !this.IsShutterOpen;
	}

	// Token: 0x06002C91 RID: 11409 RVA: 0x0011AFBC File Offset: 0x001191BC
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.msg.simpleUID == null)
		{
			info.msg.simpleUID = Facepunch.Pool.Get<SimpleUID>();
		}
		info.msg.simpleUID.uid = this.spawnedIo.uid;
	}

	// Token: 0x06002C92 RID: 11410 RVA: 0x0011B008 File Offset: 0x00119208
	protected override bool WriteSyncVar(byte id, NetWrite writer)
	{
		if (id == 1)
		{
			if (ConVar.Global.developer > 2)
			{
				string str = "SyncVar Writing: IsShutterOpen for ";
				NetworkableId id2 = this.net.ID;
				Debug.Log(str + id2.ToString());
			}
			base.SyncVarNetWrite<bool>(writer, this.__sync_IsShutterOpen);
			return true;
		}
		return base.WriteSyncVar(id, writer);
	}

	// Token: 0x06002C93 RID: 11411 RVA: 0x0011B060 File Offset: 0x00119260
	protected override bool OnSyncVar(byte id, NetRead reader, bool fromAutoSave = false)
	{
		if (id == 1)
		{
			try
			{
				bool _sync_IsShutterOpen = this.__sync_IsShutterOpen;
				bool _sync_IsShutterOpen2 = reader.Bool();
				this.__sync_IsShutterOpen = _sync_IsShutterOpen2;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
			return true;
		}
		return base.OnSyncVar(id, reader, fromAutoSave);
	}

	// Token: 0x06002C94 RID: 11412 RVA: 0x0011B0B0 File Offset: 0x001192B0
	private byte __GetWeaverID(string propertyName)
	{
		if (propertyName == "IsShutterOpen")
		{
			return 1;
		}
		return byte.MaxValue;
	}

	// Token: 0x06002C95 RID: 11413 RVA: 0x0011B0C8 File Offset: 0x001192C8
	protected override void WriteAutoSaveSyncVars(NetWrite writer)
	{
		base.WriteAutoSaveSyncVars(writer);
		this.WriteSyncVar(1, writer);
	}

	// Token: 0x06002C96 RID: 11414 RVA: 0x0011B0DC File Offset: 0x001192DC
	protected override void ReadAutoSaveSyncVars(NetRead reader)
	{
		base.ReadAutoSaveSyncVars(reader);
		this.OnSyncVar(1, reader, true);
	}

	// Token: 0x06002C97 RID: 11415 RVA: 0x0011B0F0 File Offset: 0x001192F0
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

	// Token: 0x06002C98 RID: 11416 RVA: 0x0011B19C File Offset: 0x0011939C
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

	// Token: 0x06002C99 RID: 11417 RVA: 0x0011B204 File Offset: 0x00119404
	protected override void ResetSyncVars()
	{
		base.ResetSyncVars();
		this.__sync_IsShutterOpen = false;
	}

	// Token: 0x06002C9A RID: 11418 RVA: 0x0011B214 File Offset: 0x00119414
	protected override bool ShouldInvalidateCache(byte id)
	{
		return id == 1 || base.ShouldInvalidateCache(id);
	}

	// Token: 0x040018E1 RID: 6369
	[Header("Shutter Frame")]
	[Tooltip("Tiling for the shutter material UVs, needs to be set because it will be overwritten during animation if not")]
	public Vector2 shutterDefaultTiling = new Vector2(1.15f, 1f);

	// Token: 0x040018E2 RID: 6370
	[Tooltip("Offsets for the shutter material UVs, needs to be set because it will be overwritten during animation if not")]
	public Vector2 shutterDefaultOffset = new Vector2(-0.07f, -0.2f);

	// Token: 0x040018E3 RID: 6371
	[Tooltip("UV -> V Offsets for the shutter when open and closed respectively")]
	public Vector2 shutterUVOffsets = new Vector2(0f, -0.48f);

	// Token: 0x040018E4 RID: 6372
	public List<Renderer> shutterRenderers;

	// Token: 0x040018E5 RID: 6373
	public float shutterMoveSpeed = 1f;

	// Token: 0x040018E6 RID: 6374
	public AnimationCurve shutterMovementCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	// Token: 0x040018E7 RID: 6375
	public global::GameObjectRef IoEntity;

	// Token: 0x040018E8 RID: 6376
	public Transform IoEntityAnchor;

	// Token: 0x040018E9 RID: 6377
	[Header("Sound")]
	public global::SoundDefinition moveStartSoundDef;

	// Token: 0x040018EA RID: 6378
	public global::SoundDefinition moveStopSoundDef;

	// Token: 0x040018EB RID: 6379
	public global::SoundDefinition moveLoopSoundDef;

	// Token: 0x040018EC RID: 6380
	private global::EntityRef<global::IOEntity> spawnedIo;

	// Token: 0x040018EE RID: 6382
	private bool __sync_IsShutterOpen;
}
