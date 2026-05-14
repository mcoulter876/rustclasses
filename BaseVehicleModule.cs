using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using Rust;
using Rust.Modular;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000150 RID: 336
public class BaseVehicleModule : global::BaseVehicle, IPrefabPreProcess
{
	// Token: 0x060019D5 RID: 6613 RVA: 0x0009B750 File Offset: 0x00099950
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("BaseVehicleModule.OnRpcMessage", 0))
		{
			if (rpc == 2683376664U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_Use ");
				}
				using (TimeWarning.New("RPC_Use", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2683376664U, "RPC_Use", this, player, 3f, false))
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
							this.RPC_Use(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_Use", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000174 RID: 372
	// (get) Token: 0x060019D6 RID: 6614 RVA: 0x0009B904 File Offset: 0x00099B04
	// (set) Token: 0x060019D7 RID: 6615 RVA: 0x0009B90C File Offset: 0x00099B0C
	public global::BaseModularVehicle Vehicle { get; private set; }

	// Token: 0x17000175 RID: 373
	// (get) Token: 0x060019D8 RID: 6616 RVA: 0x0009B918 File Offset: 0x00099B18
	// (set) Token: 0x060019D9 RID: 6617 RVA: 0x0009B920 File Offset: 0x00099B20
	public int FirstSocketIndex { get; private set; } = -1;

	// Token: 0x17000176 RID: 374
	// (get) Token: 0x060019DA RID: 6618 RVA: 0x0009B92C File Offset: 0x00099B2C
	public Vector3 CentreOfMass
	{
		get
		{
			return this.centreOfMassTransform.localPosition;
		}
	}

	// Token: 0x17000177 RID: 375
	// (get) Token: 0x060019DB RID: 6619 RVA: 0x0009B93C File Offset: 0x00099B3C
	public float Mass
	{
		get
		{
			return this.mass;
		}
	}

	// Token: 0x17000178 RID: 376
	// (get) Token: 0x060019DC RID: 6620 RVA: 0x0009B944 File Offset: 0x00099B44
	public NetworkableId ID
	{
		get
		{
			return this.net.ID;
		}
	}

	// Token: 0x17000179 RID: 377
	// (get) Token: 0x060019DD RID: 6621 RVA: 0x0009B954 File Offset: 0x00099B54
	public bool IsOnAVehicle
	{
		get
		{
			return this.Vehicle != null;
		}
	}

	// Token: 0x1700017A RID: 378
	// (get) Token: 0x060019DE RID: 6622 RVA: 0x0009B964 File Offset: 0x00099B64
	public global::ItemDefinition AssociatedItemDef
	{
		get
		{
			return this.repair.itemTarget;
		}
	}

	// Token: 0x1700017B RID: 379
	// (get) Token: 0x060019DF RID: 6623 RVA: 0x0009B974 File Offset: 0x00099B74
	public virtual bool HasSeating
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700017C RID: 380
	// (get) Token: 0x060019E0 RID: 6624 RVA: 0x0009B978 File Offset: 0x00099B78
	public virtual bool HasAnEngine
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700017D RID: 381
	// (get) Token: 0x060019E1 RID: 6625 RVA: 0x0009B97C File Offset: 0x00099B7C
	bool IPrefabPreProcess.CanRunDuringBundling
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060019E2 RID: 6626 RVA: 0x0009B980 File Offset: 0x00099B80
	public override void PreProcess(IPrefabProcessor process, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		base.PreProcess(process, rootObj, name, serverside, clientside, bundling);
		this.damageRenderer = base.GetComponent<global::DamageRenderer>();
		this.RefreshParameters();
		this.lights = base.GetComponentsInChildren<global::VehicleLight>();
	}

	// Token: 0x060019E3 RID: 6627 RVA: 0x0009B9B0 File Offset: 0x00099BB0
	public override bool SupportsChildDeployables()
	{
		return true;
	}

	// Token: 0x060019E4 RID: 6628 RVA: 0x0009B9B4 File Offset: 0x00099BB4
	public void RefreshParameters()
	{
		for (int i = this.conditionals.Count - 1; i >= 0; i--)
		{
			Rust.Modular.ConditionalObject conditionalObject = this.conditionals[i];
			if (conditionalObject.gameObject == null)
			{
				this.conditionals.RemoveAt(i);
			}
			else if (conditionalObject.restrictOnHealth)
			{
				conditionalObject.healthRestrictionMin = Mathf.Clamp01(conditionalObject.healthRestrictionMin);
				conditionalObject.healthRestrictionMax = Mathf.Clamp01(conditionalObject.healthRestrictionMax);
			}
			if (conditionalObject.gameObject != null)
			{
				global::Gibbable component = conditionalObject.gameObject.GetComponent<global::Gibbable>();
				if (component != null)
				{
					component.isConditional = true;
				}
			}
		}
	}

	// Token: 0x060019E5 RID: 6629 RVA: 0x0009BA5C File Offset: 0x00099C5C
	public override global::BaseVehicle VehicleParent()
	{
		return base.GetParentEntity() as global::BaseVehicle;
	}

	// Token: 0x060019E6 RID: 6630 RVA: 0x0009BA6C File Offset: 0x00099C6C
	public virtual void ModuleAdded(global::BaseModularVehicle vehicle, int firstSocketIndex)
	{
		this.Vehicle = vehicle;
		this.FirstSocketIndex = firstSocketIndex;
		this.TimeSinceAddedToVehicle = 0f;
		if (base.isServer)
		{
			global::TriggerParent[] array = this.triggerParents;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].associatedMountable = vehicle;
			}
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
		this.RefreshConditionals(false);
	}

	// Token: 0x060019E7 RID: 6631 RVA: 0x0009BACC File Offset: 0x00099CCC
	public virtual void ModuleRemoved()
	{
		this.Vehicle = null;
		this.FirstSocketIndex = -1;
		if (base.isServer)
		{
			global::TriggerParent[] array = this.triggerParents;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].associatedMountable = null;
			}
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x060019E8 RID: 6632 RVA: 0x0009BB14 File Offset: 0x00099D14
	public void OtherVehicleModulesChanged()
	{
		this.RefreshConditionals(false);
	}

	// Token: 0x060019E9 RID: 6633 RVA: 0x0009BB20 File Offset: 0x00099D20
	public override bool CanBeLooted(global::BasePlayer player)
	{
		return this.IsOnAVehicle && this.Vehicle.CanBeLooted(player);
	}

	// Token: 0x060019EA RID: 6634 RVA: 0x0009BB38 File Offset: 0x00099D38
	public bool KeycodeEntryBlocked(global::BasePlayer player)
	{
		if (this.IsOnAVehicle)
		{
			global::ModularCar modularCar = this.Vehicle as global::ModularCar;
			if (modularCar != null)
			{
				return modularCar.KeycodeEntryBlocked(player);
			}
		}
		return false;
	}

	// Token: 0x060019EB RID: 6635 RVA: 0x0009BB68 File Offset: 0x00099D68
	public virtual void OnEngineStateChanged(global::VehicleEngineController<global::GroundVehicle>.EngineState oldState, global::VehicleEngineController<global::GroundVehicle>.EngineState newState)
	{
		if (base.isServer && newState == global::VehicleEngineController<global::GroundVehicle>.EngineState.Off)
		{
			for (int i = 0; i < this.children.Count; i++)
			{
				global::ModularCarRadio modularCarRadio = this.children[i] as global::ModularCarRadio;
				if (modularCarRadio != null)
				{
					modularCarRadio.TryForceOff();
				}
			}
		}
	}

	// Token: 0x060019EC RID: 6636 RVA: 0x0009BBB4 File Offset: 0x00099DB4
	public override float MaxHealth()
	{
		if (this.maxHealthOverride > 0f)
		{
			return this.maxHealthOverride;
		}
		if (this.AssociatedItemDef != null)
		{
			return this.AssociatedItemDef.condition.max;
		}
		return base.MaxHealth();
	}

	// Token: 0x060019ED RID: 6637 RVA: 0x0009BBF0 File Offset: 0x00099DF0
	public override float StartHealth()
	{
		return this.MaxHealth();
	}

	// Token: 0x060019EE RID: 6638 RVA: 0x0009BBF8 File Offset: 0x00099DF8
	public int GetNumSocketsTaken()
	{
		if (this.AssociatedItemDef == null)
		{
			return 1;
		}
		return this.AssociatedItemDef.GetComponent<Rust.Modular.ItemModVehicleModule>().socketsTaken;
	}

	// Token: 0x060019EF RID: 6639 RVA: 0x0009BC1C File Offset: 0x00099E1C
	public List<Rust.Modular.ConditionalObject> GetConditionals()
	{
		List<Rust.Modular.ConditionalObject> list = new List<Rust.Modular.ConditionalObject>();
		foreach (Rust.Modular.ConditionalObject conditionalObject in this.conditionals)
		{
			if (conditionalObject.gameObject != null)
			{
				list.Add(conditionalObject);
			}
		}
		return list;
	}

	// Token: 0x060019F0 RID: 6640 RVA: 0x0009BC84 File Offset: 0x00099E84
	public virtual float GetMaxDriveForce()
	{
		return 0f;
	}

	// Token: 0x060019F1 RID: 6641 RVA: 0x0009BC8C File Offset: 0x00099E8C
	public void RefreshConditionals(bool canGib)
	{
		if (base.IsDestroyed || !this.IsOnAVehicle || !this.Vehicle.HasInited)
		{
			return;
		}
		foreach (Rust.Modular.ConditionalObject conditional in this.conditionals)
		{
			this.RefreshConditional(conditional, canGib);
		}
		this.prevRefreshHealth = this.Health();
		this.prevRefreshVehicleIsDead = this.Vehicle.IsDead();
		this.prevRefreshVehicleIsLockable = this.Vehicle.IsLockable;
		this.PostConditionalRefresh();
	}

	// Token: 0x060019F2 RID: 6642 RVA: 0x0009BD34 File Offset: 0x00099F34
	protected virtual void PostConditionalRefresh()
	{
	}

	// Token: 0x060019F3 RID: 6643 RVA: 0x0009BD38 File Offset: 0x00099F38
	private void RefreshConditional(Rust.Modular.ConditionalObject conditional, bool canGib)
	{
		if (conditional == null || conditional.gameObject == null)
		{
			return;
		}
		bool flag = true;
		if (conditional.restrictOnHealth)
		{
			if (Mathf.Approximately(conditional.healthRestrictionMin, conditional.healthRestrictionMax))
			{
				flag = Mathf.Approximately(base.healthFraction, conditional.healthRestrictionMin);
			}
			else
			{
				flag = (base.healthFraction > conditional.healthRestrictionMin && base.healthFraction <= conditional.healthRestrictionMax);
			}
			if (canGib)
			{
			}
		}
		if (flag && this.IsOnAVehicle && conditional.restrictOnLockable)
		{
			flag = (this.Vehicle.IsLockable == conditional.lockableRestriction);
		}
		if (flag && conditional.restrictOnAdjacent)
		{
			bool flag2 = false;
			bool flag3 = false;
			global::BaseVehicleModule moduleEntity;
			if (this.TryGetAdjacentModuleInFront(out moduleEntity))
			{
				flag2 = this.InSameVisualGroupAs(moduleEntity, conditional.adjacentMatch);
			}
			if (this.TryGetAdjacentModuleBehind(out moduleEntity))
			{
				flag3 = this.InSameVisualGroupAs(moduleEntity, conditional.adjacentMatch);
			}
			switch (conditional.adjacentRestriction)
			{
			case Rust.Modular.ConditionalObject.AdjacentCondition.SameInFront:
				flag = flag2;
				break;
			case Rust.Modular.ConditionalObject.AdjacentCondition.SameBehind:
				flag = flag3;
				break;
			case Rust.Modular.ConditionalObject.AdjacentCondition.DifferentInFront:
				flag = !flag2;
				break;
			case Rust.Modular.ConditionalObject.AdjacentCondition.DifferentBehind:
				flag = !flag3;
				break;
			case Rust.Modular.ConditionalObject.AdjacentCondition.BothDifferent:
				flag = (!flag2 && !flag3);
				break;
			case Rust.Modular.ConditionalObject.AdjacentCondition.BothSame:
				flag = (flag2 && flag3);
				break;
			}
		}
		if (flag)
		{
			if (!this.IsOnAVehicle)
			{
				for (int i = 0; i < conditional.socketSettings.Length; i++)
				{
					flag = !conditional.socketSettings[i].HasSocketRestrictions;
					if (!flag)
					{
						break;
					}
				}
			}
			else
			{
				for (int j = 0; j < conditional.socketSettings.Length; j++)
				{
					Rust.Modular.ModularVehicleSocket socket = this.Vehicle.GetSocket(this.FirstSocketIndex + j);
					if (socket == null)
					{
						Debug.LogWarning(string.Format("{0} module got NULL socket at index {1}. Total vehicle sockets: {2} FirstSocketIndex: {3} Sockets taken: {4}", new object[]
						{
							this.AssociatedItemDef.displayName.translated,
							this.FirstSocketIndex + j,
							this.Vehicle.TotalSockets,
							this.FirstSocketIndex,
							conditional.socketSettings.Length
						}));
					}
					flag = (socket != null && socket.ShouldBeActive(conditional.socketSettings[j]));
					if (!flag)
					{
						break;
					}
				}
			}
		}
		bool activeInHierarchy = conditional.gameObject.activeInHierarchy;
		conditional.SetActive(flag);
	}

	// Token: 0x060019F4 RID: 6644 RVA: 0x0009BF80 File Offset: 0x0009A180
	private bool TryGetAdjacentModuleInFront(out global::BaseVehicleModule result)
	{
		if (!this.IsOnAVehicle)
		{
			result = null;
			return false;
		}
		int socketIndex = this.FirstSocketIndex - 1;
		return this.Vehicle.TryGetModuleAt(socketIndex, out result);
	}

	// Token: 0x060019F5 RID: 6645 RVA: 0x0009BFB0 File Offset: 0x0009A1B0
	private bool TryGetAdjacentModuleBehind(out global::BaseVehicleModule result)
	{
		if (!this.IsOnAVehicle)
		{
			result = null;
			return false;
		}
		int num = this.FirstSocketIndex + this.GetNumSocketsTaken() - 1;
		return this.Vehicle.TryGetModuleAt(num + 1, out result);
	}

	// Token: 0x060019F6 RID: 6646 RVA: 0x0009BFEC File Offset: 0x0009A1EC
	private bool InSameVisualGroupAs(global::BaseVehicleModule moduleEntity, Rust.Modular.ConditionalObject.AdjacentMatchType matchType)
	{
		if (moduleEntity == null)
		{
			return false;
		}
		if (this.visualGroup == global::BaseVehicleModule.VisualGroup.None)
		{
			return matchType != Rust.Modular.ConditionalObject.AdjacentMatchType.GroupNotExact && moduleEntity.prefabID == this.prefabID;
		}
		switch (matchType)
		{
		case Rust.Modular.ConditionalObject.AdjacentMatchType.GroupOrExact:
			return moduleEntity.prefabID == this.prefabID || moduleEntity.visualGroup == this.visualGroup;
		case Rust.Modular.ConditionalObject.AdjacentMatchType.ExactOnly:
			return moduleEntity.prefabID == this.prefabID;
		case Rust.Modular.ConditionalObject.AdjacentMatchType.GroupNotExact:
			return moduleEntity.prefabID != this.prefabID && moduleEntity.visualGroup == this.visualGroup;
		default:
			return false;
		}
	}

	// Token: 0x060019F7 RID: 6647 RVA: 0x0009C084 File Offset: 0x0009A284
	protected bool CanBeUsedNowBy(global::BasePlayer player)
	{
		return this.IsOnAVehicle && !(player == null) && !this.Vehicle.IsEditableNow && !this.Vehicle.IsDead() && this.Vehicle.PlayerIsMounted(player) && this.Vehicle.PlayerCanUseThis(player, global::ModularCarCodeLock.LockType.General);
	}

	// Token: 0x060019F8 RID: 6648 RVA: 0x0009C0DC File Offset: 0x0009A2DC
	public bool PlayerIsLookingAtUsable(string lookingAtColldierName, string usableColliderName)
	{
		return string.Compare(lookingAtColldierName, usableColliderName, true) == 0;
	}

	// Token: 0x060019F9 RID: 6649 RVA: 0x0009C0EC File Offset: 0x0009A2EC
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
	}

	// Token: 0x060019FA RID: 6650 RVA: 0x0009C0F8 File Offset: 0x0009A2F8
	public override bool IsVehicleRoot()
	{
		return false;
	}

	// Token: 0x1700017E RID: 382
	// (get) Token: 0x060019FB RID: 6651 RVA: 0x0009C0FC File Offset: 0x0009A2FC
	// (set) Token: 0x060019FC RID: 6652 RVA: 0x0009C104 File Offset: 0x0009A304
	public bool PropagateDamage { get; private set; } = true;

	// Token: 0x060019FD RID: 6653 RVA: 0x0009C110 File Offset: 0x0009A310
	public override void VehicleFixedUpdate()
	{
		if (!this.isSpawned || !this.IsOnAVehicle)
		{
			return;
		}
		using (TimeWarning.New("BaseVehicleModule.VehicleFixedUpdate", 0))
		{
			base.VehicleFixedUpdate();
			if (this.Vehicle.IsEditableNow && this.AssociatedItemInstance != null && this.timeSinceItemLockRefresh > 1f)
			{
				this.AssociatedItemInstance.LockUnlock(!this.CanBeMovedNow());
				this.timeSinceItemLockRefresh = 0f;
			}
			for (int i = 0; i < this.slidingComponents.Length; i++)
			{
				this.slidingComponents[i].ServerUpdateTick(this);
			}
		}
	}

	// Token: 0x060019FE RID: 6654 RVA: 0x0009C1C8 File Offset: 0x0009A3C8
	public override void Hurt(global::HitInfo info)
	{
		if (!base.IsTransferProtected() && this.IsOnAVehicle)
		{
			this.Vehicle.ModuleHurt(this, info);
		}
		base.Hurt(info);
	}

	// Token: 0x060019FF RID: 6655 RVA: 0x0009C1F0 File Offset: 0x0009A3F0
	public override void OnHealthChanged(float oldValue, float newValue)
	{
		base.OnHealthChanged(oldValue, newValue);
		if (!base.isServer)
		{
			return;
		}
		if (this.IsOnAVehicle)
		{
			if (this.Vehicle.IsDead())
			{
				return;
			}
			if (this.AssociatedItemInstance != null)
			{
				this.AssociatedItemInstance.condition = this.Health();
			}
			if (newValue <= 0f)
			{
				this.Vehicle.ModuleReachedZeroHealth();
			}
		}
		this.RefreshConditionals(true);
	}

	// Token: 0x06001A00 RID: 6656 RVA: 0x0009C258 File Offset: 0x0009A458
	public bool CanBeMovedNow()
	{
		return !this.IsOnAVehicle || this.CanBeMovedNowOnVehicle();
	}

	// Token: 0x06001A01 RID: 6657 RVA: 0x0009C26C File Offset: 0x0009A46C
	protected virtual bool CanBeMovedNowOnVehicle()
	{
		return true;
	}

	// Token: 0x06001A02 RID: 6658 RVA: 0x0009C270 File Offset: 0x0009A470
	public virtual Translate.Phrase CannotBeMovedNowReason()
	{
		return null;
	}

	// Token: 0x06001A03 RID: 6659 RVA: 0x0009C274 File Offset: 0x0009A474
	public virtual float GetAdjustedDriveForce(float absSpeed, float topSpeed)
	{
		return 0f;
	}

	// Token: 0x06001A04 RID: 6660 RVA: 0x0009C27C File Offset: 0x0009A47C
	public void AcceptPropagatedDamage(float amount, Rust.DamageType type, global::BaseEntity attacker = null, bool useProtection = true)
	{
		this.PropagateDamage = false;
		base.Hurt(amount, type, attacker, useProtection);
		this.PropagateDamage = true;
	}

	// Token: 0x06001A05 RID: 6661 RVA: 0x0009C298 File Offset: 0x0009A498
	public override void Die(global::HitInfo info = null)
	{
	}

	// Token: 0x06001A06 RID: 6662 RVA: 0x0009C29C File Offset: 0x0009A49C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void RPC_Use(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!this.CanBeUsedNowBy(player))
		{
			return;
		}
		string lookingAtColldierName = msg.read.String(256, false);
		foreach (Rust.Modular.VehicleModuleSlidingComponent vehicleModuleSlidingComponent in this.slidingComponents)
		{
			if (this.PlayerIsLookingAtUsable(lookingAtColldierName, vehicleModuleSlidingComponent.interactionColliderName))
			{
				vehicleModuleSlidingComponent.Use(this);
				break;
			}
		}
		foreach (global::VehicleModuleButtonComponent vehicleModuleButtonComponent in this.buttonComponents)
		{
			if (vehicleModuleButtonComponent == null)
			{
				return;
			}
			if (this.PlayerIsLookingAtUsable(lookingAtColldierName, vehicleModuleButtonComponent.interactionColliderName))
			{
				vehicleModuleButtonComponent.ServerUse(player, this);
				return;
			}
		}
	}

	// Token: 0x06001A07 RID: 6663 RVA: 0x0009C344 File Offset: 0x0009A544
	public override void AdminKill()
	{
		if (this.IsOnAVehicle)
		{
			this.Vehicle.AdminKill();
		}
	}

	// Token: 0x06001A08 RID: 6664 RVA: 0x0009C35C File Offset: 0x0009A55C
	public override bool AdminFixUp(int tier)
	{
		return (!this.IsOnAVehicle || !this.Vehicle.IsDead()) && base.AdminFixUp(tier);
	}

	// Token: 0x06001A09 RID: 6665 RVA: 0x0009C37C File Offset: 0x0009A57C
	public virtual void OnPlayerDismountedVehicle(global::BasePlayer player)
	{
	}

	// Token: 0x06001A0A RID: 6666 RVA: 0x0009C380 File Offset: 0x0009A580
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.vehicleModule = Facepunch.Pool.Get<VehicleModule>();
		info.msg.vehicleModule.socketIndex = this.FirstSocketIndex;
	}

	// Token: 0x04000AD9 RID: 2777
	[SerializeField]
	[Header("Vehicle Module")]
	private Transform centreOfMassTransform;

	// Token: 0x04000ADA RID: 2778
	[SerializeField]
	private float mass = 100f;

	// Token: 0x04000ADB RID: 2779
	public global::BaseVehicleModule.VisualGroup visualGroup;

	// Token: 0x04000ADC RID: 2780
	[HideInInspector]
	[SerializeField]
	private global::VehicleLight[] lights;

	// Token: 0x04000ADF RID: 2783
	public global::BaseVehicleModule.LODLevel[] lodRenderers;

	// Token: 0x04000AE0 RID: 2784
	[HideInInspector]
	[SerializeField]
	private List<Rust.Modular.ConditionalObject> conditionals;

	// Token: 0x04000AE1 RID: 2785
	[Header("Trigger Parent")]
	[SerializeField]
	private global::TriggerParent[] triggerParents;

	// Token: 0x04000AE2 RID: 2786
	[Header("Sliding Components")]
	[SerializeField]
	private Rust.Modular.VehicleModuleSlidingComponent[] slidingComponents;

	// Token: 0x04000AE3 RID: 2787
	[SerializeField]
	protected global::VehicleModuleButtonComponent[] buttonComponents;

	// Token: 0x04000AE4 RID: 2788
	private TimeSince TimeSinceAddedToVehicle;

	// Token: 0x04000AE5 RID: 2789
	private float prevRefreshHealth = -1f;

	// Token: 0x04000AE6 RID: 2790
	private bool prevRefreshVehicleIsDead;

	// Token: 0x04000AE7 RID: 2791
	private bool prevRefreshVehicleIsLockable;

	// Token: 0x04000AE8 RID: 2792
	public global::Item AssociatedItemInstance;

	// Token: 0x04000AEA RID: 2794
	private TimeSince timeSinceItemLockRefresh;

	// Token: 0x04000AEB RID: 2795
	private const float TIME_BETWEEN_LOCK_REFRESH = 1f;

	// Token: 0x02000151 RID: 337
	public enum VisualGroup
	{
		// Token: 0x04000AED RID: 2797
		None,
		// Token: 0x04000AEE RID: 2798
		Engine,
		// Token: 0x04000AEF RID: 2799
		Cabin,
		// Token: 0x04000AF0 RID: 2800
		Flatbed
	}

	// Token: 0x02000152 RID: 338
	[Serializable]
	public class LODLevel
	{
		// Token: 0x04000AF1 RID: 2801
		public Renderer[] renderers;
	}
}
