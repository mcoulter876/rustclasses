using System;
using ConVar;
using Network;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002E1 RID: 737
public class TorchWeapon : global::BaseMelee
{
	// Token: 0x06002F93 RID: 12179 RVA: 0x0012FFFC File Offset: 0x0012E1FC
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("TorchWeapon.OnRpcMessage", 0))
		{
			if (rpc == 2235491565U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Extinguish ");
				}
				using (TimeWarning.New("Extinguish", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(2235491565U, "Extinguish", this, player))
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
							this.Extinguish(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in Extinguish", true);
					}
				}
				return true;
			}
			if (rpc == 3010584743U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Ignite ");
				}
				using (TimeWarning.New("Ignite", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(3010584743U, "Ignite", this, player))
						{
							return true;
						}
					}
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
							this.Ignite(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in Ignite", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002F94 RID: 12180 RVA: 0x0013030C File Offset: 0x0012E50C
	public override void GetAttackStats(global::HitInfo info)
	{
		base.GetAttackStats(info);
		if (base.HasFlag(global::BaseEntity.Flags.On))
		{
			info.damageTypes.Add(Rust.DamageType.Heat, 1f);
		}
	}

	// Token: 0x06002F95 RID: 12181 RVA: 0x00130330 File Offset: 0x0012E530
	public override float GetConditionLoss()
	{
		return base.GetConditionLoss() + (base.HasFlag(global::BaseEntity.Flags.On) ? 6f : 0f);
	}

	// Token: 0x06002F96 RID: 12182 RVA: 0x00130350 File Offset: 0x0012E550
	public void SetIsOn(bool isOn)
	{
		if (isOn)
		{
			base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
			base.SetFlag(global::BaseEntity.Flags.OnFire, true, false, true);
			base.InvokeRepeating(new Action(this.UseFuel), 1f, 1f);
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.OnFire, false, false, true);
		base.CancelInvoke(new Action(this.UseFuel));
	}

	// Token: 0x06002F97 RID: 12183 RVA: 0x001303B8 File Offset: 0x0012E5B8
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsActiveItem]
	private void Ignite(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player.CanInteract())
		{
			this.SetIsOn(true);
		}
	}

	// Token: 0x06002F98 RID: 12184 RVA: 0x001303D0 File Offset: 0x0012E5D0
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsActiveItem]
	private void Extinguish(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player.CanInteract())
		{
			this.SetIsOn(false);
		}
	}

	// Token: 0x06002F99 RID: 12185 RVA: 0x001303E8 File Offset: 0x0012E5E8
	public void UseFuel()
	{
		global::Item ownerItem = base.GetOwnerItem();
		if (ownerItem == null)
		{
			return;
		}
		ownerItem.LoseCondition(0.083333336f);
		SingletonComponent<global::NpcFireManager>.Instance.Move(this);
	}

	// Token: 0x06002F9A RID: 12186 RVA: 0x00130418 File Offset: 0x0012E618
	public override void OnHeldChanged()
	{
		if (base.IsDisabled())
		{
			this.SetIsOn(false);
		}
	}

	// Token: 0x06002F9B RID: 12187 RVA: 0x0013042C File Offset: 0x0012E62C
	public override string GetStrikeEffectPath(string materialName)
	{
		for (int i = 0; i < this.materialStrikeFX.Count; i++)
		{
			if (this.materialStrikeFX[i].materialName == materialName && this.materialStrikeFX[i].fx.isValid)
			{
				return this.materialStrikeFX[i].fx.resourcePath;
			}
		}
		if (base.HasFlag(global::BaseEntity.Flags.On) && this.litStrikeFX.isValid)
		{
			return this.litStrikeFX.resourcePath;
		}
		return this.strikeFX.resourcePath;
	}

	// Token: 0x04001AFF RID: 6911
	[NonSerialized]
	public const float FuelTickAmount = 0.083333336f;

	// Token: 0x04001B00 RID: 6912
	[Header("TorchWeapon")]
	public AnimatorOverrideController LitHoldAnimationOverride;

	// Token: 0x04001B01 RID: 6913
	public bool ExtinguishUnderwater = true;

	// Token: 0x04001B02 RID: 6914
	public bool UseTurnOnOffAnimations;

	// Token: 0x04001B03 RID: 6915
	public global::GameObjectRef litStrikeFX;

	// Token: 0x04001B04 RID: 6916
	public const global::BaseEntity.Flags IsInHolder = global::BaseEntity.Flags.Reserved1;
}
