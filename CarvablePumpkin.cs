using System;
using System.Collections.Generic;
using System.Diagnostics;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000176 RID: 374
public class CarvablePumpkin : global::BaseOven, global::ILOD, global::ISignage, global::IUGCBrowserEntity
{
	// Token: 0x06001C6E RID: 7278 RVA: 0x000AC488 File Offset: 0x000AA688
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("CarvablePumpkin.OnRpcMessage", 0))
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

	// Token: 0x170001A5 RID: 421
	// (get) Token: 0x06001C6F RID: 7279 RVA: 0x000AC928 File Offset: 0x000AAB28
	public global::FileStorage.Type FileType
	{
		get
		{
			return global::FileStorage.Type.png;
		}
	}

	// Token: 0x06001C70 RID: 7280 RVA: 0x000AC92C File Offset: 0x000AAB2C
	public uint[] GetTextureCRCs()
	{
		return this.textureIDs;
	}

	// Token: 0x170001A6 RID: 422
	// (get) Token: 0x06001C71 RID: 7281 RVA: 0x000AC934 File Offset: 0x000AAB34
	public NetworkableId NetworkID
	{
		get
		{
			return this.net.ID;
		}
	}

	// Token: 0x06001C72 RID: 7282 RVA: 0x000AC944 File Offset: 0x000AAB44
	public virtual bool CanUpdateSign(global::BasePlayer player)
	{
		object obj = Interface.CallHook("CanUpdateSign", player, this);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return player.IsAdmin || player.IsDeveloper || (player.CanBuild() && (!base.IsLocked() || player.userID == base.OwnerID));
	}

	// Token: 0x06001C73 RID: 7283 RVA: 0x000AC9A8 File Offset: 0x000AABA8
	public bool CanUnlockSign(global::BasePlayer player)
	{
		return base.IsLocked() && this.CanUpdateSign(player);
	}

	// Token: 0x06001C74 RID: 7284 RVA: 0x000AC9BC File Offset: 0x000AABBC
	public bool CanLockSign(global::BasePlayer player)
	{
		return !base.IsLocked() && this.CanUpdateSign(player);
	}

	// Token: 0x06001C75 RID: 7285 RVA: 0x000AC9D0 File Offset: 0x000AABD0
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

	// Token: 0x170001A7 RID: 423
	// (get) Token: 0x06001C76 RID: 7286 RVA: 0x000ACC10 File Offset: 0x000AAE10
	public global::UGCType ContentType
	{
		get
		{
			return global::UGCType.ImagePng;
		}
	}

	// Token: 0x06001C77 RID: 7287 RVA: 0x000ACC14 File Offset: 0x000AAE14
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
	}

	// Token: 0x06001C78 RID: 7288 RVA: 0x000ACC68 File Offset: 0x000AAE68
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

	// Token: 0x06001C79 RID: 7289 RVA: 0x000ACC9C File Offset: 0x000AAE9C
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
		if (this.editHistory.Count > 0)
		{
			info.msg.sign.editHistory = Facepunch.Pool.Get<List<ulong>>();
			foreach (ulong item2 in this.editHistory)
			{
				info.msg.sign.editHistory.Add(item2);
			}
		}
	}

	// Token: 0x06001C7A RID: 7290 RVA: 0x000ACD8C File Offset: 0x000AAF8C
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
		base.OnDied(info);
	}

	// Token: 0x06001C7B RID: 7291 RVA: 0x000ACDDC File Offset: 0x000AAFDC
	public override void OnPickedUpPreItemMove(global::Item createdItem, global::BasePlayer player)
	{
		base.OnPickedUpPreItemMove(createdItem, player);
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
			itemModSign.OnSignPickedUp(this, this, createdItem);
		}
	}

	// Token: 0x06001C7C RID: 7292 RVA: 0x000ACE2C File Offset: 0x000AB02C
	public override void OnDeployed(global::BaseEntity parent, global::BasePlayer deployedBy, global::Item fromItem)
	{
		base.OnDeployed(parent, deployedBy, fromItem);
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

	// Token: 0x06001C7D RID: 7293 RVA: 0x000ACE6C File Offset: 0x000AB06C
	public override bool ShouldNetworkOwnerInfo()
	{
		return true;
	}

	// Token: 0x06001C7E RID: 7294 RVA: 0x000ACE70 File Offset: 0x000AB070
	public void SetTextureCRCs(uint[] crcs)
	{
		this.textureIDs = new uint[crcs.Length];
		crcs.CopyTo(this.textureIDs, 0);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x170001A8 RID: 424
	// (get) Token: 0x06001C7F RID: 7295 RVA: 0x000ACE94 File Offset: 0x000AB094
	public List<ulong> EditingHistory
	{
		get
		{
			return this.editHistory;
		}
	}

	// Token: 0x06001C80 RID: 7296 RVA: 0x000ACE9C File Offset: 0x000AB09C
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

	// Token: 0x170001A9 RID: 425
	// (get) Token: 0x06001C81 RID: 7297 RVA: 0x000ACF00 File Offset: 0x000AB100
	public uint[] GetContentCRCs
	{
		get
		{
			return this.textureIDs;
		}
	}

	// Token: 0x06001C82 RID: 7298 RVA: 0x000ACF08 File Offset: 0x000AB108
	public void ClearContent()
	{
		this.SetTextureCRCs(Array.Empty<uint>());
	}

	// Token: 0x170001AA RID: 426
	// (get) Token: 0x06001C83 RID: 7299 RVA: 0x000ACF18 File Offset: 0x000AB118
	public override bool ShouldTransferAssociatedFiles
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170001AB RID: 427
	// (get) Token: 0x06001C84 RID: 7300 RVA: 0x000ACF1C File Offset: 0x000AB11C
	public global::BaseNetworkable UgcEntity
	{
		get
		{
			return this;
		}
	}

	// Token: 0x170001AC RID: 428
	// (get) Token: 0x06001C85 RID: 7301 RVA: 0x000ACF20 File Offset: 0x000AB120
	public string ContentString
	{
		get
		{
			return string.Empty;
		}
	}

	// Token: 0x06001C86 RID: 7302 RVA: 0x000ACF28 File Offset: 0x000AB128
	public override string Categorize()
	{
		return "sign";
	}

	// Token: 0x170001AD RID: 429
	// (get) Token: 0x06001C87 RID: 7303 RVA: 0x000ACF30 File Offset: 0x000AB130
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

	// Token: 0x170001AE RID: 430
	// (get) Token: 0x06001C88 RID: 7304 RVA: 0x000ACF70 File Offset: 0x000AB170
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

	// Token: 0x06001C89 RID: 7305 RVA: 0x000ACF80 File Offset: 0x000AB180
	public override void PreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		base.PreProcess(preProcess, rootObj, name, serverside, clientside, bundling);
		if (this.paintableSources != null && this.paintableSources.Length > 1)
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

	// Token: 0x06001C8A RID: 7306 RVA: 0x000ACFEC File Offset: 0x000AB1EC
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
		Interface.CallHook("OnSignUpdated", this, msg.player);
	}

	// Token: 0x06001C8B RID: 7307 RVA: 0x000AD144 File Offset: 0x000AB344
	public void EnsureInitialized()
	{
		int num = Mathf.Max(this.paintableSources.Length, 1);
		if (this.textureIDs == null || this.textureIDs.Length != num)
		{
			Array.Resize<uint>(ref this.textureIDs, num);
		}
	}

	// Token: 0x06001C8C RID: 7308 RVA: 0x000AD180 File Offset: 0x000AB380
	[Conditional("SIGN_DEBUG")]
	private static void SignDebugLog(string str)
	{
		UnityEngine.Debug.Log(str);
	}

	// Token: 0x04000CE9 RID: 3305
	private List<ulong> editHistory = new List<ulong>();

	// Token: 0x04000CEA RID: 3306
	private const float TextureRequestTimeout = 15f;

	// Token: 0x04000CEB RID: 3307
	public global::GameObjectRef changeTextDialog;

	// Token: 0x04000CEC RID: 3308
	public global::MeshPaintableSource[] paintableSources;

	// Token: 0x04000CED RID: 3309
	[NonSerialized]
	public uint[] textureIDs;
}
