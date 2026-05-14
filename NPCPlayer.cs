using System;
using System.Collections;
using System.Collections.Generic;
using ConVar;
using Oxide.Core;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x020004DA RID: 1242
public class NPCPlayer : global::BasePlayer
{
	// Token: 0x1700042C RID: 1068
	// (get) Token: 0x06003B0B RID: 15115 RVA: 0x0016BC30 File Offset: 0x00169E30
	public override bool IsNpc
	{
		get
		{
			return true;
		}
	}

	// Token: 0x1700042D RID: 1069
	// (get) Token: 0x06003B0C RID: 15116 RVA: 0x0016BC34 File Offset: 0x00169E34
	// (set) Token: 0x06003B0D RID: 15117 RVA: 0x0016BC3C File Offset: 0x00169E3C
	public virtual bool IsDormant
	{
		get
		{
			return this._isDormant;
		}
		set
		{
			this._isDormant = value;
			bool isDormant = this._isDormant;
		}
	}

	// Token: 0x1700042E RID: 1070
	// (get) Token: 0x06003B0E RID: 15118 RVA: 0x0016BC4C File Offset: 0x00169E4C
	protected override float PositionTickRate
	{
		get
		{
			return 0.1f;
		}
	}

	// Token: 0x06003B0F RID: 15119 RVA: 0x0016BC54 File Offset: 0x00169E54
	public virtual bool IsLoadBalanced()
	{
		return false;
	}

	// Token: 0x06003B10 RID: 15120 RVA: 0x0016BC58 File Offset: 0x00169E58
	public override void ServerInit()
	{
		if (base.isClient)
		{
			return;
		}
		this.spawnPos = this.GetPosition();
		this.randomOffset = UnityEngine.Random.Range(0f, 1f);
		base.ServerInit();
		this.UpdateNetworkGroup();
		this.EquipLoadout(this.loadouts);
		if (!this.IsLoadBalanced())
		{
			base.InvokeRepeating(new Action(this.ServerThink_Internal), 0f, 0.1f);
			this.lastThinkTime = UnityEngine.Time.time;
		}
		base.Invoke(new Action(this.EquipTest), 0.25f);
		this.finalDestination = base.transform.position;
		if (this.NavAgent == null)
		{
			this.NavAgent = base.GetComponent<NavMeshAgent>();
		}
		if (this.NavAgent)
		{
			this.NavAgent.updateRotation = false;
			this.NavAgent.updatePosition = false;
			if (!this.LegacyNavigation)
			{
				base.transform.gameObject.GetComponent<global::BaseNavigator>().Init(this, this.NavAgent);
			}
		}
		base.InvokeRandomized(new Action(this.TickMovement), this.MovementTickStartDelay, this.PositionTickRate, this.PositionTickRate * 0.1f);
	}

	// Token: 0x06003B11 RID: 15121 RVA: 0x0016BD8C File Offset: 0x00169F8C
	public string GetLoadoutName()
	{
		return this.loadoutname;
	}

	// Token: 0x06003B12 RID: 15122 RVA: 0x0016BD94 File Offset: 0x00169F94
	public void EquipLoadout(global::PlayerInventoryProperties[] loads)
	{
		if (loads == null)
		{
			return;
		}
		if (loads.Length == 0)
		{
			return;
		}
		int num = UnityEngine.Random.Range(0, loads.Length);
		this.loadoutname = loads[num].niceName;
		loads[num].GiveToPlayer(this);
	}

	// Token: 0x06003B13 RID: 15123 RVA: 0x0016BDCC File Offset: 0x00169FCC
	public override void ApplyInheritedVelocity(Vector3 velocity)
	{
		this.ServerPosition = global::BaseNpc.GetNewNavPosWithVelocity(this, velocity);
	}

	// Token: 0x06003B14 RID: 15124 RVA: 0x0016BDDC File Offset: 0x00169FDC
	public void RandomMove()
	{
		float d = 8f;
		Vector2 vector = UnityEngine.Random.insideUnitCircle * d;
		this.SetDestination(this.spawnPos + new Vector3(vector.x, 0f, vector.y));
	}

	// Token: 0x06003B15 RID: 15125 RVA: 0x0016BE24 File Offset: 0x0016A024
	public virtual void SetDestination(Vector3 newDestination)
	{
		this.finalDestination = newDestination;
	}

	// Token: 0x06003B16 RID: 15126 RVA: 0x0016BE30 File Offset: 0x0016A030
	public global::AttackEntity GetAttackEntity()
	{
		return base.GetHeldEntity() as global::AttackEntity;
	}

