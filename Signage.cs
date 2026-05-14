using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002AB RID: 683
public class Signage : global::IOEntity, global::ILOD, global::ISignage, global::IUGCBrowserEntity, global::IEaselPaintable
{
	// Token: 0x06002CBA RID: 11450 RVA: 0x0011BCA8 File Offset: 0x00119EA8
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("Signage.OnRpcMessage", 0))
		{
			if (rpc == 1455609404U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					UnityEngine.Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - LockSign ");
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
						UnityEngine.Debug.LogException(exception);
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
					UnityEngine.Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - UnLockSign ");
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
						UnityEngine.Debug.LogException(exception2);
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
					UnityEngine.Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - UpdateSign ");
				}
				using (TimeWarning.New("UpdateSign", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1255380462U, "UpdateSign", this, player, 5UL))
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
						UnityEngine.Debug.LogException(exception3);
						player.Kick("RPC Error in UpdateSign", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000319 RID: 793
	// (get) Token: 0x06002CBB RID: 11451 RVA: 0x0011C148 File Offset: 0x0011A348
	// (set) Token: 0x06002CBC RID: 11452 RVA: 0x0011C150 File Offset: 0x0011A350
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

	// Token: 0x1700031A RID: 794
	// (get) Token: 0x06002CBD RID: 11453 RVA: 0x0011C194 File Offset: 0x0011A394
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

	// Token: 0x1700031B RID: 795
	// (get) Token: 0x06002CBE RID: 11454 RVA: 0x0011C1E8 File Offset: 0x0011A3E8
	public GameObject GameObject
	{
		get
		{
			return base.gameObject;
		}
	}

	// Token: 0x06002CBF RID: 11455 RVA: 0x0011C1F0 File Offset: 0x0011A3F0
	public override bool ShowDisplayName()
	{
		return this.showIODisplayName;
	}

	// Token: 0x06002CC0 RID: 11456 RVA: 0x0011C1F8 File Offset: 0x0011A3F8
	public virtual bool CanUpdateSign(global::BasePlayer player)
	{
		object obj = Interface.CallHook("CanUpdateSign", player, this);
		if (obj is bool)
		{
			return (bool)obj;
		}
		if (player.IsAdmin || player.IsDeveloper)
		{
			return true;
		}
		if (!player.CanBuild())
		{
			return false;
		}
		if (base.IsLocked())
		{
			return player.userID == base.OwnerID;
		}
		return this.HeldEntityCheck(player);
	}

	// Token: 0x06002CC1 RID: 11457 RVA: 0x0011C268 File Offset: 0x0011A468
	public bool CanUnlockSign(global::BasePlayer player)
	{
		return base.IsLocked() && this.HeldEntityCheck(player) && this.CanUpdateSign(player);
	}

	// Token: 0x06002CC2 RID: 11458 RVA: 0x0011C288 File Offset: 0x0011A488
	public bool CanLockSign(global::BasePlayer player)
	{
		return !base.IsLocked() && this.HeldEntityCheck(player) && this.CanUpdateSign(player);
	}

	// Token: 0x06002CC3 RID: 11459 RVA: 0x0011C2A8 File Offset: 0x0011A4A8
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		this.EnsureInitialized();
		bool flag = false;
		if (info.msg.sign != null)
		{
			uint num = this.textureIDs[0];
			if (info.msg.sign.imageIds != null && info.msg.sign.imageIds.Count > 0)
			{
				int num2 = Mathf.Min(info.msg.sign.imageIds.Count, this.textureIDs.Length);
				for (int i = 0; i < num2; i++)
				{
					uint num3 = info.msg.sign.imageIds[i];
					bool flag2 = num3 != this.textureIDs[i];
					flag = (flag || flag2);
					this.textureIDs[i] = num3;
				}
			}
			else
			{
				flag = (num != info.msg.sign.imageid);
				this.textureIDs[0] = info.msg.sign.imageid;
			}
		}
		if (base.isServer)
		{
			bool flag3 = false;
			for (int j = 0; j < this.paintableSources.Length; j++)
			{
				uint num4 = this.textureIDs[j];
				if (num4 != 0U)
				{
					byte[] array = global::FileStorage.server.Get(num4, global::FileStorage.Type.png, this.net.ID, (uint)j);
					if (array == null)
					{
						base.Log(string.Format("Frame {0} (id={1}) doesn't exist, clearing", j, num4));
						this.textureIDs[j] = 0U;
					}
					flag3 = (flag3 || array != null);
				}
			}
			if (!flag3)
			{
				base.SetFlag(global::BaseEntity.Flags.Locked, false, false, true);
			}
			if (info.msg.sign != null)
			{
				if (info.msg.sign.editHistory != null)
				{
					if (this.editHistory == null)
					{
						this.editHistory = Facepunch.Pool.Get<List<ulong>>();
					}
					this.editHistory.Clear();
					using (List<ulong>.Enumerator enumerator = info.msg.sign.editHistory.GetEnumerator())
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
	}

	// Token: 0x06002CC4 RID: 11460 RVA: 0x0011C4E8 File Offset: 0x0011A6E8
	private bool HeldEntityCheck(global::BasePlayer player)
	{
		return !(this.RequiredHeldEntity != null) || (player.GetHeldEntity() && !(player.GetHeldEntity().GetItem().info != this.RequiredHeldEntity));
	}

	// Token: 0x06002CC5 RID: 11461 RVA: 0x0011C528 File Offset: 0x0011A728
	public uint[] GetTextureCRCs()
	{
		return this.textureIDs;
	}

	// Token: 0x1700031C RID: 796
	// (get) Token: 0x06002CC6 RID: 11462 RVA: 0x0011C530 File Offset: 0x0011A730
	public NetworkableId NetworkID
	{
		get
		{
			return this.net.ID;
		}
	}

	// Token: 0x1700031D RID: 797
	// (get) Token: 0x06002CC7 RID: 11463 RVA: 0x0011C540 File Offset: 0x0011A740
	public global::FileStorage.Type FileType
	{
		get
		{
			return global::FileStorage.Type.png;
		}
	}

	// Token: 0x1700031E RID: 798
	// (get) Token: 0x06002CC8 RID: 11464 RVA: 0x0011C544 File Offset: 0x0011A744
	public global::UGCType ContentType
	{
		get
		{
			return global::UGCType.ImagePng;
		}
	}

	// Token: 0x06002CC9 RID: 11465 RVA: 0x0011C548 File Offset: 0x0011A748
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

	// Token: 0x06002CCA RID: 11466 RVA: 0x0011C5AC File Offset: 0x0011A7AC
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

	// Token: 0x06002CCB RID: 11467 RVA: 0x0011C5E0 File Offset: 0x0011A7E0
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		this.EnsureInitialized();
		List<uint> list = Facepunch.Pool.Get<List<uint>>();
		foreach (uint item in this.textureIDs)
		{
			list.Add(item);
		}
		info.msg.sign = Facepunch.Pool.Get<Sign>();
		info.msg.sign.imageid = 0U;
		info.msg.sign.imageIds = list;
		if (this.editHistory != null && this.editHistory.Count > 0 && info.forDisk)
		{
			info.msg.sign.editHistory = Facepunch.Pool.Get<List<ulong>>();
			foreach (ulong item2 in this.editHistory)
			{
				info.msg.sign.editHistory.Add(item2);
			}
		}
	}

	// Token: 0x06002CCC RID: 11468 RVA: 0x0011C6E0 File Offset: 0x0011A8E0
	public override void OnDied(global::HitInfo info)
	{
		if (this.net != null)
		{
			global::FileStorage.server.RemoveAllByEntity(this.net.ID);
		}
		if (this.textureIDs != null)
		{
			Array.Clear(this.textureIDs, 0, this.textureIDs.Length);
		}
		this.RemoveFromEasel();
		base.OnDied(info);
	}

	// Token: 0x06002CCD RID: 11469 RVA: 0x0011C734 File Offset: 0x0011A934
	public override void OnPickedUpPreItemMove(global::Item createdItem, global::BasePlayer player)
	{
		base.OnPickedUpPreItemMove(createdItem, player);
		this.RemoveFromEasel();
		this.SaveSignageToItem(createdItem);
	}

	// Token: 0x06002CCE RID: 11470 RVA: 0x0011C74C File Offset: 0x0011A94C
	public void SaveSignageToItem(global::Item createdItem)
	{
		bool flag = false;
		uint[] array = this.textureIDs;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != 0U)
			{
				flag = true;
				break;
			}
		}
		global::ItemModSign itemModSign;
		if (flag && createdItem.info.TryGetComponent<global::ItemModSign>(out itemModSign))
		{
			UnityEngine.Debug.Log("Saving sign data to item");
			itemModSign.OnSignPickedUp(this, this, createdItem);
		}
	}

	// Token: 0x06002CCF RID: 11471 RVA: 0x0011C7A0 File Offset: 0x0011A9A0
	public void RemoveFromEasel()
	{
		if (this.parentEasel != null)
		{
			this.parentEasel.RemovePainting(this);
		}
		this.EaselId = default(NetworkableId);
	}

	// Token: 0x06002CD0 RID: 11472 RVA: 0x0011C7D8 File Offset: 0x0011A9D8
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

	// Token: 0x06002CD1 RID: 11473 RVA: 0x0011C810 File Offset: 0x0011AA10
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

	// Token: 0x06002CD2 RID: 11474 RVA: 0x0011C858 File Offset: 0x0011AA58
	public override bool ShouldNetworkOwnerInfo()
	{
		return true;
	}

	// Token: 0x06002CD3 RID: 11475 RVA: 0x0011C85C File Offset: 0x0011AA5C
	public void SetTextureCRCs(uint[] crcs)
	{
		this.textureIDs = new uint[crcs.Length];
		crcs.CopyTo(this.textureIDs, 0);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x1700031F RID: 799
	// (get) Token: 0x06002CD4 RID: 11476 RVA: 0x0011C880 File Offset: 0x0011AA80
	public List<ulong> EditingHistory
	{
		get
		{
			return this.editHistory;
		}
	}

	// Token: 0x17000320 RID: 800
	// (get) Token: 0x06002CD5 RID: 11477 RVA: 0x0011C888 File Offset: 0x0011AA88
	public global::BaseNetworkable UgcEntity
	{
		get
		{
			return this;
		}
	}

	// Token: 0x17000321 RID: 801
	// (get) Token: 0x06002CD6 RID: 11478 RVA: 0x0011C88C File Offset: 0x0011AA8C
	public string ContentString
	{
		get
		{
			return string.Empty;
		}
	}

	// Token: 0x06002CD7 RID: 11479 RVA: 0x0011C894 File Offset: 0x0011AA94
	public void LogEdit(global::BasePlayer byPlayer)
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

	// Token: 0x17000322 RID: 802
	// (get) Token: 0x06002CD8 RID: 11480 RVA: 0x0011C8F8 File Offset: 0x0011AAF8
	public uint[] GetContentCRCs
	{
		get
		{
			return this.GetTextureCRCs();
		}
	}

	// Token: 0x06002CD9 RID: 11481 RVA: 0x0011C900 File Offset: 0x0011AB00
	public void ClearContent()
	{
		this.SetTextureCRCs(Array.Empty<uint>());
	}

	// Token: 0x06002CDA RID: 11482 RVA: 0x0011C910 File Offset: 0x0011AB10
	public override string Admin_Who()
	{
		if (this.editHistory == null || this.editHistory.Count == 0)
		{
			return base.Admin_Who();
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(base.Admin_Who());
		for (int i = 0; i < this.editHistory.Count; i++)
		{
			stringBuilder.AppendLine(string.Format("Edit {0}: {1}", i, this.editHistory[i]));
		}
		return stringBuilder.ToString();
	}

	// Token: 0x17000323 RID: 803
	// (get) Token: 0x06002CDB RID: 11483 RVA: 0x0011C990 File Offset: 0x0011AB90
	public override bool ShouldTransferAssociatedFiles
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06002CDC RID: 11484 RVA: 0x0011C994 File Offset: 0x0011AB94
	public override int ConsumptionAmount()
	{
		return 0;
	}

	// Token: 0x06002CDD RID: 11485 RVA: 0x0011C998 File Offset: 0x0011AB98
	public override string Categorize()
	{
		return "sign";
	}

	// Token: 0x17000324 RID: 804
	// (get) Token: 0x06002CDE RID: 11486 RVA: 0x0011C9A0 File Offset: 0x0011ABA0
	public Vector2i TextureSize
	{
		get
		{
			if (this.paintableSources == null || this.paintableSources.Length == 0)
			{
				return Vector2i.zero;
			}
			global::MeshPaintableSource meshPaintableSource = this.paintableSources[0];
			return new Vector2i(meshPaintableSource.texWidth, meshPaintableSource.texHeight);
		}
	}

	// Token: 0x17000325 RID: 805
	// (get) Token: 0x06002CDF RID: 11487 RVA: 0x0011C9E0 File Offset: 0x0011ABE0
	public int TextureCount
	{
		get
		{
			global::MeshPaintableSource[] array = this.paintableSources;
			if (array == null)
			{
				return 0;
			}
			return array.Length;
		}
	}

	// Token: 0x06002CE0 RID: 11488 RVA: 0x0011C9F0 File Offset: 0x0011ABF0
	public override void PreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		base.PreProcess(preProcess, rootObj, name, serverside, clientside, bundling);
		if (clientside && this.paintableSources != null && this.paintableSources.Length > 1)
		{
			global::MeshPaintableSource meshPaintableSource = this.paintableSources[0];
			for (int i = 1; i < this.paintableSources.Length; i++)
			{
				global::MeshPaintableSource meshPaintableSource2 = this.paintableSources[i];
				meshPaintableSource2.texWidth = meshPaintableSource.texWidth;
				meshPaintableSource2.texHeight = meshPaintableSource.texHeight;
			}
		}
	}

	// Token: 0x06002CE1 RID: 11489 RVA: 0x0011CA60 File Offset: 0x0011AC60
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(5f)]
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
		int num = msg.read.Int32();
		if (num < 0 || num >= this.paintableSources.Length)
		{
			return;
		}
		byte[] array = msg.read.BytesWithSize(10485760U, false);
		if (msg.read.Unread > 0 && msg.read.Bit() && !msg.player.IsAdmin)
		{
			UnityEngine.Debug.LogWarning(string.Format("{0} tried to upload a sign from a file but they aren't admin, ignoring", msg.player));
			return;
		}
		this.EnsureInitialized();
		if (array == null)
		{
			if (this.textureIDs[num] != 0U)
			{
				global::FileStorage.server.RemoveExact(this.textureIDs[num], global::FileStorage.Type.png, this.net.ID, (uint)num);
			}
			this.textureIDs[num] = 0U;
		}
		else
		{
			if (!global::ImageProcessing.IsValidPNG(array, 1024, 1024))
			{
				return;
			}
			if (this.textureIDs[num] != 0U)
			{
				global::FileStorage.server.RemoveExact(this.textureIDs[num], global::FileStorage.Type.png, this.net.ID, (uint)num);
			}
			this.textureIDs[num] = global::FileStorage.server.Store(array, global::FileStorage.Type.png, this.net.ID, (uint)num);
		}
		this.LogEdit(msg.player);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		Interface.CallHook("OnSignUpdated", this, msg.player, num);
	}

	// Token: 0x06002CE2 RID: 11490 RVA: 0x0011CBC0 File Offset: 0x0011ADC0
	public void EnsureInitialized()
	{
		int num = Mathf.Max(this.paintableSources.Length, 1);
		if (this.textureIDs == null || this.textureIDs.Length != num)
		{
			Array.Resize<uint>(ref this.textureIDs, num);
		}
	}

	// Token: 0x06002CE3 RID: 11491 RVA: 0x0011CBFC File Offset: 0x0011ADFC
	[Conditional("SIGN_DEBUG")]
	private static void SignDebugLog(string str)
	{
		UnityEngine.Debug.Log(str);
	}

	// Token: 0x06002CE4 RID: 11492 RVA: 0x0011CC04 File Offset: 0x0011AE04
	protected override bool WriteSyncVar(byte id, NetWrite writer)
	{
		if (id == 0)
		{
			if (ConVar.Global.developer > 2)
			{
				string str = "SyncVar Writing: EaselId for ";
				NetworkableId id2 = this.net.ID;
				UnityEngine.Debug.Log(str + id2.ToString());
			}
			base.SyncVarNetWrite<NetworkableId>(writer, this.__sync_EaselId);
			return true;
		}
		return base.WriteSyncVar(id, writer);
	}

	// Token: 0x06002CE5 RID: 11493 RVA: 0x0011CC5C File Offset: 0x0011AE5C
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
				UnityEngine.Debug.LogException(exception);
			}
			return true;
		}
		return base.OnSyncVar(id, reader, fromAutoSave);
	}

	// Token: 0x06002CE6 RID: 11494 RVA: 0x0011CCAC File Offset: 0x0011AEAC
	private byte __GetWeaverID(string propertyName)
	{
		if (propertyName == "EaselId")
		{
			return 0;
		}
		return byte.MaxValue;
	}

	// Token: 0x06002CE7 RID: 11495 RVA: 0x0011CCC4 File Offset: 0x0011AEC4
	protected override void WriteAutoSaveSyncVars(NetWrite writer)
	{
		base.WriteAutoSaveSyncVars(writer);
		this.WriteSyncVar(0, writer);
	}

	// Token: 0x06002CE8 RID: 11496 RVA: 0x0011CCD8 File Offset: 0x0011AED8
	protected override void ReadAutoSaveSyncVars(NetRead reader)
	{
		base.ReadAutoSaveSyncVars(reader);
		this.OnSyncVar(0, reader, true);
	}

	// Token: 0x06002CE9 RID: 11497 RVA: 0x0011CCEC File Offset: 0x0011AEEC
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

	// Token: 0x06002CEA RID: 11498 RVA: 0x0011CD98 File Offset: 0x0011AF98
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

	// Token: 0x06002CEB RID: 11499 RVA: 0x0011CE00 File Offset: 0x0011B000
	protected override void ResetSyncVars()
	{
		base.ResetSyncVars();
		this.__sync_EaselId = default(NetworkableId);
	}

	// Token: 0x06002CEC RID: 11500 RVA: 0x0011CE14 File Offset: 0x0011B014
	protected override bool ShouldInvalidateCache(byte id)
	{
		return id == 0 || base.ShouldInvalidateCache(id);
	}

	// Token: 0x040018FC RID: 6396
	[Header("Signage")]
	public global::ItemDefinition RequiredHeldEntity;

	// Token: 0x040018FE RID: 6398
	private global::EaselDeployable _cachedParentEasel;

	// Token: 0x040018FF RID: 6399
	public bool showIODisplayName;

	// Token: 0x04001900 RID: 6400
	private List<ulong> editHistory = new List<ulong>();

	// Token: 0x04001901 RID: 6401
	private const float TextureRequestTimeout = 15f;

	// Token: 0x04001902 RID: 6402
	public global::GameObjectRef changeTextDialog;

	// Token: 0x04001903 RID: 6403
	public global::MeshPaintableSource[] paintableSources;

	// Token: 0x04001904 RID: 6404
	[NonSerialized]
	public uint[] textureIDs;

	// Token: 0x04001905 RID: 6405
	private NetworkableId __sync_EaselId;
}
