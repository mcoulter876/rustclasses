using System;
using System.Collections.Generic;
using Facepunch;
using Oxide.Core;
using ProtoBuf;
using Rust.Modular;
using UnityEngine;

// Token: 0x020009AC RID: 2476
public abstract class BaseModularVehicle : global::GroundVehicle, IPrefabPreProcess, global::PlayerInventory.ICanMoveFrom
{
	// Token: 0x17000608 RID: 1544
	// (get) Token: 0x0600502D RID: 20525 RVA: 0x001CF5B0 File Offset: 0x001CD7B0
	public Vector3 CentreOfMass
	{
		get
		{
			return this.centreOfMassTransform.localPosition;
		}
	}

	// Token: 0x17000609 RID: 1545
	// (get) Token: 0x0600502E RID: 20526 RVA: 0x001CF5C0 File Offset: 0x001CD7C0
	public int NumAttachedModules
	{
		get
		{
			return this.AttachedModuleEntities.Count;
		}
	}

	// Token: 0x1700060A RID: 1546
	// (get) Token: 0x0600502F RID: 20527 RVA: 0x001CF5D0 File Offset: 0x001CD7D0
	public bool HasAnyModules
	{
		get
		{
			return this.AttachedModuleEntities.Count > 0;
		}
	}

	// Token: 0x1700060B RID: 1547
	// (get) Token: 0x06005030 RID: 20528 RVA: 0x001CF5E0 File Offset: 0x001CD7E0
	public List<global::BaseVehicleModule> AttachedModuleEntities { get; } = new List<global::BaseVehicleModule>();

	// Token: 0x1700060C RID: 1548
	// (get) Token: 0x06005031 RID: 20529 RVA: 0x001CF5E8 File Offset: 0x001CD7E8
	public int TotalSockets
	{
		get
		{
			return this.moduleSockets.Count;
		}
	}

	// Token: 0x1700060D RID: 1549
	// (get) Token: 0x06005032 RID: 20530 RVA: 0x001CF5F8 File Offset: 0x001CD7F8
	public int NumFreeSockets
	{
		get
		{
			int num = 0;
			for (int i = 0; i < this.NumAttachedModules; i++)
			{
				num += this.AttachedModuleEntities[i].GetNumSocketsTaken();
			}
			return this.TotalSockets - num;
		}
	}

	// Token: 0x1700060E RID: 1550
	// (get) Token: 0x06005033 RID: 20531 RVA: 0x001CF634 File Offset: 0x001CD834
	private float Mass
	{
		get
		{
			if (base.isServer)
			{
				return this.rigidBody.mass;
			}
			return this._mass;
		}
	}

	// Token: 0x1700060F RID: 1551
	// (get) Token: 0x06005034 RID: 20532 RVA: 0x001CF650 File Offset: 0x001CD850
	// (set) Token: 0x06005035 RID: 20533 RVA: 0x001CF658 File Offset: 0x001CD858
	public float TotalMass { get; set; }

