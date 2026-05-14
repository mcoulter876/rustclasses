using System;
using ConVar;
using Network;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001C8 RID: 456
public class DeployedRecorder : global::StorageContainer, global::ICassettePlayer
{
	// Token: 0x06001F98 RID: 8088 RVA: 0x000C39D4 File Offset: 0x000C1BD4
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("DeployedRecorder.OnRpcMessage", 0))
		{
			if (rpc == 1785864031U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ServerTogglePlay ");
				}
				using (TimeWarning.New("ServerTogglePlay", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1785864031U, "ServerTogglePlay", this, player, 2UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1785864031U, "ServerTogglePlay", this, player, 3f))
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
							this.ServerTogglePlay(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in ServerTogglePlay", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x170001E7 RID: 487
	// (get) Token: 0x06001F99 RID: 8089 RVA: 0x000C3BA4 File Offset: 0x000C1DA4
	public global::BaseEntity ToBaseEntity
	{
		get
		{
			return this;
		}
	}

	// Token: 0x06001F9A RID: 8090 RVA: 0x000C3BA8 File Offset: 0x000C1DA8
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(2UL)]
	public void ServerTogglePlay(global::BaseEntity.RPCMessage msg)
	{
		bool play = msg.read.ReadByte() == 1;
		this.ServerTogglePlay(play);
	}

	// Token: 0x06001F9B RID: 8091 RVA: 0x000C3BCC File Offset: 0x000C1DCC
	private void ServerTogglePlay(bool play)
	{
		base.SetFlag(global::BaseEntity.Flags.On, play, false, true);
	}

	// Token: 0x06001F9C RID: 8092 RVA: 0x000C3BD8 File Offset: 0x000C1DD8
	public void OnCassetteInserted(global::Cassette c)
	{
		base.ClientRPC(global::RpcTarget.NetworkGroup("Client_OnCassetteInserted"), c.net.ID);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06001F9D RID: 8093 RVA: 0x000C3BFC File Offset: 0x000C1DFC
	public void OnCassetteRemoved(global::Cassette c)
	{
		base.ClientRPC(global::RpcTarget.NetworkGroup("Client_OnCassetteRemoved"));
		this.ServerTogglePlay(false);
	}

	// Token: 0x06001F9E RID: 8094 RVA: 0x000C3C18 File Offset: 0x000C1E18
	public override bool ItemFilter(global::Item item, int targetSlot)
	{
		global::ItemDefinition[] validCassettes = this.ValidCassettes;
		for (int i = 0; i < validCassettes.Length; i++)
		{
			if (validCassettes[i] == item.info)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001F9F RID: 8095 RVA: 0x000C3C50 File Offset: 0x000C1E50
	public override void OnCollision(Collision collision, global::BaseEntity hitEntity)
	{
		if (base.isServer)
		{
			this.DoCollisionStick(collision, hitEntity);
		}
	}

	// Token: 0x06001FA0 RID: 8096 RVA: 0x000C3C64 File Offset: 0x000C1E64
	private void DoCollisionStick(Collision collision, global::BaseEntity ent)
	{
		ContactPoint contact = collision.GetContact(0);
		this.DoStick(contact.point, contact.normal, ent, collision.collider);
	}

	// Token: 0x06001FA1 RID: 8097 RVA: 0x000C3C94 File Offset: 0x000C1E94
	public virtual void SetMotionEnabled(bool wantsMotion)
	{
		Rigidbody component = base.GetComponent<Rigidbody>();
		if (component)
		{
			if (this.initialCollisionDetectionMode == null)
			{
				this.initialCollisionDetectionMode = new CollisionDetectionMode?(component.collisionDetectionMode);
			}
			component.useGravity = wantsMotion;
			if (!wantsMotion)
			{
				component.collisionDetectionMode = CollisionDetectionMode.Discrete;
			}
			component.isKinematic = !wantsMotion;
			if (wantsMotion)
			{
				component.collisionDetectionMode = this.initialCollisionDetectionMode.Value;
			}
		}
	}

	// Token: 0x06001FA2 RID: 8098 RVA: 0x000C3D00 File Offset: 0x000C1F00
	public void DoStick(Vector3 position, Vector3 normal, global::BaseEntity ent, Collider hitCollider)
	{
		if (ent != null && ent is global::TimedExplosive)
		{
			if (!ent.HasParent())
			{
				return;
			}
			position = ent.transform.position;
			ent = ent.parentEntity.Get(true);
		}
		this.SetMotionEnabled(false);
		this.SetCollisionEnabled(false);
		if (ent != null && base.HasChild(ent))
		{
			return;
		}
		base.transform.position = position;
		base.transform.rotation = Quaternion.LookRotation(normal, base.transform.up);
		if (hitCollider != null && ent != null)
		{
			base.SetParent(ent, ent.FindBoneID(hitCollider.transform), true, false);
		}
		else
		{
			base.SetParent(ent, global::StringPool.closest, true, false);
		}
		base.ReceiveCollisionMessages(false);
	}

	// Token: 0x06001FA3 RID: 8099 RVA: 0x000C3DD0 File Offset: 0x000C1FD0
	private void UnStick()
	{
		if (!base.GetParentEntity())
		{
			return;
		}
		base.SetParent(null, true, true);
		this.SetMotionEnabled(true);
		this.SetCollisionEnabled(true);
		base.ReceiveCollisionMessages(true);
	}

	// Token: 0x06001FA4 RID: 8100 RVA: 0x000C3E00 File Offset: 0x000C2000
	internal override void OnParentRemoved()
	{
		this.UnStick();
	}

	// Token: 0x06001FA5 RID: 8101 RVA: 0x000C3E08 File Offset: 0x000C2008
	public virtual void SetCollisionEnabled(bool wantsCollision)
	{
		Collider component = base.GetComponent<Collider>();
		if (component && component.enabled != wantsCollision)
		{
			component.enabled = wantsCollision;
		}
	}

	// Token: 0x06001FA6 RID: 8102 RVA: 0x000C3E34 File Offset: 0x000C2034
	public override void ResetState()
	{
		base.ResetState();
		if (base.isServer)
		{
			this.initialCollisionDetectionMode = null;
		}
	}

	// Token: 0x04000F70 RID: 3952
	public AudioSource SoundSource;

	// Token: 0x04000F71 RID: 3953
	public global::ItemDefinition[] ValidCassettes;

	// Token: 0x04000F72 RID: 3954
	public global::SoundDefinition PlaySfx;

	// Token: 0x04000F73 RID: 3955
	public global::SoundDefinition StopSfx;

	// Token: 0x04000F74 RID: 3956
	public global::SwapKeycard TapeSwapper;

	// Token: 0x04000F75 RID: 3957
	private CollisionDetectionMode? initialCollisionDetectionMode;
}
