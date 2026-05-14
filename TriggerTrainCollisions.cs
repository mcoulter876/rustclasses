using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x020009FA RID: 2554
public class TriggerTrainCollisions : global::TriggerBase
{
	// Token: 0x17000648 RID: 1608
	// (get) Token: 0x060051B5 RID: 20917 RVA: 0x001D609C File Offset: 0x001D429C
	public bool HasAnyStaticContents
	{
		get
		{
			return this.staticContents.Count > 0;
		}
	}

	// Token: 0x17000649 RID: 1609
	// (get) Token: 0x060051B6 RID: 20918 RVA: 0x001D60AC File Offset: 0x001D42AC
	public bool HasAnyTrainContents
	{
		get
		{
			return this.trainContents.Count > 0;
		}
	}

	// Token: 0x1700064A RID: 1610
	// (get) Token: 0x060051B7 RID: 20919 RVA: 0x001D60BC File Offset: 0x001D42BC
	public bool HasAnyOtherRigidbodyContents
	{
		get
		{
			return this.otherRigidbodyContents.Count > 0;
		}
	}

	// Token: 0x1700064B RID: 1611
	// (get) Token: 0x060051B8 RID: 20920 RVA: 0x001D60CC File Offset: 0x001D42CC
	public bool HasAnyNonStaticContents
	{
		get
		{
			return this.HasAnyTrainContents || this.HasAnyOtherRigidbodyContents;
		}
	}

	// Token: 0x060051B9 RID: 20921 RVA: 0x001D60E0 File Offset: 0x001D42E0
	internal override void OnObjectAdded(GameObject obj, Collider col)
	{
		if (!this.owner.isServer)
		{
			return;
		}
		base.OnObjectAdded(obj, col);
		if (obj != null)
		{
			global::BaseEntity baseEntity = obj.ToBaseEntity(false);
			if (baseEntity != null)
			{
				Vector3 a = baseEntity.transform.position + baseEntity.transform.rotation * Vector3.Scale(obj.transform.lossyScale, baseEntity.bounds.center);
				Vector3 center = this.triggerCollider.bounds.center;
				Vector3 rhs = a - center;
				bool flag = Vector3.Dot(this.owner.transform.forward, rhs) > 0f;
				if (this.location == global::TriggerTrainCollisions.Location.Front && !flag)
				{
					return;
				}
				if (this.location == global::TriggerTrainCollisions.Location.Rear && flag)
				{
					return;
				}
			}
		}
		if (obj != null)
		{
			Rigidbody componentInParent = obj.GetComponentInParent<Rigidbody>();
			if (componentInParent != null)
			{
				global::TrainCar componentInParent2 = obj.GetComponentInParent<global::TrainCar>();
				if (componentInParent2 != null && componentInParent2 != this.owner)
				{
					this.trainContents.Add(componentInParent2);
					if (this.owner.coupling != null)
					{
						this.owner.coupling.TryCouple(componentInParent2, this.location);
					}
					base.InvokeRepeating(new Action(this.TrainContentsTick), 0.2f, 0.2f);
				}
				else
				{
					this.otherRigidbodyContents.Add(componentInParent);
				}
			}
			else
			{
				global::ITrainCollidable componentInParent3 = obj.GetComponentInParent<global::ITrainCollidable>();
				if (componentInParent3 == null)
				{
					if (!obj.CompareTag("Railway"))
					{
						this.staticContents.Add(obj);
					}
				}
				else if (!componentInParent3.EqualNetID(this.owner) && !componentInParent3.CustomCollision(this.owner, this))
				{
					this.staticContents.Add(obj);
				}
			}
		}
		if (col != null)
		{
			this.colliderContents.Add(col);
		}
	}

	// Token: 0x060051BA RID: 20922 RVA: 0x001D62C0 File Offset: 0x001D44C0
	internal override void OnObjectRemoved(GameObject obj)
	{
		if (!this.owner.isServer)
		{
			return;
		}
		if (obj == null)
		{
			return;
		}
		foreach (Collider item in obj.GetComponents<Collider>())
		{
			this.colliderContents.Remove(item);
		}
		if (!this.staticContents.Remove(obj))
		{
			global::TrainCar componentInParent = obj.GetComponentInParent<global::TrainCar>();
			if (componentInParent != null && componentInParent != this.owner)
			{
				if (!this.<OnObjectRemoved>g__HasAnotherColliderFor|18_0<global::TrainCar>(componentInParent))
				{
					this.trainContents.Remove(componentInParent);
					if (this.trainContents == null || this.trainContents.Count == 0)
					{
						base.CancelInvoke(new Action(this.TrainContentsTick));
					}
				}
			}
			else
			{
				Rigidbody componentInParent2 = obj.GetComponentInParent<Rigidbody>();
				if (!this.<OnObjectRemoved>g__HasAnotherColliderFor|18_0<Rigidbody>(componentInParent2))
				{
					this.otherRigidbodyContents.Remove(componentInParent2);
				}
			}
		}
		base.OnObjectRemoved(obj);
	}

	// Token: 0x060051BB RID: 20923 RVA: 0x001D63A0 File Offset: 0x001D45A0
	private void TrainContentsTick()
	{
		if (this.trainContents == null)
		{
			return;
		}
		foreach (global::TrainCar trainCar in this.trainContents)
		{
			if (trainCar.IsValid() && !trainCar.IsDestroyed && this.owner.coupling != null)
			{
				this.owner.coupling.TryCouple(trainCar, this.location);
			}
		}
	}

	// Token: 0x060051BD RID: 20925 RVA: 0x001D6460 File Offset: 0x001D4660
	[CompilerGenerated]
	private bool <OnObjectRemoved>g__HasAnotherColliderFor|18_0<T>(T component) where T : Component
	{
		foreach (Collider collider in this.colliderContents)
		{
			if (collider != null && collider.GetComponentInParent<T>() == component)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x04003FFF RID: 16383
	public Collider triggerCollider;

	// Token: 0x04004000 RID: 16384
	public global::TriggerTrainCollisions.Location location;

	// Token: 0x04004001 RID: 16385
	public global::TrainCar owner;

	// Token: 0x04004002 RID: 16386
	[NonSerialized]
	public HashSet<GameObject> staticContents = new HashSet<GameObject>();

	// Token: 0x04004003 RID: 16387
	[NonSerialized]
	public HashSet<global::TrainCar> trainContents = new HashSet<global::TrainCar>();

	// Token: 0x04004004 RID: 16388
	[NonSerialized]
	public HashSet<Rigidbody> otherRigidbodyContents = new HashSet<Rigidbody>();

	// Token: 0x04004005 RID: 16389
	[NonSerialized]
	public HashSet<Collider> colliderContents = new HashSet<Collider>();

	// Token: 0x04004006 RID: 16390
	private const float TICK_RATE = 0.2f;

	// Token: 0x020009FB RID: 2555
	public enum Location
	{
		// Token: 0x04004008 RID: 16392
		Front,
		// Token: 0x04004009 RID: 16393
		Rear
	}
}
