using System;
using ConVar;
using Facepunch.Rust;
using Network;
using Oxide.Core;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000175 RID: 373
public class CardReader : global::IOEntity
{
	// Token: 0x06001C62 RID: 7266 RVA: 0x000ABF90 File Offset: 0x000AA190
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("CardReader.OnRpcMessage", 0))
		{
			if (rpc == 979061374U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ServerCardSwiped ");
				}
				using (TimeWarning.New("ServerCardSwiped", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(979061374U, "ServerCardSwiped", this, player, 3f))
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
							this.ServerCardSwiped(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in ServerCardSwiped", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001C63 RID: 7267 RVA: 0x000AC144 File Offset: 0x000AA344
	public override void ResetIOState()
	{
		base.ResetIOState();
		base.CancelInvoke(new Action(this.GrantCard));
		base.CancelInvoke(new Action(this.CancelAccess));
		this.CancelAccess();
	}

	// Token: 0x06001C64 RID: 7268 RVA: 0x000AC178 File Offset: 0x000AA378
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		if (!base.IsOn())
		{
			return 0;
		}
		return base.GetPassthroughAmount(outputSlot);
	}

	// Token: 0x06001C65 RID: 7269 RVA: 0x000AC18C File Offset: 0x000AA38C
	public override void IOStateChanged(int inputAmount, int inputSlot)
	{
		base.IOStateChanged(inputAmount, inputSlot);
	}

	// Token: 0x06001C66 RID: 7270 RVA: 0x000AC198 File Offset: 0x000AA398
	public void CancelAccess()
	{
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
		this.MarkDirty();
	}

	// Token: 0x06001C67 RID: 7271 RVA: 0x000AC1AC File Offset: 0x000AA3AC
	public void FailCard()
	{
		global::Effect.server.Run(this.accessDeniedEffect.resourcePath, this.audioPosition.position, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
	}

	// Token: 0x06001C68 RID: 7272 RVA: 0x000AC1D4 File Offset: 0x000AA3D4
	public override void ServerInit()
	{
		base.ServerInit();
		base.SetFlag(this.AccessLevel1, this.accessLevel == 1, false, true);
		base.SetFlag(this.AccessLevel2, this.accessLevel == 2, false, true);
		base.SetFlag(this.AccessLevel3, this.accessLevel == 3, false, true);
	}

	// Token: 0x06001C69 RID: 7273 RVA: 0x000AC22C File Offset: 0x000AA42C
	public void GrantCard()
	{
		base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
		this.MarkDirty();
		global::Effect.server.Run(this.accessGrantedEffect.resourcePath, this.audioPosition.position, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
	}

	// Token: 0x06001C6A RID: 7274 RVA: 0x000AC264 File Offset: 0x000AA464
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void ServerCardSwiped(global::BaseEntity.RPCMessage msg)
	{
		if (!this.IsPowered())
		{
			return;
		}
		if (Vector3Ex.Distance2D(msg.player.transform.position, base.transform.position) > 1f)
		{
			return;
		}
		if (base.IsInvoking(new Action(this.GrantCard)) || base.IsInvoking(new Action(this.FailCard)))
		{
			return;
		}
		if (base.HasFlag(global::BaseEntity.Flags.On))
		{
			return;
		}
		NetworkableId uid = msg.read.EntityID();
		global::Keycard keycard = global::BaseNetworkable.serverEntities.Find(uid) as global::Keycard;
		global::Effect.server.Run(this.swipeEffect.resourcePath, this.audioPosition.position, Vector3.up, msg.player.net.connection, false, null, 0, global::Effect.Type.Generic);
		if (keycard == null)
		{
			return;
		}
		if (Interface.CallHook("OnCardSwipe", this, keycard, msg.player) != null)
		{
			return;
		}
		global::Item item = keycard.GetItem();
		if (item == null)
		{
			return;
		}
		if (item.parent.playerOwner != msg.player)
		{
			return;
		}
		if (keycard.accessLevel == this.accessLevel && item.conditionNormalized > 0f)
		{
			Facepunch.Rust.Analytics.Azure.OnKeycardSwiped(msg.player, this);
			base.Invoke(new Action(this.GrantCard), 0.5f);
			item.LoseCondition(1f);
			return;
		}
		base.Invoke(new Action(this.FailCard), 0.5f);
	}

	// Token: 0x06001C6B RID: 7275 RVA: 0x000AC3CC File Offset: 0x000AA5CC
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.ioEntity.genericInt1 = this.accessLevel;
		info.msg.ioEntity.genericFloat1 = this.accessDuration;
	}

	// Token: 0x06001C6C RID: 7276 RVA: 0x000AC404 File Offset: 0x000AA604
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.ioEntity != null)
		{
			this.accessLevel = info.msg.ioEntity.genericInt1;
			this.accessDuration = info.msg.ioEntity.genericFloat1;
		}
	}

	// Token: 0x04000CE0 RID: 3296
	public float accessDuration = 10f;

	// Token: 0x04000CE1 RID: 3297
	public int accessLevel;

	// Token: 0x04000CE2 RID: 3298
	public global::GameObjectRef accessGrantedEffect;

	// Token: 0x04000CE3 RID: 3299
	public global::GameObjectRef accessDeniedEffect;

	// Token: 0x04000CE4 RID: 3300
	public global::GameObjectRef swipeEffect;

	// Token: 0x04000CE5 RID: 3301
	public Transform audioPosition;

	// Token: 0x04000CE6 RID: 3302
	public global::BaseEntity.Flags AccessLevel1 = global::BaseEntity.Flags.Reserved1;

	// Token: 0x04000CE7 RID: 3303
	public global::BaseEntity.Flags AccessLevel2 = global::BaseEntity.Flags.Reserved2;

	// Token: 0x04000CE8 RID: 3304
	public global::BaseEntity.Flags AccessLevel3 = global::BaseEntity.Flags.Reserved3;
}