	// Token: 0x06003B17 RID: 15127 RVA: 0x0016BE40 File Offset: 0x0016A040
	public global::BaseProjectile GetGun()
	{
		global::AttackEntity attackEntity = base.GetHeldEntity() as global::AttackEntity;
		if (attackEntity == null)
		{
			return null;
		}
		global::BaseProjectile baseProjectile = attackEntity as global::BaseProjectile;
		if (baseProjectile)
		{
			return baseProjectile;
		}
		return null;
	}

	// Token: 0x06003B18 RID: 15128 RVA: 0x0016BE78 File Offset: 0x0016A078
	public virtual float AmmoFractionRemaining()
	{
		global::AttackEntity attackEntity = this.GetAttackEntity();
		if (attackEntity)
		{
			return attackEntity.AmmoFraction();
		}
		return 0f;
	}

	// Token: 0x06003B19 RID: 15129 RVA: 0x0016BEA0 File Offset: 0x0016A0A0
	public virtual bool IsReloading()
	{
		global::AttackEntity attackEntity = this.GetAttackEntity();
		return attackEntity && attackEntity.ServerIsReloading();
	}

	// Token: 0x06003B1A RID: 15130 RVA: 0x0016BEC4 File Offset: 0x0016A0C4
	public virtual void AttemptReload()
	{
		global::AttackEntity attackEntity = this.GetAttackEntity();
		if (attackEntity == null)
		{
			return;
		}
		if (attackEntity.CanReload())
		{
			attackEntity.ServerReload();
		}
	}

	// Token: 0x06003B1B RID: 15131 RVA: 0x0016BEF0 File Offset: 0x0016A0F0
	public virtual bool ShotTest(float targetDist)
	{
		global::AttackEntity attackEntity = base.GetHeldEntity() as global::AttackEntity;
		if (attackEntity == null)
		{
			return false;
		}
		global::BaseProjectile baseProjectile = attackEntity as global::BaseProjectile;
		if (baseProjectile)
		{
			if (baseProjectile.primaryMagazine.contents <= 0)
			{
				baseProjectile.ServerReload();
				return false;
			}
			if (baseProjectile.NextAttackTime > UnityEngine.Time.time)
			{
				return false;
			}
		}
		else
		{
			global::FlameThrower flameThrower = attackEntity as global::FlameThrower;
			if (flameThrower != null && flameThrower.ammo <= 0)
			{
				flameThrower.ServerReload();
				return false;
			}
		}
		if (Mathf.Approximately(attackEntity.attackLengthMin, -1f))
		{
			attackEntity.ServerUse(this.damageScale, 1f, null, true);
			this.lastGunShotTime = UnityEngine.Time.time;
			return true;
		}
		if (base.IsInvoking(new Action(this.TriggerDown)))
		{
			return true;
		}
		if (UnityEngine.Time.time < this.nextTriggerTime)
		{
			return true;
		}
		base.InvokeRepeating(new Action(this.TriggerDown), 0f, 0.01f);
		if (targetDist <= this.shortRange)
		{
			this.triggerEndTime = UnityEngine.Time.time + UnityEngine.Random.Range(attackEntity.attackLengthMin, attackEntity.attackLengthMax * this.attackLengthMaxShortRangeScale);
		}
		else
		{
			this.triggerEndTime = UnityEngine.Time.time + UnityEngine.Random.Range(attackEntity.attackLengthMin, attackEntity.attackLengthMax);
		}
		this.TriggerDown();
		return true;
	}

	// Token: 0x06003B1C RID: 15132 RVA: 0x0016C03C File Offset: 0x0016A23C
	public virtual float GetAimConeScale()
	{
		return 1f;
	}

	// Token: 0x06003B1D RID: 15133 RVA: 0x0016C044 File Offset: 0x0016A244
	public void CancelBurst(float delay = 0.2f)
	{
		if (this.triggerEndTime > UnityEngine.Time.time + delay)
		{
			this.triggerEndTime = UnityEngine.Time.time + delay;
		}
	}

	// Token: 0x06003B1E RID: 15134 RVA: 0x0016C064 File Offset: 0x0016A264
	public bool MeleeAttack()
	{
		global::AttackEntity attackEntity = base.GetHeldEntity() as global::AttackEntity;
		if (attackEntity == null)
		{
			return false;
		}
		global::BaseMelee baseMelee = attackEntity as global::BaseMelee;
		if (baseMelee == null)
		{
			return false;
		}
		baseMelee.ServerUse(this.damageScale, 1f, null, true);
		return true;
	}

