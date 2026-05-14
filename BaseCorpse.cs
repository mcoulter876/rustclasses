using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x020007AC RID: 1964
public class BaseCorpse : global::BaseCombatEntity, global::Hopper.IHopperTarget
{
	// Token: 0x1700052A RID: 1322
	// (get) Token: 0x060045DB RID: 17883 RVA: 0x0019E1CC File Offset: 0x0019C3CC
	public virtual bool CorpseIsRagdoll
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060045DC RID: 17884 RVA: 0x0019E1D0 File Offset: 0x0019C3D0
	public override void ResetState()
	{
		this.spawnGroup = null;
		base.ResetState();
	}

	// Token: 0x1700052B RID: 1323
	// (get) Token: 0x060045DD RID: 17885 RVA: 0x0019E1E0 File Offset: 0x0019C3E0
	public bool IsSleeping
	{
		get
		{
			return this.rigidBody != null && this.rigidBody.IsSleeping();
		}
	}

	// Token: 0x060045DE RID: 17886 RVA: 0x0019E200 File Offset: 0x0019C400
	public override void ServerInit()
	{
		base.ServerInit();
		this.rigidBody = this.SetupRigidBody();
		this.ResetRemovalTime();
		this.resourceDispenser = base.GetComponent<global::ResourceDispenser>();
		SingletonComponent<global::NpcFoodManager>.Instance.Add(this);
	}

	// Token: 0x060045DF RID: 17887 RVA: 0x0019E234 File Offset: 0x0019C434
	public virtual void ServerInitCorpse(global::BaseEntity pr, Vector3 posOnDeah, Quaternion rotOnDeath, global::BasePlayer.PlayerFlags playerFlagsOnDeath, ModelState modelState)
	{
		this.parentEnt = pr;
		base.transform.SetPositionAndRotation(this.parentEnt.CenterPoint(), this.parentEnt.transform.rotation);
		global::SpawnPointInstance component = base.GetComponent<global::SpawnPointInstance>();
		if (component != null)
		{
			this.spawnGroup = (component.parentSpawnPointUser as global::SpawnGroup);
		}
	}

	// Token: 0x060045E0 RID: 17888 RVA: 0x0019E290 File Offset: 0x0019C490
	public virtual bool CanRemove()
	{
		return true;
	}

	// Token: 0x060045E1 RID: 17889 RVA: 0x0019E294 File Offset: 0x0019C494
	public void RemoveCorpse()
	{
		if (!this.CanRemove())
		{
			this.ResetRemovalTime();
			return;
		}
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x060045E2 RID: 17890 RVA: 0x0019E2AC File Offset: 0x0019C4AC
	public override void DestroyShared()
	{
		base.DestroyShared();
		if (base.isServer)
		{
			SingletonComponent<global::NpcFoodManager>.Instance.Remove(this);
		}
	}

	// Token: 0x060045E3 RID: 17891 RVA: 0x0019E2C8 File Offset: 0x0019C4C8
	public void ResetRemovalTime(float dur)
	{
		using (TimeWarning.New("ResetRemovalTime", 0))
		{
			if (base.IsInvoking(new Action(this.RemoveCorpse)))
			{
				base.CancelInvoke(new Action(this.RemoveCorpse));
			}
			base.Invoke(new Action(this.RemoveCorpse), dur);
		}
	}

	// Token: 0x060045E4 RID: 17892 RVA: 0x0019E338 File Offset: 0x0019C538
	public virtual float GetRemovalTime()
	{
		global::BaseGameMode activeGameMode = global::BaseGameMode.GetActiveGameMode(true);
		if (activeGameMode != null)
		{
			return activeGameMode.CorpseRemovalTime(this);
		}
		return ConVar.Server.corpsedespawn;
	}

	// Token: 0x060045E5 RID: 17893 RVA: 0x0019E364 File Offset: 0x0019C564
	public void ResetRemovalTime()
	{
		this.ResetRemovalTime(this.GetRemovalTime());
	}

	// Token: 0x060045E6 RID: 17894 RVA: 0x0019E374 File Offset: 0x0019C574
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.corpse = Facepunch.Pool.Get<Corpse>();
		if (this.parentEnt.IsValid())
		{
			info.msg.corpse.parentID = this.parentEnt.net.ID;
		}
	}

