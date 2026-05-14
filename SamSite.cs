using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200029F RID: 671
public class SamSite : global::ContainerIOEntity
{
	// Token: 0x06002C05 RID: 11269 RVA: 0x00117784 File Offset: 0x00115984
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("SamSite.OnRpcMessage", 0))
		{
			if (rpc == 3160662357U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ToggleDefenderMode ");
				}
				using (TimeWarning.New("ToggleDefenderMode", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3160662357U, "ToggleDefenderMode", this, player, 1UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3160662357U, "ToggleDefenderMode", this, player, 3f))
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
							this.ToggleDefenderMode(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in ToggleDefenderMode", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002C06 RID: 11270 RVA: 0x00117954 File Offset: 0x00115B54
	public override bool IsPowered()
	{
		return this.staticRespawn || base.HasFlag(global::BaseEntity.Flags.Reserved8);
	}

	// Token: 0x06002C07 RID: 11271 RVA: 0x0011796C File Offset: 0x00115B6C
	public override int ConsumptionAmount()
	{
		return 25;
	}

	// Token: 0x06002C08 RID: 11272 RVA: 0x00117970 File Offset: 0x00115B70
	public bool IsInDefenderMode()
	{
		return base.HasFlag(this.Flag_TargetMode);
	}

	// Token: 0x06002C09 RID: 11273 RVA: 0x00117980 File Offset: 0x00115B80
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
	}

	// Token: 0x06002C0A RID: 11274 RVA: 0x0011798C File Offset: 0x00115B8C
	public void SetTarget(global::SamSite.ISamSiteTarget target)
	{
		bool flag = this.currentTarget != target;
		this.currentTarget = target;
		if (!target.IsUnityNull<global::SamSite.ISamSiteTarget>())
		{
			this.mostRecentTargetType = target.SAMTargetType;
		}
		if (flag)
		{
			this.MarkIODirty();
		}
	}

	// Token: 0x06002C0B RID: 11275 RVA: 0x001179C0 File Offset: 0x00115BC0
	public void MarkIODirty()
	{
		if (this.staticRespawn)
		{
			return;
		}
		this.lastPassthroughEnergy = -1;
		base.MarkDirtyForceUpdateOutputs();
	}

	// Token: 0x06002C0C RID: 11276 RVA: 0x001179D8 File Offset: 0x00115BD8
	public void ClearTarget()
	{
		this.SetTarget(null);
	}

	// Token: 0x06002C0D RID: 11277 RVA: 0x001179E4 File Offset: 0x00115BE4
	public override void ServerInit()
	{
		base.ServerInit();
		global::SamSite.targetTypeUnknown = new global::SamSite.SamTargetType(this.vehicleScanRadius, 1f, 5f);
		global::SamSite.targetTypeVehicle = new global::SamSite.SamTargetType(this.vehicleScanRadius, 1f, 5f);
		global::SamSite.targetTypeMissile = new global::SamSite.SamTargetType(this.missileScanRadius, 2.25f, 3.5f);
		this.mostRecentTargetType = global::SamSite.targetTypeUnknown;
		this.ClearTarget();
		base.InvokeRandomized(new Action(this.TargetScan), 1f, 3f, 0.2f);
		this.currentAimDir = base.transform.forward;
		if (base.inventory != null && !this.staticRespawn)
		{
			base.inventory.onItemAddedRemoved = new Action<global::Item, bool>(this.OnItemAddedRemoved);
		}
	}

	// Token: 0x06002C0E RID: 11278 RVA: 0x00117AB0 File Offset: 0x00115CB0
	public void OnItemAddedRemoved(global::Item arg1, bool arg2)
	{
		this.EnsureAmmoLoaded();
		if (this.IsPowered())
		{
			this.MarkIODirty();
		}
	}

	// Token: 0x06002C0F RID: 11279 RVA: 0x00117AC8 File Offset: 0x00115CC8
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.samSite = Facepunch.Pool.Get<SAMSite>();
		info.msg.samSite.aimDir = this.GetAimDir();
	}

	// Token: 0x06002C10 RID: 11280 RVA: 0x00117AF8 File Offset: 0x00115CF8
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		if (this.staticRespawn && base.HasFlag(global::BaseEntity.Flags.Reserved1))
		{
			base.Invoke(new Action(this.SelfHeal), global::SamSite.staticrepairseconds);
		}
	}

	// Token: 0x06002C11 RID: 11281 RVA: 0x00117B2C File Offset: 0x00115D2C
	public void SelfHeal()
	{
		this.lifestate = global::BaseCombatEntity.LifeState.Alive;
		base.health = this.startHealth;
		base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, true);
	}

	// Token: 0x06002C12 RID: 11282 RVA: 0x00117B50 File Offset: 0x00115D50
	public override void Die(global::HitInfo info = null)
	{
		if (this.staticRespawn)
		{
			this.ClearTarget();
			Quaternion rotation = Quaternion.Euler(0f, Quaternion.LookRotation(this.currentAimDir, Vector3.up).eulerAngles.y, 0f);
			this.currentAimDir = rotation * Vector3.forward;
			base.Invoke(new Action(this.SelfHeal), global::SamSite.staticrepairseconds);
			this.lifestate = global::BaseCombatEntity.LifeState.Dead;
			base.health = 0f;
			base.SetFlag(global::BaseEntity.Flags.Reserved1, true, false, true);
			return;
		}
		base.Die(info);
	}

	// Token: 0x06002C13 RID: 11283 RVA: 0x00117BE8 File Offset: 0x00115DE8
	public void FixedUpdate()
	{
		Vector3 rhs = this.currentAimDir;
		if (!this.currentTarget.IsUnityNull<global::SamSite.ISamSiteTarget>() && this.IsPowered())
		{
			float num = this.projectileTest.Get().GetComponent<global::ServerProjectile>().speed * this.currentTarget.SAMTargetType.speedMultiplier;
			Vector3 a = this.currentTarget.CenterPoint();
			float num2 = Vector3.Distance(a, this.eyePoint.transform.position);
			float num3 = num2 / num;
			Vector3 a2 = a + this.currentTarget.GetWorldVelocity() * num3;
			num3 = Vector3.Distance(a2, this.eyePoint.transform.position) / num;
			a2 = a + this.currentTarget.GetWorldVelocity() * num3;
			if (this.currentTarget.GetWorldVelocity().magnitude > 0.1f)
			{
				float d = Mathf.Sin(UnityEngine.Time.time * 3f) * (1f + num3 * 0.5f);
				a2 += this.currentTarget.GetWorldVelocity().normalized * d;
			}
			this.currentAimDir = (a2 - this.eyePoint.transform.position).normalized;
			if (num2 > this.currentTarget.SAMTargetType.scanRadius)
			{
				this.ClearTarget();
			}
		}
		Vector3 vector = Quaternion.LookRotation(this.currentAimDir, base.transform.up).eulerAngles;
		vector = global::BaseMountable.ConvertVector(vector);
		float t = Mathf.InverseLerp(0f, 90f, -vector.x);
		float z = Mathf.Lerp(15f, -75f, t);
		Quaternion localRotation = Quaternion.Euler(0f, vector.y, 0f);
		this.yaw.transform.localRotation = localRotation;
		Quaternion localRotation2 = Quaternion.Euler(this.pitch.transform.localRotation.eulerAngles.x, this.pitch.transform.localRotation.eulerAngles.y, z);
		this.pitch.transform.localRotation = localRotation2;
		if (this.currentAimDir != rhs)
		{
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x06002C14 RID: 11284 RVA: 0x00117E3C File Offset: 0x0011603C
	public Vector3 GetAimDir()
	{
		return this.currentAimDir;
	}

	// Token: 0x06002C15 RID: 11285 RVA: 0x00117E44 File Offset: 0x00116044
	public bool HasValidTarget()
	{
		return !this.currentTarget.IsUnityNull<global::SamSite.ISamSiteTarget>();
	}

	// Token: 0x06002C16 RID: 11286 RVA: 0x00117E54 File Offset: 0x00116054
	protected override bool CanCompletePickup(global::BasePlayer player)
	{
		if (this.HasAmmo())
		{
			this.pickupErrorToFormat = new ValueTuple<Translate.Phrase, Translate.Phrase>(global::BaseCombatEntity.PickupErrors.ItemInventoryMustBeEmpty, this.pickup.itemTarget.displayName);
			return false;
		}
		return base.CanCompletePickup(player);
	}

	// Token: 0x06002C17 RID: 11287 RVA: 0x00117E88 File Offset: 0x00116088
	private void AddTargetSet(List<global::SamSite.ISamSiteTarget> allTargets, float scanRadius)
	{
		foreach (global::SamSite.ISamSiteTarget samSiteTarget in global::SamSite.ISamSiteTarget.serverList)
		{
			if (!(samSiteTarget is global::MLRSRocket) && Vector3.Distance(samSiteTarget.CenterPoint(), this.eyePoint.transform.position) < scanRadius)
			{
				allTargets.Add(samSiteTarget);
			}
		}
	}

	// Token: 0x06002C18 RID: 11288 RVA: 0x00117F00 File Offset: 0x00116100
	private void AddMLRSRockets(List<global::SamSite.ISamSiteTarget> allTargets, float scanRadius)
	{
		if (global::MLRSRocket.serverList.Count == 0)
		{
			return;
		}
		foreach (global::MLRSRocket mlrsrocket in global::MLRSRocket.serverList)
		{
			if (Vector3.Distance(mlrsrocket.transform.position, base.transform.position) < scanRadius)
			{
				allTargets.Add(mlrsrocket);
			}
		}
	}

	// Token: 0x06002C19 RID: 11289 RVA: 0x00117F80 File Offset: 0x00116180
	public void TargetScan()
	{
		if (!this.IsPowered())
		{
			this.lastTargetVisibleTime = 0f;
			return;
		}
		if (UnityEngine.Time.time > this.lastTargetVisibleTime + 3f)
		{
			this.ClearTarget();
		}
		if (!this.staticRespawn)
		{
			int num = (this.ammoItem != null && this.ammoItem.parent == base.inventory) ? this.ammoItem.amount : 0;
			bool flag = this.lastAmmoCount < this.lowAmmoThreshold;
			bool flag2 = num < this.lowAmmoThreshold;
			if (num != this.lastAmmoCount && flag != flag2)
			{
				this.MarkIODirty();
			}
			this.lastAmmoCount = num;
		}
		if (this.HasValidTarget())
		{
			return;
		}
		if (this.IsDead())
		{
			return;
		}
		List<global::SamSite.ISamSiteTarget> list = Facepunch.Pool.Get<List<global::SamSite.ISamSiteTarget>>();
		if (Interface.CallHook("OnSamSiteTargetScan", this, list) == null)
		{
			if (!this.IsInDefenderMode())
			{
				this.AddTargetSet(list, global::SamSite.targetTypeVehicle.scanRadius);
			}
			this.AddMLRSRockets(list, global::SamSite.targetTypeMissile.scanRadius);
		}
		global::SamSite.ISamSiteTarget samSiteTarget = null;
		foreach (global::SamSite.ISamSiteTarget samSiteTarget2 in list)
		{
			if (!samSiteTarget2.isClient && samSiteTarget2.CenterPoint().y >= this.eyePoint.transform.position.y && samSiteTarget2.IsVisible(this.eyePoint.transform.position, samSiteTarget2.SAMTargetType.scanRadius * 2f) && samSiteTarget2.IsValidSAMTarget(this.staticRespawn) && Interface.CallHook("OnSamSiteTarget", this, samSiteTarget2) == null)
			{
				samSiteTarget = samSiteTarget2;
				break;
			}
		}
		if (!samSiteTarget.IsUnityNull<global::SamSite.ISamSiteTarget>() && this.currentTarget != samSiteTarget)
		{
			this.lockOnTime = UnityEngine.Time.time + 0.5f;
		}
		this.SetTarget(samSiteTarget);
		if (!this.currentTarget.IsUnityNull<global::SamSite.ISamSiteTarget>())
		{
			this.lastTargetVisibleTime = UnityEngine.Time.time;
		}
		Facepunch.Pool.FreeUnmanaged<global::SamSite.ISamSiteTarget>(ref list);
		if (this.currentTarget.IsUnityNull<global::SamSite.ISamSiteTarget>())
		{
			base.CancelInvoke(new Action(this.WeaponTick));
			return;
		}
		base.InvokeRandomized(new Action(this.WeaponTick), 0f, 0.5f, 0.2f);
	}

	// Token: 0x06002C1A RID: 11290 RVA: 0x001181B8 File Offset: 0x001163B8
	public virtual bool HasAmmo()
	{
		return this.staticRespawn || (this.ammoItem != null && this.ammoItem.amount > 0 && this.ammoItem.parent == base.inventory);
	}

	// Token: 0x06002C1B RID: 11291 RVA: 0x001181F0 File Offset: 0x001163F0
	public void LoadAmmo()
	{
		if (this.staticRespawn)
		{
			return;
		}
		for (int i = 0; i < base.inventory.itemList.Count; i++)
		{
			global::Item item = base.inventory.itemList[i];
			if (item != null && item.info.itemid == this.ammoType.itemid && item.amount > 0)
			{
				this.ammoItem = item;
				return;
			}
		}
		this.ammoItem = null;
	}

	// Token: 0x06002C1C RID: 11292 RVA: 0x00118268 File Offset: 0x00116468
	public void EnsureAmmoLoaded()
	{
		if (!this.HasAmmo())
		{
			this.LoadAmmo();
		}
	}

	// Token: 0x06002C1D RID: 11293 RVA: 0x00118278 File Offset: 0x00116478
	public bool IsLoadingAmmo()
	{
		return base.IsInvoking(new Action(this.LoadAmmo));
	}

	// Token: 0x06002C1E RID: 11294 RVA: 0x0011828C File Offset: 0x0011648C
	private void ReloadVolley()
	{
		if (this.mostRecentTargetType == null)
		{
			this.mostRecentTargetType = global::SamSite.targetTypeUnknown;
		}
		float timeBetweenBursts = this.mostRecentTargetType.timeBetweenBursts;
		this.reloadVolleyFinishTime = UnityEngine.Time.time + timeBetweenBursts;
		this.firedCount = 0;
	}

	// Token: 0x06002C1F RID: 11295 RVA: 0x001182CC File Offset: 0x001164CC
	public void WeaponTick()
	{
		if (this.IsDead())
		{
			return;
		}
		if (UnityEngine.Time.time < this.reloadVolleyFinishTime)
		{
			return;
		}
		if ((this.firedCount > 0 && this.sinceLastRocketFired > global::SamSite.autoreloaddelay) || this.firedCount >= 6)
		{
			this.ReloadVolley();
			return;
		}
		if (UnityEngine.Time.time < this.lockOnTime)
		{
			return;
		}
		if (!this.IsPowered())
		{
			this.firedCount = 0;
			return;
		}
		this.EnsureAmmoLoaded();
		if (Interface.CallHook("CanSamSiteShoot", this) != null)
		{
			return;
		}
		if (!this.HasAmmo())
		{
			return;
		}
		bool flag = this.ammoItem != null && this.ammoItem.amount == this.lowAmmoThreshold;
		if (!this.staticRespawn && this.ammoItem != null)
		{
			this.ammoItem.UseItem(1);
		}
		this.firedCount++;
		this.sinceLastRocketFired = 0f;
		float speedMultiplier = 1f;
		if (!this.currentTarget.IsUnityNull<global::SamSite.ISamSiteTarget>())
		{
			speedMultiplier = this.currentTarget.SAMTargetType.speedMultiplier;
		}
		this.FireProjectile(this.tubes[this.currentTubeIndex].position, this.currentAimDir, speedMultiplier);
		global::Effect.server.Run(this.muzzleFlashTest.resourcePath, this, global::StringPool.Get("Tube " + (this.currentTubeIndex + 1).ToString()), Vector3.zero, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
		this.currentTubeIndex++;
		if (this.currentTubeIndex >= this.tubes.Length)
		{
			this.currentTubeIndex = 0;
		}
		if (flag)
		{
			this.MarkIODirty();
		}
	}

	// Token: 0x06002C20 RID: 11296 RVA: 0x00118460 File Offset: 0x00116660
	public void FireProjectile(Vector3 origin, Vector3 direction, float speedMultiplier)
	{
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.projectileTest.resourcePath, origin, Quaternion.LookRotation(direction, Vector3.up), true);
		if (baseEntity == null)
		{
			return;
		}
		baseEntity.creatorEntity = this;
		global::ServerProjectile component = baseEntity.GetComponent<global::ServerProjectile>();
		if (component)
		{
			component.InitializeVelocity(this.GetInheritedProjectileVelocity(direction) + direction * component.speed * speedMultiplier);
		}
		baseEntity.Spawn();
	}

	// Token: 0x06002C21 RID: 11297 RVA: 0x001184DC File Offset: 0x001166DC
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		int result = Mathf.Min(1, this.GetCurrentEnergy());
		if (outputSlot == 0)
		{
			if (this.currentTarget.IsUnityNull<global::SamSite.ISamSiteTarget>())
			{
				return 0;
			}
			return result;
		}
		else if (outputSlot == 1)
		{
			if (this.ammoItem == null || this.ammoItem.amount >= this.lowAmmoThreshold || this.ammoItem.parent != base.inventory)
			{
				return 0;
			}
			return result;
		}
		else
		{
			if (outputSlot != 2)
			{
				return this.GetCurrentEnergy();
			}
			if (this.HasAmmo())
			{
				return 0;
			}
			return result;
		}
	}

	// Token: 0x06002C22 RID: 11298 RVA: 0x00118558 File Offset: 0x00116758
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(1UL)]
	private void ToggleDefenderMode(global::BaseEntity.RPCMessage msg)
	{
		if (this.staticRespawn)
		{
			return;
		}
		global::BasePlayer player = msg.player;
		if (player == null || !player.CanBuild())
		{
			return;
		}
		bool flag = msg.read.Bit();
		if (flag == this.IsInDefenderMode())
		{
			return;
		}
		if (Interface.CallHook("OnSamSiteModeToggle", this, player, flag) != null)
		{
			return;
		}
		base.SetFlag(this.Flag_ManuallySetMode, flag, false, true);
		base.SetFlag(this.Flag_TargetMode, flag, false, true);
	}

	// Token: 0x06002C23 RID: 11299 RVA: 0x001185D4 File Offset: 0x001167D4
	public override void UpdateHasPower(int inputAmount, int inputSlot)
	{
		if (inputSlot == 0)
		{
			base.UpdateHasPower(inputAmount, inputSlot);
		}
	}

	// Token: 0x06002C24 RID: 11300 RVA: 0x001185E4 File Offset: 0x001167E4
	public override void UpdateFromInput(int inputAmount, int inputSlot)
	{
		if (inputSlot == 0)
		{
			base.UpdateFromInput(inputAmount, inputSlot);
			return;
		}
		if (inputSlot == 1)
		{
			if (this.input1Amount != inputAmount)
			{
				bool flag = base.HasFlag(this.Flag_ManuallySetMode);
				base.SetFlag(this.Flag_TargetMode, (inputAmount == 0) ? flag : (!flag), false, true);
			}
			this.input1Amount = inputAmount;
		}
	}

	// Token: 0x04001863 RID: 6243
	[Header("SAM Site")]
	public Animator pitchAnimator;

	// Token: 0x04001864 RID: 6244
	public GameObject yaw;

	// Token: 0x04001865 RID: 6245
	public GameObject pitch;

	// Token: 0x04001866 RID: 6246
	public GameObject gear;

	// Token: 0x04001867 RID: 6247
	public Transform eyePoint;

	// Token: 0x04001868 RID: 6248
	public float gearEpislonDegrees = 20f;

	// Token: 0x04001869 RID: 6249
	public float turnSpeed = 1f;

	// Token: 0x0400186A RID: 6250
	public float clientLerpSpeed = 1f;

	// Token: 0x0400186B RID: 6251
	public Vector3 currentAimDir = Vector3.forward;

	// Token: 0x0400186C RID: 6252
	public Vector3 targetAimDir = Vector3.forward;

	// Token: 0x0400186D RID: 6253
	public float vehicleScanRadius = 350f;

	// Token: 0x0400186E RID: 6254
	public float missileScanRadius = 500f;

	// Token: 0x0400186F RID: 6255
	public global::GameObjectRef projectileTest;

	// Token: 0x04001870 RID: 6256
	public global::GameObjectRef muzzleFlashTest;

	// Token: 0x04001871 RID: 6257
	public bool staticRespawn;

	// Token: 0x04001872 RID: 6258
	public global::ItemDefinition ammoType;

	// Token: 0x04001873 RID: 6259
	public Transform[] tubes;

	// Token: 0x04001874 RID: 6260
	[ServerVar(Help = "how long until static sam sites auto repair")]
	public static float staticrepairseconds = 1200f;

	// Token: 0x04001875 RID: 6261
	[ServerVar(Help = "Delay before SAM sites that haven't shot a target will auto-reload")]
	public static float autoreloaddelay = 45f;

	// Token: 0x04001876 RID: 6262
	public global::SoundDefinition yawMovementLoopDef;

	// Token: 0x04001877 RID: 6263
	public float yawGainLerp = 8f;

	// Token: 0x04001878 RID: 6264
	public float yawGainMovementSpeedMult = 0.1f;

	// Token: 0x04001879 RID: 6265
	public global::SoundDefinition pitchMovementLoopDef;

	// Token: 0x0400187A RID: 6266
	public float pitchGainLerp = 10f;

	// Token: 0x0400187B RID: 6267
	public float pitchGainMovementSpeedMult = 0.5f;

	// Token: 0x0400187C RID: 6268
	public int lowAmmoThreshold = 5;

	// Token: 0x0400187D RID: 6269
	public global::BaseEntity.Flags Flag_TargetMode = global::BaseEntity.Flags.Reserved9;

	// Token: 0x0400187E RID: 6270
	public global::BaseEntity.Flags Flag_ManuallySetMode = global::BaseEntity.Flags.Reserved10;

	// Token: 0x0400187F RID: 6271
	public static global::SamSite.SamTargetType targetTypeUnknown;

	// Token: 0x04001880 RID: 6272
	public static global::SamSite.SamTargetType targetTypeVehicle;

	// Token: 0x04001881 RID: 6273
	public static global::SamSite.SamTargetType targetTypeMissile;

	// Token: 0x04001882 RID: 6274
	public global::SamSite.ISamSiteTarget currentTarget;

	// Token: 0x04001883 RID: 6275
	public global::SamSite.SamTargetType mostRecentTargetType;

	// Token: 0x04001884 RID: 6276
	public global::Item ammoItem;

	// Token: 0x04001885 RID: 6277
	public float lockOnTime;

	// Token: 0x04001886 RID: 6278
	public float lastTargetVisibleTime;

	// Token: 0x04001887 RID: 6279
	public int lastAmmoCount;

	// Token: 0x04001888 RID: 6280
	public int currentTubeIndex;

	// Token: 0x04001889 RID: 6281
	public int firedCount;

	// Token: 0x0400188A RID: 6282
	private float reloadVolleyFinishTime;

	// Token: 0x0400188B RID: 6283
	private TimeSince sinceLastRocketFired;

	// Token: 0x0400188C RID: 6284
	private int input1Amount;

	// Token: 0x020002A0 RID: 672
	public interface ISamSiteTarget
	{
		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06002C27 RID: 11303
		global::SamSite.SamTargetType SAMTargetType { get; }

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06002C28 RID: 11304
		bool isClient { get; }

		// Token: 0x06002C29 RID: 11305
		bool IsValidSAMTarget(bool staticRespawn);

		// Token: 0x06002C2A RID: 11306
		Vector3 CenterPoint();

		// Token: 0x06002C2B RID: 11307
		Vector3 GetWorldVelocity();

		// Token: 0x06002C2C RID: 11308
		bool IsVisible(Vector3 position, float maxDistance = float.PositiveInfinity);

		// Token: 0x0400188D RID: 6285
		public static List<global::SamSite.ISamSiteTarget> serverList = new List<global::SamSite.ISamSiteTarget>();
	}

	// Token: 0x020002A1 RID: 673
	public class SamTargetType
	{
		// Token: 0x06002C2E RID: 11310 RVA: 0x00118708 File Offset: 0x00116908
		public SamTargetType(float scanRadius, float speedMultiplier, float timeBetweenBursts)
		{
			this.scanRadius = scanRadius;
			this.speedMultiplier = speedMultiplier;
			this.timeBetweenBursts = timeBetweenBursts;
		}

		// Token: 0x0400188E RID: 6286
		public readonly float scanRadius;

		// Token: 0x0400188F RID: 6287
		public readonly float speedMultiplier;

		// Token: 0x04001890 RID: 6288
		public readonly float timeBetweenBursts;
	}
}
