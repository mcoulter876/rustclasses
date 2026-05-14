using System;
using System.Collections.Generic;
using System.Diagnostics;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200025F RID: 607
public class PaintedItemStorageEntity : global::BaseEntity, global::IServerFileReceiver, global::IUGCBrowserEntity
{
	// Token: 0x060027AA RID: 10154 RVA: 0x000FA8E0 File Offset: 0x000F8AE0
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("PaintedItemStorageEntity.OnRpcMessage", 0))
		{
			if (rpc == 2439017595U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					UnityEngine.Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_UpdateImage ");
				}
				using (TimeWarning.New("Server_UpdateImage", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(2439017595U, "Server_UpdateImage", this, player, 3UL))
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
							this.Server_UpdateImage(msg2);
						}
					}
					catch (Exception exception)
					{
						UnityEngine.Debug.LogException(exception);
						player.Kick("RPC Error in Server_UpdateImage", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x060027AB RID: 10155 RVA: 0x000FAA90 File Offset: 0x000F8C90
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.paintedItem != null)
		{
			this._currentImageCrc = info.msg.paintedItem.imageCrc;
			if (base.isServer)
			{
				this.lastEditedBy = info.msg.paintedItem.editedBy;
			}
		}
	}

	// Token: 0x060027AC RID: 10156 RVA: 0x000FAAE8 File Offset: 0x000F8CE8
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.paintedItem = Facepunch.Pool.Get<PaintedItem>();
		info.msg.paintedItem.imageCrc = this._currentImageCrc;
		info.msg.paintedItem.editedBy = this.lastEditedBy;
	}

	// Token: 0x060027AD RID: 10157 RVA: 0x000FAB38 File Offset: 0x000F8D38
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	[global::BaseEntity.RPC_Server]
	private void Server_UpdateImage(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player == null || msg.player.userID != base.OwnerID)
		{
			return;
		}
		foreach (global::Item item in msg.player.inventory.containerWear.itemList)
		{
			if (item.instanceData != null && item.instanceData.subEntity == this.net.ID)
			{
				return;
			}
		}
		global::Item item2 = msg.player.inventory.FindBySubEntityID(this.net.ID);
		if (item2 == null || item2.isBroken)
		{
			return;
		}
		byte[] array = msg.read.BytesWithSize(10485760U, false);
		if (array == null)
		{
			if (this._currentImageCrc != 0U)
			{
				global::FileStorage.server.RemoveExact(this._currentImageCrc, global::FileStorage.Type.png, this.net.ID, 0U);
			}
			this._currentImageCrc = 0U;
		}
		else
		{
			if (!global::ImageProcessing.IsValidPNG(array, 512, 512))
			{
				return;
			}
			uint currentImageCrc = this._currentImageCrc;
			if (this._currentImageCrc != 0U)
			{
				global::FileStorage.server.RemoveExact(this._currentImageCrc, global::FileStorage.Type.png, this.net.ID, 0U);
			}
			this._currentImageCrc = global::FileStorage.server.Store(array, global::FileStorage.Type.png, this.net.ID, 0U);
			if (this._currentImageCrc != currentImageCrc)
			{
				item2.LoseCondition(0.25f);
			}
			this.lastEditedBy = msg.player.userID;
		}
		Interface.CallHook("OnItemPainted", this, item2, msg.player, array);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x060027AE RID: 10158 RVA: 0x000FACF8 File Offset: 0x000F8EF8
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		if (!Rust.Application.isQuitting && this.net != null)
		{
			global::FileStorage.server.RemoveAllByEntity(this.net.ID);
		}
	}

	// Token: 0x170002A6 RID: 678
	// (get) Token: 0x060027AF RID: 10159 RVA: 0x000FAD24 File Offset: 0x000F8F24
	public uint[] GetContentCRCs
	{
		get
		{
			if (this._currentImageCrc <= 0U)
			{
				return Array.Empty<uint>();
			}
			return new uint[]
			{
				this._currentImageCrc
			};
		}
	}

	// Token: 0x060027B0 RID: 10160 RVA: 0x000FAD44 File Offset: 0x000F8F44
	public void ClearContent()
	{
		this._currentImageCrc = 0U;
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x170002A7 RID: 679
	// (get) Token: 0x060027B1 RID: 10161 RVA: 0x000FAD54 File Offset: 0x000F8F54
	public global::UGCType ContentType
	{
		get
		{
			return global::UGCType.ImageJpg;
		}
	}

	// Token: 0x170002A8 RID: 680
	// (get) Token: 0x060027B2 RID: 10162 RVA: 0x000FAD58 File Offset: 0x000F8F58
	public List<ulong> EditingHistory
	{
		get
		{
			if (this.lastEditedBy <= 0UL)
			{
				return new List<ulong>();
			}
			return new List<ulong>
			{
				this.lastEditedBy
			};
		}
	}

	// Token: 0x170002A9 RID: 681
	// (get) Token: 0x060027B3 RID: 10163 RVA: 0x000FAD7C File Offset: 0x000F8F7C
	public global::BaseNetworkable UgcEntity
	{
		get
		{
			return this;
		}
	}

	// Token: 0x170002AA RID: 682
	// (get) Token: 0x060027B4 RID: 10164 RVA: 0x000FAD80 File Offset: 0x000F8F80
	public string ContentString
	{
		get
		{
			return string.Empty;
		}
	}

	// Token: 0x170002AB RID: 683
	// (get) Token: 0x060027B5 RID: 10165 RVA: 0x000FAD88 File Offset: 0x000F8F88
	public override bool ShouldTransferAssociatedFiles
	{
		get
		{
			return true;
		}
	}

	// Token: 0x060027B6 RID: 10166 RVA: 0x000FAD8C File Offset: 0x000F8F8C
	[Conditional("PAINTED_ITEM_DEBUG")]
	private void DebugOnlyLog(string str)
	{
		UnityEngine.Debug.Log(str, this);
	}

	// Token: 0x04001595 RID: 5525
	public uint _currentImageCrc;

	// Token: 0x04001596 RID: 5526
	private ulong lastEditedBy;
}
