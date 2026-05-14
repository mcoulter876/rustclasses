using System;
using ConVar;
using Facepunch.Rust;
using Network;
using Oxide.Core;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200023A RID: 570
public class MedicalTool : global::AttackEntity
{
	// Token: 0x06002588 RID: 9608 RVA: 0x000EA300 File Offset: 0x000E8500
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("MedicalTool.OnRpcMessage", 0))
		{
			if (rpc == 789049461U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - UseOther ");
				}
				using (TimeWarning.New("UseOther", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(789049461U, "UseOther", this, player))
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
							this.UseOther(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in UseOther", true);
					}
				}
				return true;
			}
			if (rpc == 2918424470U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - UseSelf ");
				}
				using (TimeWarning.New("UseSelf", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(2918424470U, "UseSelf", this, player))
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
							this.UseSelf(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in UseSelf", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002589 RID: 9609 RVA: 0x000EA610 File Offset: 0x000E8810
	[global::BaseEntity.RPC_Server.IsActiveItem]
	[global::BaseEntity.RPC_Server]
	private void UseOther(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!this.VerifyClientAttack(player))
		{
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			return;
		}
		if (!player.CanInteract())
		{
			return;
		}
		if (!base.HasItemAmount() || !this.canUseOnOther)
		{
			return;
		}
		global::BaseEntity baseEntity;
		if (global::BaseNetworkable.serverEntities.TryGetEntity(msg.read.EntityID(), out baseEntity))
		{
			global::IMedicalToolTarget medicalToolTarget = baseEntity as global::IMedicalToolTarget;
			if (medicalToolTarget != null && Vector3.SqrMagnitude(baseEntity.transform.position - player.transform.position) < 16f && medicalToolTarget.IsValidMedicalToolItem(base.GetOwnerItemDefinition()))
			{
				base.ClientRPC(global::RpcTarget.Player("Reset", player));
				this.GiveEffectsTo(player, medicalToolTarget);
				base.UseItemAmount(1, true);
				base.StartAttackCooldown(this.repeatDelay);
			}
		}
	}

	// Token: 0x0600258A RID: 9610 RVA: 0x000EA6D8 File Offset: 0x000E88D8
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsActiveItem]
	private void UseSelf(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!this.VerifyClientAttack(player))
		{
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			return;
		}
		if (!player.CanInteract())
		{
			return;
		}
		if (!base.HasItemAmount())
		{
			return;
		}
		if (!((global::IMedicalToolTarget)player).IsValidMedicalToolItem(base.GetOwnerItemDefinition()))
		{
			return;
		}
		base.ClientRPC(global::RpcTarget.Player("Reset", player));
		this.GiveEffectsTo(player, player);
		base.UseItemAmount(1, true);
		base.StartAttackCooldown(this.repeatDelay);
	}

	// Token: 0x0600258B RID: 9611 RVA: 0x000EA74C File Offset: 0x000E894C
	public override void ServerUse(float damageModifier = 1f, float speedModifier = 1f, Matrix4x4? originOverride = null, bool useBulletThickness = true)
	{
		if (base.isClient)
		{
			return;
		}
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (ownerPlayer == null)
		{
			return;
		}
		if (!ownerPlayer.CanInteract())
		{
			return;
		}
		if (!base.HasItemAmount())
		{
			return;
		}
		if (!((global::IMedicalToolTarget)ownerPlayer).IsValidMedicalToolItem(base.GetOwnerItemDefinition()))
		{
			return;
		}
		this.GiveEffectsTo(ownerPlayer, ownerPlayer);
		base.UseItemAmount(1, true);
		base.StartAttackCooldown(this.repeatDelay);
		base.SignalBroadcast(global::BaseEntity.Signal.Attack, string.Empty, null);
		if (ownerPlayer.IsNpc)
		{
			ownerPlayer.SignalBroadcast(global::BaseEntity.Signal.Attack, null);
		}
	}

	// Token: 0x0600258C RID: 9612 RVA: 0x000EA7D0 File Offset: 0x000E89D0
	private void GiveEffectsTo(global::BasePlayer fromPlayer, global::IMedicalToolTarget toTarget)
	{
		if (fromPlayer == null || toTarget.GetEntity() == null)
		{
			return;
		}
		global::ItemDefinition ownerItemDefinition = base.GetOwnerItemDefinition();
		if (ownerItemDefinition == null)
		{
			return;
		}
		global::ItemModConsumable component = ownerItemDefinition.GetComponent<global::ItemModConsumable>();
		if (component == null)
		{
			Debug.LogWarning("No consumable for medicaltool: " + base.name);
			return;
		}
		if (Interface.CallHook("OnHealingItemUse", this, fromPlayer, toTarget) != null)
		{
			return;
		}
		Facepunch.Rust.Analytics.Azure.OnMedUsed(ownerItemDefinition.shortname, fromPlayer, toTarget.GetEntity());
		toTarget.OnMedicalToolApplied(fromPlayer, ownerItemDefinition, component, this, this.canRevive);
	}

	// Token: 0x040013D0 RID: 5072
	public float healDurationSelf = 4f;

	// Token: 0x040013D1 RID: 5073
	public float healDurationOther = 4f;

	// Token: 0x040013D2 RID: 5074
	public float healDurationOtherWounded = 7f;

	// Token: 0x040013D3 RID: 5075
	public float maxDistanceOther = 2f;

	// Token: 0x040013D4 RID: 5076
	public bool canUseOnOther = true;

	// Token: 0x040013D5 RID: 5077
	public bool canRevive = true;

	// Token: 0x040013D6 RID: 5078
	public static readonly int USE_SELF_ANIMATOR_HASH = Animator.StringToHash("use_self");

	// Token: 0x040013D7 RID: 5079
	public static readonly int USE_OTHER_ANIMATOR_HASH = Animator.StringToHash("use_other");

	// Token: 0x040013D8 RID: 5080
	public static readonly int USE_OTHER_WOUNDED_ANIMATOR_HASH = Animator.StringToHash("use_other_wounded");

	// Token: 0x040013D9 RID: 5081
	private const float SERVER_VALID_OTHER_DISTANCE = 4f;

	// Token: 0x040013DA RID: 5082
	private const float SERVER_VALID_OTHER_DISTANCE_SQR = 16f;
}
