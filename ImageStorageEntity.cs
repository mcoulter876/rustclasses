using System;
using System.Collections.Generic;
using ConVar;
using Network;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000203 RID: 515
public class ImageStorageEntity : global::BaseEntity
{
	// Token: 0x06002334 RID: 9012 RVA: 0x000D9970 File Offset: 0x000D7B70
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("ImageStorageEntity.OnRpcMessage", 0))
		{
			if (rpc == 652912521U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ImageRequested ");
				}
				using (TimeWarning.New("ImageRequested", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(652912521U, "ImageRequested", this, player, 3UL))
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
							this.ImageRequested(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in ImageRequested", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000237 RID: 567
	// (get) Token: 0x06002335 RID: 9013 RVA: 0x000D9B20 File Offset: 0x000D7D20
	protected virtual global::FileStorage.Type StorageType
	{
		get
		{
			return global::FileStorage.Type.jpg;
		}
	}

	// Token: 0x17000238 RID: 568
	// (get) Token: 0x06002336 RID: 9014 RVA: 0x000D9B24 File Offset: 0x000D7D24
	protected virtual uint CrcToLoad
	{
		get
		{
			return 0U;
		}
	}

	// Token: 0x06002337 RID: 9015 RVA: 0x000D9B28 File Offset: 0x000D7D28
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	private void ImageRequested(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player == null)
		{
			return;
		}
		byte[] array = global::FileStorage.server.Get(this.CrcToLoad, this.StorageType, this.net.ID, 0U);
		if (array == null)
		{
			Debug.LogWarning("Image entity has no image!");
			return;
		}
		SendInfo sendInfo = new SendInfo(msg.connection)
		{
			method = SendMethod.Reliable,
			channel = 2
		};
		base.ClientRPC(global::RpcTarget.SendInfo("ReceiveImage", sendInfo), (uint)array.Length, array);
	}

	// Token: 0x040011F9 RID: 4601
	private List<global::ImageStorageEntity.ImageRequest> _requests;

	// Token: 0x02000204 RID: 516
	private struct ImageRequest
	{
		// Token: 0x040011FA RID: 4602
		public global::IImageReceiver Receiver;

		// Token: 0x040011FB RID: 4603
		public float Time;
	}
}
