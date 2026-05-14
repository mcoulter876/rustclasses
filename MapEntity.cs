using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000236 RID: 566
public class MapEntity : global::HeldEntity
{
	// Token: 0x06002560 RID: 9568 RVA: 0x000E8BB8 File Offset: 0x000E6DB8
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("MapEntity.OnRpcMessage", 0))
		{
			if (rpc == 1443560440U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ImageUpdate ");
				}
				using (TimeWarning.New("ImageUpdate", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1443560440U, "ImageUpdate", this, player, 1UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(1443560440U, "ImageUpdate", this, player, false))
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
							this.ImageUpdate(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in ImageUpdate", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002561 RID: 9569 RVA: 0x000E8D84 File Offset: 0x000E6F84
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.mapEntity != null)
		{
			if (info.msg.mapEntity.fogImages.Count == this.fogImages.Length)
			{
				this.fogImages = info.msg.mapEntity.fogImages.ToArray();
			}
			if (info.msg.mapEntity.paintImages.Count == this.paintImages.Length)
			{
				this.paintImages = info.msg.mapEntity.paintImages.ToArray();
			}
		}
	}

	// Token: 0x06002562 RID: 9570 RVA: 0x000E8E1C File Offset: 0x000E701C
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.mapEntity = Facepunch.Pool.Get<ProtoBuf.MapEntity>();
		info.msg.mapEntity.fogImages = Facepunch.Pool.Get<List<uint>>();
		info.msg.mapEntity.fogImages.AddRange(this.fogImages);
		info.msg.mapEntity.paintImages = Facepunch.Pool.Get<List<uint>>();
		info.msg.mapEntity.paintImages.AddRange(this.paintImages);
	}

	// Token: 0x06002563 RID: 9571 RVA: 0x000E8EA0 File Offset: 0x000E70A0
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(1UL)]
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	public void ImageUpdate(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player == null)
		{
			return;
		}
		byte b = msg.read.UInt8();
		byte b2 = msg.read.UInt8();
		uint num = msg.read.UInt32();
		if (b == 0 && this.fogImages[(int)b2] == num)
		{
			return;
		}
		if (b == 1 && this.paintImages[(int)b2] == num)
		{
			return;
		}
		uint num2 = (uint)b * 1000U + (uint)b2;
		byte[] array = msg.read.BytesWithSize(10485760U, false);
		if (array == null)
		{
			return;
		}
		global::FileStorage.server.RemoveEntityNum(this.net.ID, num2);
		uint num3 = global::FileStorage.server.Store(array, global::FileStorage.Type.png, this.net.ID, num2);
		if (b == 0)
		{
			this.fogImages[(int)b2] = num3;
		}
		if (b == 1)
		{
			this.paintImages[(int)b2] = num3;
		}
		base.InvalidateNetworkCache();
		Interface.CallHook("OnMapImageUpdated");
	}

	// Token: 0x040013B1 RID: 5041
	[NonSerialized]
	public uint[] fogImages = new uint[1];

	// Token: 0x040013B2 RID: 5042
	[NonSerialized]
	public uint[] paintImages = new uint[144];
}
