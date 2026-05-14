using System;
using ConVar;
using Facepunch.Rust;
using Network;
using Oxide.Core;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020000E2 RID: 226
public class BaseLauncher : global::BaseProjectile
{
	// Token: 0x0600133A RID: 4922 RVA: 0x000688F4 File Offset: 0x00066AF4
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("BaseLauncher.OnRpcMessage", 0))
		{
			if (rpc == 853319324U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SV_Launch ");
				}
				using (TimeWarning.New("SV_Launch", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(853319324U, "SV_Launch", this, player))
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
							this.SV_Launch(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in SV_Launch", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x0600133B RID: 4923 RVA: 0x00068AA0 File Offset: 0x00066CA0
	public override bool ForceSendMagazine(global::BaseNetworkable.SaveInfo saveInfo)
	{
		return true;
	}

	// Token: 0x0600133C RID: 4924 RVA: 0x00068AA4 File Offset: 0x00066CA4
	public override void ServerUse(float damageModifier = 1f, float speedModifier = 1f, Matrix4x4? originOverride = null, bool useBulletThickness = true)
	{
		global::ItemModProjectile component = this.primaryMagazine.ammoType.GetComponent<global::ItemModProjectile>();
		if (!component)
		{
			return;
		}
		if (this.primaryMagazine.contents <= 0)
		{
			base.SignalBroadcast(global::BaseEntity.Signal.DryFire, null);
			base.StartAttackCooldown(1f);
			return;
		}
		if (!component.projectileObject.Get().GetComponent<global::ServerProjectile>())
		{
			base.ServerUse(damageModifier, speedModifier, originOverride, useBulletThickness);
			return;
		}
		base.ModifyAmmoCount(-1);
		if (this.primaryMagazine.contents < 0)
		{
			base.SetAmmoCount(0);
		}
		Vector3 vector = this.MuzzlePoint.transform.forward;
		Vector3 position = this.MuzzlePoint.transform.position;
		float num = this.GetAimCone() + component.projectileSpread;
		if (num > 0f)
		{
			vector = global::AimConeUtil.GetModifiedAimConeDirection(num, vector, true);
		}
		float num2 = 1f;
		RaycastHit raycastHit;
		if (UnityEngine.Physics.Raycast(position, vector, out raycastHit, num2, 1237003025))
		{
			num2 = raycastHit.distance - 0.1f;
		}
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(component.GetOverrideProjectile(this).resourcePath, position + vector * num2, default(Quaternion), true);
		if (baseEntity == null)
		{
			return;
		}
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		bool flag = ownerPlayer != null && ownerPlayer.IsNpc;
		global::ServerProjectile component2 = baseEntity.GetComponent<global::ServerProjectile>();
		if (component2)
		{
			component2.InitializeVelocity(vector * component2.speed * this.initialSpeedMultiplier);
		}
		baseEntity.SendMessage("SetDamageScale", flag ? this.npcDamageScale : this.turretDamageScale);
		baseEntity.Spawn();
		base.StartAttackCooldown(base.ScaleRepeatDelay(this.repeatDelay));
		base.SignalBroadcast(global::BaseEntity.Signal.Attack, string.Empty, null);
		global::Item ownerItem = base.GetOwnerItem();
		if (ownerItem == null)
		{
			return;
		}
		ownerItem.LoseCondition(UnityEngine.Random.Range(1f, 2f));
	}

	// Token: 0x0600133D RID: 4925 RVA: 0x00068C8C File Offset: 0x00066E8C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsActiveItem]
	private void SV_Launch(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!this.VerifyClientAttack(player))
		{
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			return;
		}
		if (this.reloadFinished && base.HasReloadCooldown())
		{
			global::AntiHack.Log(player, global::AntiHackType.ProjectileHack, "Reloading (" + base.ShortPrefabName + ")", true);
			player.stats.combat.LogInvalid(player, this, "reload_cooldown");
			return;
		}
		this.reloadStarted = false;
		this.reloadFinished = false;
		if (!base.UsingInfiniteAmmoCheat)
		{
			if (this.primaryMagazine.contents <= 0)
			{
				global::AntiHack.Log(player, global::AntiHackType.ProjectileHack, "Launch magazine empty (" + base.ShortPrefabName + ")", true);
				player.stats.combat.LogInvalid(player, this, "magazine_empty_launch");
				return;
			}
			base.ModifyAmmoCount(-1);
		}
		base.SignalBroadcast(global::BaseEntity.Signal.Attack, string.Empty, player.net.connection);
		Vector3 vector = msg.read.Vector3();
		Vector3 vector2 = msg.read.Vector3().normalized;
		bool flag = msg.read.Bit();
		global::BaseEntity baseEntity = player.GetParentEntity();
		if (baseEntity == null)
		{
			baseEntity = player.GetMounted();
		}
		if (flag)
		{
			if (baseEntity != null)
			{
				vector = baseEntity.transform.TransformPoint(vector);
				vector2 = baseEntity.transform.TransformDirection(vector2);
			}
			else
			{
				vector = player.eyes.position;
				vector2 = player.eyes.BodyForward();
			}
		}
		if (!base.ValidateEyePos(player, vector, true))
		{
			return;
		}
		global::ItemModProjectile component = this.primaryMagazine.ammoType.GetComponent<global::ItemModProjectile>();
		if (!component)
		{
			global::AntiHack.Log(player, global::AntiHackType.ProjectileHack, "Item mod not found (" + base.ShortPrefabName + ")", true);
			player.stats.combat.LogInvalid(player, this, "mod_missing");
			return;
		}
		float num = this.GetAimCone() + component.projectileSpread;
		if (num > 0f)
		{
			vector2 = global::AimConeUtil.GetModifiedAimConeDirection(num, vector2, true);
		}
		float num2 = 1f;
		RaycastHit raycastHit;
		if (UnityEngine.Physics.Raycast(vector, vector2, out raycastHit, num2, 1237003025))
		{
			num2 = raycastHit.distance - 0.1f;
		}
		global::BaseEntity baseEntity2 = global::GameManager.server.CreateEntity(component.GetOverrideProjectile(this).resourcePath, vector + vector2 * num2, default(Quaternion), true);
		if (baseEntity2 == null)
		{
			return;
		}
		baseEntity2.creatorEntity = player;
		global::ServerProjectile component2 = baseEntity2.GetComponent<global::ServerProjectile>();
		if (component2)
		{
			component2.InitializeVelocity(this.GetInheritedVelocity(player, vector2) + vector2 * component2.speed * this.initialSpeedMultiplier);
		}
		baseEntity2.Spawn();
		this.ProjectileLaunched_Server(component2);
		Facepunch.Rust.Analytics.Azure.OnExplosiveLaunched(player, baseEntity2, this);
		Interface.CallHook("OnRocketLaunched", player, baseEntity2);
		base.StartAttackCooldown(base.ScaleRepeatDelay(this.repeatDelay));
		global::Item ownerItem = base.GetOwnerItem();
		if (ownerItem == null)
		{
			return;
		}
		if (!base.UsingInfiniteAmmoCheat)
		{
			ownerItem.LoseCondition(UnityEngine.Random.Range(1f, 2f));
		}
		global::BaseMountable mounted = player.GetMounted();
		if (mounted != null)
		{
			mounted.OnWeaponFired(this);
		}
	}

	// Token: 0x0600133E RID: 4926 RVA: 0x00068F98 File Offset: 0x00067198
	public virtual void ProjectileLaunched_Server(global::ServerProjectile justLaunched)
	{
	}

	// Token: 0x040005E5 RID: 1509
	public float initialSpeedMultiplier = 1f;
}
