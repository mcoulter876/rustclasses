using System;
using ConVar;
using Network;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000217 RID: 535
public class InstrumentTool : global::HeldEntity
{
	// Token: 0x060023CB RID: 9163 RVA: 0x000DE7D4 File Offset: 0x000DC9D4
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("InstrumentTool.OnRpcMessage", 0))
		{
			if (rpc == 1625188589U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_PlayNote ");
				}
				using (TimeWarning.New("Server_PlayNote", 0))
				{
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
							this.Server_PlayNote(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in Server_PlayNote", true);
					}
				}
				return true;
			}
			if (rpc == 705843933U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_StopNote ");
				}
				using (TimeWarning.New("Server_StopNote", 0))
				{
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
							this.Server_StopNote(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in Server_StopNote", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x1700024C RID: 588
	// (get) Token: 0x060023CC RID: 9164 RVA: 0x000DEA50 File Offset: 0x000DCC50
	public override Transform MuzzleTransform
	{
		get
		{
			return this.MuzzleT;
		}
	}

	// Token: 0x060023CD RID: 9165 RVA: 0x000DEA58 File Offset: 0x000DCC58
	[global::BaseEntity.RPC_Server]
	private void Server_PlayNote(global::BaseEntity.RPCMessage msg)
	{
		int arg = msg.read.Int32();
		int arg2 = msg.read.Int32();
		int arg3 = msg.read.Int32();
		float num = msg.read.Float();
		if (num.IsNaNOrInfinity())
		{
			return;
		}
		this.KeyController.ProcessServerPlayedNote(base.GetOwnerPlayer());
		base.ClientRPC(global::RpcTarget.NetworkGroup("Client_PlayNote"), arg, arg2, arg3, num);
	}

	// Token: 0x060023CE RID: 9166 RVA: 0x000DEAC4 File Offset: 0x000DCCC4
	[global::BaseEntity.RPC_Server]
	private void Server_StopNote(global::BaseEntity.RPCMessage msg)
	{
		int arg = msg.read.Int32();
		int arg2 = msg.read.Int32();
		int arg3 = msg.read.Int32();
		base.ClientRPC(global::RpcTarget.NetworkGroup("Client_StopNote"), arg, arg2, arg3);
	}

	// Token: 0x060023CF RID: 9167 RVA: 0x000DEB08 File Offset: 0x000DCD08
	public override void ServerUse(float damageModifier = 1f, float speedModifier = 1f, Matrix4x4? originOverride = null, bool useBulletThickness = true)
	{
		base.ServerUse(damageModifier, speedModifier, originOverride, useBulletThickness);
		if (base.IsInvoking(new Action(this.StopAfterTime)))
		{
			return;
		}
		this.lastPlayedTurretData = this.KeyController.Bindings.BaseBindings[UnityEngine.Random.Range(0, this.KeyController.Bindings.BaseBindings.Length)];
		base.ClientRPC(global::RpcTarget.NetworkGroup("Client_PlayNote"), (int)this.lastPlayedTurretData.Note, (int)this.lastPlayedTurretData.Type, this.lastPlayedTurretData.NoteOctave, 1f);
		base.Invoke(new Action(this.StopAfterTime), 0.2f);
	}

	// Token: 0x060023D0 RID: 9168 RVA: 0x000DEBB8 File Offset: 0x000DCDB8
	private void StopAfterTime()
	{
		base.ClientRPC(global::RpcTarget.NetworkGroup("Client_StopNote"), (int)this.lastPlayedTurretData.Note, (int)this.lastPlayedTurretData.Type, this.lastPlayedTurretData.NoteOctave);
	}

	// Token: 0x1700024D RID: 589
	// (get) Token: 0x060023D1 RID: 9169 RVA: 0x000DEBEC File Offset: 0x000DCDEC
	public override bool IsUsableByTurret
	{
		get
		{
			return this.UsableByAutoTurrets;
		}
	}

	// Token: 0x060023D2 RID: 9170 RVA: 0x000DEBF4 File Offset: 0x000DCDF4
	public override bool IsInstrument()
	{
		return true;
	}

	// Token: 0x04001275 RID: 4725
	public global::InstrumentKeyController KeyController;

	// Token: 0x04001276 RID: 4726
	public global::SoundDefinition DeploySound;

	// Token: 0x04001277 RID: 4727
	public Vector2 PitchClamp = new Vector2(-90f, 90f);

	// Token: 0x04001278 RID: 4728
	public bool UseAnimationSlotEvents;

	// Token: 0x04001279 RID: 4729
	public Transform MuzzleT;

	// Token: 0x0400127A RID: 4730
	public bool UsableByAutoTurrets;

	// Token: 0x0400127B RID: 4731
	private global::NoteBindingCollection.NoteData lastPlayedTurretData;
}
