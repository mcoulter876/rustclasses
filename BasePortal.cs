using System;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000136 RID: 310
public class BasePortal : global::BaseCombatEntity
{
	// Token: 0x06001823 RID: 6179 RVA: 0x00091120 File Offset: 0x0008F320
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("BasePortal.OnRpcMessage", 0))
		{
			if (rpc == 561762999U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_UsePortal ");
				}
				using (TimeWarning.New("RPC_UsePortal", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(561762999U, "RPC_UsePortal", this, player, 1UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(561762999U, "RPC_UsePortal", this, player, 3f))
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
							this.RPC_UsePortal(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_UsePortal", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001824 RID: 6180 RVA: 0x000912F0 File Offset: 0x0008F4F0
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.ioEntity = Facepunch.Pool.Get<ProtoBuf.IOEntity>();
		info.msg.ioEntity.genericEntRef1 = this.targetID;
	}

	// Token: 0x06001825 RID: 6181 RVA: 0x00091320 File Offset: 0x0008F520
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.ioEntity != null)
		{
			this.targetID = info.msg.ioEntity.genericEntRef1;
		}
	}

	// Token: 0x06001826 RID: 6182 RVA: 0x0009134C File Offset: 0x0008F54C
	public override void ServerInit()
	{
		base.ServerInit();
	}

	// Token: 0x06001827 RID: 6183 RVA: 0x00091354 File Offset: 0x0008F554
	public void LinkPortal()
	{
		if (this.targetPortal != null)
		{
			this.targetID = this.targetPortal.net.ID;
		}
		if (this.targetPortal == null && this.targetID.IsValid)
		{
			global::BaseNetworkable baseNetworkable = global::BaseNetworkable.serverEntities.Find(this.targetID);
			if (baseNetworkable != null)
			{
				this.targetPortal = baseNetworkable.GetComponent<global::BasePortal>();
			}
		}
	}

	// Token: 0x06001828 RID: 6184 RVA: 0x000913C8 File Offset: 0x0008F5C8
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		Debug.Log("Post server load");
		this.LinkPortal();
	}

	// Token: 0x06001829 RID: 6185 RVA: 0x000913E0 File Offset: 0x0008F5E0
	public void SetDestination(Vector3 destPos, Quaternion destRot)
	{
		this.destination_pos = destPos;
		this.destination_rot = destRot;
	}

	// Token: 0x0600182A RID: 6186 RVA: 0x000913F0 File Offset: 0x0008F5F0
	public Vector3 GetLocalEntryExitPosition()
	{
		return this.localEntryExitPos.transform.position;
	}

	// Token: 0x0600182B RID: 6187 RVA: 0x00091404 File Offset: 0x0008F604
	public Quaternion GetLocalEntryExitRotation()
	{
		return this.localEntryExitPos.transform.rotation;
	}

	// Token: 0x0600182C RID: 6188 RVA: 0x00091418 File Offset: 0x0008F618
	public global::BasePortal GetPortal()
	{
		this.LinkPortal();
		return this.targetPortal;
	}

	// Token: 0x0600182D RID: 6189 RVA: 0x00091428 File Offset: 0x0008F628
	public virtual void UsePortal(global::BasePlayer player)
	{
		if (Interface.CallHook("OnPortalUse", player, this) != null)
		{
			return;
		}
		this.LinkPortal();
		if (this.targetPortal != null)
		{
			player.PauseFlyHackDetection(1f);
			player.PauseSpeedHackDetection(1f);
			player.ApplyStallProtection(4f);
			Vector3 position = player.transform.position;
			Vector3 vector = this.targetPortal.GetLocalEntryExitPosition();
			Vector3 direction = base.transform.InverseTransformDirection(player.eyes.BodyForward());
			Vector3 arg;
			if (this.isMirrored)
			{
				Vector3 position2 = base.transform.InverseTransformPoint(player.transform.position);
				vector = this.targetPortal.relativeAnchor.transform.TransformPoint(position2);
				arg = this.targetPortal.relativeAnchor.transform.TransformDirection(direction);
			}
			else
			{
				arg = this.targetPortal.GetLocalEntryExitRotation() * Vector3.forward;
			}
			if (this.disappearEffect.isValid)
			{
				global::Effect.server.Run(this.disappearEffect.resourcePath, position, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
			}
			if (this.appearEffect.isValid)
			{
				global::Effect.server.Run(this.appearEffect.resourcePath, vector, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
			}
			player.ClientRPC(global::RpcTarget.Player("StartLoading_Quick", player), true);
			player.SetParent(null, true, false);
			player.Teleport(vector);
			player.ClientRPC(global::RpcTarget.Player("ForceViewAnglesTo", player), arg);
			if (this.transitionSoundEffect.isValid)
			{
				global::Effect.server.Run(this.transitionSoundEffect.resourcePath, this.targetPortal.relativeAnchor.transform.position, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
			}
			player.UpdateNetworkGroup();
			player.SetPlayerFlag(global::BasePlayer.PlayerFlags.ReceivingSnapshot, true);
			base.SendNetworkUpdateImmediate();
			Interface.CallHook("OnPortalUsed", player, this);
			return;
		}
		Debug.Log("No portal...");
	}

	// Token: 0x0600182E RID: 6190 RVA: 0x00091604 File Offset: 0x0008F804
	[global::BaseEntity.RPC_Server.CallsPerSecond(1UL)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void RPC_UsePortal(global::BaseEntity.RPCMessage msg)
	{
		if (!this.IsActive())
		{
			return;
		}
		global::BasePlayer player = msg.player;
		if (!player.CanInteract())
		{
			return;
		}
		this.UsePortal(player);
	}

	// Token: 0x0600182F RID: 6191 RVA: 0x00091634 File Offset: 0x0008F834
	public bool IsActive()
	{
		return true;
	}

	// Token: 0x04000988 RID: 2440
	public bool isUsablePortal = true;

	// Token: 0x04000989 RID: 2441
	private Vector3 destination_pos;

	// Token: 0x0400098A RID: 2442
	private Quaternion destination_rot;

	// Token: 0x0400098B RID: 2443
	public global::BasePortal targetPortal;

	// Token: 0x0400098C RID: 2444
	public NetworkableId targetID;

	// Token: 0x0400098D RID: 2445
	public Transform localEntryExitPos;

	// Token: 0x0400098E RID: 2446
	public Transform relativeAnchor;

	// Token: 0x0400098F RID: 2447
	public bool isMirrored = true;

	// Token: 0x04000990 RID: 2448
	public global::GameObjectRef appearEffect;

	// Token: 0x04000991 RID: 2449
	public global::GameObjectRef disappearEffect;

	// Token: 0x04000992 RID: 2450
	public global::GameObjectRef transitionSoundEffect;

	// Token: 0x04000993 RID: 2451
	public string useTagString = "";
}