	// Token: 0x06003B1F RID: 15135 RVA: 0x0016C0B8 File Offset: 0x0016A2B8
	public virtual void TriggerDown()
	{
		global::AttackEntity attackEntity = base.GetHeldEntity() as global::AttackEntity;
		if (attackEntity != null)
		{
			attackEntity.ServerUse(this.damageScale, 1f, null, true);
		}
		this.lastGunShotTime = UnityEngine.Time.time;
		if (UnityEngine.Time.time > this.triggerEndTime)
		{
			base.CancelInvoke(new Action(this.TriggerDown));
			this.nextTriggerTime = UnityEngine.Time.time + ((attackEntity != null) ? attackEntity.attackSpacing : 1f);
		}
	}

	// Token: 0x06003B20 RID: 15136 RVA: 0x0016C144 File Offset: 0x0016A344
	public virtual void EquipWeapon(bool skipDeployDelay = false)
	{
		if (base.inventory == null || base.inventory.containerBelt == null)
		{
			return;
		}
		global::Item slot = base.inventory.containerBelt.GetSlot(0);
		if (Interface.CallHook("OnNpcEquipWeapon", this, slot) != null)
		{
			return;
		}
		if (slot != null)
		{
			base.UpdateActiveItem(base.inventory.containerBelt.GetSlot(0).uid);
			global::BaseEntity heldEntity = slot.GetHeldEntity();
			if (heldEntity != null)
			{
				global::AttackEntity component = heldEntity.GetComponent<global::AttackEntity>();
				if (component != null)
				{
					if (skipDeployDelay)
					{
						component.ResetAttackCooldown();
					}
					component.TopUpAmmo();
				}
			}
		}
	}

	// Token: 0x06003B21 RID: 15137 RVA: 0x0016C1E0 File Offset: 0x0016A3E0
	public void EquipTest()
	{
		this.EquipWeapon(true);
	}

	// Token: 0x06003B22 RID: 15138 RVA: 0x0016C1EC File Offset: 0x0016A3EC
	internal void ServerThink_Internal()
	{
		float delta = UnityEngine.Time.time - this.lastThinkTime;
		this.ServerThink(delta);
		this.lastThinkTime = UnityEngine.Time.time;
	}

	// Token: 0x06003B23 RID: 15139 RVA: 0x0016C218 File Offset: 0x0016A418
	public virtual void ServerThink(float delta)
	{
		this.TickAi(delta);
	}

	// Token: 0x06003B24 RID: 15140 RVA: 0x0016C224 File Offset: 0x0016A424
	public virtual void Resume()
	{
	}

	// Token: 0x06003B25 RID: 15141 RVA: 0x0016C228 File Offset: 0x0016A428
	public virtual bool IsNavRunning()
	{
		return false;
	}

	// Token: 0x1700042F RID: 1071
	// (get) Token: 0x06003B26 RID: 15142 RVA: 0x0016C22C File Offset: 0x0016A42C
	public virtual bool IsOnNavMeshLink
	{
		get
		{
			return this.IsNavRunning() && this.NavAgent.isOnOffMeshLink;
		}
	}

	// Token: 0x17000430 RID: 1072
	// (get) Token: 0x06003B27 RID: 15143 RVA: 0x0016C244 File Offset: 0x0016A444
	public virtual bool HasPath
	{
		get
		{
			return this.IsNavRunning() && this.NavAgent.hasPath;
		}
	}

	// Token: 0x06003B28 RID: 15144 RVA: 0x0016C25C File Offset: 0x0016A45C
	public virtual void TickAi(float delta)
	{
	}

	// Token: 0x06003B29 RID: 15145 RVA: 0x0016C260 File Offset: 0x0016A460
	public void TickMovement()
	{
		float delta = UnityEngine.Time.realtimeSinceStartup - this.lastMovementTickTime;
		this.lastMovementTickTime = UnityEngine.Time.realtimeSinceStartup;
		this.MovementUpdate(delta);
	}

	// Token: 0x06003B2A RID: 15146 RVA: 0x0016C28C File Offset: 0x0016A48C
	public override float GetNetworkTime()
	{
		if (UnityEngine.Time.realtimeSinceStartup - this.lastPositionUpdateTime > this.PositionTickRate * 2f)
		{
			return UnityEngine.Time.time;
		}
		return this.lastPositionUpdateTime;
	}

