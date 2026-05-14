using System;
using ConVar;
using Network;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200005C RID: 92
public class StrobeLight : global::IOEntity
{
	// Token: 0x0600019B RID: 411 RVA: 0x00009BEC File Offset: 0x00007DEC
	public float GetFrequency()
	{
		if (base.HasFlag(global::BaseEntity.Flags.Reserved6))
		{
			return this.speedSlow;
		}
		if (base.HasFlag(global::BaseEntity.Flags.Reserved7))
		{
			return this.speedMed;
		}
		if (base.HasFlag(global::BaseEntity.Flags.Reserved8))
		{
			return this.speedFast;
		}
		return this.speedSlow;
	}

	// Token: 0x0600019C RID: 412 RVA: 0x00009C3C File Offset: 0x00007E3C
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void SetStrobe(global::BaseEntity.RPCMessage msg)
	{
		bool strobe = msg.read.Bit();
		this.SetStrobe(strobe);
	}

	// Token: 0x0600019D RID: 413 RVA: 0x00009C5C File Offset: 0x00007E5C
	private void SetStrobe(bool wantsOn)
	{
		this.ServerEnableStrobing(wantsOn);
		if (wantsOn)
		{
			this.UpdateSpeedFlags();
		}
	}

	// Token: 0x0600019E RID: 414 RVA: 0x00009C70 File Offset: 0x00007E70
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void SetStrobeSpeed(global::BaseEntity.RPCMessage msg)
	{
		int num = msg.read.Int32();
		this.currentSpeed = num;
		this.UpdateSpeedFlags();
	}

	// Token: 0x0600019F RID: 415 RVA: 0x00009C98 File Offset: 0x00007E98
	public void UpdateSpeedFlags()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved6, this.currentSpeed == 1, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved7, this.currentSpeed == 2, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved8, this.currentSpeed == 3, false, true);
	}

	// Token: 0x060001A0 RID: 416 RVA: 0x00009CE8 File Offset: 0x00007EE8
	public void ServerEnableStrobing(bool wantsOn)
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved6, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved7, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved8, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.On, wantsOn, false, true);
		base.SendNetworkUpdateImmediate();
		this.UpdateSpeedFlags();
		if (wantsOn)
		{
			base.InvokeRandomized(new Action(this.SelfDamage), 0f, 10f, 0.1f);
			return;
		}
		base.CancelInvoke(new Action(this.SelfDamage));
	}

	// Token: 0x060001A1 RID: 417 RVA: 0x00009D6C File Offset: 0x00007F6C
	public void SelfDamage()
	{
		float num = this.burnRate / this.lifeTimeSeconds;
		base.Hurt(num * this.MaxHealth(), Rust.DamageType.Decay, this, false);
	}

	// Token: 0x060001A2 RID: 418 RVA: 0x00009D9C File Offset: 0x00007F9C
	public override void UpdateHasPower(int inputAmount, int inputSlot)
	{
		base.UpdateHasPower(inputAmount, inputSlot);
		bool strobe = false;
		if (inputSlot == 0)
		{
			strobe = (inputAmount > 0);
		}
		else if (inputSlot == 1)
		{
			if (inputAmount == 0)
			{
				return;
			}
			strobe = true;
		}
		else if (inputSlot == 2)
		{
			if (inputAmount == 0)
			{
				return;
			}
			strobe = false;
		}
		this.SetStrobe(strobe);
	}

	// Token: 0x060001A3 RID: 419 RVA: 0x00009DDC File Offset: 0x00007FDC
	public override int ConsumptionAmount()
	{
		return 0;
	}

	// Token: 0x060001A4 RID: 420 RVA: 0x00009DE0 File Offset: 0x00007FE0
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("StrobeLight.OnRpcMessage", 0))
		{
			if (rpc == 1433326740U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SetStrobe ");
				}
				using (TimeWarning.New("SetStrobe", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1433326740U, "SetStrobe", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage strobe = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SetStrobe(strobe);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in SetStrobe", true);
					}
				}
				return true;
			}
			if (rpc == 1814332702U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SetStrobeSpeed ");
				}
				using (TimeWarning.New("SetStrobeSpeed", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1814332702U, "SetStrobeSpeed", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage strobeSpeed = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SetStrobeSpeed(strobeSpeed);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in SetStrobeSpeed", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x0400018E RID: 398
	public float frequency;

	// Token: 0x0400018F RID: 399
	public MeshRenderer lightMesh;

	// Token: 0x04000190 RID: 400
	public Light strobeLight;

	// Token: 0x04000191 RID: 401
	private float speedSlow = 10f;

	// Token: 0x04000192 RID: 402
	private float speedMed = 20f;

	// Token: 0x04000193 RID: 403
	private float speedFast = 40f;

	// Token: 0x04000194 RID: 404
	public float burnRate = 10f;

	// Token: 0x04000195 RID: 405
	public float lifeTimeSeconds = 21600f;

	// Token: 0x04000196 RID: 406
	public const global::BaseEntity.Flags Flag_Slow = global::BaseEntity.Flags.Reserved6;

	// Token: 0x04000197 RID: 407
	public const global::BaseEntity.Flags Flag_Med = global::BaseEntity.Flags.Reserved7;

	// Token: 0x04000198 RID: 408
	public const global::BaseEntity.Flags Flag_Fast = global::BaseEntity.Flags.Reserved8;

	// Token: 0x04000199 RID: 409
	private int currentSpeed = 1;
}
