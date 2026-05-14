using System;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x0200098D RID: 2445
public class BaseAnimalRagdoll : global::BaseCombatEntity
{
	// Token: 0x06004FBC RID: 20412 RVA: 0x001CE3C4 File Offset: 0x001CC5C4
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.temporaryRagdoll = Pool.Get<TemporaryRagdoll>();
		if (this.linkedEntity.IsValid(base.isServer))
		{
			info.msg.temporaryRagdoll.parentID = this.linkedEntity.uid;
		}
	}

	// Token: 0x06004FBD RID: 20413 RVA: 0x001CE418 File Offset: 0x001CC618
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.temporaryRagdoll != null)
		{
			this.Load(info.msg.temporaryRagdoll);
		}
	}

	// Token: 0x06004FBE RID: 20414 RVA: 0x001CE440 File Offset: 0x001CC640
	private void Load(TemporaryRagdoll tempRagdoll)
	{
	}

	// Token: 0x06004FBF RID: 20415 RVA: 0x001CE444 File Offset: 0x001CC644
	private void LateUpdate()
	{
		global::BaseCombatEntity baseCombatEntity = this.linkedEntity.Get(base.isServer);
		if (base.isServer)
		{
			if (baseCombatEntity == null || baseCombatEntity.IsDead())
			{
				base.Kill(global::BaseNetworkable.DestroyMode.None);
				return;
			}
			baseCombatEntity.transform.position = base.transform.position;
			baseCombatEntity.transform.rotation = base.transform.rotation;
			base.SendNetworkUpdateImmediate();
		}
	}

	// Token: 0x06004FC0 RID: 20416 RVA: 0x001CE4B8 File Offset: 0x001CC6B8
	public override void ServerInit()
	{
		base.ServerInit();
		Rigidbody rigidbody = base.GetComponent<Rigidbody>();
		if (rigidbody == null)
		{
			rigidbody = base.gameObject.AddComponent<Rigidbody>();
			rigidbody.mass = 10f;
			rigidbody.drag = 0f;
			rigidbody.angularDrag = 0f;
		}
		rigidbody.useGravity = true;
		rigidbody.collisionDetectionMode = CollisionDetectionMode.Discrete;
		rigidbody.sleepThreshold = Mathf.Max(0.05f, Physics.sleepThreshold);
	}

	// Token: 0x170005FF RID: 1535
	// (get) Token: 0x06004FC1 RID: 20417 RVA: 0x001CE52C File Offset: 0x001CC72C
	protected override float PositionTickRate
	{
		get
		{
			return 0.05f;
		}
	}

	// Token: 0x06004FC2 RID: 20418 RVA: 0x001CE534 File Offset: 0x001CC734
	public void InitFromEnt(global::BaseCombatEntity ent)
	{
		this.linkedEntity.Set(ent);
		ent.model.skeleton.CopyTo(this.model.skeleton);
		base.transform.SetPositionAndRotation(ent.transform.position, ent.transform.rotation);
		this.Ragdoll.ServerInit();
		Vector3 worldVelocity = ent.GetWorldVelocity();
		foreach (Rigidbody rigidbody in this.Ragdoll.rigidbodies)
		{
			rigidbody.AddForce(worldVelocity, ForceMode.VelocityChange);
			rigidbody.drag = 0f;
		}
		base.Invoke(new Action(this.StopRagdolling), 5f);
	}

	// Token: 0x06004FC3 RID: 20419 RVA: 0x001CE608 File Offset: 0x001CC808
	private void StopRagdolling()
	{
		global::BaseCombatEntity baseCombatEntity = this.linkedEntity.Get(true);
		if (baseCombatEntity != null)
		{
			baseCombatEntity.SetFlag(global::BaseEntity.Flags.Reserved12, false, false, true);
		}
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x06004FC4 RID: 20420 RVA: 0x001CE630 File Offset: 0x001CC830
	public override void OnCollision(Collision collision, global::BaseEntity hitEntity)
	{
		this.ProcessCollision(collision);
	}

	// Token: 0x06004FC5 RID: 20421 RVA: 0x001CE63C File Offset: 0x001CC83C
	protected void OnCollisionEnter(Collision collision)
	{
		this.ProcessCollision(collision);
	}

	// Token: 0x06004FC6 RID: 20422 RVA: 0x001CE648 File Offset: 0x001CC848
	protected void ProcessCollision(Collision collision)
	{
		if (base.isClient || collision == null || collision.gameObject == null || collision.gameObject == null)
		{
			return;
		}
		global::IAnimalRagdollCollisionReceiver animalRagdollCollisionReceiver = this.linkedEntity.Get(true) as global::IAnimalRagdollCollisionReceiver;
		if (animalRagdollCollisionReceiver != null)
		{
			animalRagdollCollisionReceiver.OnRagdollCollisionEnter(collision);
		}
	}

	// Token: 0x04003D8D RID: 15757
	[SerializeField]
	private global::Ragdoll Ragdoll;

	// Token: 0x04003D8E RID: 15758
	private global::EntityRef<global::BaseCombatEntity> linkedEntity;
}
