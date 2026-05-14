using System;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.UI;

// Token: 0x020001E0 RID: 480
public class ExcavatorSignalComputer : global::BaseCombatEntity
{
	// Token: 0x0600210F RID: 8463 RVA: 0x000CD234 File Offset: 0x000CB434
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("ExcavatorSignalComputer.OnRpcMessage", 0))
		{
			if (rpc == 1824723998U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RequestSupplies ");
				}
				using (TimeWarning.New("RequestSupplies", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1824723998U, "RequestSupplies", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1824723998U, "RequestSupplies", this, player, 3f))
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
							this.RequestSupplies(rpc2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RequestSupplies", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002110 RID: 8464 RVA: 0x000CD404 File Offset: 0x000CB604
	public bool HasSuppliesRemaining()
	{
		return this.maxNumSuppliesCalled == -1 || this.numSuppliesCalled < this.maxNumSuppliesCalled;
	}

	// Token: 0x06002111 RID: 8465 RVA: 0x000CD420 File Offset: 0x000CB620
	public float GetChargeNeededForSupplies()
	{
		if (this.requiresPowerToCharge)
		{
			return global::ExcavatorSignalComputer.chargeNeededForSupplies;
		}
		return global::ExcavatorSignalComputer.automaticChargeNeededForSupplies;
	}

	// Token: 0x06002112 RID: 8466 RVA: 0x000CD438 File Offset: 0x000CB638
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.ioEntity = Facepunch.Pool.Get<ProtoBuf.IOEntity>();
		info.msg.ioEntity.genericFloat1 = this.chargePower;
		info.msg.ioEntity.genericFloat2 = this.GetChargeNeededForSupplies();
		info.msg.ioEntity.genericInt1 = this.numSuppliesCalled;
	}

	// Token: 0x06002113 RID: 8467 RVA: 0x000CD4A0 File Offset: 0x000CB6A0
	public override void ServerInit()
	{
		base.ServerInit();
		this.lastChargeTime = UnityEngine.Time.time;
		base.InvokeRepeating(new Action(this.ChargeThink), 0f, 1f);
		if (!this.requiresPowerToCharge)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved8, true, false, true);
			this.chargePower = UnityEngine.Random.Range(this.startChargeMin, this.startChargeMax) * this.GetChargeNeededForSupplies();
		}
	}

	// Token: 0x06002114 RID: 8468 RVA: 0x000CD510 File Offset: 0x000CB710
	public override void PostServerLoad()
	{
		if (this.requiresPowerToCharge)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved8, false, false, true);
		}
		else
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved8, true, false, true);
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved7, false, false, true);
	}

	// Token: 0x06002115 RID: 8469 RVA: 0x000CD548 File Offset: 0x000CB748
	public virtual void ChargeThink()
	{
		float num = this.chargePower;
		float num2 = UnityEngine.Time.time - this.lastChargeTime;
		this.lastChargeTime = UnityEngine.Time.time;
		if (this.IsPowered() && this.HasSuppliesRemaining())
		{
			this.chargePower += num2;
		}
		this.chargePower = Mathf.Clamp(this.chargePower, 0f, this.GetChargeNeededForSupplies());
		base.SetFlag(global::BaseEntity.Flags.Reserved7, this.chargePower >= this.GetChargeNeededForSupplies(), false, true);
		if (num != this.chargePower)
		{
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x06002116 RID: 8470 RVA: 0x000CD5DC File Offset: 0x000CB7DC
	public override void OnEntityMessage(global::BaseEntity from, string msg)
	{
		base.OnEntityMessage(from, msg);
		if (msg == "DieselEngineOn")
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved8, true, false, true);
			return;
		}
		if (msg == "DieselEngineOff")
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved8, false, false, true);
		}
	}

	// Token: 0x06002117 RID: 8471 RVA: 0x000CD628 File Offset: 0x000CB828
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void RequestSupplies(global::BaseEntity.RPCMessage rpc)
	{
		if (base.HasFlag(global::BaseEntity.Flags.Reserved7) && this.IsPowered() && this.chargePower >= this.GetChargeNeededForSupplies() && this.HasSuppliesRemaining())
		{
			if (Interface.CallHook("OnExcavatorSuppliesRequest", this, rpc.player) != null)
			{
				return;
			}
			global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.supplyPlanePrefab.resourcePath, default(Vector3), default(Quaternion), true);
			if (baseEntity)
			{
				Vector3 position = this.dropPoints[UnityEngine.Random.Range(0, this.dropPoints.Length)].position;
				Vector3 b = new Vector3(UnityEngine.Random.Range(-3f, 3f), 0f, UnityEngine.Random.Range(-3f, 3f));
				baseEntity.SendMessage("InitDropPosition", position + b, SendMessageOptions.DontRequireReceiver);
				baseEntity.Spawn();
			}
			Interface.CallHook("OnExcavatorSuppliesRequested", this, rpc.player, baseEntity);
			this.chargePower -= this.GetChargeNeededForSupplies();
			base.SetFlag(global::BaseEntity.Flags.Reserved7, false, false, true);
			base.SetFlag(global::BaseEntity.Flags.Reserved9, true, false, true);
			base.Invoke(new Action(this.StopTransmitting), 5f);
			this.numSuppliesCalled++;
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x06002118 RID: 8472 RVA: 0x000CD784 File Offset: 0x000CB984
	public void StopTransmitting()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved9, false, false, true);
	}

	// Token: 0x06002119 RID: 8473 RVA: 0x000CD794 File Offset: 0x000CB994
	public virtual bool IsPowered()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved8);
	}

	// Token: 0x0600211A RID: 8474 RVA: 0x000CD7A4 File Offset: 0x000CB9A4
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.ioEntity != null)
		{
			this.chargePower = info.msg.ioEntity.genericFloat1;
			this.numSuppliesCalled = info.msg.ioEntity.genericInt1;
		}
	}

	// Token: 0x04001089 RID: 4233
	public float chargePower;

	// Token: 0x0400108A RID: 4234
	public const global::BaseEntity.Flags Flag_Ready = global::BaseEntity.Flags.Reserved7;

	// Token: 0x0400108B RID: 4235
	public const global::BaseEntity.Flags Flag_HasPower = global::BaseEntity.Flags.Reserved8;

	// Token: 0x0400108C RID: 4236
	public const global::BaseEntity.Flags Flag_Transmitting = global::BaseEntity.Flags.Reserved9;

	// Token: 0x0400108D RID: 4237
	public global::GameObjectRef supplyPlanePrefab;

	// Token: 0x0400108E RID: 4238
	public Transform[] dropPoints;

	// Token: 0x0400108F RID: 4239
	public Text statusText;

	// Token: 0x04001090 RID: 4240
	public Text timerText;

	// Token: 0x04001091 RID: 4241
	[Tooltip("If true, will auto charge without any power")]
	public bool requiresPowerToCharge = true;

	// Token: 0x04001092 RID: 4242
	[Tooltip("How much we start with min note:only if no power required")]
	public float startChargeMin;

	// Token: 0x04001093 RID: 4243
	[Tooltip("How much we start with max note:only if no power required")]
	public float startChargeMax;

	// Token: 0x04001094 RID: 4244
	private int numSuppliesCalled;

	// Token: 0x04001095 RID: 4245
	public int maxNumSuppliesCalled = -1;

	// Token: 0x04001096 RID: 4246
	public static readonly Translate.Phrase readyphrase = new Translate.Phrase("excavator.signal.ready", "READY");

	// Token: 0x04001097 RID: 4247
	public static readonly Translate.Phrase chargephrase = new Translate.Phrase("excavator.signal.charging", "COMSYS CHARGING");

	// Token: 0x04001098 RID: 4248
	public static readonly Translate.Phrase emptyphrase = new Translate.Phrase("excavator.signal.empty", "OFFLINE");

	// Token: 0x04001099 RID: 4249
	public static readonly Translate.Phrase transmitphrase = new Translate.Phrase("excavator.signal.transmit", "TRANSMITTING");

	// Token: 0x0400109A RID: 4250
	public static readonly Translate.Phrase inboundphrase = new Translate.Phrase("excavator.signal.inbound", "CARGO INBOUND");

	// Token: 0x0400109B RID: 4251
	[ServerVar]
	public static float chargeNeededForSupplies = 600f;

	// Token: 0x0400109C RID: 4252
	[ServerVar]
	public static float automaticChargeNeededForSupplies = 600f;

	// Token: 0x0400109D RID: 4253
	private float lastChargeTime;
}