	// Token: 0x060045E7 RID: 17895 RVA: 0x0019E3C8 File Offset: 0x0019C5C8
	public void TakeChildren(global::BaseEntity takeChildrenFrom)
	{
		if (takeChildrenFrom.children == null)
		{
			return;
		}
		using (TimeWarning.New("Corpse.TakeChildren", 0))
		{
			global::BaseEntity[] array = takeChildrenFrom.children.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SwitchParent(this);
			}
		}
	}

	// Token: 0x060045E8 RID: 17896 RVA: 0x0019E42C File Offset: 0x0019C62C
	public override void ApplyInheritedVelocity(Vector3 velocity)
	{
	}

	// Token: 0x060045E9 RID: 17897 RVA: 0x0019E430 File Offset: 0x0019C630
	private Rigidbody SetupRigidBody()
	{
		if (!this.prefabRagdoll.isValid)
		{
			return base.GetComponent<Rigidbody>();
		}
		if (base.isServer)
		{
			GameObject gameObject = base.gameManager.FindPrefab(this.prefabRagdoll.resourcePath);
			if (gameObject == null)
			{
				return null;
			}
			global::Ragdoll component = gameObject.GetComponent<global::Ragdoll>();
			if (component == null)
			{
				return null;
			}
			if (component.primaryBody == null)
			{
				Debug.LogError("[BaseCorpse] ragdoll.primaryBody isn't set!" + component.gameObject.name);
				return null;
			}
			if (base.gameObject.GetComponent<Collider>() == null)
			{
				BoxCollider component2 = component.primaryBody.GetComponent<BoxCollider>();
				if (component2 == null)
				{
					Debug.LogError("Ragdoll has unsupported primary collider (make it supported) ", component);
					return null;
				}
				BoxCollider boxCollider = base.gameObject.AddComponent<BoxCollider>();
				boxCollider.size = component2.size * 2f;
				boxCollider.center = component2.center;
				boxCollider.sharedMaterial = component2.sharedMaterial;
			}
		}
		Rigidbody rigidbody = base.GetComponent<Rigidbody>();
		if (rigidbody == null)
		{
			rigidbody = base.gameObject.AddComponent<Rigidbody>();
			rigidbody.mass = 10f;
			rigidbody.drag = 0.5f;
			rigidbody.angularDrag = 0.5f;
		}
		rigidbody.useGravity = true;
		rigidbody.collisionDetectionMode = CollisionDetectionMode.Discrete;
		rigidbody.sleepThreshold = Mathf.Max(0.05f, UnityEngine.Physics.sleepThreshold);
		if (base.isServer)
		{
			global::Buoyancy component3 = base.GetComponent<global::Buoyancy>();
			if (component3 != null)
			{
				component3.rigidBody = rigidbody;
			}
			Vector3 velocity = Vector3Ex.Range(-1f, 1f);
			velocity.y += 1f;
			rigidbody.velocity = velocity;
			rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
			rigidbody.angularVelocity = Vector3Ex.Range(-10f, 10f);
		}
		return rigidbody;
	}

	// Token: 0x060045EA RID: 17898 RVA: 0x0019E5F0 File Offset: 0x0019C7F0
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.corpse != null)
		{
			this.Load(info.msg.corpse);
		}
	}

	// Token: 0x060045EB RID: 17899 RVA: 0x0019E618 File Offset: 0x0019C818
	private void Load(Corpse corpse)
	{
		if (base.isServer)
		{
			this.parentEnt = (global::BaseNetworkable.serverEntities.Find(corpse.parentID) as global::BaseEntity);
		}
		bool isClient = base.isClient;
	}

	// Token: 0x060045EC RID: 17900 RVA: 0x0019E644 File Offset: 0x0019C844
	public override void OnAttacked(global::HitInfo info)
	{
		if (base.isServer)
		{
			this.ResetRemovalTime();
			if (this.blockDamageIfNotGather)
			{
				global::BaseMelee baseMelee = info.Weapon as global::BaseMelee;
				if (baseMelee != null && baseMelee.GetGatherInfoFromIndex(global::ResourceDispenser.GatherType.Flesh).gatherDamage == 0f)
				{
					return;
				}
			}
			if (this.resourceDispenser)
			{
				this.resourceDispenser.DoGather(info, this);
			}
			if (!info.DidGather)
			{
				base.OnAttacked(info);
			}
			if (this.CorpseIsRagdoll)
			{
				this.PushRagdoll(info);
			}
		}
	}

	// Token: 0x060045ED RID: 17901 RVA: 0x0019E6C4 File Offset: 0x0019C8C4
	protected virtual void PushRagdoll(global::HitInfo info)
	{
		List<Rigidbody> list = Facepunch.Pool.Get<List<Rigidbody>>();
		global::Vis.Components<Rigidbody>(info.HitPositionWorld, 0.5f, list, 512, QueryTriggerInteraction.Collide);
		this.PushRigidbodies(list, info.HitPositionWorld, info.attackNormal);
		Facepunch.Pool.FreeUnmanaged<Rigidbody>(ref list);
	}

	// Token: 0x060045EE RID: 17902 RVA: 0x0019E708 File Offset: 0x0019C908
	protected void PushRigidbodies(List<Rigidbody> rbs, Vector3 hitPos, Vector3 hitNormal)
	{
		foreach (Rigidbody rigidbody in rbs)
		{
			float value = Vector3.Distance(hitPos, rigidbody.position);
			float num = 1f - Mathf.InverseLerp(0f, 0.5f, value);
			if (num > 0f)
			{
				if (num < 0.5f)
				{
					num = 0.5f;
				}
				rigidbody.AddForceAtPosition(hitNormal * 2.5f * num, hitPos, ForceMode.Impulse);
			}
		}
	}

	// Token: 0x060045EF RID: 17903 RVA: 0x0019E7A4 File Offset: 0x0019C9A4
	public override string Categorize()
	{
		return "corpse";
	}

	// Token: 0x1700052C RID: 1324
	// (get) Token: 0x060045F0 RID: 17904 RVA: 0x0019E7AC File Offset: 0x0019C9AC
	public override global::BaseEntity.TraitFlag Traits
	{
		get
		{
			return base.Traits | global::BaseEntity.TraitFlag.Food | global::BaseEntity.TraitFlag.Meat;
		}
	}

	// Token: 0x060045F1 RID: 17905 RVA: 0x0019E7BC File Offset: 0x0019C9BC
	public override void Eat(global::BaseNpc baseNpc, float timeSpent)
	{
		this.ResetRemovalTime();
		base.Hurt(timeSpent * 5f);
		baseNpc.AddCalories(timeSpent * 2f);
	}

	// Token: 0x060045F2 RID: 17906 RVA: 0x0019E7E0 File Offset: 0x0019C9E0
	public void PrepareForHopper()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved1, true, false, true);
		Collider collider;
		if (base.TryGetComponent<Collider>(out collider))
		{
			collider.enabled = false;
		}
	}

	// Token: 0x060045F3 RID: 17907 RVA: 0x0019E80C File Offset: 0x0019CA0C
	public void HopperCancelled()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, true);
		Collider collider;
		if (base.TryGetComponent<Collider>(out collider))
		{
			collider.enabled = true;
		}
	}

	// Token: 0x1700052D RID: 1325
	// (get) Token: 0x060045F4 RID: 17908 RVA: 0x0019E838 File Offset: 0x0019CA38
	public global::BaseEntity ToEntity
	{
		get
		{
			return this;
		}
	}

	// Token: 0x1700052E RID: 1326
	// (get) Token: 0x060045F5 RID: 17909 RVA: 0x0019E83C File Offset: 0x0019CA3C
	public Rigidbody Rigidbody
	{
		get
		{
			return this.rigidBody;
		}
	}

	// Token: 0x1700052F RID: 1327
	// (get) Token: 0x060045F6 RID: 17910 RVA: 0x0019E844 File Offset: 0x0019CA44
	public virtual int NumberOfItemsToTransfer
	{
		get
		{
			int num = 0;
			global::ResourceDispenser resourceDispenser;
			if (base.TryGetComponent<global::ResourceDispenser>(out resourceDispenser))
			{
				num += resourceDispenser.containedItems.Count;
			}
			return num;
		}
	}

	// Token: 0x17000530 RID: 1328
	// (get) Token: 0x060045F7 RID: 17911 RVA: 0x0019E86C File Offset: 0x0019CA6C
	public float EndPositionToleranceMultiplier
	{
		get
		{
			return 2f;
		}
	}

	// Token: 0x060045F8 RID: 17912 RVA: 0x0019E874 File Offset: 0x0019CA74
	public virtual void TransferAllItemsToContainer(global::ItemContainer itemContainer, Vector3 fallbackWorldPos)
	{
		global::ResourceDispenser resourceDispenser;
		if (base.TryGetComponent<global::ResourceDispenser>(out resourceDispenser))
		{
			foreach (global::ItemAmount itemAmount in resourceDispenser.containedItems)
			{
				if (itemAmount.amount >= 1f)
				{
					global::Item item = global::ItemManager.Create(itemAmount.itemDef, (int)itemAmount.amount, 0UL, true);
					resourceDispenser.OverrideOwnership(item, null);
					if (!item.MoveToContainer(itemContainer, -1, true, false, null, true))
					{
						item.Drop(fallbackWorldPos, Vector3.zero, Quaternion.identity);
					}
				}
			}
		}
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x060045F9 RID: 17913 RVA: 0x0019E920 File Offset: 0x0019CB20
	public override bool ShouldInheritNetworkGroup()
	{
		return false;
	}

	// Token: 0x040032EE RID: 13038
	public global::GameObjectRef prefabRagdoll;

	// Token: 0x040032EF RID: 13039
	public global::BaseEntity parentEnt;

	// Token: 0x040032F0 RID: 13040
	[NonSerialized]
	public global::ResourceDispenser resourceDispenser;

	// Token: 0x040032F1 RID: 13041
	public const float CORPSE_SLEEP_THRESHOLD = 0.05f;

	// Token: 0x040032F2 RID: 13042
	protected Rigidbody rigidBody;

	// Token: 0x040032F3 RID: 13043
	public bool blockDamageIfNotGather;

	// Token: 0x040032F4 RID: 13044
	public const global::BaseEntity.Flags FLAG_HOPPERANIMATING = global::BaseEntity.Flags.Reserved1;

	// Token: 0x040032F5 RID: 13045
	public const global::BaseEntity.Flags FLAG_CORPSEBEINGCARRIED = global::BaseEntity.Flags.Reserved3;

	// Token: 0x040032F6 RID: 13046
	[NonSerialized]
	public global::SpawnGroup spawnGroup;

	// Token: 0x040032F7 RID: 13047
	private const float RAGDOLL_PUSH_DIST = 0.5f;

	// Token: 0x040032F8 RID: 13048
	private const float RAGDOLL_PUSH_FORCE = 2.5f;
}
