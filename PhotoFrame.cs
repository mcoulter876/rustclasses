using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000264 RID: 612
public class PhotoFrame : global::StorageContainer, global::ILOD, global::IImageReceiver, global::ISignage, global::IUGCBrowserEntity, global::IEaselPaintable
{
	// Token: 0x06002806 RID: 10246 RVA: 0x000FC908 File Offset: 0x000FAB08
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("PhotoFrame.OnRpcMessage", 0))
		{
			if (rpc == 1455609404U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - LockSign ");
				}
				using (TimeWarning.New("LockSign", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(1455609404U, "LockSign", this, player, 3f, false))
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
							this.LockSign(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in LockSign", true);
					}
				}
				return true;
			}
			if (rpc == 4149904254U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - UnLockSign ");
				}
				using (TimeWarning.New("UnLockSign", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(4149904254U, "UnLockSign", this, player, 3f, false))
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
							this.UnLockSign(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in UnLockSign", true);
					}
				}
				return true;
			}
			if (rpc == 1255380462U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - UpdateSign ");
				}
				using (TimeWarning.New("UpdateSign", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1255380462U, "UpdateSign", this, player, 3UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(1255380462U, "UpdateSign", this, player, 5f, false))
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
							this.UpdateSign(msg4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in UpdateSign", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x170002B0 RID: 688
	// (get) Token: 0x06002807 RID: 10247 RVA: 0x000FCDA8 File Offset: 0x000FAFA8
	public GameObject GameObject
	{
		get
		{
			return base.gameObject;
		}
	}

	// Token: 0x170002B1 RID: 689
	// (get) Token: 0x06002808 RID: 10248 RVA: 0x000FCDB0 File Offset: 0x000FAFB0
	// (set) Token: 0x06002809 RID: 10249 RVA: 0x000FCDB8 File Offset: 0x000FAFB8
	[global::Sync(Autosave = true)]
	public NetworkableId EaselId
	{
		[CompilerGenerated]
		get
		{
			return this.__sync_EaselId;
		}
		[CompilerGenerated]
		set
		{
			if (this.IsSyncVarEqual<NetworkableId>(this.__sync_EaselId, value))
			{
				return;
			}
			this.__sync_EaselId = value;
			byte nameID = this.__GetWeaverID("EaselId");
			base.QueueSyncVar(nameID);
		}
	}

	// Token: 0x170002B2 RID: 690
	// (get) Token: 0x0600280A RID: 10250 RVA: 0x000FCDFC File Offset: 0x000FAFFC
	public global::EaselDeployable parentEasel
	{
		get
		{
			if (!this.EaselId.IsValid)
			{
				return null;
			}
			if (this._cachedParentEasel == null)
			{
				this._cachedParentEasel = new global::EntityRef<global::EaselDeployable>(this.EaselId).Get(base.isServer);
			}
			return this._cachedParentEasel;
		}
	}

	// Token: 0x0600280B RID: 10251 RVA: 0x000FCE50 File Offset: 0x000FB050
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.photoFrame != null)
		{
			this._photoEntity.uid = info.msg.photoFrame.photoEntityId;
			this._overlayTextureCrc = info.msg.photoFrame.overlayImageCrc;
		}
		if (base.isServer && info.msg.photoFrame != null)
		{
			if (info.msg.photoFrame.editHistory != null)
			{
				if (this.editHistory == null)
				{
					this.editHistory = Facepunch.Pool.Get<List<ulong>>();
				}
				this.editHistory.Clear();
				using (List<ulong>.Enumerator enumerator = info.msg.photoFrame.editHistory.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						ulong item = enumerator.Current;
						this.editHistory.Add(item);
					}
					return;
				}
			}
			if (this.editHistory != null)
			{
				Facepunch.Pool.FreeUnmanaged<ulong>(ref this.editHistory);
			}
		}
	}

	// Token: 0x0600280C RID: 10252 RVA: 0x000FCF58 File Offset: 0x000FB158
	public uint[] GetTextureCRCs()
	{
		return new uint[]
		{
			this._overlayTextureCrc
		};
	}

	// Token: 0x170002B3 RID: 691
	// (get) Token: 0x0600280D RID: 10253 RVA: 0x000FCF6C File Offset: 0x000FB16C
	public NetworkableId NetworkID
	{
		get
		{
			return this.net.ID;
		}
	}

	// Token: 0x170002B4 RID: 692
	// (get) Token: 0x0600280E RID: 10254 RVA: 0x000FCF7C File Offset: 0x000FB17C
	public global::FileStorage.Type FileType
	{
		get
		{
			return global::FileStorage.Type.png;
		}
	}

	// Token: 0x170002B5 RID: 693
	// (get) Token: 0x0600280F RID: 10255 RVA: 0x000FCF80 File Offset: 0x000FB180
	public global::UGCType ContentType
	{
		get
		{
			return global::UGCType.ImagePng;
		}
	}

	// Token: 0x06002810 RID: 10256 RVA: 0x000FCF84 File Offset: 0x000FB184
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.photoFrame = Facepunch.Pool.Get<ProtoBuf.PhotoFrame>();
		info.msg.photoFrame.photoEntityId = this._photoEntity.uid;
		info.msg.photoFrame.overlayImageCrc = this._overlayTextureCrc;
		if (this.editHistory.Count > 0)
		{
			info.msg.photoFrame.editHistory = Facepunch.Pool.Get<List<ulong>>();
			foreach (ulong item in this.editHistory)
			{
				info.msg.photoFrame.editHistory.Add(item);
			}
		}
	}

	// Token: 0x06002811 RID: 10257 RVA: 0x000FD054 File Offset: 0x000FB254
	public override void OnItemAddedOrRemoved(global::Item item, bool added)
	{
		base.OnItemAddedOrRemoved(item, added);
		global::Item item2 = (base.inventory.itemList.Count > 0) ? base.inventory.itemList[0] : null;
		NetworkableId networkableId = (item2 != null && item2.IsValid()) ? item2.instanceData.subEntity : default(NetworkableId);
		if (networkableId != this._photoEntity.uid)
		{
			this._photoEntity.uid = networkableId;
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x06002812 RID: 10258 RVA: 0x000FD0DC File Offset: 0x000FB2DC
	public override void OnPickedUpPreItemMove(global::Item createdItem, global::BasePlayer player)
	{
		base.OnPickedUpPreItemMove(createdItem, player);
		this.RemoveFromEasel();
		this.SaveSignageToItem(createdItem);
	}

	// Token: 0x06002813 RID: 10259 RVA: 0x000FD0F4 File Offset: 0x000FB2F4
	public void SaveSignageToItem(global::Item createdItem)
	{
		global::ItemModSign itemModSign;
		if (this._overlayTextureCrc > 0U && createdItem.info.TryGetComponent<global::ItemModSign>(out itemModSign))
		{
			itemModSign.OnSignPickedUp(this, this, createdItem);
		}
	}

	// Token: 0x06002814 RID: 10260 RVA: 0x000FD124 File Offset: 0x000FB324
	public override void OnDeployed(global::BaseEntity parent, global::BasePlayer deployedBy, global::Item fromItem)
	{
		base.OnDeployed(parent, deployedBy, fromItem);
		this.AddToEasel(parent);
		global::ItemModSign itemModSign;
		if (fromItem.info.TryGetComponent<global::ItemModSign>(out itemModSign))
		{
			global::SignContent associatedEntity = global::ItemModAssociatedEntity<global::SignContent>.GetAssociatedEntity(fromItem, true);
			if (associatedEntity != null)
			{
				associatedEntity.CopyInfoToSign(this, this);
			}
		}
	}

	// Token: 0x06002815 RID: 10261 RVA: 0x000FD16C File Offset: 0x000FB36C
	public void SetTextureCRCs(uint[] crcs)
	{
		if (crcs.Length != 0)
		{
			this._overlayTextureCrc = crcs[0];
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x170002B6 RID: 694
	// (get) Token: 0x06002816 RID: 10262 RVA: 0x000FD184 File Offset: 0x000FB384
	public List<ulong> EditingHistory
	{
		get
		{
			return this.editHistory;
		}
	}

	// Token: 0x06002817 RID: 10263 RVA: 0x000FD18C File Offset: 0x000FB38C
	private void LogEdit(global::BasePlayer byPlayer)
	{
		if (this.editHistory.Contains(byPlayer.userID))
		{
			return;
		}
		this.editHistory.Insert(0, byPlayer.userID);
		int num = 0;
		while (this.editHistory.Count > 5 && num < 10)
		{
			this.editHistory.RemoveAt(5);
			num++;
		}
	}

	// Token: 0x170002B7 RID: 695
	// (get) Token: 0x06002818 RID: 10264 RVA: 0x000FD1F0 File Offset: 0x000FB3F0
	public uint[] GetContentCRCs
	{
		get
		{
			return new uint[]
			{
				this._overlayTextureCrc
			};
		}
	}

	// Token: 0x06002819 RID: 10265 RVA: 0x000FD204 File Offset: 0x000FB404
	public void ClearContent()
	{
		this._overlayTextureCrc = 0U;
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x170002B8 RID: 696
	// (get) Token: 0x0600281A RID: 10266 RVA: 0x000FD214 File Offset: 0x000FB414
	public override bool ShouldTransferAssociatedFiles
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170002B9 RID: 697
	// (get) Token: 0x0600281B RID: 10267 RVA: 0x000FD218 File Offset: 0x000FB418
	public global::BaseNetworkable UgcEntity
	{
		get
		{
			return this;
		}
	}

	// Token: 0x170002BA RID: 698
	// (get) Token: 0x0600281C RID: 10268 RVA: 0x000FD21C File Offset: 0x000FB41C
	public string ContentString
	{
		get
		{
			return string.Empty;
		}
	}

	// Token: 0x0600281D RID: 10269 RVA: 0x000FD224 File Offset: 0x000FB424
	public void RemoveFromEasel()
	{
		if (this.parentEasel != null)
		{
			this.parentEasel.RemovePainting(this);
		}
		this.EaselId = default(NetworkableId);
	}

	// Token: 0x0600281E RID: 10270 RVA: 0x000FD25C File Offset: 0x000FB45C
	public void AddToEasel(global::BaseEntity parent)
	{
		if (parent != null)
		{
			global::EaselDeployable easelDeployable = parent as global::EaselDeployable;
			if (easelDeployable != null)
			{
				this.EaselId = easelDeployable.net.ID;
				easelDeployable.SetPainting(this);
			}
		}
	}

	// Token: 0x0600281F RID: 10271 RVA: 0x000FD294 File Offset: 0x000FB494
	protected override bool CanCompletePickup(global::BasePlayer player)
	{
		if (this._photoEntity.uid.IsValid)
		{
			this.pickupErrorToFormat = new ValueTuple<Translate.Phrase, Translate.Phrase>(global::BaseCombatEntity.PickupErrors.ItemMustBeEmpty, this.pickup.itemTarget.displayName);
			return false;
		}
		return base.CanCompletePickup(player) && !this._photoEntity.uid.IsValid;
	}

	// Token: 0x170002BB RID: 699
	// (get) Token: 0x06002820 RID: 10272 RVA: 0x000FD2FC File Offset: 0x000FB4FC
	public Vector2i TextureSize
	{
		get
		{
			return new Vector2i(this.PaintableSource.texWidth, this.PaintableSource.texHeight);
		}
	}

	// Token: 0x170002BC RID: 700
	// (get) Token: 0x06002821 RID: 10273 RVA: 0x000FD31C File Offset: 0x000FB51C
	public int TextureCount
	{
		get
		{
			return 1;
		}
	}

	// Token: 0x06002822 RID: 10274 RVA: 0x000FD320 File Offset: 0x000FB520
	public bool CanUpdateSign(global::BasePlayer player)
	{
		object obj = Interface.CallHook("CanUpdateSign", player, this);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return player.IsAdmin || player.IsDeveloper || (player.CanBuild() && (!base.IsLocked() || player.userID == base.OwnerID));
	}

	// Token: 0x06002823 RID: 10275 RVA: 0x000FD384 File Offset: 0x000FB584
	public bool CanUnlockSign(global::BasePlayer player)
	{
		return base.IsLocked() && this.CanUpdateSign(player);
	}

	// Token: 0x06002824 RID: 10276 RVA: 0x000FD398 File Offset: 0x000FB598
	public bool CanLockSign(global::BasePlayer player)
	{
		return !base.IsLocked() && this.CanUpdateSign(player);
	}

	// Token: 0x06002825 RID: 10277 RVA: 0x000FD3AC File Offset: 0x000FB5AC
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(5f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	public void UpdateSign(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player == null)
		{
			return;
		}
		if (!this.CanUpdateSign(msg.player))
		{
			return;
		}
		byte[] array = msg.read.BytesWithSize(10485760U, false);
		if (array == null)
		{
			return;
		}
		if (!global::ImageProcessing.IsValidPNG(array, 1024, 1024))
		{
			return;
		}
		global::FileStorage.server.RemoveAllByEntity(this.net.ID);
		this._overlayTextureCrc = global::FileStorage.server.Store(array, global::FileStorage.Type.png, this.net.ID, 0U);
		this.LogEdit(msg.player);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		Interface.CallHook("OnSignUpdated", this, msg.player);
	}

	// Token: 0x06002826 RID: 10278 RVA: 0x000FD458 File Offset: 0x000FB658
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void LockSign(global::BaseEntity.RPCMessage msg)
	{
		if (!msg.player.CanInteract())
		{
			return;
		}
		if (!this.CanUpdateSign(msg.player))
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Locked, true, false, true);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		base.OwnerID = msg.player.userID;
		Interface.CallHook("OnSignLocked", this, msg.player);
	}

	// Token: 0x06002827 RID: 10279 RVA: 0x000FD4BC File Offset: 0x000FB6BC
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void UnLockSign(global::BaseEntity.RPCMessage msg)
	{
		if (!msg.player.CanInteract())
		{
			return;
		}
		if (!this.CanUnlockSign(msg.player))
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Locked, false, false, true);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06002828 RID: 10280 RVA: 0x000FD4F0 File Offset: 0x000FB6F0
	public override void OnDied(global::HitInfo info)
	{
		if (this.net != null)
		{
			global::FileStorage.server.RemoveAllByEntity(this.net.ID);
		}
		this._overlayTextureCrc = 0U;
		this.RemoveFromEasel();
		base.OnDied(info);
	}

	// Token: 0x06002829 RID: 10281 RVA: 0x000FD524 File Offset: 0x000FB724
	public override bool ShouldNetworkOwnerInfo()
	{
		return true;
	}

	// Token: 0x0600282A RID: 10282 RVA: 0x000FD528 File Offset: 0x000FB728
	public override string Categorize()
	{
		return "sign";
	}

	// Token: 0x0600282B RID: 10283 RVA: 0x000FD530 File Offset: 0x000FB730
	protected override bool WriteSyncVar(byte id, NetWrite writer)
	{
		if (id == 0)
		{
			if (ConVar.Global.developer > 2)
			{
				string str = "SyncVar Writing: EaselId for ";
				NetworkableId id2 = this.net.ID;
				Debug.Log(str + id2.ToString());
			}
			base.SyncVarNetWrite<NetworkableId>(writer, this.__sync_EaselId);
			return true;
		}
		return base.WriteSyncVar(id, writer);
	}

	// Token: 0x0600282C RID: 10284 RVA: 0x000FD588 File Offset: 0x000FB788
	protected override bool OnSyncVar(byte id, NetRead reader, bool fromAutoSave = false)
	{
		if (id == 0)
		{
			try
			{
				NetworkableId _sync_EaselId = this.__sync_EaselId;
				NetworkableId _sync_EaselId2 = reader.EntityID();
				this.__sync_EaselId = _sync_EaselId2;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
			return true;
		}
		return base.OnSyncVar(id, reader, fromAutoSave);
	}

	// Token: 0x0600282D RID: 10285 RVA: 0x000FD5D8 File Offset: 0x000FB7D8
	private byte __GetWeaverID(string propertyName)
	{
		if (propertyName == "EaselId")
		{
			return 0;
		}
		return byte.MaxValue;
	}

	// Token: 0x0600282E RID: 10286 RVA: 0x000FD5F0 File Offset: 0x000FB7F0
	protected override void WriteAutoSaveSyncVars(NetWrite writer)
	{
		base.WriteAutoSaveSyncVars(writer);
		this.WriteSyncVar(0, writer);
	}

	// Token: 0x0600282F RID: 10287 RVA: 0x000FD604 File Offset: 0x000FB804
	protected override void ReadAutoSaveSyncVars(NetRead reader)
	{
		base.ReadAutoSaveSyncVars(reader);
		this.OnSyncVar(0, reader, true);
	}

	// Token: 0x06002830 RID: 10288 RVA: 0x000FD618 File Offset: 0x000FB818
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

	// Token: 0x06002831 RID: 10289 RVA: 0x000FD6C4 File Offset: 0x000FB8C4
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

	// Token: 0x06002832 RID: 10290 RVA: 0x000FD72C File Offset: 0x000FB92C
	protected override void ResetSyncVars()
	{
		base.ResetSyncVars();
		this.__sync_EaselId = default(NetworkableId);
	}

	// Token: 0x06002833 RID: 10291 RVA: 0x000FD740 File Offset: 0x000FB940
	protected override bool ShouldInvalidateCache(byte id)
	{
		return id == 0 || base.ShouldInvalidateCache(id);
	}

	// Token: 0x040015FB RID: 5627
	private const float TextureRequestDistance = 100f;

	// Token: 0x040015FC RID: 5628
	public global::EntityRef _photoEntity;

	// Token: 0x040015FD RID: 5629
	public uint _overlayTextureCrc;

	// Token: 0x040015FF RID: 5631
	private global::EaselDeployable _cachedParentEasel;

	// Token: 0x04001600 RID: 5632
	private List<ulong> editHistory = new List<ulong>();

	// Token: 0x04001601 RID: 5633
	public global::GameObjectRef SignEditorDialog;

	// Token: 0x04001602 RID: 5634
	public global::OverlayMeshPaintableSource PaintableSource;

	// Token: 0x04001603 RID: 5635
	private NetworkableId __sync_EaselId;
}