	// Token: 0x06003B2B RID: 15147 RVA: 0x0016C2B4 File Offset: 0x0016A4B4
	public virtual void MovementUpdate(float delta)
	{
		if (!this.LegacyNavigation)
		{
			return;
		}
		if (base.isClient)
		{
			return;
		}
		if (!this.IsAlive() || base.IsWounded() || (!base.isMounted && !this.IsNavRunning()))
		{
			return;
		}
		if (this.IsDormant || !this.syncPosition)
		{
			if (this.IsNavRunning())
			{
				this.NavAgent.destination = this.ServerPosition;
			}
			return;
		}
		Vector3 moveToPosition = base.transform.position;
		if (this.HasPath)
		{
			moveToPosition = this.NavAgent.nextPosition;
		}
		if (!this.ValidateNextPosition(ref moveToPosition))
		{
			return;
		}
		this.UpdateSpeed(delta);
		this.UpdatePositionAndRotation(moveToPosition);
	}

	// Token: 0x06003B2C RID: 15148 RVA: 0x0016C358 File Offset: 0x0016A558
	private bool ValidateNextPosition(ref Vector3 moveToPosition)
	{
		if (!global::ValidBounds.Test(this, moveToPosition) && base.transform != null && !base.IsDestroyed)
		{
			Debug.Log(string.Concat(new string[]
			{
				"Invalid NavAgent Position: ",
				(this != null) ? this.ToString() : null,
				" ",
				moveToPosition.ToString(),
				" (destroying)"
			}));
			base.Kill(global::BaseNetworkable.DestroyMode.None);
			return false;
		}
		return true;
	}

	// Token: 0x06003B2D RID: 15149 RVA: 0x0016C3DC File Offset: 0x0016A5DC
	private void UpdateSpeed(float delta)
	{
		float b = this.DesiredMoveSpeed();
		this.NavAgent.speed = Mathf.Lerp(this.NavAgent.speed, b, delta * 8f);
	}

	// Token: 0x06003B2E RID: 15150 RVA: 0x0016C414 File Offset: 0x0016A614
	protected virtual void UpdatePositionAndRotation(Vector3 moveToPosition)
	{
		this.lastPositionUpdateTime = UnityEngine.Time.time;
		this.ServerPosition = moveToPosition;
		this.SetAimDirection(this.GetAimDirection());
	}

	// Token: 0x06003B2F RID: 15151 RVA: 0x0016C434 File Offset: 0x0016A634
	public Vector3 GetPosition()
	{
		return base.transform.position;
	}

	// Token: 0x06003B30 RID: 15152 RVA: 0x0016C444 File Offset: 0x0016A644
	public virtual float DesiredMoveSpeed()
	{
		float running = Mathf.Sin(UnityEngine.Time.time + this.randomOffset);
		return base.GetSpeed(running, 0f, 0f);
	}

	// Token: 0x06003B31 RID: 15153 RVA: 0x0016C474 File Offset: 0x0016A674
	public override bool EligibleForWounding(global::HitInfo info)
	{
		return false;
	}

	// Token: 0x06003B32 RID: 15154 RVA: 0x0016C478 File Offset: 0x0016A678
	public virtual Vector3 GetAimDirection()
	{
		if (Vector3Ex.Distance2D(this.finalDestination, this.GetPosition()) >= 1f)
		{
			Vector3 normalized = (this.finalDestination - this.GetPosition()).normalized;
			return new Vector3(normalized.x, 0f, normalized.z);
		}
		return base.eyes.BodyForward();
	}

	// Token: 0x06003B33 RID: 15155 RVA: 0x0016C4DC File Offset: 0x0016A6DC
	public virtual void SetAimDirection(Vector3 newAim)
	{
		if (newAim == Vector3.zero)
		{
			return;
		}
		global::AttackEntity attackEntity = this.GetAttackEntity();
		if (attackEntity)
		{
			newAim = attackEntity.ModifyAIAim(newAim, 1f);
		}
		base.eyes.rotation = Quaternion.LookRotation(newAim, Vector3.up);
		this.viewAngles = base.eyes.rotation.eulerAngles;
		this.ServerRotation = base.eyes.rotation;
		this.lastPositionUpdateTime = UnityEngine.Time.time;
	}

	// Token: 0x06003B34 RID: 15156 RVA: 0x0016C560 File Offset: 0x0016A760
	public bool TryUseThrownWeapon(global::BaseEntity target, float attackRate)
	{
		if (this.HasThrownItemCooldown())
		{
			return false;
		}
		global::Item item = this.FindThrownWeapon();
		if (item == null)
		{
			this.lastThrowTime = UnityEngine.Time.time;
			return false;
		}
		return this.TryUseThrownWeapon(item, target, attackRate);
	}

