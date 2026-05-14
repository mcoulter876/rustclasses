using System;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001D7 RID: 471
public class DudTimedExplosive : global::TimedExplosive, global::IIgniteable, global::ISplashable
{
	// Token: 0x060020A9 RID: 8361 RVA: 0x000CA620 File Offset: 0x000C8820
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("DudTimedExplosive.OnRpcMessage", 0))
		{
			if (rpc == 2436818324U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_Pickup ");
				}
				using (TimeWarning.New("RPC_Pickup", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2436818324U, "RPC_Pickup", this, player, 3f, false))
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
							this.RPC_Pickup(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_Pickup", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x060020AA RID: 8362 RVA: 0x000CA7D4 File Offset: 0x000C89D4
	private bool IsWickBurning()
	{
		return base.HasFlag(global::BaseEntity.Flags.On);
	}

	// Token: 0x170001FE RID: 510
	// (get) Token: 0x060020AB RID: 8363 RVA: 0x000CA7E0 File Offset: 0x000C89E0
	protected override bool AlwaysRunWaterCheck
	{
		get
		{
			return this.becomeDudInWater;
		}
	}

	// Token: 0x060020AC RID: 8364 RVA: 0x000CA7E8 File Offset: 0x000C89E8
	public override void WaterCheck()
	{
		if (!this.becomeDudInWater || this.WaterFactor() < 0.5f)
		{
			base.WaterCheck();
			return;
		}
		if (this.creatorEntity != null && this.creatorEntity.IsNpc)
		{
			base.Explode();
			return;
		}
		this.BecomeDud();
		if (base.IsInvoking(new Action(this.WaterCheck)))
		{
			base.CancelInvoke(new Action(this.WaterCheck));
		}
		if (base.IsInvoking(new Action(this.Explode)))
		{
			base.CancelInvoke(new Action(this.Explode));
		}
	}

	// Token: 0x060020AD RID: 8365 RVA: 0x000CA88C File Offset: 0x000C8A8C
	public override float GetRandomTimerTime()
	{
		float randomTimerTime = base.GetRandomTimerTime();
		float num = 1f;
		if (UnityEngine.Random.Range(0f, 1f) <= 0.15f)
		{
			num = 0.334f;
		}
		else if (UnityEngine.Random.Range(0f, 1f) <= 0.15f)
		{
			num = 3f;
		}
		return randomTimerTime * num;
	}

	// Token: 0x060020AE RID: 8366 RVA: 0x000CA8E4 File Offset: 0x000C8AE4
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	public void RPC_Pickup(global::BaseEntity.RPCMessage msg)
	{
		if (this.IsWickBurning())
		{
			return;
		}
		global::BasePlayer player = msg.player;
		if (UnityEngine.Random.Range(0f, 1f) >= 0.5f && base.HasParent())
		{
			this.SetFuse(UnityEngine.Random.Range(2.5f, 3f));
			return;
		}
		global::Item item = global::ItemManager.Create(this.itemToGive, 1, this.skinID, true);
		if (this.ItemOwnership.IsValid())
		{
			item.SetItemOwnership(this.ItemOwnership);
		}
		player.GiveItem(item, global::BaseEntity.GiveItemReason.Generic, global::GiveItemOptions.None);
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x060020AF RID: 8367 RVA: 0x000CA974 File Offset: 0x000C8B74
	public override void SetFuse(float fuseLength)
	{
		base.SetFuse(fuseLength);
		this.explodeTime = UnityEngine.Time.realtimeSinceStartup + fuseLength;
		base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		base.CancelInvoke(new Action(base.KillMessage));
	}

	// Token: 0x060020B0 RID: 8368 RVA: 0x000CA9B0 File Offset: 0x000C8BB0
	public override void Explode()
	{
		if (this.creatorEntity != null && this.creatorEntity.IsNpc)
		{
			base.Explode();
			return;
		}
		if (UnityEngine.Random.Range(0f, 1f) < this.dudChance && Interface.CallHook("OnExplosiveDud", this) == null)
		{
			this.BecomeDud();
			return;
		}
		base.Explode();
	}

	// Token: 0x060020B1 RID: 8369 RVA: 0x000CAA10 File Offset: 0x000C8C10
	public override bool CanStickTo(global::BaseEntity entity)
	{
		return base.CanStickTo(entity) && this.IsWickBurning();
	}

	// Token: 0x060020B2 RID: 8370 RVA: 0x000CAA24 File Offset: 0x000C8C24
	public virtual void BecomeDud()
	{
		bool flag = false;
		global::EntityRef parentEntity = this.parentEntity;
		while (parentEntity.IsValid(base.isServer) && !flag)
		{
			global::BaseEntity baseEntity = parentEntity.Get(base.isServer);
			if (baseEntity.syncPosition)
			{
				flag = true;
			}
			parentEntity = baseEntity.parentEntity;
		}
		if (flag)
		{
			base.SetParent(null, true, false);
		}
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
		if (flag)
		{
			this.SetMotionEnabled(true);
		}
		if (this.fizzleEffect.isValid)
		{
			global::Effect.server.Run(this.fizzleEffect.resourcePath, this, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
		}
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		base.CancelInvoke(new Action(base.KillMessage));
		base.Invoke(new Action(base.KillMessage), 1200f);
	}

	// Token: 0x060020B3 RID: 8371 RVA: 0x000CAAEC File Offset: 0x000C8CEC
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.dudExplosive = Facepunch.Pool.Get<DudExplosive>();
		info.msg.dudExplosive.fuseTimeLeft = this.explodeTime - UnityEngine.Time.realtimeSinceStartup;
	}

	// Token: 0x060020B4 RID: 8372 RVA: 0x000CAB24 File Offset: 0x000C8D24
	public void Ignite(Vector3 fromPos)
	{
		this.SetFuse(this.GetRandomTimerTime());
		base.ReceiveCollisionMessages(true);
		if (this.waterCausesExplosion)
		{
			base.InvokeRepeating(new Action(this.WaterCheck), 0f, 0.5f);
		}
	}

	// Token: 0x060020B5 RID: 8373 RVA: 0x000CAB60 File Offset: 0x000C8D60
	public bool CanIgnite()
	{
		return !base.HasFlag(global::BaseEntity.Flags.On);
	}

	// Token: 0x060020B6 RID: 8374 RVA: 0x000CAB6C File Offset: 0x000C8D6C
	public bool WantsSplash(global::ItemDefinition splashType, int amount)
	{
		return !base.IsDestroyed && base.HasFlag(global::BaseEntity.Flags.On);
	}

	// Token: 0x060020B7 RID: 8375 RVA: 0x000CAB80 File Offset: 0x000C8D80
	public int DoSplash(global::ItemDefinition splashType, int amount)
	{
		this.BecomeDud();
		if (base.IsInvoking(new Action(this.Explode)))
		{
			base.CancelInvoke(new Action(this.Explode));
		}
		return 1;
	}

	// Token: 0x060020B8 RID: 8376 RVA: 0x000CABB4 File Offset: 0x000C8DB4
	protected override bool ShouldBypassClippingWallCheck()
	{
		return !this.IsWickBurning();
	}

	// Token: 0x060020B9 RID: 8377 RVA: 0x000CABC4 File Offset: 0x000C8DC4
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.dudExplosive != null)
		{
			this.explodeTime = UnityEngine.Time.realtimeSinceStartup + info.msg.dudExplosive.fuseTimeLeft;
		}
	}

	// Token: 0x04001046 RID: 4166
	public global::GameObjectRef fizzleEffect;

	// Token: 0x04001047 RID: 4167
	public GameObject wickSpark;

	// Token: 0x04001048 RID: 4168
	public AudioSource wickSound;

	// Token: 0x04001049 RID: 4169
	public float dudChance = 0.4f;

	// Token: 0x0400104A RID: 4170
	[global::ItemSelector]
	public global::ItemDefinition itemToGive;

	// Token: 0x0400104B RID: 4171
	[NonSerialized]
	private float explodeTime;

	// Token: 0x0400104C RID: 4172
	public bool becomeDudInWater;
}
