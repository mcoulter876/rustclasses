using System;
using System.Linq;
using ConVar;
using Facepunch.Rust;
using Oxide.Core;
using UnityEngine;

// Token: 0x02000A09 RID: 2569
public class DroppedItem : global::WorldItem, global::IContainerSounds, global::Hopper.IHopperTarget
{
	// Token: 0x17000657 RID: 1623
	// (get) Token: 0x060051E9 RID: 20969 RVA: 0x001D6AA8 File Offset: 0x001D4CA8
	// (set) Token: 0x060051EA RID: 20970 RVA: 0x001D6AB0 File Offset: 0x001D4CB0
	public Collider childCollider { get; private set; }

	// Token: 0x17000658 RID: 1624
	// (get) Token: 0x060051EB RID: 20971 RVA: 0x001D6ABC File Offset: 0x001D4CBC
	private bool StuckInSomething
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved1);
		}
	}

	// Token: 0x17000659 RID: 1625
	// (get) Token: 0x060051EC RID: 20972 RVA: 0x001D6ACC File Offset: 0x001D4CCC
	public global::SoundDefinition OpenSound
	{
		get
		{
			if (this.item == null)
			{
				return null;
			}
			global::ItemModContainer component = this.item.info.GetComponent<global::ItemModContainer>();
			if (component == null)
			{
				return null;
			}
			return component.openSound;
		}
	}

	// Token: 0x1700065A RID: 1626
	// (get) Token: 0x060051ED RID: 20973 RVA: 0x001D6B08 File Offset: 0x001D4D08
	public global::SoundDefinition CloseSound
	{
		get
		{
			if (this.item == null)
			{
				return null;
			}
			global::ItemModContainer component = this.item.info.GetComponent<global::ItemModContainer>();
			if (component == null)
			{
				return null;
			}
			return component.closeSound;
		}
	}

	// Token: 0x1700065B RID: 1627
	// (get) Token: 0x060051EE RID: 20974 RVA: 0x001D6B44 File Offset: 0x001D4D44
	public Rigidbody Rigidbody
	{
		get
		{
			return this.rB;
		}
	}

	// Token: 0x1700065C RID: 1628
	// (get) Token: 0x060051EF RID: 20975 RVA: 0x001D6B4C File Offset: 0x001D4D4C
	public int NumberOfItemsToTransfer
	{
		get
		{
			return 1 + ((this.item.contents != null) ? this.item.contents.itemList.Count<global::Item>() : 0);
		}
	}

	// Token: 0x1700065D RID: 1629
	// (get) Token: 0x060051F0 RID: 20976 RVA: 0x001D6B78 File Offset: 0x001D4D78
	public float EndPositionToleranceMultiplier
	{
		get
		{
			return 1f;
		}
	}

	// Token: 0x060051F1 RID: 20977 RVA: 0x001D6B80 File Offset: 0x001D4D80
	public void TransferAllItemsToContainer(global::ItemContainer itemContainer, Vector3 itemFallbackPosition)
	{
		if (this.item == null || itemContainer == null)
		{
			return;
		}
		if (this.item.contents != null && this.item.IsBackpack())
		{
			int capacity = this.item.contents.capacity;
			for (int i = 0; i < capacity; i++)
			{
				if (this.item.contents != null)
				{
					global::Item slot = this.item.contents.GetSlot(i);
					if (slot != null && !slot.MoveToContainer(itemContainer, -1, true, false, null, true))
					{
						slot.DropAndTossUpwards(itemFallbackPosition, 2f);
					}
				}
			}
		}
		if (this.item == null)
		{
			return;
		}
		if (this.item.MoveToContainer(itemContainer, -1, true, false, null, true))
		{
			base.RemoveItem();
			return;
		}
		this.CancelHopper();
	}

	// Token: 0x1700065E RID: 1630
	// (get) Token: 0x060051F2 RID: 20978 RVA: 0x001D6C38 File Offset: 0x001D4E38
	public bool IsSleeping
	{
		get
		{
			return this.rB != null && this.rB.IsSleeping();
		}
	}

	// Token: 0x060051F3 RID: 20979 RVA: 0x001D6C58 File Offset: 0x001D4E58
	public override float GetNetworkTime()
	{
		return UnityEngine.Time.fixedTime;
	}

	// Token: 0x060051F4 RID: 20980 RVA: 0x001D6C60 File Offset: 0x001D4E60
	public override void ServerInit()
	{
		base.ServerInit();
		if (this.GetDespawnDuration() < float.PositiveInfinity)
		{
			base.Invoke(new Action(this.IdleDestroy), this.GetDespawnDuration());
		}
		base.ReceiveCollisionMessages(true);
		this.prevLocalPos = base.transform.localPosition;
		global::DroppedItem.underwaterStatusQueue.Add(this);
	}

	// Token: 0x060051F5 RID: 20981 RVA: 0x001D6CBC File Offset: 0x001D4EBC
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		global::DroppedItem.underwaterStatusQueue.Remove(this);
	}

	// Token: 0x060051F6 RID: 20982 RVA: 0x001D6CD0 File Offset: 0x001D4ED0
	public virtual float GetDespawnDuration()
	{
		global::Item item = this.item;
		if (item == null)
		{
			return ConVar.Server.itemdespawn;
		}
		return item.GetDespawnDuration();
	}

	// Token: 0x060051F7 RID: 20983 RVA: 0x001D6CE8 File Offset: 0x001D4EE8
	public void IdleDestroy()
	{
		Interface.CallHook("OnItemDespawn", this.item);
		Facepunch.Rust.Analytics.Azure.OnItemDespawn(this, this.item, (int)this.DropReason, this.DroppedBy);
		if (this.item != null)
		{
			global::BuriedItems.Instance.Register(this.item, base.transform.position);
		}
		base.DestroyItem();
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x060051F8 RID: 20984 RVA: 0x001D6D50 File Offset: 0x001D4F50
	public override void OnCollision(Collision collision, global::BaseEntity hitEntity)
	{
		if (this.item == null)
		{
			return;
		}
		if (this.item.MaxStackable() <= 1)
		{
			return;
		}
		global::DroppedItem droppedItem = hitEntity as global::DroppedItem;
		if (droppedItem == null)
		{
			return;
		}
		if (droppedItem.item == null)
		{
			return;
		}
		if (droppedItem.item.info != this.item.info)
		{
			return;
		}
		if (droppedItem.item.skin != this.item.skin)
		{
			return;
		}
		droppedItem.OnDroppedOn(this);
	}

	// Token: 0x060051F9 RID: 20985 RVA: 0x001D6DD0 File Offset: 0x001D4FD0
	public void OnDroppedOn(global::DroppedItem di)
	{
		if (this.item == null)
		{
			return;
		}
		if (di.item == null)
		{
			return;
		}
		if (Interface.CallHook("CanCombineDroppedItem", this, di) != null)
		{
			return;
		}
		if (di.item.info != this.item.info)
		{
			return;
		}
		if (di.item.IsBlueprint() && di.item.blueprintTarget != this.item.blueprintTarget)
		{
			return;
		}
		if (this.NeverCombine || di.NeverCombine)
		{
			return;
		}
		if ((di.item.hasCondition && di.item.condition != di.item.maxCondition) || (this.item.hasCondition && this.item.condition != this.item.maxCondition))
		{
			return;
		}
		if (di.item.info != null)
		{
			if (di.item.info.amountType == global::ItemDefinition.AmountType.Genetics)
			{
				int num = (di.item.instanceData != null) ? di.item.instanceData.dataInt : -1;
				int num2 = (this.item.instanceData != null) ? this.item.instanceData.dataInt : -1;
				if (num != num2)
				{
					return;
				}
			}
			if (di.item.info.GetComponent<global::ItemModSign>() != null && global::ItemModAssociatedEntity<global::SignContent>.GetAssociatedEntity(di.item, true) != null)
			{
				return;
			}
			if (this.item.info != null && this.item.info.GetComponent<global::ItemModSign>() != null && global::ItemModAssociatedEntity<global::SignContent>.GetAssociatedEntity(this.item, true) != null)
			{
				return;
			}
		}
		if (global::Item.BlockStackFoodItem(this.item, di.item))
		{
			return;
		}
		int num3 = di.item.amount + this.item.amount;
		int num4 = num3;
		Interface.CallHook("OnDroppedItemCombined", this);
		if (num4 > this.item.MaxStackable())
		{
			return;
		}
		if (num3 == 0)
		{
			return;
		}
		if (di.DropReason == global::DroppedItem.DropReasonEnum.Player)
		{
			this.DropReason = global::DroppedItem.DropReasonEnum.Player;
		}
		di.item.MigrateItemOwnership(this.item, di.item.amount);
		di.DestroyItem();
		di.Kill(global::BaseNetworkable.DestroyMode.None);
		int worldModelIndex = this.item.info.GetWorldModelIndex(this.item.amount);
		this.item.amount = num3;
		this.item.MarkDirty();
		if (this.GetDespawnDuration() < float.PositiveInfinity)
		{
			base.Invoke(new Action(this.IdleDestroy), this.GetDespawnDuration());
		}
		global::Effect.server.Run("assets/bundled/prefabs/fx/notice/stack.world.fx.prefab", this, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
		int worldModelIndex2 = this.item.info.GetWorldModelIndex(this.item.amount);
		if (worldModelIndex != worldModelIndex2)
		{
			this.item.Drop(base.transform.position, Vector3.zero, base.transform.rotation);
		}
	}

	// Token: 0x060051FA RID: 20986 RVA: 0x001D70B8 File Offset: 0x001D52B8
	public override void OnParentChanging(global::BaseEntity oldParent, global::BaseEntity newParent)
	{
		base.OnParentChanging(oldParent, newParent);
		if (newParent != null && newParent != oldParent)
		{
			this.OnParented();
			return;
		}
		if (newParent == null && oldParent != null)
		{
			this.OnUnparented();
		}
	}

	// Token: 0x060051FB RID: 20987 RVA: 0x001D70F4 File Offset: 0x001D52F4
	internal override void OnParentRemoved()
	{
		if (this.rB == null)
		{
			base.OnParentRemoved();
			return;
		}
		Vector3 vector = base.transform.position;
		Quaternion rotation = base.transform.rotation;
		base.SetParent(null, false, false);
		RaycastHit raycastHit;
		if (UnityEngine.Physics.Raycast(vector + Vector3.up * 2f, Vector3.down, out raycastHit, 2f, 161546240) && vector.y < raycastHit.point.y)
		{
			vector += Vector3.up * 1.5f;
		}
		base.transform.position = vector;
		base.transform.rotation = rotation;
		this.Unstick();
		if (this.GetDespawnDuration() < float.PositiveInfinity)
		{
			base.Invoke(new Action(this.IdleDestroy), this.GetDespawnDuration());
		}
	}

	// Token: 0x060051FC RID: 20988 RVA: 0x001D71D4 File Offset: 0x001D53D4
	public void StickIn()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved1, true, false, true);
	}

	// Token: 0x060051FD RID: 20989 RVA: 0x001D71E4 File Offset: 0x001D53E4
	public void Unstick()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, true);
	}

	// Token: 0x060051FE RID: 20990 RVA: 0x001D71F4 File Offset: 0x001D53F4
	private void SleepCheck()
	{
		if (!base.HasParent() || this.StuckInSomething)
		{
			return;
		}
		if (this.rB.isKinematic)
		{
			if (this.maxBoundsExtent == 0f)
			{
				this.maxBoundsExtent = ((this.childCollider != null) ? this.childCollider.bounds.extents.Max() : this.bounds.extents.Max());
			}
			RaycastHit raycastHit;
			if (!global::GamePhysics.Trace(new Ray(base.CenterPoint(), Vector3.down), 0f, out raycastHit, this.maxBoundsExtent + 0.1f, -928830719, QueryTriggerInteraction.Ignore, this))
			{
				this.BecomeActive();
			}
		}
		else if (Vector3.SqrMagnitude(base.transform.localPosition - this.prevLocalPos) < 0.075f)
		{
			this.BecomeInactive();
		}
		this.prevLocalPos = base.transform.localPosition;
	}

	// Token: 0x060051FF RID: 20991 RVA: 0x001D72E0 File Offset: 0x001D54E0
	private void OnPhysicsNeighbourChanged()
	{
		if (!this.StuckInSomething)
		{
			this.BecomeActive();
		}
	}

	// Token: 0x06005200 RID: 20992 RVA: 0x001D72F0 File Offset: 0x001D54F0
	public override void OnPositionalNetworkUpdate()
	{
		base.OnPositionalNetworkUpdate();
		if (!base.HasFlag(global::BaseEntity.Flags.Reserved3))
		{
			this.CheckValidPosition();
		}
	}

	// Token: 0x06005201 RID: 20993 RVA: 0x001D730C File Offset: 0x001D550C
	protected override bool ShouldUpdateNetworkPosition()
	{
		return this.syncPosition && !this.rB.isKinematic;
	}

	// Token: 0x06005202 RID: 20994 RVA: 0x001D7328 File Offset: 0x001D5528
	private void CheckValidPosition()
	{
		if (this.rB != null && this.childCollider != null)
		{
			Vector3 a = this.childCollider.bounds.center + this.smallVerticalOffset;
			Vector3 vector = a - this.lastGoodColliderCentre;
			Ray ray = new Ray(this.lastGoodColliderCentre, vector.normalized);
			RaycastHit raycastHit;
			if (this.hasLastPos && global::GamePhysics.Trace(ray, 0f, out raycastHit, vector.magnitude, 1218511105, QueryTriggerInteraction.Ignore, this))
			{
				base.transform.position = this.lastGoodPos + this.smallVerticalOffset;
				base.transform.rotation = this.lastGoodRot;
				if (!this.rB.isKinematic)
				{
					this.rB.velocity = Vector3.zero;
					this.rB.angularVelocity = Vector3.zero;
				}
				UnityEngine.Physics.SyncTransforms();
				return;
			}
			this.lastGoodColliderCentre = a;
			this.lastGoodPos = base.transform.position;
			this.lastGoodRot = base.transform.rotation;
			this.hasLastPos = true;
		}
	}

	// Token: 0x06005203 RID: 20995 RVA: 0x001D744C File Offset: 0x001D564C
	public void PrepareForHopper()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved3, true, false, true);
		if (this.childCollider != null)
		{
			this.childCollider.enabled = false;
		}
	}

	// Token: 0x06005204 RID: 20996 RVA: 0x001D7478 File Offset: 0x001D5678
	public void HopperCancelled()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved3, false, false, true);
		if (this.childCollider != null)
		{
			this.childCollider.enabled = true;
		}
	}

	// Token: 0x1700065F RID: 1631
	// (get) Token: 0x06005205 RID: 20997 RVA: 0x001D74A4 File Offset: 0x001D56A4
	public global::BaseEntity ToEntity
	{
		get
		{
			return this;
		}
	}

	// Token: 0x06005206 RID: 20998 RVA: 0x001D74A8 File Offset: 0x001D56A8
	public void CancelHopper()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved3, false, false, true);
		if (this.Rigidbody != null)
		{
			this.Rigidbody.useGravity = true;
		}
		if (this.childCollider != null)
		{
			this.childCollider.enabled = true;
		}
	}

	// Token: 0x06005207 RID: 20999 RVA: 0x001D74F8 File Offset: 0x001D56F8
	private void OnUnparented()
	{
		if (this.cachedSleepCheck != null)
		{
			base.CancelInvoke(this.cachedSleepCheck);
		}
	}

	// Token: 0x06005208 RID: 21000 RVA: 0x001D7510 File Offset: 0x001D5710
	private void OnParented()
	{
		if (this.childCollider == null)
		{
			return;
		}
		if (this.childCollider)
		{
			this.childCollider.enabled = false;
			base.Invoke(new Action(this.EnableCollider), 0.1f);
		}
		if (base.isServer && !this.StuckInSomething)
		{
			if (this.cachedSleepCheck == null)
			{
				this.cachedSleepCheck = new Action(this.SleepCheck);
			}
			base.InvokeRandomized(this.cachedSleepCheck, 5.5f, 11f, UnityEngine.Random.Range(-1.1f, 1.1f));
		}
	}

	// Token: 0x06005209 RID: 21001 RVA: 0x001D75AC File Offset: 0x001D57AC
	public override void PostInitShared()
	{
		base.PostInitShared();
		GameObject gameObject;
		if (this.item != null && this.item.GetWorldModel().isValid)
		{
			gameObject = base.gameManager.CreatePrefab(this.item.GetWorldModel().resourcePath, base.transform, true, true);
			gameObject.transform.localScale = this.item.GetWorldModel().Get().transform.localScale;
		}
		else
		{
			gameObject = base.gameManager.CreatePrefab(this.itemModel.resourcePath, base.transform, true, true);
		}
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.SetLayerRecursive(base.gameObject.layer);
		this.childCollider = gameObject.GetComponentInChildren<Collider>();
		if (this.childCollider)
		{
			this.childCollider.enabled = false;
			if (base.HasParent())
			{
				this.OnParented();
			}
			else
			{
				this.childCollider.enabled = true;
			}
			this.originalLayer = this.childCollider.gameObject.layer;
		}
		if (base.isServer)
		{
			float angularDrag = 0.1f;
			this.rB = base.gameObject.AddComponent<Rigidbody>();
			this.UpdateItemMass();
			this.rB.drag = 0.1f;
			this.rB.angularDrag = angularDrag;
			this.rB.interpolation = RigidbodyInterpolation.None;
			this.rB.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
			this.originalCollisionMode = this.rB.collisionDetectionMode;
			this.rB.sleepThreshold = Mathf.Max(0.05f, UnityEngine.Physics.sleepThreshold);
			this.CheckValidPosition();
			this.CheckUnderwaterStatus(false);
			this.UpdateUnderwaterDrag();
		}
		if (this.item != null)
		{
			global::PhysicsEffects component = base.gameObject.GetComponent<global::PhysicsEffects>();
			if (component != null)
			{
				component.entity = this;
				if (this.item.info.physImpactSoundDef != null)
				{
					component.physImpactSoundDef = this.item.info.physImpactSoundDef;
				}
			}
			global::Buoyancy component2 = gameObject.GetComponent<global::Buoyancy>();
			if (component2 != null && base.isServer)
			{
				component2.rigidBody = this.rB;
			}
		}
		gameObject.SetActive(true);
	}

	// Token: 0x0600520A RID: 21002 RVA: 0x001D77E4 File Offset: 0x001D59E4
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		if (!old.HasFlag(global::BaseEntity.Flags.Reserved1) && next.HasFlag(global::BaseEntity.Flags.Reserved1))
		{
			this.BecomeInactive();
		}
		else if (old.HasFlag(global::BaseEntity.Flags.Reserved1) && !next.HasFlag(global::BaseEntity.Flags.Reserved1))
		{
			this.BecomeActive();
		}
		if (base.isServer && old.HasFlag(global::BaseEntity.Flags.Reserved2) != next.HasFlag(global::BaseEntity.Flags.Reserved2))
		{
			this.UpdateUnderwaterDrag();
		}
	}

	// Token: 0x0600520B RID: 21003 RVA: 0x001D78A0 File Offset: 0x001D5AA0
	private void BecomeActive()
	{
		if (base.isServer)
		{
			this.rB.isKinematic = false;
			this.rB.collisionDetectionMode = this.originalCollisionMode;
			this.rB.WakeUp();
			if (base.HasParent())
			{
				Rigidbody component = base.GetParentEntity().GetComponent<Rigidbody>();
				if (component != null)
				{
					this.rB.velocity = component.velocity;
					this.rB.angularVelocity = component.angularVelocity;
				}
			}
			this.prevLocalPos = base.transform.localPosition;
		}
		if (this.childCollider != null)
		{
			this.childCollider.gameObject.layer = this.originalLayer;
		}
	}

	// Token: 0x0600520C RID: 21004 RVA: 0x001D7954 File Offset: 0x001D5B54
	private void BecomeInactive()
	{
		if (base.isServer)
		{
			this.rB.collisionDetectionMode = CollisionDetectionMode.Discrete;
			this.rB.isKinematic = true;
		}
		if (this.childCollider != null)
		{
			this.childCollider.gameObject.layer = 19;
		}
	}

	// Token: 0x0600520D RID: 21005 RVA: 0x001D79A4 File Offset: 0x001D5BA4
	private void EnableCollider()
	{
		if (this.childCollider)
		{
			this.childCollider.enabled = true;
		}
	}

	// Token: 0x0600520E RID: 21006 RVA: 0x001D79C0 File Offset: 0x001D5BC0
	public void UpdateItemMass()
	{
		if (this.rB == null)
		{
			this.rB = base.GetComponent<Rigidbody>();
		}
		if (this.rB == null)
		{
			return;
		}
		if (this.item != null)
		{
			global::ItemContainer contents = this.item.contents;
			if (((contents != null) ? contents.itemList : null) != null)
			{
				float num = this.item.info.GetWorldModelMass();
				global::ItemModContainer component = this.item.info.GetComponent<global::ItemModContainer>();
				if (component != null)
				{
					float worldWeightScale = component.worldWeightScale;
				}
				foreach (global::Item item in this.item.contents.itemList)
				{
					num += item.info.GetWorldModelMass() * component.worldWeightScale;
				}
				if (component != null && component.maxWeight > 0f)
				{
					num = Mathf.Min(component.maxWeight, num);
				}
				this.rB.mass = num;
				return;
			}
		}
	}

	// Token: 0x0600520F RID: 21007 RVA: 0x001D7AD8 File Offset: 0x001D5CD8
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		base.SetFlag(global::BaseEntity.Flags.Reserved3, false, false, true);
	}

	// Token: 0x06005210 RID: 21008 RVA: 0x001D7AF0 File Offset: 0x001D5CF0
	public override bool ShouldInheritNetworkGroup()
	{
		return false;
	}

	// Token: 0x06005211 RID: 21009 RVA: 0x001D7AF4 File Offset: 0x001D5CF4
	private void CheckUnderwaterStatus(bool canSplash)
	{
		if (this.Rigidbody != null && this.Rigidbody.IsSleeping())
		{
			return;
		}
		bool flag = global::WaterLevel.Test(base.transform.position, false, true, this);
		if (canSplash && flag && !base.HasFlag(global::BaseEntity.Flags.Reserved2) && this.splashEffect.isValid)
		{
			global::Effect.server.Run(this.splashEffect.resourcePath, base.transform.position, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved2, flag, false, true);
		if (flag && this.rB != null && !this.rB.IsSleeping() && this.lastUnderwaterFlowImpulse > 1f)
		{
			this.lastUnderwaterFlowImpulse = -UnityEngine.Random.Range(0f, 1f);
			this.rB.AddForceAtPosition(UnityEngine.Random.onUnitSphere, base.transform.position + UnityEngine.Random.onUnitSphere * 3f, ForceMode.Impulse);
		}
	}

	// Token: 0x06005212 RID: 21010 RVA: 0x001D7C00 File Offset: 0x001D5E00
	private void UpdateUnderwaterDrag()
	{
		if (this.rB != null)
		{
			this.rB.drag = (base.HasFlag(global::BaseEntity.Flags.Reserved2) ? 7f : 0.1f);
		}
	}

	// Token: 0x17000660 RID: 1632
	// (get) Token: 0x06005213 RID: 21011 RVA: 0x001D7C34 File Offset: 0x001D5E34
	protected override bool CanBePickedUp
	{
		get
		{
			return !base.HasFlag(global::BaseEntity.Flags.Reserved3);
		}
	}

	// Token: 0x04004039 RID: 16441
	[Header("DroppedItem")]
	public global::GameObjectRef itemModel;

	// Token: 0x0400403A RID: 16442
	public global::GameObjectRef splashEffect;

	// Token: 0x0400403C RID: 16444
	[ServerVar(Help = "How many milliseconds to spend on updating underwater drag levels")]
	public static float underwater_drag_budget_ms = 0.05f;

	// Token: 0x0400403D RID: 16445
	private const global::BaseEntity.Flags FLAG_STUCK = global::BaseEntity.Flags.Reserved1;

	// Token: 0x0400403E RID: 16446
	private const global::BaseEntity.Flags FLAG_UNDERWATER = global::BaseEntity.Flags.Reserved2;

	// Token: 0x0400403F RID: 16447
	public const global::BaseEntity.Flags FLAG_HOPPERANIMATING = global::BaseEntity.Flags.Reserved3;

	// Token: 0x04004040 RID: 16448
	private int originalLayer = -1;

	// Token: 0x04004041 RID: 16449
	[NonSerialized]
	public global::DroppedItem.DropReasonEnum DropReason;

	// Token: 0x04004042 RID: 16450
	[NonSerialized]
	public ulong DroppedBy;

	// Token: 0x04004043 RID: 16451
	[NonSerialized]
	public DateTime DroppedTime;

	// Token: 0x04004044 RID: 16452
	[NonSerialized]
	public bool NeverCombine;

	// Token: 0x04004045 RID: 16453
	private Rigidbody rB;

	// Token: 0x04004046 RID: 16454
	private CollisionDetectionMode originalCollisionMode;

	// Token: 0x04004047 RID: 16455
	private Vector3 prevLocalPos;

	// Token: 0x04004048 RID: 16456
	private const float SLEEP_CHECK_FREQUENCY = 11f;

	// Token: 0x04004049 RID: 16457
	private const float AIR_DRAG = 0.1f;

	// Token: 0x0400404A RID: 16458
	private const float UNDERWATER_DRAG = 7f;

	// Token: 0x0400404B RID: 16459
	private bool hasLastPos;

	// Token: 0x0400404C RID: 16460
	private Vector3 lastGoodColliderCentre;

	// Token: 0x0400404D RID: 16461
	private Vector3 lastGoodPos;

	// Token: 0x0400404E RID: 16462
	private Quaternion lastGoodRot;

	// Token: 0x0400404F RID: 16463
	private Action cachedSleepCheck;

	// Token: 0x04004050 RID: 16464
	private float maxBoundsExtent;

	// Token: 0x04004051 RID: 16465
	private readonly Vector3 smallVerticalOffset = new Vector3(0f, 0.05f, 0f);

	// Token: 0x04004052 RID: 16466
	public static global::DroppedItem.DroppedItemUnderwaterQueue underwaterStatusQueue = new global::DroppedItem.DroppedItemUnderwaterQueue();

	// Token: 0x04004053 RID: 16467
	private TimeSince lastUnderwaterFlowImpulse;

	// Token: 0x02000A0A RID: 2570
	public enum DropReasonEnum
	{
		// Token: 0x04004055 RID: 16469
		Unknown,
		// Token: 0x04004056 RID: 16470
		Player,
		// Token: 0x04004057 RID: 16471
		Death,
		// Token: 0x04004058 RID: 16472
		Loot
	}

	// Token: 0x02000A0B RID: 2571
	public class DroppedItemUnderwaterQueue : PersistentObjectWorkQueue<global::DroppedItem>
	{
		// Token: 0x06005216 RID: 21014 RVA: 0x001D7C88 File Offset: 0x001D5E88
		protected override void RunJob(global::DroppedItem entity)
		{
			if (entity != null)
			{
				entity.CheckUnderwaterStatus(true);
			}
		}
	}
}