	// Token: 0x06003B35 RID: 15157 RVA: 0x0016C598 File Offset: 0x0016A798
	public bool TryUseThrownWeapon(global::Item item, global::BaseEntity target, float attackRate)
	{
		if (this.HasThrownItemCooldown())
		{
			return false;
		}
		float num = Vector3.Distance(target.transform.position, base.transform.position);
		if (num <= 2f || num >= 20f)
		{
			return false;
		}
		Vector3 position = target.transform.position;
		if (!base.IsVisible(base.CenterPoint(), position, float.PositiveInfinity))
		{
			return false;
		}
		if (this.UseThrownWeapon(item, target))
		{
			if (this is global::ScarecrowNPC)
			{
				global::ScarecrowNPC.NextBeanCanAllowedTime = UnityEngine.Time.time + ConVar.Halloween.scarecrow_throw_beancan_global_delay;
			}
			this.lastThrowTime = UnityEngine.Time.time;
			return true;
		}
		return false;
	}

	// Token: 0x06003B36 RID: 15158 RVA: 0x0016C634 File Offset: 0x0016A834
	public bool HasThrownItemCooldown()
	{
		return UnityEngine.Time.time - this.lastThrowTime < 10f;
	}

	// Token: 0x06003B37 RID: 15159 RVA: 0x0016C64C File Offset: 0x0016A84C
	protected bool UseThrownWeapon(global::Item item, global::BaseEntity target)
	{
		base.UpdateActiveItem(item.uid);
		global::ThrownWeapon thrownWeapon = base.GetActiveItem().GetHeldEntity() as global::ThrownWeapon;
		if (thrownWeapon == null)
		{
			return false;
		}
		base.StartCoroutine(this.DoThrow(thrownWeapon, target));
		return true;
	}

	// Token: 0x06003B38 RID: 15160 RVA: 0x0016C694 File Offset: 0x0016A894
	private IEnumerator DoThrow(global::ThrownWeapon thrownWeapon, global::BaseEntity target)
	{
		this.modelState.aiming = true;
		yield return new WaitForSeconds(1.5f);
		this.SetAimDirection(Vector3Ex.Direction(target.transform.position, base.transform.position));
		thrownWeapon.ResetAttackCooldown();
		thrownWeapon.ServerThrow(target.transform.position);
		this.modelState.aiming = false;
		base.Invoke(new Action(this.EquipTest), 0.5f);
		yield break;
	}

	// Token: 0x06003B39 RID: 15161 RVA: 0x0016C6B4 File Offset: 0x0016A8B4
	public global::Item FindThrownWeapon()
	{
		if (base.inventory == null || base.inventory.containerBelt == null)
		{
			return null;
		}
		for (int i = 0; i < base.inventory.containerBelt.capacity; i++)
		{
			global::Item slot = base.inventory.containerBelt.GetSlot(i);
			if (slot != null && slot.GetHeldEntity() as global::ThrownWeapon != null)
			{
				return slot;
			}
		}
		return null;
	}

	// Token: 0x17000431 RID: 1073
	// (get) Token: 0x06003B3A RID: 15162 RVA: 0x0016C724 File Offset: 0x0016A924
	protected virtual string CorpsePath
	{
		get
		{
			return "assets/prefabs/npc/scientist/scientist_corpse.prefab";
		}
	}

	// Token: 0x17000432 RID: 1074
	// (get) Token: 0x06003B3B RID: 15163 RVA: 0x0016C72C File Offset: 0x0016A92C
	protected virtual bool ShouldCorpseTakeChildren
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000433 RID: 1075
	// (get) Token: 0x06003B3C RID: 15164 RVA: 0x0016C730 File Offset: 0x0016A930
	protected virtual bool KeepCorpseClothingIntact
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000434 RID: 1076
	// (get) Token: 0x06003B3D RID: 15165 RVA: 0x0016C734 File Offset: 0x0016A934
	protected virtual string OverrideCorpseName
	{
		get
		{
			return this.displayName;
		}
	}

