using System;
using ConVar;
using Network;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000172 RID: 370
public class Candle : global::BaseCombatEntity, global::ISplashable, global::IIgniteable, global::IAlwaysOn
{
	// Token: 0x06001C3F RID: 7231 RVA: 0x000AB6B4 File Offset: 0x000A98B4
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("Candle.OnRpcMessage", 0))
		{
			if (rpc == 2523893445U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SetWantsOn ");
				}
				using (TimeWarning.New("SetWantsOn", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2523893445U, "SetWantsOn", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage wantsOn = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SetWantsOn(wantsOn);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in SetWantsOn", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001C40 RID: 7232 RVA: 0x000AB868 File Offset: 0x000A9A68
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void SetWantsOn(global::BaseEntity.RPCMessage msg)
	{
		bool b = msg.read.Bit();
		base.SetFlag(global::BaseEntity.Flags.On, b, false, true);
		this.UpdateInvokes();
	}

	// Token: 0x06001C41 RID: 7233 RVA: 0x000AB894 File Offset: 0x000A9A94
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		this.UpdateInvokes();
	}

	// Token: 0x06001C42 RID: 7234 RVA: 0x000AB8A4 File Offset: 0x000A9AA4
	public void UpdateInvokes()
	{
		if (base.IsOn())
		{
			base.InvokeRandomized(new Action(this.Burn), this.burnRate, this.burnRate, 1f);
			return;
		}
		base.CancelInvoke(new Action(this.Burn));
	}

	// Token: 0x06001C43 RID: 7235 RVA: 0x000AB8E4 File Offset: 0x000A9AE4
	public void Burn()
	{
		if (this.IsAlwaysOn())
		{
			return;
		}
		float num = this.burnRate / this.lifeTimeSeconds;
		base.Hurt(num * this.MaxHealth(), Rust.DamageType.Decay, this, false);
	}

	// Token: 0x06001C44 RID: 7236 RVA: 0x000AB91C File Offset: 0x000A9B1C
	public override void OnAttacked(global::HitInfo info)
	{
		if (base.isServer && info.damageTypes.Get(Rust.DamageType.Heat) > 0f && !base.IsOn())
		{
			base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
			this.UpdateInvokes();
		}
		base.OnAttacked(info);
	}

	// Token: 0x06001C45 RID: 7237 RVA: 0x000AB95C File Offset: 0x000A9B5C
	public bool WantsSplash(global::ItemDefinition splashType, int amount)
	{
		return !base.IsDestroyed && amount > 1 && base.IsOn();
	}

	// Token: 0x06001C46 RID: 7238 RVA: 0x000AB974 File Offset: 0x000A9B74
	public int DoSplash(global::ItemDefinition splashType, int amount)
	{
		if (amount > 1)
		{
			base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
			this.UpdateInvokes();
			amount--;
		}
		return amount;
	}

	// Token: 0x06001C47 RID: 7239 RVA: 0x000AB990 File Offset: 0x000A9B90
	public void Ignite(Vector3 fromPos)
	{
		base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
		this.UpdateInvokes();
	}

	// Token: 0x06001C48 RID: 7240 RVA: 0x000AB9A4 File Offset: 0x000A9BA4
	public bool CanIgnite()
	{
		return !base.IsOn();
	}

	// Token: 0x06001C49 RID: 7241 RVA: 0x000AB9B0 File Offset: 0x000A9BB0
	public virtual bool IsAlwaysOn()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved3) && ConVar.Creative.alwaysOnEnabled;
	}

	// Token: 0x06001C4A RID: 7242 RVA: 0x000AB9C8 File Offset: 0x000A9BC8
	public override void ServerInit()
	{
		base.ServerInit();
		global::SplashableStaticGrid.RegisterSplashable(this);
	}

	// Token: 0x06001C4B RID: 7243 RVA: 0x000AB9D8 File Offset: 0x000A9BD8
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		global::SplashableStaticGrid.DeregisterSplashable(this);
	}

	// Token: 0x06001C4C RID: 7244 RVA: 0x000AB9E8 File Offset: 0x000A9BE8
	public void SetAlwaysOn(bool flag)
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved3, flag, false, true);
		this.AlwaysOnToggled(flag);
	}

	// Token: 0x06001C4D RID: 7245 RVA: 0x000ABA00 File Offset: 0x000A9C00
	public void AlwaysOnToggled(bool flag)
	{
		if (flag)
		{
			if (this.CanIgnite())
			{
				this.Ignite(base.transform.position);
				return;
			}
		}
		else
		{
			base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
			this.UpdateInvokes();
		}
	}

	// Token: 0x04000CBC RID: 3260
	public float lifeTimeSeconds = 7200f;

	// Token: 0x04000CBD RID: 3261
	public float burnRate = 10f;

	// Token: 0x04000CBE RID: 3262
	public const global::BaseEntity.Flags AlwaysOn = global::BaseEntity.Flags.Reserved3;
}
