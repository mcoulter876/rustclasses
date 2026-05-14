using System;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002BE RID: 702
public class SpinnerWheel : global::Signage
{
	// Token: 0x06002DFB RID: 11771 RVA: 0x001238E8 File Offset: 0x00121AE8
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("SpinnerWheel.OnRpcMessage", 0))
		{
			if (rpc == 3019675107U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_AnyoneSpin ");
				}
				using (TimeWarning.New("RPC_AnyoneSpin", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(3019675107U, "RPC_AnyoneSpin", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_AnyoneSpin(rpc2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_AnyoneSpin", true);
					}
				}
				return true;
			}
			if (rpc == 1455840454U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_Spin ");
				}
				using (TimeWarning.New("RPC_Spin", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(1455840454U, "RPC_Spin", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc3 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_Spin(rpc3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in RPC_Spin", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002DFC RID: 11772 RVA: 0x00123C04 File Offset: 0x00121E04
	public virtual bool AllowPlayerSpins()
	{
		return true;
	}

	// Token: 0x06002DFD RID: 11773 RVA: 0x00123C08 File Offset: 0x00121E08
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.spinnerWheel = Facepunch.Pool.Get<ProtoBuf.SpinnerWheel>();
		info.msg.spinnerWheel.spin = this.wheel.localRotation.eulerAngles;
	}

	// Token: 0x06002DFE RID: 11774 RVA: 0x00123C50 File Offset: 0x00121E50
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.spinnerWheel != null)
		{
			Quaternion localRotation = Quaternion.Euler(info.msg.spinnerWheel.spin);
			if (base.isServer && info.fromDisk)
			{
				localRotation = Quaternion.identity;
			}
			if (base.isServer)
			{
				this.wheel.transform.localRotation = localRotation;
			}
		}
	}

	// Token: 0x06002DFF RID: 11775 RVA: 0x00123CB8 File Offset: 0x00121EB8
	public virtual float GetMaxSpinSpeed()
	{
		return 720f;
	}

	// Token: 0x06002E00 RID: 11776 RVA: 0x00123CC0 File Offset: 0x00121EC0
	public virtual void Update_Server()
	{
		if (this.velocity > 0f)
		{
			float num = Mathf.Clamp(this.GetMaxSpinSpeed() * this.velocity, 0f, this.GetMaxSpinSpeed());
			this.velocity -= UnityEngine.Time.deltaTime * Mathf.Clamp(this.velocity / 2f, 0.1f, 1f);
			if (this.velocity < 0f)
			{
				this.velocity = 0f;
				this.ToggleChildEntityColliders(true);
			}
			this.wheel.Rotate(Vector3.up, num * UnityEngine.Time.deltaTime, Space.Self);
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x06002E01 RID: 11777 RVA: 0x00123D68 File Offset: 0x00121F68
	public void Update_Client()
	{
	}

	// Token: 0x06002E02 RID: 11778 RVA: 0x00123D6C File Offset: 0x00121F6C
	public void Update()
	{
		if (base.isClient)
		{
			this.Update_Client();
		}
		if (base.isServer)
		{
			this.Update_Server();
		}
	}

	// Token: 0x06002E03 RID: 11779 RVA: 0x00123D8C File Offset: 0x00121F8C
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	private void RPC_Spin(global::BaseEntity.RPCMessage rpc)
	{
		if (!rpc.player.CanInteract())
		{
			return;
		}
		if (!this.AllowPlayerSpins())
		{
			return;
		}
		if (this.AnyoneSpin() || rpc.player.CanBuild())
		{
			if (Interface.CallHook("OnSpinWheel", rpc.player, this) != null)
			{
				return;
			}
			if (this.velocity > 15f)
			{
				return;
			}
			this.velocity += UnityEngine.Random.Range(4f, 7f);
			this.ToggleChildEntityColliders(false);
		}
	}

	// Token: 0x06002E04 RID: 11780 RVA: 0x00123E0C File Offset: 0x0012200C
	private void ToggleChildEntityColliders(bool state)
	{
		foreach (global::BaseEntity baseEntity in this.children)
		{
			global::DroppedItem droppedItem = baseEntity as global::DroppedItem;
			if (droppedItem != null && droppedItem.childCollider != null)
			{
				droppedItem.childCollider.enabled = state;
			}
		}
	}

	// Token: 0x06002E05 RID: 11781 RVA: 0x00123E7C File Offset: 0x0012207C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	private void RPC_AnyoneSpin(global::BaseEntity.RPCMessage rpc)
	{
		if (!rpc.player.CanInteract())
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved3, rpc.read.Bit(), false, true);
	}

	// Token: 0x06002E06 RID: 11782 RVA: 0x00123EA4 File Offset: 0x001220A4
	public bool AnyoneSpin()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved3);
	}

	// Token: 0x040019C1 RID: 6593
	public Transform wheel;

	// Token: 0x040019C2 RID: 6594
	public float velocity;

	// Token: 0x040019C3 RID: 6595
	public Quaternion targetRotation = Quaternion.identity;

	// Token: 0x040019C4 RID: 6596
	[Header("Sound")]
	public global::SoundDefinition spinLoopSoundDef;

	// Token: 0x040019C5 RID: 6597
	public global::SoundDefinition spinStartSoundDef;

	// Token: 0x040019C6 RID: 6598
	public global::SoundDefinition spinAccentSoundDef;

	// Token: 0x040019C7 RID: 6599
	public global::SoundDefinition spinStopSoundDef;

	// Token: 0x040019C8 RID: 6600
	public float minTimeBetweenSpinAccentSounds = 0.3f;

	// Token: 0x040019C9 RID: 6601
	public float spinAccentAngleDelta = 180f;

	// Token: 0x040019CA RID: 6602
	private global::Sound spinSound;

	// Token: 0x040019CB RID: 6603
	private global::SoundModulation.Modulator spinSoundGain;
}
