using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch;
using Facepunch.Rust;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using Rust.Ai.Gen2;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000137 RID: 311
public class BaseProjectile : global::AttackEntity
{
	// Token: 0x06001831 RID: 6193 RVA: 0x0009165C File Offset: 0x0008F85C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("BaseProjectile.OnRpcMessage", 0))
		{
			if (rpc == 3168282921U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - CLProject ");
				}
				using (TimeWarning.New("CLProject", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(3168282921U, "CLProject", this, player, false))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(3168282921U, "CLProject", this, player))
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
							this.CLProject(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in CLProject", true);
					}
				}
				return true;
			}
			if (rpc == 1720368164U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Reload ");
				}
				using (TimeWarning.New("Reload", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(1720368164U, "Reload", this, player))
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
							this.Reload(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in Reload", true);
					}
				}
				return true;
			}
			if (rpc == 240404208U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ServerFractionalReloadInsert ");
				}
				using (TimeWarning.New("ServerFractionalReloadInsert", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(240404208U, "ServerFractionalReloadInsert", this, player))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg4 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.ServerFractionalReloadInsert(msg4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in ServerFractionalReloadInsert", true);
					}
				}
				return true;
			}
			if (rpc == 555589155U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - StartReload ");
				}
				using (TimeWarning.New("StartReload", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(555589155U, "StartReload", this, player))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg5 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.StartReload(msg5);
						}
					}
					catch (Exception exception4)
					{
						Debug.LogException(exception4);
						player.Kick("RPC Error in StartReload", true);
					}
				}
				return true;
			}
			if (rpc == 1918419884U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SwitchAmmoTo ");
				}
				using (TimeWarning.New("SwitchAmmoTo", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(1918419884U, "SwitchAmmoTo", this, player))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg6 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SwitchAmmoTo(msg6);
						}
					}
					catch (Exception exception5)
					{
						Debug.LogException(exception5);
						player.Kick("RPC Error in SwitchAmmoTo", true);
					}
				}
				return true;
			}
			if (rpc == 3327286961U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ToggleFireMode ");
				}
				using (TimeWarning.New("ToggleFireMode", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3327286961U, "ToggleFireMode", this, player, 2UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(3327286961U, "ToggleFireMode", this, player))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg7 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.ToggleFireMode(msg7);
						}
					}
					catch (Exception exception6)
					{
						Debug.LogException(exception6);
						player.Kick("RPC Error in ToggleFireMode", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001832 RID: 6194 RVA: 0x00091F30 File Offset: 0x00090130
	protected bool TryReload(global::IAmmoContainer ammoSource, int desiredAmount, bool canRefundAmmo = true)
	{
		bool result;
		using (PooledList<global::Item> pooledList = Facepunch.Pool.Get<PooledList<global::Item>>())
		{
			ammoSource.FindItemsByItemID(pooledList, this.primaryMagazine.ammoType.itemid);
			if (pooledList.Count == 0 && !this.primaryMagazine.allowAmmoSwitching)
			{
				result = false;
			}
			else
			{
				if (pooledList.Count == 0)
				{
					global::Item item = ammoSource.FindAmmo(this.primaryMagazine.definition.ammoTypes);
					if (item == null)
					{
						return false;
					}
					ammoSource.FindItemsByItemID(pooledList, item.info.itemid);
					if (pooledList.Count == 0)
					{
						return false;
					}
					if (this.primaryMagazine.contents > 0)
					{
						if (canRefundAmmo)
						{
							ammoSource.GiveItem(global::ItemManager.CreateByItemID(this.primaryMagazine.ammoType.itemid, this.primaryMagazine.contents, 0UL), null, global::GiveItemOptions.None);
						}
						this.SetAmmoCount(0);
					}
					this.primaryMagazine.ammoType = pooledList[0].info;
				}
				int num = desiredAmount;
				if (num == -1)
				{
					num = this.primaryMagazine.capacity - this.primaryMagazine.contents;
				}
				for (int i = 0; i < pooledList.Count; i++)
				{
					global::Item item2 = pooledList[i];
					int amount = item2.amount;
					int num2 = Mathf.Min(num, item2.amount);
					item2.UseItem(num2);
					this.ModifyAmmoCount(num2);
					num -= num2;
					if (num <= 0)
					{
						break;
					}
				}
				result = true;
			}
		}
		return result;
	}

	// Token: 0x06001833 RID: 6195 RVA: 0x000920B8 File Offset: 0x000902B8
	public void SwitchAmmoTypesIfNeeded(global::IAmmoContainer ammoSource)
	{
		if (ammoSource.FindItemByItemID(this.primaryMagazine.ammoType.itemid) == null)
		{
			global::Item item = ammoSource.FindAmmo(this.primaryMagazine.definition.ammoTypes);
			if (item == null)
			{
				return;
			}
			global::Item item2 = ammoSource.FindItemByItemID(item.info.itemid);
			if (item2 == null)
			{
				return;
			}
			if (this.primaryMagazine.contents > 0)
			{
				ammoSource.GiveItem(global::ItemManager.CreateByItemID(this.primaryMagazine.ammoType.itemid, this.primaryMagazine.contents, 0UL), null, global::GiveItemOptions.None);
				this.SetAmmoCount(0);
			}
			this.primaryMagazine.ammoType = item2.info;
		}
	}

	// Token: 0x06001834 RID: 6196 RVA: 0x00092164 File Offset: 0x00090364
	public static void StripAmmoToType(ref List<global::Item> ammos, global::ItemDefinition onlyAllowed)
	{
		if (onlyAllowed != null)
		{
			for (int i = ammos.Count - 1; i >= 0; i--)
			{
				if (ammos[i].info != onlyAllowed)
				{
					ammos.RemoveAt(i);
				}
			}
		}
	}

	// Token: 0x06001835 RID: 6197 RVA: 0x000921AC File Offset: 0x000903AC
	public void SetAmmoCount(int newCount)
	{
		this.primaryMagazine.contents = newCount;
		global::Item item = this.GetItem();
		if (item != null)
		{
			item.MarkDirty();
		}
	}

	// Token: 0x06001836 RID: 6198 RVA: 0x000921D8 File Offset: 0x000903D8
	public void ModifyAmmoCount(int amount)
	{
		this.SetAmmoCount(this.primaryMagazine.contents + amount);
	}

	// Token: 0x17000147 RID: 327
	// (get) Token: 0x06001837 RID: 6199 RVA: 0x000921F0 File Offset: 0x000903F0
	public global::RecoilProperties recoilProperties
	{
		get
		{
			if (!(this.recoil == null))
			{
				return this.recoil.GetRecoil();
			}
			return null;
		}
	}

	// Token: 0x06001838 RID: 6200 RVA: 0x00092210 File Offset: 0x00090410
	public override Vector3 GetInheritedVelocity(global::BasePlayer player, Vector3 direction)
	{
		return player.GetInheritedProjectileVelocity(direction);
	}

	// Token: 0x06001839 RID: 6201 RVA: 0x0009221C File Offset: 0x0009041C
	public virtual float GetDamageScale(bool getMax = false)
	{
		return this.damageScale;
	}

	// Token: 0x0600183A RID: 6202 RVA: 0x00092224 File Offset: 0x00090424
	public virtual float GetDistanceScale(bool getMax = false)
	{
		return this.distanceScale;
	}

	// Token: 0x0600183B RID: 6203 RVA: 0x0009222C File Offset: 0x0009042C
	public virtual float GetProjectileVelocityScale(bool getMax = false)
	{
		return this.projectileVelocityScale;
	}

	// Token: 0x0600183C RID: 6204 RVA: 0x00092234 File Offset: 0x00090434
	public virtual float GetOverrideProjectileThickness(global::Projectile projectile)
	{
		if (projectile == null)
		{
			return 0f;
		}
		return projectile.thickness;
	}

	// Token: 0x0600183D RID: 6205 RVA: 0x0009224C File Offset: 0x0009044C
	protected void StartReloadCooldown(float cooldown)
	{
		this.nextReloadTime = base.CalculateCooldownTime(this.nextReloadTime, cooldown, false, true);
		this.startReloadTime = this.nextReloadTime - cooldown;
	}

	// Token: 0x0600183E RID: 6206 RVA: 0x00092288 File Offset: 0x00090488
	protected void ResetReloadCooldown()
	{
		this.nextReloadTime = float.NegativeInfinity;
	}

	// Token: 0x0600183F RID: 6207 RVA: 0x0009229C File Offset: 0x0009049C
	protected bool HasReloadCooldown()
	{
		return UnityEngine.Time.unscaledTime < this.nextReloadTime;
	}

	// Token: 0x06001840 RID: 6208 RVA: 0x000922B0 File Offset: 0x000904B0
	protected float GetReloadCooldown()
	{
		return Mathf.Max(this.nextReloadTime - UnityEngine.Time.unscaledTime, 0f);
	}

	// Token: 0x06001841 RID: 6209 RVA: 0x000922D0 File Offset: 0x000904D0
	protected float GetReloadIdle()
	{
		return Mathf.Max(UnityEngine.Time.unscaledTime - this.nextReloadTime, 0f);
	}

	// Token: 0x06001842 RID: 6210 RVA: 0x000922F0 File Offset: 0x000904F0
	private void OnDrawGizmos()
	{
		if (!base.isClient)
		{
			return;
		}
		if (this.MuzzlePoint != null)
		{
			Gizmos.color = Color.blue;
			Gizmos.DrawLine(this.MuzzlePoint.position, this.MuzzlePoint.position + this.MuzzlePoint.forward * 10f);
			global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
			if (ownerPlayer)
			{
				Gizmos.color = Color.cyan;
				Gizmos.DrawLine(this.MuzzlePoint.position, this.MuzzlePoint.position + ownerPlayer.eyes.rotation * Vector3.forward * 10f);
			}
		}
	}

	// Token: 0x06001843 RID: 6211 RVA: 0x000923B0 File Offset: 0x000905B0
	public virtual global::RecoilProperties GetRecoil()
	{
		return this.recoilProperties;
	}

	// Token: 0x17000148 RID: 328
	// (get) Token: 0x06001844 RID: 6212 RVA: 0x000923B8 File Offset: 0x000905B8
	public bool isSemiAuto
	{
		get
		{
			return !this.automatic;
		}
	}

	// Token: 0x17000149 RID: 329
	// (get) Token: 0x06001845 RID: 6213 RVA: 0x000923C4 File Offset: 0x000905C4
	public override Transform MuzzleTransform
	{
		get
		{
			return this.MuzzlePoint;
		}
	}

	// Token: 0x06001846 RID: 6214 RVA: 0x000923CC File Offset: 0x000905CC
	public override float AmmoFraction()
	{
		return (float)this.primaryMagazine.contents / (float)this.primaryMagazine.capacity;
	}

	// Token: 0x1700014A RID: 330
	// (get) Token: 0x06001847 RID: 6215 RVA: 0x000923E8 File Offset: 0x000905E8
	public override bool IsUsableByTurret
	{
		get
		{
			return this.usableByTurret;
		}
	}

	// Token: 0x06001848 RID: 6216 RVA: 0x000923F0 File Offset: 0x000905F0
	public virtual void DidAttackServerside()
	{
	}

	// Token: 0x06001849 RID: 6217 RVA: 0x000923F4 File Offset: 0x000905F4
	public override bool ServerIsReloading()
	{
		return UnityEngine.Time.time < this.lastReloadTime + this.reloadTime;
	}

	// Token: 0x0600184A RID: 6218 RVA: 0x0009240C File Offset: 0x0009060C
	public override bool CanReload()
	{
		return this.primaryMagazine.contents < this.primaryMagazine.capacity;
	}

	// Token: 0x0600184B RID: 6219 RVA: 0x00092428 File Offset: 0x00090628
	public override void TopUpAmmo()
	{
		this.SetAmmoCount(this.primaryMagazine.capacity);
	}

	// Token: 0x0600184C RID: 6220 RVA: 0x0009243C File Offset: 0x0009063C
	public override void ServerReload()
	{
		if (this.ServerIsReloading())
		{
			return;
		}
		this.lastReloadTime = UnityEngine.Time.time;
		base.StartAttackCooldown(this.reloadTime);
		if (this.sendReloadSignalFromServer)
		{
			base.SignalBroadcast(global::BaseEntity.Signal.Reload, null);
		}
		else
		{
			global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
			if (ownerPlayer != null)
			{
				ownerPlayer.SignalBroadcast(global::BaseEntity.Signal.Reload, null);
			}
		}
		this.SetAmmoCount(this.primaryMagazine.capacity);
	}

	// Token: 0x0600184D RID: 6221 RVA: 0x000924A4 File Offset: 0x000906A4
	public override bool ServerTryReload(global::IAmmoContainer ammoSource)
	{
		if (this.ServerIsReloading())
		{
			return false;
		}
		if (this.TryReloadMagazine(ammoSource, -1))
		{
			if (this.sendReloadSignalFromServer)
			{
				base.SignalBroadcast(global::BaseEntity.Signal.Reload, null);
			}
			else
			{
				global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
				if (ownerPlayer != null)
				{
					ownerPlayer.SignalBroadcast(global::BaseEntity.Signal.Reload, null);
				}
			}
			this.lastReloadTime = UnityEngine.Time.time;
			base.StartAttackCooldown(this.reloadTime);
			return true;
		}
		return false;
	}

	// Token: 0x0600184E RID: 6222 RVA: 0x0009250C File Offset: 0x0009070C
	public override Vector3 ModifyAIAim(Vector3 eulerInput, float swayModifier = 1f)
	{
		bool flag = false;
		float num = UnityEngine.Time.time * (this.aimSwaySpeed * 1f + this.aiAimSwayOffset);
		float num2 = Mathf.Sin(UnityEngine.Time.time * 2f);
		float num3 = (num2 < 0f) ? (1f - Mathf.Clamp(Mathf.Abs(num2) / 1f, 0f, 1f)) : 1f;
		float num4 = flag ? 0.6f : 1f;
		float num5 = (this.aimSway * 1f + this.aiAimSwayOffset) * num4 * num3 * swayModifier;
		eulerInput.y += (Mathf.PerlinNoise(num, num) - 0.5f) * num5 * UnityEngine.Time.deltaTime;
		eulerInput.x += (Mathf.PerlinNoise(num + 0.1f, num + 0.2f) - 0.5f) * num5 * UnityEngine.Time.deltaTime;
		return eulerInput;
	}

	// Token: 0x0600184F RID: 6223 RVA: 0x000925F0 File Offset: 0x000907F0
	public float GetAIAimcone()
	{
		global::NPCPlayer npcplayer = base.GetOwnerPlayer() as global::NPCPlayer;
		if (npcplayer)
		{
			return npcplayer.GetAimConeScale() * this.aiAimCone;
		}
		return this.aiAimCone;
	}

	// Token: 0x06001850 RID: 6224 RVA: 0x00092628 File Offset: 0x00090828
	public override void ServerUse(float damageModifier = 1f, float speedModifier = 1f, Matrix4x4? originOverride = null, bool useBulletThickness = true)
	{
		if (base.isClient)
		{
			return;
		}
		if (base.HasAttackCooldown())
		{
			return;
		}
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		bool flag = ownerPlayer != null;
		if (this.primaryMagazine.contents <= 0)
		{
			base.SignalBroadcast(global::BaseEntity.Signal.DryFire, null);
			base.StartAttackCooldownRaw(1f);
			return;
		}
		this.ModifyAmmoCount(-1);
		if (this.primaryMagazine.contents < 0)
		{
			this.SetAmmoCount(0);
		}
		bool flag2 = flag && ownerPlayer.IsNpc;
		if (flag2 && (ownerPlayer.isMounted || ownerPlayer.GetParentEntity() != null))
		{
			global::NPCPlayer npcplayer = ownerPlayer as global::NPCPlayer;
			if (npcplayer != null)
			{
				npcplayer.SetAimDirection(npcplayer.GetAimDirection());
			}
		}
		base.StartAttackCooldownRaw(this.repeatDelay);
		Vector3 vector = flag ? ownerPlayer.eyes.position : this.MuzzlePoint.transform.position;
		Vector3 inputVec = this.MuzzlePoint.transform.forward;
		if (originOverride != null)
		{
			vector = originOverride.Value.GetPosition();
			inputVec = originOverride.Value.MultiplyVector(Vector3.forward);
		}
		global::ItemModProjectile ammoInfo = this.primaryMagazine.ammoType.GetComponent<global::ItemModProjectile>();
		base.SignalBroadcast(global::BaseEntity.Signal.Attack, string.Empty, null, this.GetAttackEffect(), this.maxAttackEffectDistance);
		global::Projectile component = ammoInfo.projectileObject.Get().GetComponent<global::Projectile>();
		float num = ammoInfo.projectileVelocity * speedModifier;
		bool flag3 = base.GetParentEntity() is global::BasePlayer;
		global::BaseEntity baseEntity = null;
		if (flag && this.useOwnerForward)
		{
			inputVec = ownerPlayer.eyes.BodyForward();
		}
		for (int i = 0; i < ammoInfo.numProjectiles; i++)
		{
			Vector3 modifiedAimConeDirection;
			if (flag2)
			{
				modifiedAimConeDirection = global::AimConeUtil.GetModifiedAimConeDirection(ammoInfo.projectileSpread + this.GetAimCone() + this.GetAIAimcone(), inputVec, true);
			}
			else
			{
				modifiedAimConeDirection = global::AimConeUtil.GetModifiedAimConeDirection(ammoInfo.projectileSpread + this.GetAimCone(), inputVec, true);
			}
			float radius = useBulletThickness ? this.GetOverrideProjectileThickness(component) : 0f;
			List<RaycastHit> list = Facepunch.Pool.Get<List<RaycastHit>>();
			Ray ray = new Ray(vector, modifiedAimConeDirection);
			global::GamePhysics.TraceAll(ray, radius, list, 300f, 1220225793, QueryTriggerInteraction.Ignore, ownerPlayer);
			float distanceOverride = 0f;
			int num2 = 0;
			while (num2 < list.Count && damageModifier != 0f)
			{
				RaycastHit hit = list[num2];
				global::BaseEntity entity = hit.GetEntity();
				if (flag3)
				{
					if (!(entity != null))
					{
						goto IL_296;
					}
					if (!(entity == this))
					{
						if (!entity.EqualNetID(this))
						{
							goto IL_296;
						}
					}
				}
				else if (!(entity != null) || !this.HasEntityInParents(entity))
				{
					goto IL_296;
				}
				IL_589:
				num2++;
				continue;
				IL_296:
				global::BasePlayer basePlayer = entity as global::BasePlayer;
				global::Shield shield;
				if (basePlayer != null && basePlayer.GetActiveShield(out shield) && shield.RaycastAgainstColliders(ray, 300f))
				{
					Vector3 vector2 = base.transform.InverseTransformPoint(shield.transform.position);
					Vector3 vector3 = base.transform.InverseTransformPoint(basePlayer.CenterPoint());
					if (vector2.sqrMagnitude < vector3.sqrMagnitude)
					{
						goto IL_589;
					}
				}
				if (entity != null && entity.isClient)
				{
					goto IL_589;
				}
				global::ColliderInfo component2 = hit.collider.GetComponent<global::ColliderInfo>();
				if (component2 != null && !component2.HasFlag(global::ColliderInfo.Flags.Shootable))
				{
					goto IL_589;
				}
				global::BaseCombatEntity baseCombatEntity = entity as global::BaseCombatEntity;
				if ((entity != null && entity.IsNpc && flag2 && baseCombatEntity != null && baseCombatEntity.GetFaction() != global::BaseCombatEntity.Faction.Horror && !(entity is global::BasePet)) || !(entity != null) || (!(baseEntity == null) && !(entity == baseEntity) && !entity.EqualNetID(baseEntity)) || !entity.IsVisible(vector, hit.point, 300f))
				{
					goto IL_589;
				}
				global::HitInfo info = new global::HitInfo();
				this.AssignInitiator(info);
				info.Weapon = this;
				info.WeaponPrefab = base.gameManager.FindPrefab(base.PrefabName).GetComponent<global::AttackEntity>();
				info.IsPredicting = false;
				info.DoHitEffects = component.doHitEffects;
				info.DidHit = true;
				info.ProjectileVelocity = modifiedAimConeDirection * 300f;
				info.PointStart = this.MuzzlePoint.position;
				info.PointEnd = hit.point;
				info.HitPositionWorld = hit.point;
				info.HitNormalWorld = hit.normal;
				info.HitEntity = entity;
				info.UseProtection = true;
				distanceOverride = hit.distance;
				component.CalculateDamage(info, this.GetProjectileModifier(), 1f);
				info.damageTypes.ScaleAll(this.GetDamageScale(false) * damageModifier * (flag2 ? this.npcDamageScale : this.turretDamageScale));
				float num3 = (num > 0f) ? (hit.distance / num) : 0f;
				if (num3 > 0.2f)
				{
					base.Invoke(delegate()
					{
						global::BaseProjectile.<ServerUse>g__ProcessHit|92_0(info, ammoInfo);
					}, num3);
				}
				else
				{
					global::BaseProjectile.<ServerUse>g__ProcessHit|92_0(info, ammoInfo);
				}
				if (entity != null && !entity.ShouldBlockProjectiles())
				{
					goto IL_589;
				}
				break;
			}
			Facepunch.Pool.FreeUnmanaged<RaycastHit>(ref list);
			Vector3 b = (flag && ownerPlayer.isMounted) ? (modifiedAimConeDirection * 6f) : Vector3.zero;
			this.CreateProjectileEffectClientside(ammoInfo.GetOverrideProjectile(this).resourcePath, vector + b, modifiedAimConeDirection * num, UnityEngine.Random.Range(1, 100), null, this.IsSilenced(), true, null, distanceOverride);
		}
	}

	// Token: 0x06001851 RID: 6225 RVA: 0x00092C50 File Offset: 0x00090E50
	private void AssignInitiator(global::HitInfo info)
	{
		info.Initiator = base.GetOwnerPlayer();
		if (info.Initiator == null)
		{
			info.Initiator = base.GetParentEntity();
		}
	}

	// Token: 0x06001852 RID: 6226 RVA: 0x00092C78 File Offset: 0x00090E78
	public override void ServerInit()
	{
		base.ServerInit();
		this.primaryMagazine.ServerInit();
		base.Invoke(new Action(this.DelayedModSetup), 0.1f);
	}

	// Token: 0x06001853 RID: 6227 RVA: 0x00092CA4 File Offset: 0x00090EA4
	public void DelayedModSetup()
	{
		if (this.modsChangedInitialized)
		{
			return;
		}
		global::Item cachedItem = base.GetCachedItem();
		if (cachedItem != null && cachedItem.contents != null)
		{
			global::ItemContainer contents = cachedItem.contents;
			contents.onItemAddedRemoved = (Action<global::Item, bool>)Delegate.Combine(contents.onItemAddedRemoved, new Action<global::Item, bool>(this.ModsChanged));
			this.modsChangedInitialized = true;
		}
	}

	// Token: 0x06001854 RID: 6228 RVA: 0x00092CFC File Offset: 0x00090EFC
	public override void DestroyShared()
	{
		if (base.isServer)
		{
			global::Item cachedItem = base.GetCachedItem();
			if (cachedItem != null && cachedItem.contents != null)
			{
				global::ItemContainer contents = cachedItem.contents;
				contents.onItemAddedRemoved = (Action<global::Item, bool>)Delegate.Remove(contents.onItemAddedRemoved, new Action<global::Item, bool>(this.ModsChanged));
				this.modsChangedInitialized = false;
			}
		}
		base.DestroyShared();
	}

	// Token: 0x06001855 RID: 6229 RVA: 0x00092D58 File Offset: 0x00090F58
	public void ModsChanged(global::Item item, bool added)
	{
		base.Invoke(new Action(this.DelayedModsChanged), 0.1f);
	}

	// Token: 0x06001856 RID: 6230 RVA: 0x00092D74 File Offset: 0x00090F74
	public void ForceModsChanged()
	{
		base.Invoke(new Action(this.DelayedModSetup), 0f);
		base.Invoke(new Action(this.DelayedModsChanged), 0.2f);
	}

	// Token: 0x06001857 RID: 6231 RVA: 0x00092DA4 File Offset: 0x00090FA4
	public void DelayedModsChanged()
	{
		if (Interface.CallHook("OnWeaponModChange", this, this.GetOwnerPlayer()) != null)
		{
			return;
		}
		int num = Mathf.CeilToInt(global::ProjectileWeaponMod.Mult(this, (global::ProjectileWeaponMod x) => x.magazineCapacity, (global::ProjectileWeaponMod.Modifier y) => y.scalar, 1f, false) * (float)this.primaryMagazine.definition.builtInSize);
		if (num == this.primaryMagazine.capacity)
		{
			return;
		}
		if (this.primaryMagazine.contents > 0 && this.primaryMagazine.contents > num)
		{
			global::ItemDefinition ammoType = this.primaryMagazine.ammoType;
			int contents = this.primaryMagazine.contents;
			global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
			global::ItemContainer itemContainer = null;
			if (ownerPlayer != null)
			{
				itemContainer = ownerPlayer.inventory.containerMain;
			}
			else if (base.GetCachedItem() != null)
			{
				itemContainer = base.GetCachedItem().parent;
			}
			this.SetAmmoCount(0);
			if (itemContainer != null)
			{
				global::Item item = global::ItemManager.Create(this.primaryMagazine.ammoType, contents, 0UL, true);
				if (!item.MoveToContainer(itemContainer, -1, true, false, null, true))
				{
					Vector3 vPos = base.transform.position;
					if (itemContainer.entityOwner != null)
					{
						vPos = itemContainer.entityOwner.transform.position + Vector3.up * 0.25f;
					}
					item.Drop(vPos, Vector3.up * 5f, default(Quaternion));
				}
			}
		}
		this.primaryMagazine.capacity = num;
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06001858 RID: 6232 RVA: 0x00092F50 File Offset: 0x00091150
	public override void ServerCommand(global::Item item, string command, global::BasePlayer player)
	{
		if (item == null)
		{
			return;
		}
		if (command == "unload_ammo" && !this.HasReloadCooldown())
		{
			this.UnloadAmmo(item, player);
		}
	}

	// Token: 0x06001859 RID: 6233 RVA: 0x00092F74 File Offset: 0x00091174
	public void UnloadAmmo(global::Item item, global::BasePlayer player)
	{
		global::BaseProjectile component = item.GetHeldEntity().GetComponent<global::BaseProjectile>();
		if (!component.canUnloadAmmo)
		{
			return;
		}
		if (Interface.CallHook("OnAmmoUnload", component, item, player) != null)
		{
			return;
		}
		if (component)
		{
			int num = component.primaryMagazine.contents;
			if (num > 0)
			{
				component.SetAmmoCount(0);
				item.MarkDirty();
				base.SendNetworkUpdateImmediate();
				int stackable = component.primaryMagazine.ammoType.stackable;
				if (num > stackable)
				{
					int num2 = Mathf.FloorToInt((float)(num / component.primaryMagazine.ammoType.stackable));
					num %= stackable;
					for (int i = 0; i < num2; i++)
					{
						global::Item item2 = global::ItemManager.Create(component.primaryMagazine.ammoType, stackable, 0UL, true);
						player.GiveItem(item2, global::BaseEntity.GiveItemReason.Generic, global::GiveItemOptions.None);
					}
				}
				if (num > 0)
				{
					global::Item item3 = global::ItemManager.Create(component.primaryMagazine.ammoType, num, 0UL, true);
					player.GiveItem(item3, global::BaseEntity.GiveItemReason.Generic, global::GiveItemOptions.None);
				}
			}
		}
	}

	// Token: 0x0600185A RID: 6234 RVA: 0x00093060 File Offset: 0x00091260
	public override void CollectedForCrafting(global::Item item, global::BasePlayer crafter)
	{
		if (crafter == null || item == null)
		{
			return;
		}
		this.UnloadAmmo(item, crafter);
	}

	// Token: 0x0600185B RID: 6235 RVA: 0x00093078 File Offset: 0x00091278
	public override void ReturnedFromCancelledCraft(global::Item item, global::BasePlayer crafter)
	{
		if (crafter == null || item == null)
		{
			return;
		}
		global::BaseProjectile component = item.GetHeldEntity().GetComponent<global::BaseProjectile>();
		if (component)
		{
			component.SetAmmoCount(0);
		}
	}

	// Token: 0x0600185C RID: 6236 RVA: 0x000930B0 File Offset: 0x000912B0
	public override void SetLightsOn(bool isOn)
	{
		base.SetLightsOn(isOn);
		this.UpdateAttachmentsState();
	}

	// Token: 0x0600185D RID: 6237 RVA: 0x000930C0 File Offset: 0x000912C0
	protected override bool BroadcastSignalFromClientFilter(global::BaseEntity.Signal signal)
	{
		return signal == global::BaseEntity.Signal.Attack;
	}

	// Token: 0x0600185E RID: 6238 RVA: 0x000930C8 File Offset: 0x000912C8
	public void UpdateAttachmentsState()
	{
		global::BaseEntity.Flags flags = this.flags;
		bool b = this.ShouldLightsBeOn();
		if (this.children != null)
		{
			foreach (global::BaseEntity baseEntity in this.children)
			{
				global::ProjectileWeaponMod projectileWeaponMod = baseEntity as global::ProjectileWeaponMod;
				if (projectileWeaponMod != null && projectileWeaponMod.isLight)
				{
					projectileWeaponMod.SetFlag(global::BaseEntity.Flags.On, b, false, true);
				}
			}
		}
	}

	// Token: 0x0600185F RID: 6239 RVA: 0x0009314C File Offset: 0x0009134C
	private bool ShouldLightsBeOn()
	{
		return base.LightsOn() && (base.IsDeployed() || this.parentEntity.Get(base.isServer) is global::AutoTurret);
	}

	// Token: 0x06001860 RID: 6240 RVA: 0x0009317C File Offset: 0x0009137C
	protected override void OnChildRemoved(global::BaseEntity child)
	{
		base.OnChildRemoved(child);
		global::ProjectileWeaponMod projectileWeaponMod = child as global::ProjectileWeaponMod;
		if (projectileWeaponMod != null && projectileWeaponMod.isLight)
		{
			child.SetFlag(global::BaseEntity.Flags.On, false, false, true);
			this.SetLightsOn(false);
		}
	}

	// Token: 0x06001861 RID: 6241 RVA: 0x000931B4 File Offset: 0x000913B4
	public bool CanAiAttack()
	{
		return true;
	}

	// Token: 0x06001862 RID: 6242 RVA: 0x000931B8 File Offset: 0x000913B8
	public virtual float GetAimCone()
	{
		uint num = 0U;
		foreach (global::BaseEntity baseEntity in this.children)
		{
			num += (uint)baseEntity.net.ID.Value;
			num = (uint)((int)num + baseEntity.flags);
		}
		uint num2 = CRC.Compute32(0U, num);
		if (num2 != this.cachedModHash)
		{
			this.sightAimConeScale = global::ProjectileWeaponMod.Mult(this, (global::ProjectileWeaponMod x) => x.sightAimCone, (global::ProjectileWeaponMod.Modifier y) => y.scalar, 1f, false);
			this.sightAimConeOffset = global::ProjectileWeaponMod.Sum(this, (global::ProjectileWeaponMod x) => x.sightAimCone, (global::ProjectileWeaponMod.Modifier y) => y.offset, 0f, false);
			this.hipAimConeScale = global::ProjectileWeaponMod.Mult(this, (global::ProjectileWeaponMod x) => x.hipAimCone, (global::ProjectileWeaponMod.Modifier y) => y.scalar, 1f, false);
			this.hipAimConeOffset = global::ProjectileWeaponMod.Sum(this, (global::ProjectileWeaponMod x) => x.hipAimCone, (global::ProjectileWeaponMod.Modifier y) => y.offset, 0f, false);
			this.cachedModHash = num2;
		}
		float num3 = this.aimCone;
		num3 *= (this.UsingInternalBurstMode() ? this.internalBurstAimConeScale : 1f);
		if (this.recoilProperties != null && this.recoilProperties.overrideAimconeWithCurve && this.primaryMagazine.capacity > 0)
		{
			num3 += this.recoilProperties.aimconeCurve.Evaluate((float)this.numShotsFired / (float)this.primaryMagazine.capacity % 1f) * this.recoilProperties.aimconeCurveScale;
			this.aimconePenalty = 0f;
		}
		if (this.aiming || base.isServer)
		{
			return (num3 + this.aimconePenalty + this.stancePenalty * this.stancePenaltyScale) * this.sightAimConeScale + this.sightAimConeOffset;
		}
		return (num3 + this.aimconePenalty + this.stancePenalty * this.stancePenaltyScale) * this.sightAimConeScale + this.sightAimConeOffset + this.hipAimCone * this.hipAimConeScale + this.hipAimConeOffset;
	}

	// Token: 0x06001863 RID: 6243 RVA: 0x0009347C File Offset: 0x0009167C
	public float ScaleRepeatDelay(float delay)
	{
		float num = global::ProjectileWeaponMod.Mult(this, (global::ProjectileWeaponMod x) => x.repeatDelay, (global::ProjectileWeaponMod.Modifier y) => y.scalar, 1f, false);
		float num2 = global::ProjectileWeaponMod.Sum(this, (global::ProjectileWeaponMod x) => x.repeatDelay, (global::ProjectileWeaponMod.Modifier y) => y.offset, 0f, false);
		float num3 = this.UsingInternalBurstMode() ? this.internalBurstFireRateScale : 1f;
		return delay * num * num3 + num2;
	}

	// Token: 0x06001864 RID: 6244 RVA: 0x0009353C File Offset: 0x0009173C
	public global::Projectile.Modifier GetProjectileModifier()
	{
		global::Projectile.Modifier result = default(global::Projectile.Modifier);
		result.damageOffset = global::ProjectileWeaponMod.Sum(this, (global::ProjectileWeaponMod x) => x.projectileDamage, (global::ProjectileWeaponMod.Modifier y) => y.offset, 0f, false);
		result.damageScale = global::ProjectileWeaponMod.Mult(this, (global::ProjectileWeaponMod x) => x.projectileDamage, (global::ProjectileWeaponMod.Modifier y) => y.scalar, 1f, false) * this.GetDamageScale(false);
		result.distanceOffset = global::ProjectileWeaponMod.Sum(this, (global::ProjectileWeaponMod x) => x.projectileDistance, (global::ProjectileWeaponMod.Modifier y) => y.offset, 0f, false);
		result.distanceScale = global::ProjectileWeaponMod.Mult(this, (global::ProjectileWeaponMod x) => x.projectileDistance, (global::ProjectileWeaponMod.Modifier y) => y.scalar, 1f, false) * this.GetDistanceScale(false);
		return result;
	}

	// Token: 0x06001865 RID: 6245 RVA: 0x000936A8 File Offset: 0x000918A8
	public bool UsingBurstMode()
	{
		return !this.IsBurstDisabled() && this.IsBurstEligable();
	}

	// Token: 0x06001866 RID: 6246 RVA: 0x000936BC File Offset: 0x000918BC
	public bool UsingInternalBurstMode()
	{
		return !this.IsBurstDisabled() && this.isBurstWeapon;
	}

	// Token: 0x06001867 RID: 6247 RVA: 0x000936D0 File Offset: 0x000918D0
	public bool IsBurstEligable()
	{
		if (this.isBurstWeapon)
		{
			return true;
		}
		if (this.children != null)
		{
			foreach (global::BaseEntity baseEntity in this.children)
			{
				global::ProjectileWeaponMod projectileWeaponMod = baseEntity as global::ProjectileWeaponMod;
				if (projectileWeaponMod != null && projectileWeaponMod.burstCount > 0)
				{
					return true;
				}
			}
			return false;
		}
		return false;
	}

	// Token: 0x06001868 RID: 6248 RVA: 0x0009374C File Offset: 0x0009194C
	public float TimeBetweenBursts()
	{
		return this.repeatDelay * 2f;
	}

	// Token: 0x06001869 RID: 6249 RVA: 0x0009375C File Offset: 0x0009195C
	public virtual bool CanAttack()
	{
		return !global::ProjectileWeaponMod.HasBrokenWeaponMod(this);
	}

	// Token: 0x0600186A RID: 6250 RVA: 0x0009376C File Offset: 0x0009196C
	public virtual float GetTurretReloadDuration()
	{
		if (this.turretReloadDurationOverride == -1f)
		{
			return this.GetReloadDuration() * 0.5f;
		}
		return this.turretReloadDurationOverride;
	}

	// Token: 0x0600186B RID: 6251 RVA: 0x00093790 File Offset: 0x00091990
	public virtual float GetReloadDuration()
	{
		if (this.fractionalReload)
		{
			int num = Mathf.Min(this.primaryMagazine.capacity - this.primaryMagazine.contents, this.GetAvailableAmmo());
			return this.reloadStartDuration + this.reloadEndDuration + this.reloadFractionDuration * (float)num;
		}
		return this.reloadTime;
	}

	// Token: 0x0600186C RID: 6252 RVA: 0x000937E8 File Offset: 0x000919E8
	public int GetAvailableAmmo()
	{
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (ownerPlayer == null)
		{
			return this.primaryMagazine.contents;
		}
		List<global::Item> list = Facepunch.Pool.Get<List<global::Item>>();
		ownerPlayer.inventory.FindAmmo(list, this.primaryMagazine.definition.ammoTypes);
		int num = 0;
		if (list.Count != 0)
		{
			for (int i = 0; i < list.Count; i++)
			{
				global::Item item = list[i];
				if (item.info == this.primaryMagazine.ammoType)
				{
					num += item.amount;
				}
			}
		}
		Facepunch.Pool.Free<global::Item>(ref list, false);
		return num;
	}

	// Token: 0x0600186D RID: 6253 RVA: 0x00093884 File Offset: 0x00091A84
	public bool IsBurstDisabled()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved6) == this.defaultOn;
	}

	// Token: 0x0600186E RID: 6254 RVA: 0x0009389C File Offset: 0x00091A9C
	[global::BaseEntity.RPC_Server.CallsPerSecond(2UL)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsActiveItem]
	private void ToggleFireMode(global::BaseEntity.RPCMessage msg)
	{
		if (!this.canChangeFireModes)
		{
			return;
		}
		if (!this.IsBurstEligable())
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved6, !base.HasFlag(global::BaseEntity.Flags.Reserved6), false, true);
		base.SendNetworkUpdate_Flags();
		Facepunch.Rust.Analytics.Azure.OnBurstModeToggled(msg.player, this, base.HasFlag(global::BaseEntity.Flags.Reserved6));
	}

	// Token: 0x0600186F RID: 6255 RVA: 0x000938F4 File Offset: 0x00091AF4
	public virtual bool TryReloadMagazine(global::IAmmoContainer ammoSource, int desiredAmount = -1)
	{
		object obj = Interface.CallHook("OnMagazineReload", this, ammoSource, this.GetOwnerPlayer());
		if (obj is bool)
		{
			return (bool)obj;
		}
		if (!this.TryReload(ammoSource, desiredAmount, true))
		{
			return false;
		}
		base.SendNetworkUpdateImmediate();
		global::ItemManager.DoRemoves(false);
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (ownerPlayer != null)
		{
			ownerPlayer.inventory.ServerUpdate(0f);
		}
		if (!this.fractionalReload)
		{
			base.UpdateShieldState(true);
		}
		else if (this.primaryMagazine.contents == this.primaryMagazine.capacity || !ammoSource.HasAmmo(this.primaryMagazine.definition.ammoTypes))
		{
			base.UpdateShieldState(true);
		}
		return true;
	}

	// Token: 0x06001870 RID: 6256 RVA: 0x000939A8 File Offset: 0x00091BA8
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsActiveItem]
	private void SwitchAmmoTo(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer basePlayer;
		if (!base.TryGetOwnerPlayer(out basePlayer))
		{
			return;
		}
		int num = msg.read.Int32();
		if (num == this.primaryMagazine.ammoType.itemid)
		{
			return;
		}
		global::ItemDefinition itemDefinition = global::ItemManager.FindItemDefinition(num);
		if (itemDefinition == null)
		{
			return;
		}
		global::ItemModProjectile component = itemDefinition.GetComponent<global::ItemModProjectile>();
		if (!component || !component.IsAmmo(this.primaryMagazine.definition.ammoTypes))
		{
			return;
		}
		if (Interface.CallHook("OnAmmoSwitch", this, basePlayer, itemDefinition) != null)
		{
			return;
		}
		if (this.primaryMagazine.contents > 0)
		{
			basePlayer.GiveItem(global::ItemManager.CreateByItemID(this.primaryMagazine.ammoType.itemid, this.primaryMagazine.contents, 0UL), global::BaseEntity.GiveItemReason.Generic, global::GiveItemOptions.None);
			this.SetAmmoCount(0);
		}
		this.primaryMagazine.ammoType = itemDefinition;
		base.SendNetworkUpdateImmediate();
		global::ItemManager.DoRemoves(false);
		basePlayer.inventory.ServerUpdate(0f);
	}

	// Token: 0x06001871 RID: 6257 RVA: 0x00093A94 File Offset: 0x00091C94
	public override void OnHeldChanged()
	{
		base.OnHeldChanged();
		this.reloadStarted = false;
		this.reloadFinished = false;
		this.fractionalInsertCounter = 0;
		this.UpdateAttachmentsState();
	}

	// Token: 0x06001872 RID: 6258 RVA: 0x00093AB8 File Offset: 0x00091CB8
	[global::BaseEntity.RPC_Server.IsActiveItem]
	[global::BaseEntity.RPC_Server]
	private void StartReload(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!base.VerifyClientRPC(player))
		{
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			this.reloadStarted = false;
			this.reloadFinished = false;
			return;
		}
		if (Interface.CallHook("OnWeaponReload", this, player) != null)
		{
			return;
		}
		this.reloadFinished = false;
		this.reloadStarted = true;
		this.fractionalInsertCounter = 0;
		if (this.CanRefundAmmo)
		{
			this.SwitchAmmoTypesIfNeeded(player.inventory);
		}
		this.OnReloadStarted();
		this.StartReloadCooldown(this.GetReloadDuration());
	}

	// Token: 0x06001873 RID: 6259 RVA: 0x00093B38 File Offset: 0x00091D38
	protected virtual void OnReloadStarted()
	{
		base.UpdateShieldState(false);
	}

	// Token: 0x1700014B RID: 331
	// (get) Token: 0x06001874 RID: 6260 RVA: 0x00093B44 File Offset: 0x00091D44
	protected virtual bool CanRefundAmmo
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06001875 RID: 6261 RVA: 0x00093B48 File Offset: 0x00091D48
	[global::BaseEntity.RPC_Server.IsActiveItem]
	[global::BaseEntity.RPC_Server]
	private void ServerFractionalReloadInsert(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!base.VerifyClientRPC(player))
		{
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			this.reloadStarted = false;
			this.reloadFinished = false;
			return;
		}
		if (!this.fractionalReload)
		{
			global::AntiHack.Log(player, global::AntiHackType.ReloadHack, "Fractional reload not allowed (" + base.ShortPrefabName + ")", true);
			player.stats.combat.LogInvalid(player, this, "reload_type");
			return;
		}
		if (!this.reloadStarted)
		{
			global::AntiHack.Log(player, global::AntiHackType.ReloadHack, "Fractional reload request skipped (" + base.ShortPrefabName + ")", true);
			player.stats.combat.LogInvalid(player, this, "reload_skip");
			this.reloadStarted = false;
			this.reloadFinished = false;
			return;
		}
		if (this.GetReloadIdle() > 3f)
		{
			global::AntiHack.Log(player, global::AntiHackType.ReloadHack, string.Concat(new string[]
			{
				"T+",
				this.GetReloadIdle().ToString(),
				"s (",
				base.ShortPrefabName,
				")"
			}), true);
			player.stats.combat.LogInvalid(player, this, "reload_time");
			this.reloadStarted = false;
			this.reloadFinished = false;
			return;
		}
		if (UnityEngine.Time.unscaledTime < this.startReloadTime + this.reloadStartDuration)
		{
			global::AntiHack.Log(player, global::AntiHackType.ReloadHack, "Fractional reload too early (" + base.ShortPrefabName + ")", true);
			player.stats.combat.LogInvalid(player, this, "reload_fraction_too_early");
			this.reloadStarted = false;
			this.reloadFinished = false;
		}
		if (UnityEngine.Time.unscaledTime < this.startReloadTime + this.reloadStartDuration + (float)this.fractionalInsertCounter * this.reloadFractionDuration)
		{
			global::AntiHack.Log(player, global::AntiHackType.ReloadHack, "Fractional reload rate too high (" + base.ShortPrefabName + ")", true);
			player.stats.combat.LogInvalid(player, this, "reload_fraction_rate");
			this.reloadStarted = false;
			this.reloadFinished = false;
			return;
		}
		this.fractionalInsertCounter++;
		if (this.primaryMagazine.contents < this.primaryMagazine.capacity)
		{
			this.TryReloadMagazine(player.inventory, 1);
		}
	}

	// Token: 0x06001876 RID: 6262 RVA: 0x00093D78 File Offset: 0x00091F78
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsActiveItem]
	private void Reload(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!base.VerifyClientRPC(player))
		{
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			this.reloadStarted = false;
			this.reloadFinished = false;
			return;
		}
		if (!this.reloadStarted)
		{
			global::AntiHack.Log(player, global::AntiHackType.ReloadHack, "Request skipped (" + base.ShortPrefabName + ")", true);
			player.stats.combat.LogInvalid(player, this, "reload_skip");
			this.reloadStarted = false;
			this.reloadFinished = false;
			return;
		}
		if (!this.fractionalReload)
		{
			if (this.GetReloadCooldown() > 1f)
			{
				global::AntiHack.Log(player, global::AntiHackType.ReloadHack, string.Concat(new string[]
				{
					"T-",
					this.GetReloadCooldown().ToString(),
					"s (",
					base.ShortPrefabName,
					")"
				}), true);
				player.stats.combat.LogInvalid(player, this, "reload_time");
				this.reloadStarted = false;
				this.reloadFinished = false;
				return;
			}
			if (this.GetReloadIdle() > 1.5f)
			{
				global::AntiHack.Log(player, global::AntiHackType.ReloadHack, string.Concat(new string[]
				{
					"T+",
					this.GetReloadIdle().ToString(),
					"s (",
					base.ShortPrefabName,
					")"
				}), true);
				player.stats.combat.LogInvalid(player, this, "reload_time");
				this.reloadStarted = false;
				this.reloadFinished = false;
				return;
			}
		}
		if (this.fractionalReload)
		{
			this.ResetReloadCooldown();
			base.UpdateShieldState(true);
		}
		this.reloadStarted = false;
		this.reloadFinished = true;
		if (!this.fractionalReload)
		{
			this.TryReloadMagazine(player.inventory, -1);
		}
	}

	// Token: 0x06001877 RID: 6263 RVA: 0x00093F2C File Offset: 0x0009212C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server.IsActiveItem]
	private void CLProject(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!this.VerifyClientAttack(player))
		{
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			return;
		}
		if (this.reloadFinished && this.HasReloadCooldown())
		{
			global::AntiHack.Log(player, global::AntiHackType.ProjectileHack, "Reloading (" + base.ShortPrefabName + ")", true);
			player.stats.combat.LogInvalid(player, this, "reload_cooldown");
			return;
		}
		this.reloadStarted = false;
		this.reloadFinished = false;
		if (this.primaryMagazine.contents <= 0 && !base.UsingInfiniteAmmoCheat)
		{
			global::AntiHack.Log(player, global::AntiHackType.ProjectileHack, "Project magazine empty (" + base.ShortPrefabName + ")", true);
			player.stats.combat.LogInvalid(player, this, "magazine_empty_project");
			return;
		}
		global::ItemDefinition primaryMagazineAmmo = this.PrimaryMagazineAmmo;
		using (ProjectileShoot projectileShoot = msg.read.Proto<ProjectileShoot>(null))
		{
			if (primaryMagazineAmmo.itemid != projectileShoot.ammoType)
			{
				global::AntiHack.Log(player, global::AntiHackType.ProjectileHack, "Ammo mismatch (" + base.ShortPrefabName + ")", true);
				player.stats.combat.LogInvalid(player, this, "ammo_mismatch");
			}
			else
			{
				if (!base.UsingInfiniteAmmoCheat)
				{
					this.ModifyAmmoCount(-1);
				}
				global::ItemModProjectile component = primaryMagazineAmmo.GetComponent<global::ItemModProjectile>();
				if (component == null)
				{
					global::AntiHack.Log(player, global::AntiHackType.ProjectileHack, "Item mod not found (" + base.ShortPrefabName + ")", true);
					player.stats.combat.LogInvalid(player, this, "mod_missing");
				}
				else if (projectileShoot.projectiles.Count > component.numProjectiles)
				{
					global::AntiHack.Log(player, global::AntiHackType.ProjectileHack, "Count mismatch (" + base.ShortPrefabName + ")", true);
					player.stats.combat.LogInvalid(player, this, "count_mismatch");
				}
				else
				{
					Interface.CallHook("OnWeaponFired", this, msg.player, component, projectileShoot);
					if (!player.InGesture)
					{
						base.SignalBroadcast(global::BaseEntity.Signal.Attack, string.Empty, msg.connection, this.GetAttackEffect(), this.maxAttackEffectDistance);
						player.CleanupExpiredProjectiles();
						Guid projectileGroupId = Guid.NewGuid();
						foreach (ProjectileShoot.Projectile projectile in projectileShoot.projectiles)
						{
							if (player.HasFiredProjectile(projectile.projectileID))
							{
								global::AntiHack.Log(player, global::AntiHackType.ProjectileHack, "Duplicate ID (" + projectile.projectileID.ToString() + ")", true);
								player.stats.combat.LogInvalid(player, this, "duplicate_id");
							}
							else
							{
								Vector3 positionOffset = Vector3.zero;
								if (ConVar.AntiHack.projectile_positionoffset && (player.isMounted || player.HasParent()))
								{
									if (!base.ValidateEyePos(player, projectile.startPos, false))
									{
										continue;
									}
									Vector3 position = player.eyes.position;
									positionOffset = position - projectile.startPos;
									projectile.startPos = position;
								}
								else if (!base.ValidateEyePos(player, projectile.startPos, true))
								{
									continue;
								}
								player.NoteFiredProjectile(projectile.projectileID, projectile.startPos, projectile.startVel, this, primaryMagazineAmmo, projectileGroupId, positionOffset, null);
								if (!player.limitNetworking)
								{
									this.CreateProjectileEffectClientside(component.GetOverrideProjectile(this).resourcePath, projectile.startPos, projectile.startVel, projectile.seed, msg.connection, this.IsSilenced(), false, null, 0f);
								}
							}
						}
						player.MakeNoise(player.transform.position, global::BaseCombatEntity.ActionVolume.Loud);
						SingletonComponent<Rust.Ai.Gen2.NpcNoiseManager>.Instance.OnWeaponShot(player, this);
						player.stats.Add(component.category + "_fired", projectileShoot.projectiles.Count, (global::Stats)5);
						player.LifeStoryShotFired(this);
						base.StartAttackCooldown(this.ScaleRepeatDelay(this.repeatDelay) + this.animationDelay);
						player.MarkHostileFor(60f);
						this.UpdateItemCondition();
						this.DidAttackServerside();
						global::BaseMountable mounted = player.GetMounted();
						if (mounted != null)
						{
							mounted.OnWeaponFired(this);
						}
						global::EACServer.LogPlayerUseWeapon(player, this);
					}
				}
			}
		}
	}

	// Token: 0x1700014C RID: 332
	// (get) Token: 0x06001878 RID: 6264 RVA: 0x0009436C File Offset: 0x0009256C
	protected virtual global::ItemDefinition PrimaryMagazineAmmo
	{
		get
		{
			return this.primaryMagazine.ammoType;
		}
	}

	// Token: 0x06001879 RID: 6265 RVA: 0x0009437C File Offset: 0x0009257C
	public void CreateProjectileEffectClientside(string prefabName, Vector3 pos, Vector3 velocity, int seed, Connection sourceConnection, bool silenced = false, bool forceClientsideEffects = false, List<Connection> targets = null, float distanceOverride = 0f)
	{
		if (Interface.CallHook("OnClientProjectileEffectCreate", sourceConnection, this, prefabName) != null)
		{
			return;
		}
		global::Effect effect = global::BaseProjectile.reusableInstance;
		effect.Init(global::Effect.Type.Projectile, pos, velocity, sourceConnection);
		effect.scale = (silenced ? 0f : 1f);
		if (forceClientsideEffects)
		{
			effect.scale = 2f;
		}
		effect.pooledString = prefabName;
		effect.number = seed;
		effect.targets = targets;
		effect.distanceOverride = distanceOverride;
		global::EffectNetwork.Send(effect);
	}

	// Token: 0x0600187A RID: 6266 RVA: 0x000943F8 File Offset: 0x000925F8
	public void UpdateItemCondition()
	{
		global::Item ownerItem = base.GetOwnerItem();
		if (ownerItem == null)
		{
			return;
		}
		float barrelConditionLoss = this.primaryMagazine.ammoType.GetComponent<global::ItemModProjectile>().barrelConditionLoss;
		float num = 0.25f;
		bool usingInfiniteAmmoCheat = base.UsingInfiniteAmmoCheat;
		if (!usingInfiniteAmmoCheat)
		{
			ownerItem.LoseCondition(num + barrelConditionLoss);
		}
		if (ownerItem.contents != null && ownerItem.contents.itemList != null)
		{
			for (int i = ownerItem.contents.itemList.Count - 1; i >= 0; i--)
			{
				global::Item item = ownerItem.contents.itemList[i];
				if (item != null && !usingInfiniteAmmoCheat)
				{
					float num2 = 1f;
					global::ProjectileWeaponMod projectileWeaponMod = item.GetHeldEntity() as global::ProjectileWeaponMod;
					if (projectileWeaponMod != null)
					{
						num2 = projectileWeaponMod.ConditionLossMultiplier;
					}
					item.LoseCondition((num + barrelConditionLoss) * num2);
				}
			}
		}
	}

	// Token: 0x0600187B RID: 6267 RVA: 0x000944C8 File Offset: 0x000926C8
	public bool IsSilenced()
	{
		if (this.children != null)
		{
			foreach (global::BaseEntity baseEntity in this.children)
			{
				global::ProjectileWeaponMod projectileWeaponMod = baseEntity as global::ProjectileWeaponMod;
				if (projectileWeaponMod != null && projectileWeaponMod.isSilencer && !projectileWeaponMod.IsBroken())
				{
					return true;
				}
			}
			return false;
		}
		return false;
	}

	// Token: 0x0600187C RID: 6268 RVA: 0x00094544 File Offset: 0x00092744
	public bool AllowsPingUsage()
	{
		using (TimeWarning.New("AllowsPingUsage", 0))
		{
			if (this.children != null)
			{
				foreach (global::BaseEntity baseEntity in this.children)
				{
					global::ProjectileWeaponMod projectileWeaponMod = baseEntity as global::ProjectileWeaponMod;
					if (projectileWeaponMod != null && projectileWeaponMod.allowPings && !projectileWeaponMod.IsBroken())
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x0600187D RID: 6269 RVA: 0x000945E4 File Offset: 0x000927E4
	public string GetAttackEffectAdditive()
	{
		string result = "";
		if (this.children != null)
		{
			foreach (global::BaseEntity baseEntity in this.children)
			{
				global::ProjectileWeaponMod projectileWeaponMod = baseEntity as global::ProjectileWeaponMod;
				if (!(projectileWeaponMod == null) && projectileWeaponMod.additiveEffect.isValid)
				{
					result = projectileWeaponMod.additiveEffect.resourcePath;
					break;
				}
			}
		}
		return result;
	}

	// Token: 0x0600187E RID: 6270 RVA: 0x00094668 File Offset: 0x00092868
	protected string GetAttackEffect()
	{
		string resourcePath = this.attackFX.resourcePath;
		if (this.primaryMagazine.ammoType != null)
		{
			global::ItemModProjectile component = this.primaryMagazine.ammoType.GetComponent<global::ItemModProjectile>();
			if (component.attackEffectOverride.isValid)
			{
				resourcePath = component.attackEffectOverride.resourcePath;
			}
		}
		if (this.children != null)
		{
			foreach (global::BaseEntity baseEntity in this.children)
			{
				global::ProjectileWeaponMod projectileWeaponMod = baseEntity as global::ProjectileWeaponMod;
				if (!(projectileWeaponMod == null))
				{
					if (projectileWeaponMod.isSilencer)
					{
						resourcePath = projectileWeaponMod.defaultSilencerEffect.resourcePath;
						if (!this.silencedAttack.isValid)
						{
							break;
						}
						resourcePath = this.silencedAttack.resourcePath;
						GameObject gameObject = this.silencedAttack.Get();
						global::EffectSilencerSelect effectSilencerSelect;
						global::GameObjectRef gameObjectRef;
						if (gameObject != null && gameObject.TryGetComponent<global::EffectSilencerSelect>(out effectSilencerSelect) && effectSilencerSelect.GetEffectForSilencerType(projectileWeaponMod.silencerType, out gameObjectRef))
						{
							resourcePath = gameObjectRef.resourcePath;
							break;
						}
						break;
					}
					else if (projectileWeaponMod.isMuzzleBrake)
					{
						if (this.muzzleBrakeAttack.isValid)
						{
							resourcePath = this.muzzleBrakeAttack.resourcePath;
							break;
						}
						break;
					}
				}
			}
		}
		return resourcePath;
	}

	// Token: 0x0600187F RID: 6271 RVA: 0x000947B0 File Offset: 0x000929B0
	public override bool CanUseNetworkCache(Connection sendingTo)
	{
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (ownerPlayer == null || ownerPlayer.net == null)
		{
			return true;
		}
		if (ownerPlayer.IsBeingSpectated)
		{
			return false;
		}
		Connection connection = ownerPlayer.net.connection;
		return sendingTo == null || connection == null || sendingTo != connection;
	}

	// Token: 0x06001880 RID: 6272 RVA: 0x000947FC File Offset: 0x000929FC
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.baseProjectile = Facepunch.Pool.Get<ProtoBuf.BaseProjectile>();
		if (info.forDisk || info.SendingTo(base.GetOwnerConnection()) || this.ForceSendMagazine(info))
		{
			info.msg.baseProjectile.primaryMagazine = this.primaryMagazine.Save();
		}
	}

	// Token: 0x06001881 RID: 6273 RVA: 0x0009485C File Offset: 0x00092A5C
	public unsafe virtual bool ForceSendMagazine(global::BaseNetworkable.SaveInfo saveInfo)
	{
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (ownerPlayer && ownerPlayer.IsBeingSpectated)
		{
			ReadOnlySpan<global::BasePlayer> spectators = ownerPlayer.GetSpectators();
			for (int i = 0; i < spectators.Length; i++)
			{
				if (spectators[i]->net.connection == saveInfo.forConnection)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06001882 RID: 6274 RVA: 0x000948B8 File Offset: 0x00092AB8
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.baseProjectile != null && info.msg.baseProjectile.primaryMagazine != null)
		{
			this.primaryMagazine.Load(info.msg.baseProjectile.primaryMagazine);
		}
	}

	// Token: 0x06001885 RID: 6277 RVA: 0x00094A90 File Offset: 0x00092C90
	[CompilerGenerated]
	internal static void <ServerUse>g__ProcessHit|92_0(global::HitInfo info, global::ItemModProjectile ammoInfo)
	{
		if (!info.Weapon.IsValid())
		{
			return;
		}
		if (!info.HitEntity.IsValid())
		{
			return;
		}
		info.HitEntity.OnAttacked(info);
		ammoInfo.ServerProjectileHit(info);
		ammoInfo.ServerProjectileHitEntity(info);
		global::Shield shield = info.HitEntity as global::Shield;
		if (info.HitEntity is global::BasePlayer || info.HitEntity is global::BaseNpc || shield != null)
		{
			info.HitPositionLocal = info.HitEntity.transform.InverseTransformPoint(info.HitPositionWorld);
			info.HitNormalLocal = info.HitEntity.transform.InverseTransformDirection(info.HitNormalWorld);
			info.HitMaterial = global::StringPool.Get((shield != null) ? shield.GetHitMaterialString() : "Flesh");
			global::Effect.server.ImpactEffect(info, null);
		}
	}

	// Token: 0x04000994 RID: 2452
	[Header("NPC Info")]
	public float NoiseRadius = 100f;

	// Token: 0x04000995 RID: 2453
	[Header("Projectile")]
	public float damageScale = 1f;

	// Token: 0x04000996 RID: 2454
	public float distanceScale = 1f;

	// Token: 0x04000997 RID: 2455
	public float projectileVelocityScale = 1f;

	// Token: 0x04000998 RID: 2456
	public bool automatic;

	// Token: 0x04000999 RID: 2457
	public bool usableByTurret = true;

	// Token: 0x0400099A RID: 2458
	[Tooltip("Final damage is scaled by this amount before being applied to a target when this weapon is mounted to a turret")]
	public float turretDamageScale = 0.35f;

	// Token: 0x0400099B RID: 2459
	public bool largeTurretWeapon;

	// Token: 0x0400099C RID: 2460
	public float turretReloadDurationOverride = -1f;

	// Token: 0x0400099D RID: 2461
	[Tooltip("How far away this attack effect can be heard")]
	[Header("Effects")]
	public float maxAttackEffectDistance = 400f;

	// Token: 0x0400099E RID: 2462
	public global::GameObjectRef attackFX;

	// Token: 0x0400099F RID: 2463
	public global::GameObjectRef silencedAttack;

	// Token: 0x040009A0 RID: 2464
	public global::GameObjectRef muzzleBrakeAttack;

	// Token: 0x040009A1 RID: 2465
	public global::SoundDefinition fireModeSound;

	// Token: 0x040009A2 RID: 2466
	public Transform MuzzlePoint;

	// Token: 0x040009A3 RID: 2467
	[Header("Reloading")]
	public float reloadTime = 1f;

	// Token: 0x040009A4 RID: 2468
	public bool canUnloadAmmo = true;

	// Token: 0x040009A5 RID: 2469
	public global::BaseProjectile.Magazine primaryMagazine;

	// Token: 0x040009A6 RID: 2470
	public bool fractionalReload;

	// Token: 0x040009A7 RID: 2471
	public float reloadStartDuration;

	// Token: 0x040009A8 RID: 2472
	public float reloadFractionDuration;

	// Token: 0x040009A9 RID: 2473
	public float reloadEndDuration;

	// Token: 0x040009AA RID: 2474
	public float alternateDryFireRate;

	// Token: 0x040009AB RID: 2475
	public bool sendReloadSignalFromServer;

	// Token: 0x040009AC RID: 2476
	[Header("Recoil")]
	public float aimSway = 3f;

	// Token: 0x040009AD RID: 2477
	public float aimSwaySpeed = 1f;

	// Token: 0x040009AE RID: 2478
	public global::RecoilProperties recoil;

	// Token: 0x040009AF RID: 2479
	[Header("Aim Cone")]
	public AnimationCurve aimconeCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 1f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x040009B0 RID: 2480
	public float aimCone;

	// Token: 0x040009B1 RID: 2481
	public float hipAimCone = 1.8f;

	// Token: 0x040009B2 RID: 2482
	public float aimconePenaltyPerShot;

	// Token: 0x040009B3 RID: 2483
	public float aimConePenaltyMax;

	// Token: 0x040009B4 RID: 2484
	public float aimconePenaltyRecoverTime = 0.1f;

	// Token: 0x040009B5 RID: 2485
	public float aimconePenaltyRecoverDelay = 0.1f;

	// Token: 0x040009B6 RID: 2486
	public float stancePenaltyScale = 1f;

	// Token: 0x040009B7 RID: 2487
	[Header("Iconsights")]
	public bool hasADS = true;

	// Token: 0x040009B8 RID: 2488
	public bool noAimingWhileCycling;

	// Token: 0x040009B9 RID: 2489
	public bool manualCycle;

	// Token: 0x040009BA RID: 2490
	public global::BaseProjectile.WeaponCrosshairSettings CrosshairSettings;

	// Token: 0x040009BB RID: 2491
	[NonSerialized]
	protected bool needsCycle;

	// Token: 0x040009BC RID: 2492
	[NonSerialized]
	protected bool isCycling;

	// Token: 0x040009BD RID: 2493
	[NonSerialized]
	public bool aiming;

	// Token: 0x040009BE RID: 2494
	[Header("Burst Information")]
	public bool isBurstWeapon;

	// Token: 0x040009BF RID: 2495
	public bool canChangeFireModes = true;

	// Token: 0x040009C0 RID: 2496
	public bool defaultOn = true;

	// Token: 0x040009C1 RID: 2497
	public float internalBurstRecoilScale = 0.8f;

	// Token: 0x040009C2 RID: 2498
	public float internalBurstFireRateScale = 0.8f;

	// Token: 0x040009C3 RID: 2499
	public float internalBurstAimConeScale = 0.8f;

	// Token: 0x040009C4 RID: 2500
	public float resetDuration = 0.3f;

	// Token: 0x040009C5 RID: 2501
	public int numShotsFired;

	// Token: 0x040009C6 RID: 2502
	public const float maxDistance = 300f;

	// Token: 0x040009C7 RID: 2503
	[NonSerialized]
	private global::EncryptedValue<float> nextReloadTime = float.NegativeInfinity;

	// Token: 0x040009C8 RID: 2504
	[NonSerialized]
	private global::EncryptedValue<float> startReloadTime = float.NegativeInfinity;

	// Token: 0x040009C9 RID: 2505
	private float lastReloadTime = -10f;

	// Token: 0x040009CA RID: 2506
	private bool modsChangedInitialized;

	// Token: 0x040009CB RID: 2507
	private float stancePenalty;

	// Token: 0x040009CC RID: 2508
	private float aimconePenalty;

	// Token: 0x040009CD RID: 2509
	private uint cachedModHash;

	// Token: 0x040009CE RID: 2510
	private float sightAimConeScale = 1f;

	// Token: 0x040009CF RID: 2511
	private float sightAimConeOffset;

	// Token: 0x040009D0 RID: 2512
	private float hipAimConeScale = 1f;

	// Token: 0x040009D1 RID: 2513
	private float hipAimConeOffset;

	// Token: 0x040009D2 RID: 2514
	protected bool reloadStarted;

	// Token: 0x040009D3 RID: 2515
	protected bool reloadFinished;

	// Token: 0x040009D4 RID: 2516
	private int fractionalInsertCounter;

	// Token: 0x040009D5 RID: 2517
	private static readonly global::Effect reusableInstance = new global::Effect();

	// Token: 0x02000138 RID: 312
	[Serializable]
	public class Magazine
	{
		// Token: 0x06001886 RID: 6278 RVA: 0x00094B64 File Offset: 0x00092D64
		public void ServerInit()
		{
			if (this.definition.builtInSize > 0)
			{
				this.capacity = this.definition.builtInSize;
			}
		}

		// Token: 0x06001887 RID: 6279 RVA: 0x00094B88 File Offset: 0x00092D88
		public ProtoBuf.Magazine Save()
		{
			ProtoBuf.Magazine magazine = Facepunch.Pool.Get<ProtoBuf.Magazine>();
			if (this.ammoType == null)
			{
				magazine.capacity = this.capacity;
				magazine.contents = 0;
				magazine.ammoType = 0;
			}
			else
			{
				magazine.capacity = this.capacity;
				magazine.contents = this.contents;
				magazine.ammoType = this.ammoType.itemid;
			}
			return magazine;
		}

		// Token: 0x06001888 RID: 6280 RVA: 0x00094BF0 File Offset: 0x00092DF0
		public void Load(ProtoBuf.Magazine mag)
		{
			this.contents = mag.contents;
			this.capacity = mag.capacity;
			this.ammoType = global::ItemManager.FindItemDefinition(mag.ammoType);
		}

		// Token: 0x06001889 RID: 6281 RVA: 0x00094C1C File Offset: 0x00092E1C
		public bool CanReload(global::IAmmoContainer ammoSource)
		{
			return this.contents < this.capacity && ammoSource.HasAmmo(this.definition.ammoTypes);
		}

		// Token: 0x040009D6 RID: 2518
		public global::BaseProjectile.Magazine.Definition definition;

		// Token: 0x040009D7 RID: 2519
		public int capacity;

		// Token: 0x040009D8 RID: 2520
		public int contents;

		// Token: 0x040009D9 RID: 2521
		[global::ItemSelector]
		public global::ItemDefinition ammoType;

		// Token: 0x040009DA RID: 2522
		public bool allowPlayerReloading = true;

		// Token: 0x040009DB RID: 2523
		public bool allowAmmoSwitching = true;

		// Token: 0x02000139 RID: 313
		[Serializable]
		public struct Definition
		{
			// Token: 0x040009DC RID: 2524
			[Tooltip("Set to 0 to not use inbuilt mag")]
			public int builtInSize;

			// Token: 0x040009DD RID: 2525
			[global::InspectorFlags]
			[Tooltip("If using inbuilt mag, will accept these types of ammo")]
			public AmmoTypes ammoTypes;
		}
	}

	// Token: 0x0200013A RID: 314
	public enum WeaponCrosshairSettings
	{
		// Token: 0x040009DF RID: 2527
		Standard,
		// Token: 0x040009E0 RID: 2528
		StandardWithAiming,
		// Token: 0x040009E1 RID: 2529
		StandardWithReloading,
		// Token: 0x040009E2 RID: 2530
		StandardWithAimingAndReloading,
		// Token: 0x040009E3 RID: 2531
		Always
	}

	// Token: 0x0200013B RID: 315
	public static class BaseProjectileFlags
	{
		// Token: 0x040009E4 RID: 2532
		public const global::BaseEntity.Flags BurstToggle = global::BaseEntity.Flags.Reserved6;
	}
}
