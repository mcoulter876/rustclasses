using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using Rust.UI;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200030D RID: 781
public class WantedPoster : global::DecayEntity, global::ISignage, global::IUGCBrowserEntity, global::ILOD, global::IServerFileReceiver
{
	// Token: 0x0600322D RID: 12845 RVA: 0x00141CF8 File Offset: 0x0013FEF8
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("WantedPoster.OnRpcMessage", 0))
		{
			if (rpc == 2419123501U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ClearPlayer ");
				}
				using (TimeWarning.New("ClearPlayer", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(2419123501U, "ClearPlayer", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2419123501U, "ClearPlayer", this, player, 3f))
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
							this.ClearPlayer(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in ClearPlayer", true);
					}
				}
				return true;
			}
			if (rpc == 657465493U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - UpdatePoster ");
				}
				using (TimeWarning.New("UpdatePoster", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(657465493U, "UpdatePoster", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(657465493U, "UpdatePoster", this, player, 3f))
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
							this.UpdatePoster(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in UpdatePoster", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x0600322E RID: 12846 RVA: 0x0014204C File Offset: 0x0014024C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	private void UpdatePoster(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player == null)
		{
			return;
		}
		if (!this.CanUpdateSign(msg.player))
		{
			return;
		}
		ulong num = msg.read.UInt64();
		string text = msg.read.String(256, false);
		byte[] array = msg.read.BytesWithSize(10485760U, false);
		this.playerId = num;
		this.playerName = text;
		base.SetFlag(global::BaseEntity.Flags.Reserved1, true, false, true);
		if (array == null)
		{
			if (this.imageCrc != 0U)
			{
				global::FileStorage.server.RemoveExact(this.imageCrc, this.FileType, this.net.ID, 0U);
			}
			this.imageCrc = 0U;
		}
		else
		{
			if (!global::ImageProcessing.IsValidJPG(array, 1024, 1024))
			{
				return;
			}
			if (this.imageCrc != 0U)
			{
				global::FileStorage.server.RemoveExact(this.imageCrc, this.FileType, this.net.ID, 0U);
			}
			this.imageCrc = global::FileStorage.server.Store(array, this.FileType, this.net.ID, 0U);
		}
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x0600322F RID: 12847 RVA: 0x00142160 File Offset: 0x00140360
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	private void ClearPlayer(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player == null)
		{
			return;
		}
		if (!this.CanUpdateSign(msg.player))
		{
			return;
		}
		this.playerId = 0UL;
		this.playerName = string.Empty;
		base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, true);
		if (this.imageCrc != 0U)
		{
			global::FileStorage.server.RemoveExact(this.imageCrc, this.FileType, this.net.ID, 0U);
			this.imageCrc = 0U;
		}
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06003230 RID: 12848 RVA: 0x001421E4 File Offset: 0x001403E4
	public void SetTextureCRCs(uint[] crcs)
	{
		this.imageCrc = crcs[0];
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x17000392 RID: 914
	// (get) Token: 0x06003231 RID: 12849 RVA: 0x001421F8 File Offset: 0x001403F8
	public uint[] GetContentCRCs
	{
		get
		{
			if (this.imageCrc == 0U)
			{
				return null;
			}
			return new uint[]
			{
				this.imageCrc
			};
		}
	}

	// Token: 0x06003232 RID: 12850 RVA: 0x00142214 File Offset: 0x00140414
	public void ClearContent()
	{
		this.imageCrc = 0U;
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x17000393 RID: 915
	// (get) Token: 0x06003233 RID: 12851 RVA: 0x00142224 File Offset: 0x00140424
	public global::UGCType ContentType
	{
		get
		{
			return global::UGCType.ImageJpg;
		}
	}

	// Token: 0x17000394 RID: 916
	// (get) Token: 0x06003234 RID: 12852 RVA: 0x00142228 File Offset: 0x00140428
	public List<ulong> EditingHistory { get; } = new List<ulong>();

	// Token: 0x17000395 RID: 917
	// (get) Token: 0x06003235 RID: 12853 RVA: 0x00142230 File Offset: 0x00140430
	public global::BaseNetworkable UgcEntity
	{
		get
		{
			return this;
		}
	}

	// Token: 0x17000396 RID: 918
	// (get) Token: 0x06003236 RID: 12854 RVA: 0x00142234 File Offset: 0x00140434
	public string ContentString
	{
		get
		{
			return string.Empty;
		}
	}

	// Token: 0x06003237 RID: 12855 RVA: 0x0014223C File Offset: 0x0014043C
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.wantedPoster = Facepunch.Pool.Get<ProtoBuf.WantedPoster>();
		info.msg.wantedPoster.imageCrc = this.imageCrc;
		info.msg.wantedPoster.playerId = this.playerId;
		info.msg.wantedPoster.playerName = this.playerName;
	}

	// Token: 0x06003238 RID: 12856 RVA: 0x001422A4 File Offset: 0x001404A4
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.wantedPoster != null)
		{
			this.imageCrc = info.msg.wantedPoster.imageCrc;
			this.playerName = info.msg.wantedPoster.playerName;
			this.playerId = info.msg.wantedPoster.playerId;
		}
	}

	// Token: 0x06003239 RID: 12857 RVA: 0x00142308 File Offset: 0x00140508
	public bool CanUpdateSign(global::BasePlayer player)
	{
		return player.IsAdmin || player.IsDeveloper || (player.CanBuild() && (!base.IsLocked() || player.userID == base.OwnerID));
	}

	// Token: 0x17000397 RID: 919
	// (get) Token: 0x0600323A RID: 12858 RVA: 0x00142344 File Offset: 0x00140544
	public Vector2i TextureSize
	{
		get
		{
			return new Vector2i(1024, 1024);
		}
	}

	// Token: 0x17000398 RID: 920
	// (get) Token: 0x0600323B RID: 12859 RVA: 0x00142358 File Offset: 0x00140558
	public int TextureCount
	{
		get
		{
			return 1;
		}
	}

	// Token: 0x0600323C RID: 12860 RVA: 0x0014235C File Offset: 0x0014055C
	public uint[] GetTextureCRCs()
	{
		return new uint[]
		{
			this.imageCrc
		};
	}

	// Token: 0x17000399 RID: 921
	// (get) Token: 0x0600323D RID: 12861 RVA: 0x00142370 File Offset: 0x00140570
	public NetworkableId NetworkID
	{
		get
		{
			return this.net.ID;
		}
	}

	// Token: 0x1700039A RID: 922
	// (get) Token: 0x0600323E RID: 12862 RVA: 0x00142380 File Offset: 0x00140580
	public global::FileStorage.Type FileType
	{
		get
		{
			return global::FileStorage.Type.jpg;
		}
	}

	// Token: 0x04001D37 RID: 7479
	public uint imageCrc;

	// Token: 0x04001D38 RID: 7480
	public ulong playerId;

	// Token: 0x04001D39 RID: 7481
	public string playerName;

	// Token: 0x04001D3A RID: 7482
	public MeshRenderer PhotoImage;

	// Token: 0x04001D3B RID: 7483
	public RustText WantedName;

	// Token: 0x04001D3C RID: 7484
	public global::GameObjectRef AssignDialog;

	// Token: 0x04001D3D RID: 7485
	public const global::BaseEntity.Flags HasTarget = global::BaseEntity.Flags.Reserved1;

	// Token: 0x04001D3E RID: 7486
	public global::uiPlayerPreview.EffectMode EffectMode = global::uiPlayerPreview.EffectMode.Polaroid;
}
