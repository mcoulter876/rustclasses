using System;
using System.Collections.Generic;
using System.Linq;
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

// Token: 0x020000A6 RID: 166
public class BaseCombatEntity : global::BaseEntity
{
	// Token: 0x06001084 RID: 4228 RVA: 0x00059BAC File Offset: 0x00057DAC
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("BaseCombatEntity.OnRpcMessage", 0))
		{
			if (rpc == 1191093595U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_PickupStart ");
				}
				using (TimeWarning.New("RPC_PickupStart", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(1191093595U, "RPC_PickupStart", this, player, 3f, false))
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
							this.RPC_PickupStart(rpc2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_PickupStart", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001085 RID: 4229 RVA: 0x00059D60 File Offset: 0x00057F60
	public virtual void TryDropCorpse(global::HitInfo info)
	{
		if (this.ShouldDropDeployableCorpse(info))
		{
			this.DropDeployableCorpse(base.OwnerID);
		}
	}

	// Token: 0x06001086 RID: 4230 RVA: 0x00059D78 File Offset: 0x00057F78
	public virtual bool ShouldDropDeployableCorpse(global::HitInfo info)
	{
		if (info == null)
		{
			return this.ShouldDropDeployableCorpse(null, Rust.DamageType.Generic);
		}
		return this.ShouldDropDeployableCorpse(info.InitiatorPlayer, info.damageTypes.GetMajorityDamageType());
	}

	// Token: 0x06001087 RID: 4231 RVA: 0x00059DA0 File Offset: 0x00057FA0
	public virtual bool ShouldDropDeployableCorpse(global::BaseEntity lastAttackerEnt, Rust.DamageType damageType)
	{
		if (!global::StorageContainer.dropCorpseOnDeath)
		{
			return false;
		}
		if (!this.spawnDeployableCorpseOnDeath)
		{
			return false;
		}
		if (damageType == Rust.DamageType.Decay)
		{
			return false;
		}
		if (base.HasParent() && this.parentEntity.Get(true) is global::PlayerBoat)
		{
			return false;
		}
		bool result;
		using (PooledList<global::BaseEntity> pooledList = Facepunch.Pool.Get<PooledList<global::BaseEntity>>())
		{
			global::Vis.Entities<global::BaseEntity>(base.transform.position, 1f, pooledList, 134217728, QueryTriggerInteraction.Collide);
			using (List<global::BaseEntity>.Enumerator enumerator = pooledList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current is global::BoatBuildingBlock)
					{
						return false;
					}
				}
			}
			if (lastAttackerEnt != null)
			{
				global::BasePlayer basePlayer = lastAttackerEnt as global::BasePlayer;
				if (basePlayer != null && (basePlayer.userID == base.OwnerID || basePlayer.IsBuildingAuthed(base.transform.position, base.transform.rotation, this.bounds)))
				{
					return false;
				}
			}
			foreach (global::EntityComponentBase entityComponentBase in base.Components)
			{
				global::GroundWatch groundWatch = entityComponentBase as global::GroundWatch;
				if (groundWatch != null)
				{
					if (groundWatch.cachedGround.IsRealNull())
					{
						break;
					}
					if (groundWatch.cachedGround.lastDamage == Rust.DamageType.Decay)
					{
						return false;
					}
					global::BaseEntity baseEntity = groundWatch.cachedGround.lastAttacker;
					global::BasePlayer basePlayer2 = (baseEntity != null) ? baseEntity.ToPlayer() : null;
					if (basePlayer2 != null && (basePlayer2.userID == base.OwnerID || basePlayer2.IsBuildingAuthed(base.transform.position, base.transform.rotation, this.bounds)))
					{
						return false;
					}
					break;
				}
			}
			result = true;
		}
		return result;
	}

	// Token: 0x06001088 RID: 4232 RVA: 0x00059FB8 File Offset: 0x000581B8
	public void DropDeployableCorpse(ulong owner)
	{
		if (!this.deployableCorpsePrefab.isValid)
		{
			return;
		}
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.deployableCorpsePrefab.resourcePath, base.transform.position, base.transform.rotation, true);
		if (baseEntity == null)
		{
			return;
		}
		if (base.HasParent())
		{
			baseEntity.SetParent(base.GetParentEntity(), true, false);
		}
		baseEntity.OwnerID = owner;
		baseEntity.skinID = this.skinID;
		if (baseEntity != null)
		{
			baseEntity.Spawn();
		}
		global::ContainerCorpse containerCorpse = baseEntity as global::ContainerCorpse;
		if (containerCorpse != null)
		{
			global::BaseLock baseLock = base.GetSlot(global::BaseEntity.Slot.Lock) as global::BaseLock;
			if (baseLock != null)
			{
				containerCorpse.SaveLock(baseLock);
			}
			containerCorpse.timePlaced = this.GetNetworkTime();
		}
		this.OnDeployableCorpseSpawned(baseEntity);
	}

	// Token: 0x06001089 RID: 4233 RVA: 0x0005A078 File Offset: 0x00058278
	public virtual void OnDeployableCorpseSpawned(global::BaseEntity corpse)
	{
	}

	// Token: 0x0600108A RID: 4234 RVA: 0x0005A07C File Offset: 0x0005827C
	public override void AdminKill()
	{
		this.TryDropCorpse(null);
		base.AdminKill();
	}

	// Token: 0x0600108B RID: 4235 RVA: 0x0005A08C File Offset: 0x0005828C
	public virtual bool IsDead()
	{
		return this.lifestate == global::BaseCombatEntity.LifeState.Dead;
	}

	// Token: 0x0600108C RID: 4236 RVA: 0x0005A098 File Offset: 0x00058298
	public virtual bool IsAlive()
	{
		return this.lifestate == global::BaseCombatEntity.LifeState.Alive;
	}

	// Token: 0x0600108D RID: 4237 RVA: 0x0005A0A4 File Offset: 0x000582A4
	public global::BaseCombatEntity.Faction GetFaction()
	{
		return this.faction;
	}

	// Token: 0x0600108E RID: 4238 RVA: 0x0005A0AC File Offset: 0x000582AC
	public virtual bool IsFriendly(global::BaseCombatEntity other)
	{
		return false;
	}

	// Token: 0x1700008E RID: 142
	// (get) Token: 0x0600108F RID: 4239 RVA: 0x0005A0B0 File Offset: 0x000582B0
	public float SecondsSinceAttacked
	{
		get
		{
			if (base.isServer)
			{
				return UnityEngine.Time.time - this.lastAttackedTime;
			}
			return UnityEngine.Time.time - this.clientLastAttackedTime;
		}
	}

	// Token: 0x1700008F RID: 143
	// (get) Token: 0x06001090 RID: 4240 RVA: 0x0005A0D4 File Offset: 0x000582D4
	// (set) Token: 0x06001091 RID: 4241 RVA: 0x0005A0DC File Offset: 0x000582DC
	public Vector3 LastAttackedDir { get; set; }

	// Token: 0x17000090 RID: 144
	// (get) Token: 0x06001092 RID: 4242 RVA: 0x0005A0E8 File Offset: 0x000582E8
	public float SecondsSinceDealtDamage
	{
		get
		{
			return UnityEngine.Time.time - this.lastDealtDamageTime;
		}
	}

	// Token: 0x17000091 RID: 145
	// (get) Token: 0x06001093 RID: 4243 RVA: 0x0005A0F8 File Offset: 0x000582F8
	public float healthFraction
	{
		get
		{
			return this.Health() / this.MaxHealth();
		}
	}

	// Token: 0x06001094 RID: 4244 RVA: 0x0005A108 File Offset: 0x00058308
	public override void ResetState()
	{
		base.ResetState();
		this.health = this.MaxHealth();
		this.maxHealthOverride = 0f;
		if (base.isServer)
		{
			this.lastAttackedTime = float.NegativeInfinity;
			this.lastDealtDamageTime = float.NegativeInfinity;
		}
	}

	// Token: 0x06001095 RID: 4245 RVA: 0x0005A148 File Offset: 0x00058348
	public override void DestroyShared()
	{
		base.DestroyShared();
		if (base.isServer)
		{
			global::PlayerBoat playerBoat = this as global::PlayerBoat;
			if (playerBoat != null && playerBoat.KilledForEditMode)
			{
				return;
			}
			this.UpdateSurroundingsOnDestroy();
		}
	}

	// Token: 0x06001096 RID: 4246 RVA: 0x0005A17C File Offset: 0x0005837C
	public virtual float GetThreatLevel()
	{
		return 0f;
	}

	// Token: 0x06001097 RID: 4247 RVA: 0x0005A184 File Offset: 0x00058384
	public override float PenetrationResistance(global::HitInfo info)
	{
		if (!this.baseProtection)
		{
			return 100f;
		}
		return this.baseProtection.density;
	}

	// Token: 0x06001098 RID: 4248 RVA: 0x0005A1A4 File Offset: 0x000583A4
	public virtual void ScaleDamage(global::HitInfo info)
	{
		if (info.UseProtection && this.baseProtection != null)
		{
			this.baseProtection.Scale(info.damageTypes, 1f);
		}
	}

	// Token: 0x06001099 RID: 4249 RVA: 0x0005A1D4 File Offset: 0x000583D4
	public global::HitArea SkeletonLookup(uint boneID)
	{
		if (this.skeletonProperties == null)
		{
			return (global::HitArea)-1;
		}
		global::SkeletonProperties.BoneProperty boneProperty = this.skeletonProperties.FindBone(boneID);
		if (boneProperty == null)
		{
			return (global::HitArea)-1;
		}
		return boneProperty.area;
	}

	// Token: 0x0600109A RID: 4250 RVA: 0x0005A20C File Offset: 0x0005840C
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.baseCombat = Facepunch.Pool.Get<BaseCombat>();
		info.msg.baseCombat.state = (int)this.lifestate;
		info.msg.baseCombat.health = this.Health();
		info.msg.baseCombat.maxHealthOverride = this.maxHealthOverride;
		if (this.ItemOwnership.IsValid())
		{
			info.msg.ownership = Facepunch.Pool.Get<ItemOwnershipAmount>();
			info.msg.ownership.username = this.ItemOwnership.username;
			info.msg.ownership.reason = this.ItemOwnership.reason;
			info.msg.ownership.amount = this.ItemOwnership.amount;
		}
	}

	// Token: 0x0600109B RID: 4251 RVA: 0x0005A2E0 File Offset: 0x000584E0
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		if (this.Health() > this.MaxHealth())
		{
			this.health = this.MaxHealth();
		}
		if (float.IsNaN(this.Health()))
		{
			this.health = this.MaxHealth();
		}
	}

	// Token: 0x0600109C RID: 4252 RVA: 0x0005A31C File Offset: 0x0005851C
	public void SetJustAttacked()
	{
		this.lastAttackedTime = UnityEngine.Time.time;
		base.ClientRPC(global::RpcTarget.NetworkGroup("Client_SetJustAttacked"));
	}

	// Token: 0x0600109D RID: 4253 RVA: 0x0005A33C File Offset: 0x0005853C
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		if (base.isServer)
		{
			this.lifestate = global::BaseCombatEntity.LifeState.Alive;
		}
		if (info.msg.baseCombat != null)
		{
			this.lifestate = (global::BaseCombatEntity.LifeState)info.msg.baseCombat.state;
			this._health = info.msg.baseCombat.health;
			this.maxHealthOverride = info.msg.baseCombat.maxHealthOverride;
		}
		base.Load(info);
		if (info.msg.ownership != null)
		{
			this.ItemOwnership = new global::ItemOwnershipShare
			{
				username = info.msg.ownership.username,
				reason = info.msg.ownership.reason,
				amount = info.msg.ownership.amount
			};
		}
	}

	// Token: 0x17000092 RID: 146
	// (get) Token: 0x0600109E RID: 4254 RVA: 0x0005A410 File Offset: 0x00058610
	// (set) Token: 0x0600109F RID: 4255 RVA: 0x0005A418 File Offset: 0x00058618
	public float health
	{
		get
		{
			return this._health;
		}
		set
		{
			float health = this._health;
			this._health = Mathf.Clamp(value, 0f, this.MaxHealth());
			if (base.isServer && this._health != health)
			{
				this.OnHealthChanged(health, this._health);
			}
		}
	}

	// Token: 0x060010A0 RID: 4256 RVA: 0x0005A464 File Offset: 0x00058664
	public override float Health()
	{
		return this._health;
	}

	// Token: 0x060010A1 RID: 4257 RVA: 0x0005A46C File Offset: 0x0005866C
	public override float MaxHealth()
	{
		if (this.maxHealthOverride > 0f)
		{
			return this.maxHealthOverride;
		}
		return this._maxHealth;
	}

	// Token: 0x060010A2 RID: 4258 RVA: 0x0005A488 File Offset: 0x00058688
	public virtual float StartHealth()
	{
		return this.startHealth;
	}

	// Token: 0x060010A3 RID: 4259 RVA: 0x0005A490 File Offset: 0x00058690
	public virtual float StartMaxHealth()
	{
		return this.StartHealth();
	}

	// Token: 0x060010A4 RID: 4260 RVA: 0x0005A498 File Offset: 0x00058698
	public void SetMaxHealth(float newMax)
	{
		this._maxHealth = newMax;
		this._health = Mathf.Min(this._health, newMax);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x060010A5 RID: 4261 RVA: 0x0005A4BC File Offset: 0x000586BC
	public void OverrideMaxHealth(float value, bool sendNetworkUpdate = true, bool clampHealth = true)
	{
		this.maxHealthOverride = value;
		if (clampHealth && this.health > this.MaxHealth())
		{
			this.health = this.MaxHealth();
		}
		if (sendNetworkUpdate)
		{
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x060010A6 RID: 4262 RVA: 0x0005A4EC File Offset: 0x000586EC
	public void DoHitNotify(global::HitInfo info)
	{
		using (TimeWarning.New("DoHitNotify", 0))
		{
			if (this.sendsHitNotification && !(info.Initiator == null) && info.Initiator is global::BasePlayer && !(this == info.Initiator))
			{
				if (info.isHeadshot)
				{
					if (!(info.HitEntity is global::BasePlayer))
					{
						Rust.Ai.Gen2.ScientistNPC2 scientistNPC = info.HitEntity as Rust.Ai.Gen2.ScientistNPC2;
						if (scientistNPC == null || !scientistNPC.canBeHeadshot)
						{
							goto IL_70;
						}
					}
					return;
				}
				IL_70:
				if (UnityEngine.Time.frameCount != this.lastNotifyFrame)
				{
					this.lastNotifyFrame = UnityEngine.Time.frameCount;
					bool flag = info.Weapon is global::BaseMelee;
					if (base.isServer && (!flag || this.sendsMeleeHitNotification))
					{
						bool arg = info.Initiator.net.connection == info.Predicted;
						base.ClientRPC(global::RpcTarget.PlayerAndSpectators("HitNotify", info.Initiator as global::BasePlayer), arg);
					}
				}
			}
		}
	}

	// Token: 0x060010A7 RID: 4263 RVA: 0x0005A5F8 File Offset: 0x000587F8
	public bool OnAttacked(float amount, Rust.DamageType type, global::BaseEntity attacker = null, bool ignoreShield = true)
	{
		if (!ignoreShield && this.ProcessAngleBasedShieldDetection(amount, type, attacker))
		{
			return false;
		}
		global::HitInfo hitInfo = Facepunch.Pool.Get<global::HitInfo>();
		hitInfo.Init(attacker, this, type, amount, base.transform.position);
		this.OnAttacked(hitInfo);
		Facepunch.Pool.Free<global::HitInfo>(ref hitInfo);
		return true;
	}

	// Token: 0x060010A8 RID: 4264 RVA: 0x0005A640 File Offset: 0x00058840
	private bool ProcessAngleBasedShieldDetection(float amount, Rust.DamageType type, global::BaseEntity attacker)
	{
		global::BasePlayer basePlayer;
		global::Shield shield;
		if (attacker.IsValid() && this.ToNonNpcPlayer(out basePlayer) && basePlayer.GetActiveShield(out shield) && shield.IsBlocking())
		{
			Vector3 lhs = (attacker.transform.position - attacker.transform.forward * 1f - base.transform.position).NormalizeXZ();
			Vector3 rhs = basePlayer.eyes.BodyForward().NormalizeXZ();
			if (Vector3.Dot(lhs, rhs) > 0f)
			{
				global::HitInfo hitInfo = Facepunch.Pool.Get<global::HitInfo>();
				hitInfo.Init(attacker, shield, type, amount, base.transform.position);
				shield.OnAttacked(hitInfo);
				Facepunch.Pool.Free<global::HitInfo>(ref hitInfo);
				return true;
			}
		}
		return false;
	}

	// Token: 0x060010A9 RID: 4265 RVA: 0x0005A704 File Offset: 0x00058904
	public bool OnAttacked(global::HitInfo info, bool ignoreShield)
	{
		if (!ignoreShield && this.ProcessAngleBasedShieldDetection(info.damageTypes.Total(), info.damageTypes.GetMajorityDamageType(), info.Initiator))
		{
			return false;
		}
		this.OnAttacked(info);
		return true;
	}

	// Token: 0x060010AA RID: 4266 RVA: 0x0005A738 File Offset: 0x00058938
	public override void OnAttacked(global::HitInfo info)
	{
		using (TimeWarning.New("BaseCombatEntity.OnAttacked", 0))
		{
			if (base.Components != null)
			{
				for (int i = 0; i < base.Components.Count; i++)
				{
					if (!(base.Components[i] == null))
					{
						base.Components[i].OnAttacked(info);
					}
				}
			}
			if (!this.IsDead())
			{
				this.DoHitNotify(info);
			}
			if (base.isServer)
			{
				this.Hurt(info);
			}
		}
		base.OnAttacked(info);
	}

	// Token: 0x060010AB RID: 4267 RVA: 0x0005A7D8 File Offset: 0x000589D8
	public override void OnDeployed(global::BaseEntity parent, global::BasePlayer deployedBy, global::Item fromItem)
	{
		base.OnDeployed(parent, deployedBy, fromItem);
		if (fromItem != null && fromItem.HasItemOwnership())
		{
			this.ItemOwnership = fromItem.TakeOwnershipShare();
			return;
		}
		if (deployedBy != null)
		{
			this.ItemOwnership = new global::ItemOwnershipShare
			{
				username = deployedBy.displayName,
				amount = 1
			};
		}
	}

	// Token: 0x060010AC RID: 4268 RVA: 0x0005A834 File Offset: 0x00058A34
	protected virtual int GetPickupCount()
	{
		return this.pickup.itemCount;
	}

	// Token: 0x060010AD RID: 4269 RVA: 0x0005A844 File Offset: 0x00058A44
	protected virtual bool ShouldDisplayPickupOption(global::BasePlayer player)
	{
		bool flag2;
		bool flag = global::PlayerBoat.HasPermissionToPickup(player, this, out flag2);
		bool flag3 = this.pickup.enabled && (!this.pickup.requireBuildingPrivilege || player.CanBuild() || flag) && (!this.pickup.requireHammer || player.IsHoldingEntity<global::Hammer>()) && player != null && !player.IsInTutorial;
		if (flag3 && !flag && flag2)
		{
			flag3 = false;
		}
		if (flag3)
		{
			global::PickupVolume[] volumes = global::PrefabAttribute.server.FindAll<global::PickupVolume>(this.prefabID);
			if (global::PickupVolume.Check(base.transform.position, base.transform.rotation, volumes, this))
			{
				flag3 = false;
			}
		}
		return flag3;
	}

	// Token: 0x060010AE RID: 4270 RVA: 0x0005A8F8 File Offset: 0x00058AF8
	protected virtual bool CanCompletePickup(global::BasePlayer player)
	{
		object obj = Interface.CallHook("CanPickupEntity", player, this);
		return !(obj is bool) || (bool)obj;
	}

	// Token: 0x060010AF RID: 4271 RVA: 0x0005A924 File Offset: 0x00058B24
	public virtual void OnPickedUp(global::Item createdItem, global::BasePlayer player)
	{
		Interface.CallHook("OnEntityPickedUp", this, createdItem, player);
	}

	// Token: 0x060010B0 RID: 4272 RVA: 0x0005A934 File Offset: 0x00058B34
	public virtual void OnPickedUpPreItemMove(global::Item createdItem, global::BasePlayer player)
	{
	}

	// Token: 0x060010B1 RID: 4273 RVA: 0x0005A938 File Offset: 0x00058B38
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	private void RPC_PickupStart(global::BaseEntity.RPCMessage rpc)
	{
		this.pickupErrorToFormat = new ValueTuple<Translate.Phrase, Translate.Phrase>(null, null);
		if (!rpc.player.CanInteract())
		{
			return;
		}
		if (!this.ShouldDisplayPickupOption(rpc.player))
		{
			return;
		}
		if (this.CanCompletePickup(rpc.player))
		{
			global::Item item = global::ItemManager.Create(this.pickup.itemTarget, this.GetPickupCount(), this.skinID, true);
			if (this.ItemOwnership.IsValid())
			{
				item.SetItemOwnership(this.ItemOwnership);
			}
			else
			{
				item.SetItemOwnership(rpc.player, global::ItemOwnershipPhrases.PickedUp);
			}
			if (this.pickup.setConditionFromHealth && item.hasCondition)
			{
				item.conditionNormalized = Mathf.Clamp01(this.healthFraction - this.pickup.subtractCondition);
			}
			this.OnPickedUpPreItemMove(item, rpc.player);
			rpc.player.GiveItem(item, global::BaseEntity.GiveItemReason.PickedUp, global::GiveItemOptions.None);
			this.OnPickedUp(item, rpc.player);
			Facepunch.Rust.Analytics.Azure.OnEntityPickedUp(rpc.player, this);
			base.Kill(global::BaseNetworkable.DestroyMode.None);
			return;
		}
		if (this.pickupErrorToFormat.Item1 == null || this.pickupErrorToFormat.Item2 == null)
		{
			Debug.LogWarning(rpc.player.ToString() + " failed to pickup " + base.name + " but no valid error reason was given", this);
			return;
		}
		string token = this.pickupErrorToFormat.Item1.token;
		string token2 = this.pickupErrorToFormat.Item2.token;
		base.ClientRPC(global::RpcTarget.Player("Client_ShowFormattedErrorToast", rpc.player), token, token2);
	}

	// Token: 0x060010B2 RID: 4274 RVA: 0x0005AAB4 File Offset: 0x00058CB4
	public virtual List<global::ItemAmount> BuildCost()
	{
		if (this.repair.itemTarget == null)
		{
			return null;
		}
		global::ItemBlueprint itemBlueprint = global::ItemManager.FindBlueprint(this.repair.itemTarget);
		if (itemBlueprint == null)
		{
			return null;
		}
		return itemBlueprint.GetIngredients();
	}

	// Token: 0x060010B3 RID: 4275 RVA: 0x0005AAF8 File Offset: 0x00058CF8
	public virtual bool ShouldRepairViaParent()
	{
		return false;
	}

	// Token: 0x060010B4 RID: 4276 RVA: 0x0005AAFC File Offset: 0x00058CFC
	public virtual global::BaseCombatEntity GetRepairableParent()
	{
		return null;
	}

	// Token: 0x060010B5 RID: 4277 RVA: 0x0005AB00 File Offset: 0x00058D00
	public virtual float RepairCostFraction()
	{
		return 0.5f;
	}

	// Token: 0x060010B6 RID: 4278 RVA: 0x0005AB08 File Offset: 0x00058D08
	public List<global::ItemAmount> RepairCost(float healthMissingFraction)
	{
		List<global::ItemAmount> list = this.BuildCost();
		if (list == null)
		{
			return null;
		}
		List<global::ItemAmount> list2 = new List<global::ItemAmount>();
		foreach (global::ItemAmount itemAmount in list)
		{
			if (!(this.repair.ignoreForRepair != null) || itemAmount.itemDef.itemid != this.repair.ignoreForRepair.itemid)
			{
				list2.Add(new global::ItemAmount(itemAmount.itemDef, (float)Mathf.Max(Mathf.RoundToInt(itemAmount.amount * this.RepairCostFraction() * healthMissingFraction), 1)));
			}
		}
		global::RepairBench.StripComponentRepairCost(list2, this.RepairCostFraction() * healthMissingFraction);
		return list2;
	}

	// Token: 0x060010B7 RID: 4279 RVA: 0x0005ABCC File Offset: 0x00058DCC
	public virtual void OnRepair()
	{
		global::Effect.server.Run(this.repair.repairEffect.isValid ? this.repair.repairEffect.resourcePath : "assets/bundled/prefabs/fx/build/repair.prefab", this, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
	}

	// Token: 0x060010B8 RID: 4280 RVA: 0x0005AC18 File Offset: 0x00058E18
	public virtual void OnRepairFinished(global::BasePlayer player)
	{
		global::Effect.server.Run(this.repair.repairFullEffect.isValid ? this.repair.repairFullEffect.resourcePath : "assets/bundled/prefabs/fx/build/repair_full.prefab", this, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
	}

	// Token: 0x060010B9 RID: 4281 RVA: 0x0005AC64 File Offset: 0x00058E64
	public virtual void OnRepairFailed(global::BasePlayer player, Translate.Phrase reason, params string[] args)
	{
		global::Effect.server.Run(this.repair.repairFailedEffect.isValid ? this.repair.repairFailedEffect.resourcePath : "assets/bundled/prefabs/fx/build/repair_failed.prefab", this, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
		if (player != null && !string.IsNullOrEmpty(reason.token))
		{
			player.ShowToast(global::GameTip.Styles.Error, reason, false, args);
		}
	}

	// Token: 0x060010BA RID: 4282 RVA: 0x0005ACD0 File Offset: 0x00058ED0
	public virtual void OnRepairFailedResources(global::BasePlayer player, List<global::ItemAmount> requirements)
	{
		global::Effect.server.Run(this.repair.repairFailedEffect.isValid ? this.repair.repairFailedEffect.resourcePath : "assets/bundled/prefabs/fx/build/repair_failed.prefab", this, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
		if (player != null)
		{
			using (ItemAmountList itemAmountList = global::ItemAmount.SerialiseList(requirements))
			{
				player.ClientRPC(global::RpcTarget.Player("Client_OnRepairFailedResources", player), itemAmountList);
			}
		}
	}

	// Token: 0x060010BB RID: 4283 RVA: 0x0005AD5C File Offset: 0x00058F5C
	public virtual void DoRepair(global::BasePlayer player)
	{
		global::BasePlayer player = player2;
		if (!this.repair.enabled)
		{
			return;
		}
		if (Interface.CallHook("OnStructureRepair", this, player2) != null)
		{
			return;
		}
		float num = this.GetDamageRepairCooldown();
		if (player.IsInCreativeMode && ConVar.Creative.freeRepair)
		{
			num = 0f;
		}
		if (this.SecondsSinceAttacked <= num)
		{
			this.OnRepairFailed(player, global::BaseCombatEntity.RecentlyDamagedError, new string[]
			{
				(num - this.SecondsSinceAttacked).ToString("N0")
			});
			return;
		}
		float num2 = this.MaxHealth() - this.Health();
		float num3 = num2 / this.MaxHealth();
		if (num2 <= 0f || num3 <= 0f)
		{
			this.OnRepairFailed(player, global::BaseCombatEntity.NotDamagedError, Array.Empty<string>());
			return;
		}
		List<global::ItemAmount> list = this.RepairCost(num3);
		if (list == null)
		{
			return;
		}
		float num4 = list.Sum((global::ItemAmount x) => x.amount);
		float health = this.health;
		if (player.IsInCreativeMode && ConVar.Creative.freeRepair)
		{
			num4 = 0f;
		}
		if (num4 > 0f)
		{
			float num5 = list.Min((global::ItemAmount x) => Mathf.Clamp01((float)player.inventory.GetAmount(x.itemid, false) / x.amount));
			if (float.IsNaN(num5))
			{
				num5 = 0f;
			}
			num5 = Mathf.Min(num5, 50f / num2);
			if (num5 <= 0f)
			{
				this.OnRepairFailedResources(player, list);
				return;
			}
			int num6 = 0;
			foreach (global::ItemAmount itemAmount in list)
			{
				int amount = Mathf.CeilToInt(num5 * itemAmount.amount);
				int num7 = player.inventory.Take(null, itemAmount.itemid, amount);
				Facepunch.Rust.Analytics.Azure.LogResource(Facepunch.Rust.Analytics.Azure.ResourceMode.Consumed, "repair_entity", itemAmount.itemDef.shortname, num7, this, null, false, null, player.userID, null, null, null, 0UL);
				if (num7 > 0)
				{
					num6 += num7;
					player.Command("note.inv", new object[]
					{
						itemAmount.itemid,
						num7 * -1
					});
				}
			}
			float num8 = (float)num6 / num4;
			this.health += num2 * num8;
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
		else
		{
			this.health += num2;
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
		Facepunch.Rust.Analytics.Azure.OnEntityRepaired(player, this, health, this.health);
		if (this.Health() >= this.MaxHealth())
		{
			this.OnRepairFinished(player);
			return;
		}
		this.OnRepair();
	}

	// Token: 0x060010BC RID: 4284 RVA: 0x0005B030 File Offset: 0x00059230
	public virtual float GetDamageRepairCooldown()
	{
		return 30f;
	}

	// Token: 0x060010BD RID: 4285 RVA: 0x0005B038 File Offset: 0x00059238
	public virtual void InitializeHealth(float newhealth, float newmax)
	{
		this._maxHealth = newmax;
		this._health = newhealth;
		this.lifestate = global::BaseCombatEntity.LifeState.Alive;
	}

	// Token: 0x060010BE RID: 4286 RVA: 0x0005B050 File Offset: 0x00059250
	public override void ServerInit()
	{
		this.propDirection = global::PrefabAttribute.server.FindAll<global::DirectionProperties>(this.prefabID);
		if (this.ResetLifeStateOnSpawn)
		{
			this.InitializeHealth(this.StartHealth(), this.StartMaxHealth());
			this.lifestate = global::BaseCombatEntity.LifeState.Alive;
		}
		base.ServerInit();
	}

	// Token: 0x060010BF RID: 4287 RVA: 0x0005B090 File Offset: 0x00059290
	public virtual void OnHealthChanged(float oldvalue, float newvalue)
	{
	}

	// Token: 0x060010C0 RID: 4288 RVA: 0x0005B094 File Offset: 0x00059294
	public void Hurt(float amount)
	{
		this.Hurt(Mathf.Abs(amount), Rust.DamageType.Generic, null, true);
	}

	// Token: 0x060010C1 RID: 4289 RVA: 0x0005B0A8 File Offset: 0x000592A8
	public void Hurt(float amount, Rust.DamageType type, global::BaseEntity attacker = null, bool useProtection = true)
	{
		using (TimeWarning.New("Hurt", 0))
		{
			global::HitInfo hitInfo = Facepunch.Pool.Get<global::HitInfo>();
			hitInfo.Init(attacker, this, type, amount, base.transform.position);
			hitInfo.UseProtection = useProtection;
			this.Hurt(hitInfo);
			Facepunch.Pool.Free<global::HitInfo>(ref hitInfo);
		}
	}

	// Token: 0x060010C2 RID: 4290 RVA: 0x0005B110 File Offset: 0x00059310
	public virtual void Hurt(global::HitInfo info)
	{
		Assert.IsTrue(base.isServer, "This should be called serverside only");
		if (this.IsDead())
		{
			return;
		}
		if (base.IsTransferProtected())
		{
			return;
		}
		using (TimeWarning.New("Hurt( HitInfo )", 50))
		{
			float health = this.health;
			this.ScaleDamage(info);
			if (info.PointStart != Vector3.zero)
			{
				for (int i = 0; i < this.propDirection.Length; i++)
				{
					if (!(this.propDirection[i].extraProtection == null) && !this.propDirection[i].IsWeakspot(base.transform, info))
					{
						this.propDirection[i].extraProtection.Scale(info.damageTypes, 1f);
					}
				}
			}
			info.damageTypes.Scale(Rust.DamageType.Arrow, ConVar.Server.arrowdamage);
			info.damageTypes.Scale(Rust.DamageType.Bullet, ConVar.Server.bulletdamage);
			info.damageTypes.Scale(Rust.DamageType.Slash, ConVar.Server.meleedamage);
			info.damageTypes.Scale(Rust.DamageType.Blunt, ConVar.Server.meleedamage);
			info.damageTypes.Scale(Rust.DamageType.Stab, ConVar.Server.meleedamage);
			info.damageTypes.Scale(Rust.DamageType.Bleeding, ConVar.Server.bleedingdamage);
			if (base.Components != null)
			{
				for (int j = 0; j < base.Components.Count; j++)
				{
					if (!(base.Components[j] == null))
					{
						base.Components[j].Hurt(info);
					}
				}
			}
			if (!(this is global::BasePlayer))
			{
				info.damageTypes.Scale(Rust.DamageType.Fun_Water, 0f);
			}
			if (info.damageTypes.Has(Rust.DamageType.Paintball))
			{
				bool flag = info.boneArea != (global::HitArea)-1;
				bool flag2 = global::PaintballColorLookup.instance != null && global::PaintballColorLookup.instance.overallsItemDefinition != null;
				float amount;
				if (flag && flag2)
				{
					global::BasePlayer basePlayer = this as global::BasePlayer;
					bool flag3 = basePlayer != null && basePlayer.inventory != null && basePlayer.inventory.containerWear != null && basePlayer.inventory.containerWear.HasItem(global::PaintballColorLookup.instance.overallsItemDefinition);
					bool flag4 = info.InitiatorPlayer != null && info.InitiatorPlayer.inventory != null && info.InitiatorPlayer.inventory.containerWear != null && info.InitiatorPlayer.inventory.containerWear.HasItem(global::PaintballColorLookup.instance.overallsItemDefinition);
					if (flag3 && flag4)
					{
						amount = 30f * ConVar.Server.paintballoverallsdamage;
					}
					else
					{
						amount = ConVar.Server.paintballstandarddamage;
					}
				}
				else
				{
					amount = 0f;
				}
				info.damageTypes.Scale(Rust.DamageType.Paintball, amount);
			}
			if (Interface.CallHook("IOnBaseCombatEntityHurt", this, info) != null)
			{
				return;
			}
			this.DebugHurt(info);
			float num = info.damageTypes.Total();
			this.health = health - num;
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			base.LogEntry<Rust.DamageType, float, string>(global::RustLog.EntryType.Combat, 2, "hurt {0}/{1} - {2} health left", info.damageTypes.GetMajorityDamageType(), num, this.health.ToString("0"));
			this.lastDamage = info.damageTypes.GetMajorityDamageType();
			this.lastAttacker = info.Initiator;
			if (this.lastAttacker != null)
			{
				global::BaseCombatEntity baseCombatEntity = this.lastAttacker as global::BaseCombatEntity;
				if (baseCombatEntity != null)
				{
					baseCombatEntity.lastDealtDamageTime = UnityEngine.Time.time;
					baseCombatEntity.lastDealtDamageTo = this;
				}
				if (this.IsValid())
				{
					global::BasePlayer basePlayer2 = this.lastAttacker as global::BasePlayer;
					if (basePlayer2 != null)
					{
						basePlayer2.ProcessMissionEvent(global::BaseMission.MissionEventType.HURT_ENTITY, this.net.ID, num);
					}
				}
			}
			global::BaseCombatEntity baseCombatEntity2 = this.lastAttacker as global::BaseCombatEntity;
			if (this.markAttackerHostile && baseCombatEntity2 != null && baseCombatEntity2 != this)
			{
				baseCombatEntity2.MarkHostileFor(60f);
			}
			if (this.lastDamage.IsConsideredAnAttack())
			{
				this.SetJustAttacked();
				if (this.lastAttacker != null)
				{
					this.LastAttackedDir = (this.lastAttacker.transform.position - base.transform.position).normalized;
				}
			}
			bool flag5 = this.Health() <= 0f;
			Facepunch.Rust.Analytics.Azure.OnEntityTakeDamage(info, flag5);
			if (flag5)
			{
				this.Die(info);
			}
			global::BasePlayer initiatorPlayer = info.InitiatorPlayer;
			if (initiatorPlayer)
			{
				if (this.IsDead())
				{
					initiatorPlayer.stats.combat.LogAttack(info, "killed", health);
				}
				else
				{
					initiatorPlayer.stats.combat.LogAttack(info, "", health);
				}
			}
		}
	}

	// Token: 0x060010C3 RID: 4291 RVA: 0x0005B5BC File Offset: 0x000597BC
	public virtual bool IsHostile()
	{
		object obj = Interface.CallHook("CanEntityBeHostile", this);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return this.unHostileTime > UnityEngine.Time.realtimeSinceStartup;
	}

	// Token: 0x060010C4 RID: 4292 RVA: 0x0005B5F4 File Offset: 0x000597F4
	public virtual void MarkHostileFor(float duration = 60f)
	{
		if (Interface.CallHook("OnEntityMarkHostile", this, duration) != null)
		{
			return;
		}
		float b = UnityEngine.Time.realtimeSinceStartup + duration;
		this.unHostileTime = Mathf.Max(this.unHostileTime, b);
	}

	// Token: 0x060010C5 RID: 4293 RVA: 0x0005B630 File Offset: 0x00059830
	private void DebugHurt(global::HitInfo info)
	{
		if (!ConVar.Vis.damage)
		{
			return;
		}
		if (info.PointStart != info.PointEnd)
		{
			global::ConsoleNetwork.BroadcastToAllClients("ddraw.arrow", new object[]
			{
				60,
				Color.cyan,
				info.PointStart,
				info.PointEnd,
				0.1f
			});
			global::ConsoleNetwork.BroadcastToAllClients("ddraw.sphere", new object[]
			{
				60,
				Color.cyan,
				info.HitPositionWorld,
				0.01f
			});
		}
		string text = "";
		for (int i = 0; i < info.damageTypes.types.Length; i++)
		{
			float num = info.damageTypes.types[i];
			if (num != 0f)
			{
				string[] array = new string[5];
				array[0] = text;
				array[1] = " ";
				int num2 = 2;
				Rust.DamageType damageType = (Rust.DamageType)i;
				array[num2] = damageType.ToString().PadRight(10);
				array[3] = num.ToString("0.00");
				array[4] = "\n";
				text = string.Concat(array);
			}
		}
		string[] array2 = new string[18];
		array2[0] = "<color=lightblue>Damage:</color>".PadRight(10);
		array2[1] = info.damageTypes.Total().ToString("0.00");
		array2[2] = "\n<color=lightblue>Health:</color>".PadRight(10);
		array2[3] = this.health.ToString("0.00");
		array2[4] = " / ";
		array2[5] = ((this.health - info.damageTypes.Total() <= 0f) ? "<color=red>" : "<color=green>");
		array2[6] = (this.health - info.damageTypes.Total()).ToString("0.00");
		array2[7] = "</color>";
		array2[8] = "\n<color=lightblue>HitEnt:</color>".PadRight(10);
		array2[9] = ((this != null) ? this.ToString() : null);
		array2[10] = "\n<color=lightblue>HitBone:</color>".PadRight(10);
		array2[11] = info.boneName;
		array2[12] = "\n<color=lightblue>Attacker:</color>".PadRight(10);
		int num3 = 13;
		global::BaseEntity initiator = info.Initiator;
		array2[num3] = ((initiator != null) ? initiator.ToString() : null);
		array2[14] = "\n<color=lightblue>WeaponPrefab:</color>".PadRight(10);
		int num4 = 15;
		global::BaseEntity weaponPrefab = info.WeaponPrefab;
		array2[num4] = ((weaponPrefab != null) ? weaponPrefab.ToString() : null);
		array2[16] = "\n<color=lightblue>Damages:</color>\n";
		array2[17] = text;
		string text2 = string.Concat(array2);
		global::ConsoleNetwork.BroadcastToAllClients("ddraw.text", new object[]
		{
			60,
			Color.white,
			info.HitPositionWorld,
			text2
		});
	}

	// Token: 0x060010C6 RID: 4294 RVA: 0x0005B8F0 File Offset: 0x00059AF0
	public void SetHealth(float hp)
	{
		if (this.health == hp)
		{
			return;
		}
		this.health = hp;
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x060010C7 RID: 4295 RVA: 0x0005B90C File Offset: 0x00059B0C
	public virtual void Heal(float amount)
	{
		base.LogEntry<float>(global::RustLog.EntryType.Combat, 2, "healed {0}", amount);
		this.health = this._health + amount;
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x060010C8 RID: 4296 RVA: 0x0005B934 File Offset: 0x00059B34
	public virtual void OnDied(global::HitInfo info)
	{
		bool flag = true;
		if (base.Components != null)
		{
			for (int i = 0; i < base.Components.Count; i++)
			{
				if (!(base.Components[i] == null) && (!base.Components[i].OnDied(info) && flag))
				{
					flag = false;
				}
			}
		}
		if (flag)
		{
			base.Kill(global::BaseNetworkable.DestroyMode.Gib);
		}
	}

	// Token: 0x060010C9 RID: 4297 RVA: 0x0005B99C File Offset: 0x00059B9C
	public virtual void Die(global::HitInfo info = null)
	{
		if (this.IsDead())
		{
			return;
		}
		base.LogEntry(global::RustLog.EntryType.Combat, 2, "died");
		this.health = 0f;
		this.lifestate = global::BaseCombatEntity.LifeState.Dead;
		Interface.CallHook("OnEntityDeath", this, info);
		if (info != null && info.InitiatorPlayer != null && !info.InitiatorPlayer.IsNpc && info.InitiatorPlayer != this)
		{
			global::BaseMission.MissionEventPayload payload = new global::BaseMission.MissionEventPayload
			{
				NetworkIdentifier = info.InitiatorPlayer.net.ID,
				UintIdentifier = this.prefabID,
				IntIdentifier = 1,
				WorldPosition = base.transform.position
			};
			info.InitiatorPlayer.ProcessMissionEvent(global::BaseMission.MissionEventType.KILL_ENTITY, payload, 0f);
			if (info.InitiatorPlayer.Team != null)
			{
				for (int i = 0; i < info.InitiatorPlayer.Team.members.Count; i++)
				{
					global::BasePlayer basePlayer = global::RelationshipManager.FindByID(info.InitiatorPlayer.Team.members[i]);
					if (!(basePlayer == null) && !(basePlayer == info.InitiatorPlayer))
					{
						basePlayer.ProcessMissionEvent(global::BaseMission.MissionEventType.KILL_ENTITY, payload, 0f);
					}
				}
			}
		}
		using (TimeWarning.New("OnDied", 0))
		{
			this.TryDropCorpse(info);
			this.OnDied(info);
		}
	}

	// Token: 0x060010CA RID: 4298 RVA: 0x0005BB18 File Offset: 0x00059D18
	public void DieInstantly()
	{
		if (this.IsDead())
		{
			return;
		}
		base.LogEntry(global::RustLog.EntryType.Combat, 2, "died");
		this.health = 0f;
		this.lifestate = global::BaseCombatEntity.LifeState.Dead;
		this.TryDropCorpse(null);
		this.OnDied(null);
	}

	// Token: 0x060010CB RID: 4299 RVA: 0x0005BB50 File Offset: 0x00059D50
	public void UpdateSurroundingsOnDestroy()
	{
		global::BaseEntity parentEntity = base.GetParentEntity();
		if (parentEntity != null && parentEntity.GetWorldVelocity().sqrMagnitude > 5f)
		{
			global::StabilityEntity.UpdateSurroundingsQueue.NotifyNeighbours(this.WorldSpaceBounds().ToBounds());
			return;
		}
		global::StabilityEntity.updateSurroundingsQueue.Add(this.WorldSpaceBounds().ToBounds());
	}

	// Token: 0x17000093 RID: 147
	// (get) Token: 0x060010CC RID: 4300 RVA: 0x0005BBB0 File Offset: 0x00059DB0
	public float TimeSinceLastNoise
	{
		get
		{
			return UnityEngine.Time.time - this.lastNoiseTime;
		}
	}

	// Token: 0x17000094 RID: 148
	// (get) Token: 0x060010CD RID: 4301 RVA: 0x0005BBC0 File Offset: 0x00059DC0
	// (set) Token: 0x060010CE RID: 4302 RVA: 0x0005BBC8 File Offset: 0x00059DC8
	public global::BaseCombatEntity.ActionVolume LastNoiseVolume { get; private set; }

	// Token: 0x17000095 RID: 149
	// (get) Token: 0x060010CF RID: 4303 RVA: 0x0005BBD4 File Offset: 0x00059DD4
	// (set) Token: 0x060010D0 RID: 4304 RVA: 0x0005BBDC File Offset: 0x00059DDC
	public Vector3 LastNoisePosition { get; private set; }

	// Token: 0x060010D1 RID: 4305 RVA: 0x0005BBE8 File Offset: 0x00059DE8
	public void MakeNoise(Vector3 position, global::BaseCombatEntity.ActionVolume loudness)
	{
		this.LastNoisePosition = position;
		this.LastNoiseVolume = loudness;
		this.lastNoiseTime = UnityEngine.Time.time;
	}

	// Token: 0x060010D2 RID: 4306 RVA: 0x0005BC04 File Offset: 0x00059E04
	public bool CanLastNoiseBeHeard(Vector3 listenPosition, float listenRange)
	{
		return listenRange > 0f && Vector3.Distance(listenPosition, this.LastNoisePosition) <= listenRange;
	}

	// Token: 0x04000425 RID: 1061
	[global::InspectorName("Spawn Corpse")]
	[Header("Deployable Corpse")]
	public bool spawnDeployableCorpseOnDeath;

	// Token: 0x04000426 RID: 1062
	[global::InspectorName("Corpse Prefab")]
	public global::GameObjectRef deployableCorpsePrefab;

	// Token: 0x04000427 RID: 1063
	[Header("BaseCombatEntity")]
	public global::SkeletonProperties skeletonProperties;

	// Token: 0x04000428 RID: 1064
	public global::ProtectionProperties baseProtection;

	// Token: 0x04000429 RID: 1065
	public float startHealth;

	// Token: 0x0400042A RID: 1066
	public global::BaseCombatEntity.Pickup pickup;

	// Token: 0x0400042B RID: 1067
	public global::BaseCombatEntity.Repair repair;

	// Token: 0x0400042C RID: 1068
	[Tooltip("[DEPRECATED] Should health info be shown on this entity, this is clientside only, and has been kept for backwards compatibility")]
	public bool ShowHealthInfo = true;

	// Token: 0x0400042D RID: 1069
	[Tooltip("The health threshold at which health info will be shown")]
	public global::BaseCombatEntity.ShowHealthThreshold showHealthInfoThreshold = global::BaseCombatEntity.ShowHealthThreshold.ThreeQuarters;

	// Token: 0x0400042E RID: 1070
	[ReadOnly]
	public global::BaseCombatEntity.LifeState lifestate;

	// Token: 0x0400042F RID: 1071
	public bool sendsHitNotification;

	// Token: 0x04000430 RID: 1072
	public bool sendsMeleeHitNotification = true;

	// Token: 0x04000431 RID: 1073
	public bool markAttackerHostile = true;

	// Token: 0x04000432 RID: 1074
	[NonSerialized]
	public float maxHealthOverride;

	// Token: 0x04000433 RID: 1075
	public float _health;

	// Token: 0x04000434 RID: 1076
	public float _maxHealth = 100f;

	// Token: 0x04000435 RID: 1077
	public global::BaseCombatEntity.Faction faction;

	// Token: 0x04000436 RID: 1078
	private float clientLastAttackedTime;

	// Token: 0x04000437 RID: 1079
	[NonSerialized]
	public float lastAttackedTime = float.NegativeInfinity;

	// Token: 0x04000439 RID: 1081
	[NonSerialized]
	public float lastDealtDamageTime = float.NegativeInfinity;

	// Token: 0x0400043A RID: 1082
	public int lastNotifyFrame;

	// Token: 0x0400043B RID: 1083
	[TupleElementNames(new string[]
	{
		"format",
		"arg0"
	})]
	protected ValueTuple<Translate.Phrase, Translate.Phrase> pickupErrorToFormat;

	// Token: 0x0400043C RID: 1084
	[NonSerialized]
	public global::ItemOwnershipShare ItemOwnership;

	// Token: 0x0400043D RID: 1085
	private const float MAX_HEALTH_REPAIR = 50f;

	// Token: 0x0400043E RID: 1086
	public static readonly Translate.Phrase RecentlyDamagedError = new Translate.Phrase("error_recentlydamaged", "Recently damaged, repairable in {0} seconds");

	// Token: 0x0400043F RID: 1087
	public static readonly Translate.Phrase NotDamagedError = new Translate.Phrase("error_notdamaged", "Not damaged");

	// Token: 0x04000440 RID: 1088
	[NonSerialized]
	public Rust.DamageType lastDamage;

	// Token: 0x04000441 RID: 1089
	[NonSerialized]
	public global::BaseEntity lastAttacker;

	// Token: 0x04000442 RID: 1090
	[NonSerialized]
	public global::BaseEntity lastDealtDamageTo;

	// Token: 0x04000443 RID: 1091
	[NonSerialized]
	public bool ResetLifeStateOnSpawn = true;

	// Token: 0x04000444 RID: 1092
	public global::DirectionProperties[] propDirection;

	// Token: 0x04000445 RID: 1093
	public float unHostileTime;

	// Token: 0x04000448 RID: 1096
	public float lastNoiseTime;

	// Token: 0x020000A7 RID: 167
	public enum LifeState
	{
		// Token: 0x0400044A RID: 1098
		Alive,
		// Token: 0x0400044B RID: 1099
		Dead
	}

	// Token: 0x020000A8 RID: 168
	public enum ShowHealthThreshold
	{
		// Token: 0x0400044D RID: 1101
		MinorDamage = 5,
		// Token: 0x0400044E RID: 1102
		ThreeQuarters = 25,
		// Token: 0x0400044F RID: 1103
		Half = 50,
		// Token: 0x04000450 RID: 1104
		Quarter = 75,
		// Token: 0x04000451 RID: 1105
		TenPercent = 90
	}

	// Token: 0x020000A9 RID: 169
	[Serializable]
	public enum Faction
	{
		// Token: 0x04000453 RID: 1107
		Default,
		// Token: 0x04000454 RID: 1108
		Player,
		// Token: 0x04000455 RID: 1109
		Bandit,
		// Token: 0x04000456 RID: 1110
		Scientist,
		// Token: 0x04000457 RID: 1111
		Horror
	}

	// Token: 0x020000AA RID: 170
	[Serializable]
	public struct Pickup
	{
		// Token: 0x04000458 RID: 1112
		public bool enabled;

		// Token: 0x04000459 RID: 1113
		[global::ItemSelector]
		public global::ItemDefinition itemTarget;

		// Token: 0x0400045A RID: 1114
		public int itemCount;

		// Token: 0x0400045B RID: 1115
		[Tooltip("Should we set the condition of the item based on the health of the picked up entity")]
		public bool setConditionFromHealth;

		// Token: 0x0400045C RID: 1116
		[Tooltip("How much to reduce the item condition when picking up")]
		public float subtractCondition;

		// Token: 0x0400045D RID: 1117
		[Tooltip("Must have building access to pick up")]
		public bool requireBuildingPrivilege;

		// Token: 0x0400045E RID: 1118
		[Tooltip("Must have hammer equipped to pick up")]
		public bool requireHammer;

		// Token: 0x0400045F RID: 1119
		[Tooltip("Inventory Must be empty (if applicable) to be picked up")]
		public bool requireEmptyInv;

		// Token: 0x04000460 RID: 1120
		[Tooltip("If set, pickup will take this long in seconds")]
		public float overridePickupTime;
	}

	// Token: 0x020000AB RID: 171
	public static class PickupErrors
	{
		// Token: 0x04000461 RID: 1121
		public static readonly Translate.Phrase ItemMustBeEmpty = new Translate.Phrase("pickuperror_itemmustbeempty", "{0} must be empty");

		// Token: 0x04000462 RID: 1122
		public static readonly Translate.Phrase ItemInventoryMustBeEmpty = new Translate.Phrase("pickuperror_iteminventorymustbeempty", "{0} inventory must be empty");

		// Token: 0x04000463 RID: 1123
		public static readonly Translate.Phrase ItemIsBeingUsed = new Translate.Phrase("pickuperrors_itemisbeingused", "{0} is being used");

		// Token: 0x04000464 RID: 1124
		public static readonly Translate.Phrase ItemHasCloser = new Translate.Phrase("pickuperrors_itemhascloser", "{0} has closer");

		// Token: 0x04000465 RID: 1125
		public static readonly Translate.Phrase ItemHasLock = new Translate.Phrase("pickuperrors_itemhaslock", "{0} has lock");

		// Token: 0x04000466 RID: 1126
		public static readonly Translate.Phrase ItemHasStorageAdaptor = new Translate.Phrase("pickuperrors_itemhasstorageadaptor", "{0} has storage adaptor");

		// Token: 0x04000467 RID: 1127
		public static readonly Translate.Phrase ItemHasStorageMonitor = new Translate.Phrase("pickuperrors_itemhasstoragemonitor", "{0} has storage monitor");

		// Token: 0x04000468 RID: 1128
		public static readonly Translate.Phrase ItemHasDecoration = new Translate.Phrase("pickuperrors_itemhasdecoration", "{0} has decoration");

		// Token: 0x04000469 RID: 1129
		public static readonly Translate.Phrase ItemHasAttachment = new Translate.Phrase("pickuperrors_itemhasattachment", "{0} has attachment");

		// Token: 0x0400046A RID: 1130
		public static readonly Translate.Phrase ItemIsOnline = new Translate.Phrase("pickuperrors_itemisonline", "{0} is online");

		// Token: 0x0400046B RID: 1131
		public static readonly Translate.Phrase ItemIsArmed = new Translate.Phrase("pickuperrors_itemisarmed", "{0} is armed");

		// Token: 0x0400046C RID: 1132
		public static readonly Translate.Phrase ItemIsOccupied = new Translate.Phrase("pickuperror_itemisoccupied", "{0} is occupied");
	}

	// Token: 0x020000AC RID: 172
	[Serializable]
	public struct Repair
	{
		// Token: 0x0400046D RID: 1133
		public bool enabled;

		// Token: 0x0400046E RID: 1134
		[global::ItemSelector]
		public global::ItemDefinition itemTarget;

		// Token: 0x0400046F RID: 1135
		[global::ItemSelector]
		public global::ItemDefinition ignoreForRepair;

		// Token: 0x04000470 RID: 1136
		public global::GameObjectRef repairEffect;

		// Token: 0x04000471 RID: 1137
		public global::GameObjectRef repairFullEffect;

		// Token: 0x04000472 RID: 1138
		public global::GameObjectRef repairFailedEffect;
	}

	// Token: 0x020000AD RID: 173
	public enum ActionVolume
	{
		// Token: 0x04000474 RID: 1140
		Quiet,
		// Token: 0x04000475 RID: 1141
		Normal,
		// Token: 0x04000476 RID: 1142
		Loud
	}
}
