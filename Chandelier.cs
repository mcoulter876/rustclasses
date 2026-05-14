using System;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch;
using Network;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000180 RID: 384
public class Chandelier : global::IOEntity
{
	// Token: 0x06001D21 RID: 7457 RVA: 0x000B0A10 File Offset: 0x000AEC10
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("Chandelier.OnRpcMessage", 0))
		{
			if (rpc == 3461669953U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_AdjustChandelierLength ");
				}
				using (TimeWarning.New("SERVER_AdjustChandelierLength", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3461669953U, "SERVER_AdjustChandelierLength", this, player, 5UL))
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
							this.SERVER_AdjustChandelierLength(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in SERVER_AdjustChandelierLength", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001D22 RID: 7458 RVA: 0x000B0BC0 File Offset: 0x000AEDC0
	public override int ConsumptionAmount()
	{
		return 4;
	}

	// Token: 0x170001BD RID: 445
	// (get) Token: 0x06001D23 RID: 7459 RVA: 0x000B0BC4 File Offset: 0x000AEDC4
	// (set) Token: 0x06001D24 RID: 7460 RVA: 0x000B0BCC File Offset: 0x000AEDCC
	[global::Sync(Autosave = true)]
	public float ChandelierLength
	{
		[CompilerGenerated]
		get
		{
			return this.__sync_ChandelierLength;
		}
		[CompilerGenerated]
		set
		{
			if (this.IsSyncVarEqual<float>(this.__sync_ChandelierLength, value))
			{
				return;
			}
			this.__sync_ChandelierLength = value;
			byte nameID = this.__GetWeaverID("ChandelierLength");
			base.QueueSyncVar(nameID);
		}
	}

	// Token: 0x06001D25 RID: 7461 RVA: 0x000B0C10 File Offset: 0x000AEE10
	public override float AntiHackPadding()
	{
		return this.ChandelierLength + 0.25f;
	}

	// Token: 0x06001D26 RID: 7462 RVA: 0x000B0C20 File Offset: 0x000AEE20
	private void UpdateChandelierLength(float deltaTime)
	{
		float chandelierLength = this.ChandelierLength;
		if (base.isServer)
		{
			if (this.ChandelierBodyRoot != null)
			{
				float y = Mathx.Lerp(this.ChandelierBodyRoot.localPosition.y, -this.ChandelierLength, 15f, deltaTime);
				this.ChandelierBodyRoot.localPosition = this.ChandelierBodyRoot.localPosition.WithY(y);
			}
			return;
		}
		this.SetBoundsYSize(0.35f + chandelierLength * 0.5f);
	}

	// Token: 0x06001D27 RID: 7463 RVA: 0x000B0CA0 File Offset: 0x000AEEA0
	private void ResetLength()
	{
		this.lastLength = -1f;
	}

	// Token: 0x06001D28 RID: 7464 RVA: 0x000B0CB0 File Offset: 0x000AEEB0
	private void SetBoundsYSize(float y)
	{
		Bounds bounds = this.bounds;
		bounds.center = new Vector3(this.bounds.center.x, -y, this.bounds.center.z);
		bounds.extents = new Vector3(this.bounds.extents.x, y, this.bounds.extents.z);
		this.bounds = bounds;
	}

	// Token: 0x06001D29 RID: 7465 RVA: 0x000B0D28 File Offset: 0x000AEF28
	public override void ServerInit()
	{
		base.ServerInit();
		this.UpdateChandelierLength(1000f);
	}

	// Token: 0x06001D2A RID: 7466 RVA: 0x000B0D3C File Offset: 0x000AEF3C
	public override void OnDeployed(global::BaseEntity parent, global::BasePlayer deployedBy, global::Item fromItem)
	{
		base.OnDeployed(parent, deployedBy, fromItem);
		this.SetChandelierLength(0f);
	}

	// Token: 0x06001D2B RID: 7467 RVA: 0x000B0D54 File Offset: 0x000AEF54
	private void StartServerTick()
	{
		base.CancelInvoke(new Action(this.ServerTick));
		base.InvokeRepeating(new Action(this.ServerTick), 0f, 0f);
		base.Invoke(delegate()
		{
			base.CancelInvoke(new Action(this.ServerTick));
		}, 2.5f);
	}

	// Token: 0x06001D2C RID: 7468 RVA: 0x000B0DA8 File Offset: 0x000AEFA8
	public void ServerTick()
	{
		if (base.IsDestroyed)
		{
			return;
		}
		this.UpdateChandelierLength(UnityEngine.Time.deltaTime);
	}

	// Token: 0x06001D2D RID: 7469 RVA: 0x000B0DC0 File Offset: 0x000AEFC0
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	[global::BaseEntity.RPC_Server]
	private void SERVER_AdjustChandelierLength(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null || !player.CanBuild(true, 1f))
		{
			return;
		}
		if (player.Distance(this.ChandelierBodyRoot.position) > 3f)
		{
			return;
		}
		bool flag = msg.read.Bool();
		float num = this.MoveIncrement;
		if (flag)
		{
			num = -num;
		}
		if (!flag && this.ChandelierLength >= this.MaxLength)
		{
			player.ShowToast(global::GameTip.Styles.Error, global::Chandelier.BlockedByObjectPhrase, false, Array.Empty<string>());
			return;
		}
		if (flag && this.ChandelierLength == this.MinLength)
		{
			return;
		}
		if (this.ReferenceBoxTrace != null)
		{
			using (PooledList<RaycastHit> pooledList = Facepunch.Pool.Get<PooledList<RaycastHit>>())
			{
				Vector3 direction = flag ? Vector3.up : (-Vector3.up);
				global::GamePhysics.OBBSweep(new OBB(this.ReferenceBoxTrace.transform, new Bounds(this.ReferenceBoxTrace.center, this.ReferenceBoxTrace.size)), direction, this.MoveIncrement, pooledList, 1755513089, QueryTriggerInteraction.Ignore);
				foreach (RaycastHit hit in pooledList)
				{
					global::BaseEntity entity = hit.GetEntity();
					if (!(entity == this))
					{
						if (entity != null && entity.isServer)
						{
							player.ShowBlockedByEntityToast(entity, global::Chandelier.BlockedByObjectPhrase);
							return;
						}
						if (entity == null)
						{
							player.ShowToast(global::GameTip.Styles.Error, global::Chandelier.BlockedByObjectPhrase, false, Array.Empty<string>());
							return;
						}
					}
				}
			}
		}
		float chandelierLength = Mathf.Clamp(this.ChandelierLength + num, this.MinLength, this.MaxLength);
		this.SetChandelierLength(chandelierLength);
	}

	// Token: 0x06001D2E RID: 7470 RVA: 0x000B0F88 File Offset: 0x000AF188
	private void SetChandelierLength(float length)
	{
		if (length != this.ChandelierLength)
		{
			this.ChandelierLength = length;
			this.lastLength = length;
			this.StartServerTick();
			if (this.adjustHeightEffect.isValid)
			{
				global::Effect.server.Run(this.adjustHeightEffect.resourcePath, base.transform.position, default(Vector3), null, false, null, 0, global::Effect.Type.Generic);
			}
		}
	}

	// Token: 0x06001D2F RID: 7471 RVA: 0x000B0FE8 File Offset: 0x000AF1E8
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (base.isServer && this.lastLength != this.ChandelierLength)
		{
			this.StartServerTick();
			this.lastLength = this.ChandelierLength;
		}
	}

	// Token: 0x06001D30 RID: 7472 RVA: 0x000B101C File Offset: 0x000AF21C
	protected override bool WriteSyncVar(byte id, NetWrite writer)
	{
		if (id == 0)
		{
			if (ConVar.Global.developer > 2)
			{
				string str = "SyncVar Writing: ChandelierLength for ";
				NetworkableId id2 = this.net.ID;
				Debug.Log(str + id2.ToString());
			}
			base.SyncVarNetWrite<float>(writer, this.__sync_ChandelierLength);
			return true;
		}
		return base.WriteSyncVar(id, writer);
	}

	// Token: 0x06001D31 RID: 7473 RVA: 0x000B1074 File Offset: 0x000AF274
	protected override bool OnSyncVar(byte id, NetRead reader, bool fromAutoSave = false)
	{
		if (id == 0)
		{
			try
			{
				float _sync_ChandelierLength = this.__sync_ChandelierLength;
				float _sync_ChandelierLength2 = reader.Float();
				this.__sync_ChandelierLength = _sync_ChandelierLength2;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
			return true;
		}
		return base.OnSyncVar(id, reader, fromAutoSave);
	}

	// Token: 0x06001D32 RID: 7474 RVA: 0x000B10C4 File Offset: 0x000AF2C4
	private byte __GetWeaverID(string propertyName)
	{
		if (propertyName == "ChandelierLength")
		{
			return 0;
		}
		return byte.MaxValue;
	}

	// Token: 0x06001D33 RID: 7475 RVA: 0x000B10DC File Offset: 0x000AF2DC
	protected override void WriteAutoSaveSyncVars(NetWrite writer)
	{
		base.WriteAutoSaveSyncVars(writer);
		this.WriteSyncVar(0, writer);
	}

	// Token: 0x06001D34 RID: 7476 RVA: 0x000B10F0 File Offset: 0x000AF2F0
	protected override void ReadAutoSaveSyncVars(NetRead reader)
	{
		base.ReadAutoSaveSyncVars(reader);
		this.OnSyncVar(0, reader, true);
	}

	// Token: 0x06001D35 RID: 7477 RVA: 0x000B1104 File Offset: 0x000AF304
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

	// Token: 0x06001D36 RID: 7478 RVA: 0x000B11B0 File Offset: 0x000AF3B0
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

	// Token: 0x06001D37 RID: 7479 RVA: 0x000B1218 File Offset: 0x000AF418
	protected override void ResetSyncVars()
	{
		base.ResetSyncVars();
		this.__sync_ChandelierLength = 0f;
	}

	// Token: 0x06001D38 RID: 7480 RVA: 0x000B122C File Offset: 0x000AF42C
	protected override bool ShouldInvalidateCache(byte id)
	{
		return id == 0 || base.ShouldInvalidateCache(id);
	}

	// Token: 0x04000D56 RID: 3414
	public float DefaultLength = 0.25f;

	// Token: 0x04000D57 RID: 3415
	public float MaxLength = 3f;

	// Token: 0x04000D58 RID: 3416
	public float MinLength = 0.25f;

	// Token: 0x04000D59 RID: 3417
	public float MoveIncrement = 0.25f;

	// Token: 0x04000D5A RID: 3418
	public Transform ChandelierBodyRoot;

	// Token: 0x04000D5B RID: 3419
	public Transform ChandelierCableRoot;

	// Token: 0x04000D5C RID: 3420
	public MeshRenderer CableRenderer;

	// Token: 0x04000D5D RID: 3421
	public MeshRenderer PedalCableRenderer;

	// Token: 0x04000D5E RID: 3422
	public global::GameObjectRef adjustHeightEffect;

	// Token: 0x04000D5F RID: 3423
	[SerializeField]
	private float pedalAnglePerIncrement;

	// Token: 0x04000D60 RID: 3424
	public Transform PedalTransform;

	// Token: 0x04000D61 RID: 3425
	public BoxCollider ReferenceBoxTrace;

	// Token: 0x04000D63 RID: 3427
	private float lastLength = -1f;

	// Token: 0x04000D64 RID: 3428
	private const float baseBoundsSizeY = 0.35f;

	// Token: 0x04000D65 RID: 3429
	public static Translate.Phrase BlockedByObjectPhrase = new Translate.Phrase("chandelier.blocked", "Cannot extend through solid objects");

	// Token: 0x04000D66 RID: 3430
	public static Translate.Phrase MaxLengthPhrase = new Translate.Phrase("chandelier.maxlengthreached", "Maximum length reached");

	// Token: 0x04000D67 RID: 3431
	private float __sync_ChandelierLength;
}
