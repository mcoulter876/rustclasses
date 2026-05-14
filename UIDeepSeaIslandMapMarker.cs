using System;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch;
using Network;
using UnityEngine;

// Token: 0x020010D4 RID: 4308
public class UIDeepSeaIslandMapMarker : global::MapMarker
{
	// Token: 0x17000859 RID: 2137
	// (get) Token: 0x06006B70 RID: 27504 RVA: 0x0026C914 File Offset: 0x0026AB14
	// (set) Token: 0x06006B71 RID: 27505 RVA: 0x0026C91C File Offset: 0x0026AB1C
	[global::Sync(Autosave = true)]
	private int _islandType
	{
		[CompilerGenerated]
		get
		{
			return this.__sync__islandType;
		}
		[CompilerGenerated]
		set
		{
			if (this.IsSyncVarEqual<int>(this.__sync__islandType, value))
			{
				return;
			}
			this.__sync__islandType = value;
			byte nameID = this.__GetWeaverID("_islandType");
			base.QueueSyncVar(nameID);
		}
	}

	// Token: 0x1700085A RID: 2138
	// (get) Token: 0x06006B72 RID: 27506 RVA: 0x0026C960 File Offset: 0x0026AB60
	// (set) Token: 0x06006B73 RID: 27507 RVA: 0x0026C968 File Offset: 0x0026AB68
	public global::DeepSeaIsland.IslandType IslandType
	{
		get
		{
			return (global::DeepSeaIsland.IslandType)this._islandType;
		}
		set
		{
			this._islandType = (int)value;
		}
	}

	// Token: 0x06006B74 RID: 27508 RVA: 0x0026C974 File Offset: 0x0026AB74
	protected override bool WriteSyncVar(byte id, NetWrite writer)
	{
		if (id == 0)
		{
			if (ConVar.Global.developer > 2)
			{
				string str = "SyncVar Writing: _islandType for ";
				NetworkableId id2 = this.net.ID;
				Debug.Log(str + id2.ToString());
			}
			base.SyncVarNetWrite<int>(writer, this.__sync__islandType);
			return true;
		}
		return base.WriteSyncVar(id, writer);
	}

	// Token: 0x06006B75 RID: 27509 RVA: 0x0026C9CC File Offset: 0x0026ABCC
	protected override bool OnSyncVar(byte id, NetRead reader, bool fromAutoSave = false)
	{
		if (id == 0)
		{
			try
			{
				int _sync__islandType = this.__sync__islandType;
				int _sync__islandType2 = reader.Int32();
				this.__sync__islandType = _sync__islandType2;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
			return true;
		}
		return base.OnSyncVar(id, reader, fromAutoSave);
	}

	// Token: 0x06006B76 RID: 27510 RVA: 0x0026CA1C File Offset: 0x0026AC1C
	private byte __GetWeaverID(string propertyName)
	{
		if (propertyName == "_islandType")
		{
			return 0;
		}
		return byte.MaxValue;
	}

	// Token: 0x06006B77 RID: 27511 RVA: 0x0026CA34 File Offset: 0x0026AC34
	protected override void WriteAutoSaveSyncVars(NetWrite writer)
	{
		base.WriteAutoSaveSyncVars(writer);
		this.WriteSyncVar(0, writer);
	}

	// Token: 0x06006B78 RID: 27512 RVA: 0x0026CA48 File Offset: 0x0026AC48
	protected override void ReadAutoSaveSyncVars(NetRead reader)
	{
		base.ReadAutoSaveSyncVars(reader);
		this.OnSyncVar(0, reader, true);
	}

	// Token: 0x06006B79 RID: 27513 RVA: 0x0026CA5C File Offset: 0x0026AC5C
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

	// Token: 0x06006B7A RID: 27514 RVA: 0x0026CB08 File Offset: 0x0026AD08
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

	// Token: 0x06006B7B RID: 27515 RVA: 0x0026CB70 File Offset: 0x0026AD70
	protected override void ResetSyncVars()
	{
		base.ResetSyncVars();
		this.__sync__islandType = 0;
	}

	// Token: 0x06006B7C RID: 27516 RVA: 0x0026CB80 File Offset: 0x0026AD80
	protected override bool ShouldInvalidateCache(byte id)
	{
		return id == 0 || base.ShouldInvalidateCache(id);
	}

	// Token: 0x04005FF6 RID: 24566
	private int __sync__islandType;
}