	// Token: 0x17000610 RID: 1552
	// (get) Token: 0x06005036 RID: 20534 RVA: 0x001CF664 File Offset: 0x001CD864
	public bool IsKinematic
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved6);
		}
	}

	// Token: 0x17000611 RID: 1553
	// (get) Token: 0x06005037 RID: 20535 RVA: 0x001CF674 File Offset: 0x001CD874
	public virtual bool IsLockable
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000612 RID: 1554
	// (get) Token: 0x06005038 RID: 20536 RVA: 0x001CF678 File Offset: 0x001CD878
	// (set) Token: 0x06005039 RID: 20537 RVA: 0x001CF680 File Offset: 0x001CD880
	public bool HasInited { get; private set; }

	// Token: 0x17000613 RID: 1555
	// (get) Token: 0x0600503A RID: 20538 RVA: 0x001CF68C File Offset: 0x001CD88C
	public global::ItemDefinition AssociatedItemDef
	{
		get
		{
			return this.repair.itemTarget;
		}
	}

	// Token: 0x17000614 RID: 1556
	// (get) Token: 0x0600503B RID: 20539 RVA: 0x001CF69C File Offset: 0x001CD89C
	public bool IsEditableNow
	{
		get
		{
			return base.isServer && this.inEditableLocation && this.CouldBeEdited();
		}
	}

	// Token: 0x0600503C RID: 20540 RVA: 0x001CF6B8 File Offset: 0x001CD8B8
	public override void InitShared()
	{
		base.InitShared();
		this.AddMass(this.Mass, this.CentreOfMass, base.transform.position);
		this.HasInited = true;
		foreach (global::BaseVehicleModule baseVehicleModule in this.AttachedModuleEntities)
		{
			baseVehicleModule.RefreshConditionals(false);
		}
	}

	// Token: 0x0600503D RID: 20541 RVA: 0x001CF734 File Offset: 0x001CD934
	public virtual bool PlayerCanUseThis(global::BasePlayer player, global::ModularCarCodeLock.LockType lockType)
	{
		return true;
	}

	// Token: 0x0600503E RID: 20542 RVA: 0x001CF738 File Offset: 0x001CD938
	public bool TryDeduceSocketIndex(global::BaseVehicleModule addedModule, out int index)
	{
		if (addedModule.FirstSocketIndex >= 0)
		{
			index = addedModule.FirstSocketIndex;
			return index >= 0;
		}
		index = -1;
		for (int i = 0; i < this.moduleSockets.Count; i++)
		{
			if (Vector3.SqrMagnitude(this.moduleSockets[i].WorldPosition - addedModule.transform.position) < 0.1f)
			{
				index = i;
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600503F RID: 20543 RVA: 0x001CF7AC File Offset: 0x001CD9AC
	public void AddMass(float moduleMass, Vector3 moduleCOM, Vector3 moduleWorldPos)
	{
		if (base.isServer)
		{
			Vector3 vector = base.transform.InverseTransformPoint(moduleWorldPos) + moduleCOM;
			if (this.TotalMass == 0f)
			{
				this.SetMass(moduleMass);
				this.SetCOM(vector);
				return;
			}
			float num = this.TotalMass + moduleMass;
			Vector3 com = this.realLocalCOM * (this.TotalMass / num) + vector * (moduleMass / num);
			this.SetMass(num);
			this.SetCOM(com);
		}
	}

	// Token: 0x06005040 RID: 20544 RVA: 0x001CF82C File Offset: 0x001CDA2C
	public void RemoveMass(float moduleMass, Vector3 moduleCOM, Vector3 moduleWorldPos)
	{
		if (base.isServer)
		{
			float num = this.TotalMass - moduleMass;
			Vector3 a = base.transform.InverseTransformPoint(moduleWorldPos) + moduleCOM;
			Vector3 com = (this.realLocalCOM - a * (moduleMass / this.TotalMass)) / (num / this.TotalMass);
			this.SetMass(num);
			this.SetCOM(com);
		}
	}

	// Token: 0x06005041 RID: 20545 RVA: 0x001CF894 File Offset: 0x001CDA94
	public bool TryGetModuleAt(int socketIndex, out global::BaseVehicleModule result)
	{
		if (socketIndex < 0 || socketIndex >= this.moduleSockets.Count)
		{
			result = null;
			return false;
		}
		foreach (global::BaseVehicleModule baseVehicleModule in this.AttachedModuleEntities)
		{
			int firstSocketIndex = baseVehicleModule.FirstSocketIndex;
			int num = firstSocketIndex + baseVehicleModule.GetNumSocketsTaken() - 1;
			if (firstSocketIndex <= socketIndex && num >= socketIndex)
			{
				result = baseVehicleModule;
				return true;
			}
		}
		result = null;
		return false;
	}

	// Token: 0x06005042 RID: 20546 RVA: 0x001CF91C File Offset: 0x001CDB1C
	public Rust.Modular.ModularVehicleSocket GetSocket(int index)
	{
		if (index < 0 || index >= this.moduleSockets.Count)
		{
			return null;
		}
		return this.moduleSockets[index];
	}

	// Token: 0x06005043 RID: 20547 RVA: 0x001CF940 File Offset: 0x001CDB40
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		ModularVehicle modularVehicle = info.msg.modularVehicle;
	}

	// Token: 0x06005044 RID: 20548 RVA: 0x001CF958 File Offset: 0x001CDB58
	public override bool CanPushNow(global::BasePlayer pusher)
	{
		return base.CanPushNow(pusher) && !this.IsKinematic && !this.IsEditableNow;
	}

	// Token: 0x06005045 RID: 20549 RVA: 0x001CF978 File Offset: 0x001CDB78
	public override void OnChildAdded(global::BaseEntity childEntity)
	{
		base.OnChildAdded(childEntity);
		global::BaseVehicleModule module = childEntity as global::BaseVehicleModule;
		if (module != null)
		{
			Action action = delegate()
			{
				this.ModuleEntityAdded(module);
			};
			this.moduleAddActions[module] = action;
			module.Invoke(action, 0f);
		}
	}

	// Token: 0x06005046 RID: 20550 RVA: 0x001CF9E0 File Offset: 0x001CDBE0
	public override void OnChildRemoved(global::BaseEntity childEntity)
	{
		base.OnChildRemoved(childEntity);
		global::BaseVehicleModule baseVehicleModule = childEntity as global::BaseVehicleModule;
		if (baseVehicleModule != null)
		{
			this.ModuleEntityRemoved(baseVehicleModule);
		}
	}

	// Token: 0x06005047 RID: 20551 RVA: 0x001CFA08 File Offset: 0x001CDC08
	public virtual void ModuleEntityAdded(global::BaseVehicleModule addedModule)
	{
		if (this.AttachedModuleEntities.Contains(addedModule))
		{
			return;
		}
		if (base.isServer && (this == null || this.IsDead() || base.IsDestroyed))
		{
			if (addedModule != null && !addedModule.IsDestroyed)
			{
				addedModule.Kill(global::BaseNetworkable.DestroyMode.None);
			}
			return;
		}
		int num = -1;
		if (base.isServer && addedModule.AssociatedItemInstance != null)
		{
			num = addedModule.AssociatedItemInstance.position;
		}
		if (num == -1 && !this.TryDeduceSocketIndex(addedModule, out num))
		{
			string text = string.Format("{0}: Couldn't get socket index from position ({1}).", base.GetType().Name, addedModule.transform.position);
			for (int i = 0; i < this.moduleSockets.Count; i++)
			{
				text += string.Format(" Sqr dist to socket {0} at {1} is {2}.", i, this.moduleSockets[i].WorldPosition, Vector3.SqrMagnitude(this.moduleSockets[i].WorldPosition - addedModule.transform.position));
			}
			Debug.LogError(text, addedModule.gameObject);
			return;
		}
		if (this.moduleAddActions.ContainsKey(addedModule))
		{
			this.moduleAddActions.Remove(addedModule);
		}
		this.AttachedModuleEntities.Add(addedModule);
		addedModule.ModuleAdded(this, num);
		this.AddMass(addedModule.Mass, addedModule.CentreOfMass, addedModule.transform.position);
		if (base.isServer && !this.Inventory.TrySyncModuleInventory(addedModule, num))
		{
			Debug.LogError(string.Format("{0}: Unable to add module {1} to socket ({2}). Destroying it.", base.GetType().Name, addedModule.name, num), base.gameObject);
			addedModule.Kill(global::BaseNetworkable.DestroyMode.None);
			this.AttachedModuleEntities.Remove(addedModule);
			return;
		}
		this.RefreshModulesExcept(addedModule);
		if (base.isServer)
		{
			this.UpdateMountFlags();
		}
	}

	// Token: 0x06005048 RID: 20552 RVA: 0x001CFBEC File Offset: 0x001CDDEC
	public virtual void ModuleEntityRemoved(global::BaseVehicleModule removedModule)
	{
		if (base.IsDestroyed)
		{
			return;
		}
		if (this.moduleAddActions.ContainsKey(removedModule))
		{
			removedModule.CancelInvoke(this.moduleAddActions[removedModule]);
			this.moduleAddActions.Remove(removedModule);
		}
		if (!this.AttachedModuleEntities.Contains(removedModule))
		{
			return;
		}
		this.RemoveMass(removedModule.Mass, removedModule.CentreOfMass, removedModule.transform.position);
		this.AttachedModuleEntities.Remove(removedModule);
		removedModule.ModuleRemoved();
		this.RefreshModulesExcept(removedModule);
		if (base.isServer)
		{
			this.UpdateMountFlags();
		}
	}

	// Token: 0x06005049 RID: 20553 RVA: 0x001CFC84 File Offset: 0x001CDE84
	public void RefreshModulesExcept(global::BaseVehicleModule ignoredModule)
	{
		foreach (global::BaseVehicleModule baseVehicleModule in this.AttachedModuleEntities)
		{
			if (baseVehicleModule != ignoredModule)
			{
				baseVehicleModule.OtherVehicleModulesChanged();
			}
		}
	}

	// Token: 0x17000615 RID: 1557
	// (get) Token: 0x0600504A RID: 20554 RVA: 0x001CFCE0 File Offset: 0x001CDEE0
	// (set) Token: 0x0600504B RID: 20555 RVA: 0x001CFCE8 File Offset: 0x001CDEE8
	public Rust.Modular.ModularVehicleInventory Inventory { get; set; }

	// Token: 0x0600504C RID: 20556 RVA: 0x001CFCF4 File Offset: 0x001CDEF4
	public override void ServerInit()
	{
		base.ServerInit();
		if (!this.disablePhysics)
		{
			this.rigidBody.isKinematic = false;
		}
		this.prevEditable = this.IsEditableNow;
		if (this.Inventory == null)
		{
			this.Inventory = new Rust.Modular.ModularVehicleInventory(this, this.AssociatedItemDef, true);
		}
	}

	// Token: 0x0600504D RID: 20557 RVA: 0x001CFD44 File Offset: 0x001CDF44
	public override void PreServerLoad()
	{
		base.PreServerLoad();
		if (this.Inventory == null)
		{
			this.Inventory = new Rust.Modular.ModularVehicleInventory(this, this.AssociatedItemDef, false);
		}
	}

	// Token: 0x0600504E RID: 20558 RVA: 0x001CFD68 File Offset: 0x001CDF68
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		if (this.Inventory != null && !this.Inventory.UID.IsValid)
		{
			this.Inventory.GiveUIDs();
		}
		base.SetFlag(global::BaseEntity.Flags.Open, false, false, true);
	}

	// Token: 0x0600504F RID: 20559 RVA: 0x001CFDB0 File Offset: 0x001CDFB0
	public override void DoServerDestroy()
	{
		base.DoServerDestroy();
		if (this.Inventory != null)
		{
			this.Inventory.Dispose();
			this.Inventory = null;
		}
	}

	// Token: 0x06005050 RID: 20560 RVA: 0x001CFDD4 File Offset: 0x001CDFD4
	public override float AntiHackVelocity()
	{
		return Mathf.Max(this.GetMaxForwardSpeed() * 1.3f, 30f);
	}

	// Token: 0x06005051 RID: 20561
	public abstract bool IsComplete();

	// Token: 0x06005052 RID: 20562 RVA: 0x001CFDEC File Offset: 0x001CDFEC
	public bool CouldBeEdited()
	{
		return !this.AnyMounted() && !this.IsDead();
	}

	// Token: 0x06005053 RID: 20563 RVA: 0x001CFE04 File Offset: 0x001CE004
	public void DisablePhysics()
	{
		this.disablePhysics = true;
		this.rigidBody.isKinematic = true;
	}

	// Token: 0x06005054 RID: 20564 RVA: 0x001CFE1C File Offset: 0x001CE01C
	public void EnablePhysics()
	{
		this.disablePhysics = false;
		this.rigidBody.isKinematic = false;
	}

	// Token: 0x06005055 RID: 20565 RVA: 0x001CFE34 File Offset: 0x001CE034
	public override void VehicleFixedUpdate()
	{
		using (TimeWarning.New("BaseModularVehicle.VehicleFixedUpdate", 0))
		{
			base.VehicleFixedUpdate();
			if (this.IsEditableNow != this.prevEditable)
			{
				base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
				this.prevEditable = this.IsEditableNow;
			}
			base.SetFlag(global::BaseEntity.Flags.Reserved6, this.rigidBody.isKinematic, false, true);
		}
	}

	// Token: 0x06005056 RID: 20566 RVA: 0x001CFEA8 File Offset: 0x001CE0A8
	public override bool MountEligable(global::BasePlayer player)
	{
		return base.MountEligable(player) && !this.IsDead() && (!base.HasDriver() || base.Velocity.magnitude < 2f);
	}

	// Token: 0x06005057 RID: 20567 RVA: 0x001CFEEC File Offset: 0x001CE0EC
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.modularVehicle = Pool.Get<ModularVehicle>();
		info.msg.modularVehicle.editable = this.IsEditableNow;
	}

	// Token: 0x06005058 RID: 20568 RVA: 0x001CFF1C File Offset: 0x001CE11C
	public global::PlayerInventory.CanMoveFromResponse CanMoveFrom(global::BasePlayer player, global::Item item)
	{
		global::BaseVehicleModule moduleForItem = this.GetModuleForItem(item);
		if (!(moduleForItem != null))
		{
			return global::PlayerInventory.CanMoveFromResponse.Success();
		}
		object obj = Interface.CallHook("OnVehicleModuleMove", moduleForItem, this, player);
		if (obj is global::PlayerInventory.CanMoveFromResponse)
		{
			return (global::PlayerInventory.CanMoveFromResponse)obj;
		}
		return new global::PlayerInventory.CanMoveFromResponse(moduleForItem.CanBeMovedNow(), moduleForItem.CannotBeMovedNowReason());
	}

	// Token: 0x06005059 RID: 20569
	protected abstract Vector3 GetCOMMultiplier();

	// Token: 0x0600505A RID: 20570 RVA: 0x001CFF70 File Offset: 0x001CE170
	public virtual void ModuleHurt(global::BaseVehicleModule hurtModule, global::HitInfo info)
	{
		base.DoExplosionForce(info);
	}

	// Token: 0x0600505B RID: 20571
	public abstract void ModuleReachedZeroHealth();

	// Token: 0x0600505C RID: 20572 RVA: 0x001CFF7C File Offset: 0x001CE17C
	public bool TryAddModule(global::Item moduleItem, int socketIndex)
	{
		string str;
		if (!this.ModuleCanBeAdded(moduleItem, socketIndex, out str))
		{
			Debug.LogError(base.GetType().Name + ": Can't add module: " + str);
			return false;
		}
		bool flag = this.Inventory.TryAddModuleItem(moduleItem, socketIndex);
		if (!flag)
		{
			Debug.LogError(base.GetType().Name + ": Couldn't add new item!");
		}
		return flag;
	}

	// Token: 0x0600505D RID: 20573 RVA: 0x001CFFDC File Offset: 0x001CE1DC
	public bool TryAddModule(global::Item moduleItem)
	{
		Rust.Modular.ItemModVehicleModule component = moduleItem.info.GetComponent<Rust.Modular.ItemModVehicleModule>();
		if (component == null)
		{
			return false;
		}
		int socketsTaken = component.socketsTaken;
		int num = this.Inventory.TryGetFreeSocket(socketsTaken);
		return num >= 0 && this.TryAddModule(moduleItem, num);
	}

	// Token: 0x0600505E RID: 20574 RVA: 0x001D0024 File Offset: 0x001CE224
	public bool ModuleCanBeAdded(global::Item moduleItem, int socketIndex, out string failureReason)
	{
		if (!base.isServer)
		{
			failureReason = "Can only add modules on server";
			return false;
		}
		if (moduleItem == null)
		{
			failureReason = "Module item is null";
			return false;
		}
		if (moduleItem.info.category != global::ItemCategory.Component)
		{
			failureReason = "Not a component type item";
			return false;
		}
		Rust.Modular.ItemModVehicleModule component = moduleItem.info.GetComponent<Rust.Modular.ItemModVehicleModule>();
		if (component == null)
		{
			failureReason = "Not the right item module type";
			return false;
		}
		int socketsTaken = component.socketsTaken;
		if (socketIndex < 0)
		{
			socketIndex = this.Inventory.TryGetFreeSocket(socketsTaken);
		}
		if (!this.Inventory.SocketsAreFree(socketIndex, socketsTaken, moduleItem))
		{
			failureReason = "One or more desired sockets already in use";
			return false;
		}
		failureReason = string.Empty;
		return true;
	}

	// Token: 0x0600505F RID: 20575 RVA: 0x001D00C0 File Offset: 0x001CE2C0
	public global::BaseVehicleModule CreatePhysicalModuleEntity(global::Item moduleItem, Rust.Modular.ItemModVehicleModule itemModModule, int socketIndex)
	{
		Vector3 worldPosition = this.moduleSockets[socketIndex].WorldPosition;
		Quaternion worldRotation = this.moduleSockets[socketIndex].WorldRotation;
		global::BaseVehicleModule baseVehicleModule = itemModModule.CreateModuleEntity(this, worldPosition, worldRotation);
		baseVehicleModule.AssociatedItemInstance = moduleItem;
		this.SetUpModule(baseVehicleModule, moduleItem);
		return baseVehicleModule;
	}

	// Token: 0x06005060 RID: 20576 RVA: 0x001D010C File Offset: 0x001CE30C
	public void SetUpModule(global::BaseVehicleModule moduleEntity, global::Item moduleItem)
	{
		moduleEntity.InitializeHealth(moduleItem.condition, moduleItem.maxCondition);
		if (moduleItem.condition < moduleItem.maxCondition)
		{
			moduleEntity.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x06005061 RID: 20577 RVA: 0x001D0138 File Offset: 0x001CE338
	public global::Item GetVehicleItem(ItemId itemUID)
	{
		global::Item item = this.Inventory.ChassisContainer.FindItemByUID(itemUID);
		if (item == null)
		{
			item = this.Inventory.ModuleContainer.FindItemByUID(itemUID);
		}
		return item;
	}

	// Token: 0x06005062 RID: 20578 RVA: 0x001D0170 File Offset: 0x001CE370
	public global::BaseVehicleModule GetModuleForItem(global::Item item)
	{
		if (item == null)
		{
			return null;
		}
		foreach (global::BaseVehicleModule baseVehicleModule in this.AttachedModuleEntities)
		{
			if (baseVehicleModule.AssociatedItemInstance == item)
			{
				return baseVehicleModule;
			}
		}
		return null;
	}

	// Token: 0x06005063 RID: 20579 RVA: 0x001D01D4 File Offset: 0x001CE3D4
	public void SetMass(float mass)
	{
		this.TotalMass = mass;
		this.rigidBody.mass = this.TotalMass;
	}

	// Token: 0x06005064 RID: 20580 RVA: 0x001D01F0 File Offset: 0x001CE3F0
	public void SetCOM(Vector3 com)
	{
		this.realLocalCOM = com;
		this.rigidBody.centerOfMass = Vector3.Scale(this.realLocalCOM, this.GetCOMMultiplier());
	}

	// Token: 0x04003E3B RID: 15931
	[Header("Modular Vehicle")]
	[SerializeField]
	public List<Rust.Modular.ModularVehicleSocket> moduleSockets;

	// Token: 0x04003E3C RID: 15932
	[SerializeField]
	public Transform centreOfMassTransform;

	// Token: 0x04003E3D RID: 15933
	[SerializeField]
	public Transform waterSample;

	// Token: 0x04003E3E RID: 15934
	[SerializeField]
	public LODGroup lodGroup;

	// Token: 0x04003E3F RID: 15935
	public global::GameObjectRef keyEnterDialog;

	// Token: 0x04003E41 RID: 15937
	private float _mass = -1f;

	// Token: 0x04003E44 RID: 15940
	public const global::BaseEntity.Flags FLAG_KINEMATIC = global::BaseEntity.Flags.Reserved6;

	// Token: 0x04003E45 RID: 15941
	public Dictionary<global::BaseVehicleModule, Action> moduleAddActions = new Dictionary<global::BaseVehicleModule, Action>();

	// Token: 0x04003E46 RID: 15942
	public bool inEditableLocation;

	// Token: 0x04003E47 RID: 15943
	public bool prevEditable;

	// Token: 0x04003E48 RID: 15944
	public bool immuneToDecay;

	// Token: 0x04003E4A RID: 15946
	public Vector3 realLocalCOM;

	// Token: 0x04003E4B RID: 15947
	public global::Item AssociatedItemInstance;

	// Token: 0x04003E4C RID: 15948
	private bool disablePhysics;
}
