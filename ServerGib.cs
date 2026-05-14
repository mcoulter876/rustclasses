using System;
using System.Collections.Generic;
using Facepunch;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;

// Token: 0x020008A7 RID: 2215
public class ServerGib : global::BaseCombatEntity
{
	// Token: 0x06004B22 RID: 19234 RVA: 0x001B71DC File Offset: 0x001B53DC
	public override float AntiHackPadding()
	{
		return 3f;
	}

	// Token: 0x06004B23 RID: 19235 RVA: 0x001B71E4 File Offset: 0x001B53E4
	public static List<global::ServerGib> CreateGibs(string entityToCreatePath, GameObject creator, GameObject gibSource, Vector3 inheritVelocity, float spreadVelocity)
	{
		List<global::ServerGib> list = new List<global::ServerGib>();
		foreach (MeshRenderer meshRenderer in gibSource.GetComponentsInChildren<MeshRenderer>(true))
		{
			MeshFilter component = meshRenderer.GetComponent<MeshFilter>();
			Vector3 normalized = meshRenderer.transform.localPosition.normalized;
			Vector3 vector = creator.transform.localToWorldMatrix.MultiplyPoint(meshRenderer.transform.localPosition) + normalized * 0.5f;
			Quaternion quaternion = creator.transform.rotation * meshRenderer.transform.localRotation;
			global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(entityToCreatePath, vector, quaternion, true);
			if (baseEntity)
			{
				global::ServerGib component2 = baseEntity.GetComponent<global::ServerGib>();
				component2.transform.SetPositionAndRotation(vector, quaternion);
				component2._gibName = meshRenderer.name;
				MeshCollider component3 = meshRenderer.GetComponent<MeshCollider>();
				Mesh physicsMesh = (component3 != null) ? component3.sharedMesh : component.sharedMesh;
				component2.PhysicsInit(physicsMesh);
				Vector3 b = meshRenderer.transform.localPosition.normalized * spreadVelocity;
				component2.rigidBody.velocity = inheritVelocity + b;
				component2.rigidBody.angularVelocity = Vector3Ex.Range(-1f, 1f).normalized * 1f;
				component2.rigidBody.WakeUp();
				component2.Spawn();
				list.Add(component2);
			}
		}
		foreach (global::ServerGib serverGib in list)
		{
			foreach (global::ServerGib serverGib2 in list)
			{
				if (!(serverGib == serverGib2))
				{
					Physics.IgnoreCollision(serverGib2.GetCollider(), serverGib.GetCollider(), true);
				}
			}
		}
		Interface.CallHook("OnGibsSpawned", list, creator);
		return list;
	}

	// Token: 0x06004B24 RID: 19236 RVA: 0x001B7410 File Offset: 0x001B5610
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (!info.forDisk && this._gibName != "")
		{
			info.msg.servergib = Pool.Get<ProtoBuf.ServerGib>();
			info.msg.servergib.gibName = this._gibName;
		}
	}

	// Token: 0x06004B25 RID: 19237 RVA: 0x001B7464 File Offset: 0x001B5664
	public MeshCollider GetCollider()
	{
		if (this.meshCollider == null)
		{
			this.meshCollider = base.GetComponent<MeshCollider>();
		}
		if (this.meshCollider == null)
		{
			this.meshCollider = base.GetComponentInChildren<MeshCollider>();
		}
		return this.meshCollider;
	}

	// Token: 0x06004B26 RID: 19238 RVA: 0x001B74A0 File Offset: 0x001B56A0
	public override void ServerInit()
	{
		base.ServerInit();
		base.Invoke(new Action(this.RemoveMe), 1800f);
	}

	// Token: 0x06004B27 RID: 19239 RVA: 0x001B74C0 File Offset: 0x001B56C0
	public void RemoveMe()
	{
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x06004B28 RID: 19240 RVA: 0x001B74CC File Offset: 0x001B56CC
	public virtual void PhysicsInit(Mesh physicsMesh)
	{
		Mesh sharedMesh = null;
		MeshFilter component = base.gameObject.GetComponent<MeshFilter>();
		if (component != null)
		{
			sharedMesh = component.sharedMesh;
			component.sharedMesh = physicsMesh;
		}
		this.meshCollider = base.gameObject.AddComponent<MeshCollider>();
		this.meshCollider.sharedMesh = physicsMesh;
		this.meshCollider.convex = true;
		this.meshCollider.material = this.physicsMaterial;
		if (component != null)
		{
			component.sharedMesh = sharedMesh;
		}
		Rigidbody rigidbody = base.gameObject.AddComponent<Rigidbody>();
		rigidbody.useGravity = true;
		rigidbody.mass = Mathf.Clamp(this.meshCollider.bounds.size.magnitude * this.meshCollider.bounds.size.magnitude * 20f, 10f, 2000f);
		rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
		rigidbody.collisionDetectionMode = (this.useContinuousCollision ? CollisionDetectionMode.ContinuousDynamic : CollisionDetectionMode.Discrete);
		if (base.isServer)
		{
			rigidbody.drag = 0.1f;
			rigidbody.angularDrag = 0.1f;
		}
		this.rigidBody = rigidbody;
		base.gameObject.layer = LayerMask.NameToLayer("Default");
		if (base.isClient)
		{
			rigidbody.isKinematic = true;
		}
	}

	// Token: 0x040037C0 RID: 14272
	public GameObject _gibSource;

	// Token: 0x040037C1 RID: 14273
	public string _gibName;

	// Token: 0x040037C2 RID: 14274
	public PhysicMaterial physicsMaterial;

	// Token: 0x040037C3 RID: 14275
	public bool useContinuousCollision;

	// Token: 0x040037C4 RID: 14276
	private MeshCollider meshCollider;

	// Token: 0x040037C5 RID: 14277
	private Rigidbody rigidBody;
}