	// Token: 0x17000435 RID: 1077
	// (get) Token: 0x06003B3E RID: 15166 RVA: 0x0016C73C File Offset: 0x0016A93C
	protected virtual bool CopyInventoryToCorpse
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06003B3F RID: 15167 RVA: 0x0016C740 File Offset: 0x0016A940
	public override global::BaseCorpse CreateCorpse(global::BasePlayer.PlayerFlags flagsOnDeath, Vector3 posOnDeath, Quaternion rotOnDeath, List<global::TriggerBase> triggersOnDeath, bool forceServerSide = false)
	{
		global::BaseCorpse result;
		using (TimeWarning.New("Create corpse", 0))
		{
			global::NPCPlayerCorpse npcplayerCorpse = base.DropCorpse(this.CorpsePath, flagsOnDeath, this.modelState) as global::NPCPlayerCorpse;
			if (npcplayerCorpse)
			{
				if (this.NavAgent != null)
				{
					npcplayerCorpse.transform.position += Vector3.down * this.NavAgent.baseOffset;
				}
				npcplayerCorpse.SetLootableIn(2f);
				npcplayerCorpse.SetFlag(global::BaseEntity.Flags.Reserved5, base.HasPlayerFlag(global::BasePlayer.PlayerFlags.DisplaySash), false, true);
				npcplayerCorpse.SetFlag(global::BaseEntity.Flags.Reserved2, true, false, true);
				if (this.CopyInventoryToCorpse)
				{
					npcplayerCorpse.TakeFrom(this, base.inventory.containerMain, base.inventory.containerWear, base.inventory.containerBelt);
				}
				else
				{
					npcplayerCorpse.CreateEmptyContainer(base.inventory.containerMain.capacity);
				}
				npcplayerCorpse.playerName = this.OverrideCorpseName;
				npcplayerCorpse.playerSteamID = this.userID;
				npcplayerCorpse.Spawn();
				if (this.ShouldCorpseTakeChildren)
				{
					npcplayerCorpse.TakeChildren(this);
				}
				for (int i = 0; i < npcplayerCorpse.containers.Length; i++)
				{
					global::ItemContainer itemContainer = npcplayerCorpse.containers[i];
					if (!this.KeepCorpseClothingIntact || i != 1)
					{
						itemContainer.Clear();
					}
				}
				object obj = Interface.CallHook("OnCorpsePopulate", this, npcplayerCorpse);
				if (obj is global::BaseCorpse)
				{
					return (global::BaseCorpse)obj;
				}
				this.ApplyLoot(npcplayerCorpse);
			}
			result = npcplayerCorpse;
		}
		return result;
	}

	// Token: 0x06003B40 RID: 15168 RVA: 0x0016C8E4 File Offset: 0x0016AAE4
	protected virtual void ApplyLoot(global::NPCPlayerCorpse corpse)
	{
	}

	// Token: 0x04002677 RID: 9847
	public float MovementTickStartDelay = 1f;

	// Token: 0x04002678 RID: 9848
	public global::AIInformationZone VirtualInfoZone;

	// Token: 0x04002679 RID: 9849
	public Vector3 finalDestination;

	// Token: 0x0400267A RID: 9850
	[NonSerialized]
	private float randomOffset;

	// Token: 0x0400267B RID: 9851
	[NonSerialized]
	public Vector3 spawnPos;

	// Token: 0x0400267C RID: 9852
	public global::PlayerInventoryProperties[] loadouts;

	// Token: 0x0400267D RID: 9853
	public LayerMask movementMask = 1503731969;

	// Token: 0x0400267E RID: 9854
	public bool LegacyNavigation = true;

	// Token: 0x0400267F RID: 9855
	public NavMeshAgent NavAgent;

	// Token: 0x04002680 RID: 9856
	public float damageScale = 1f;

	// Token: 0x04002681 RID: 9857
	public float shortRange = 10f;

	// Token: 0x04002682 RID: 9858
	public float attackLengthMaxShortRangeScale = 1f;

	// Token: 0x04002683 RID: 9859
	private bool _isDormant;

	// Token: 0x04002684 RID: 9860
	private string loadoutname;

	// Token: 0x04002685 RID: 9861
	public float lastGunShotTime;

	// Token: 0x04002686 RID: 9862
	public float triggerEndTime;

	// Token: 0x04002687 RID: 9863
	public float nextTriggerTime;

	// Token: 0x04002688 RID: 9864
	private float lastThinkTime;

	// Token: 0x04002689 RID: 9865
	private float lastPositionUpdateTime;

	// Token: 0x0400268A RID: 9866
	private float lastMovementTickTime;

	// Token: 0x0400268B RID: 9867
	public Vector3 lastPos;

	// Token: 0x0400268C RID: 9868
	private float lastThrowTime;
}
