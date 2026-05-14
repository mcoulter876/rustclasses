using System;
using System.Collections.Generic;
using Rust;
using UnityEngine;

// Token: 0x020009A8 RID: 2472
public class MLRSRocket : global::TimedExplosive, global::SamSite.ISamSiteTarget
{
	// Token: 0x17000605 RID: 1541
	// (get) Token: 0x0600501D RID: 20509 RVA: 0x001CF398 File Offset: 0x001CD598
	public global::SamSite.SamTargetType SAMTargetType
	{
		get
		{
			return global::SamSite.targetTypeMissile;
		}
	}

	// Token: 0x0600501E RID: 20510 RVA: 0x001CF3A0 File Offset: 0x001CD5A0
	public override void ServerInit()
	{
		base.ServerInit();
		global::MLRSRocket.serverList.Add(this);
		this.CreateMapMarker();
		global::Effect.server.Run(this.launchBlastFXPrefab.resourcePath, base.PivotPoint(), base.transform.up, null, true, null, 0, global::Effect.Type.Generic);
	}

	// Token: 0x0600501F RID: 20511 RVA: 0x001CF3E0 File Offset: 0x001CD5E0
	internal override void DoServerDestroy()
	{
		global::MLRSRocket.serverList.Remove(this);
		base.DoServerDestroy();
	}

	// Token: 0x06005020 RID: 20512 RVA: 0x001CF3F4 File Offset: 0x001CD5F4
	public override void ProjectileImpact(RaycastHit info, Vector3 rayOrigin)
	{
		this.Explode(rayOrigin);
		if (Physics.Raycast(info.point + Vector3.up, Vector3.down, 4f, 1084293393, QueryTriggerInteraction.Ignore))
		{
			global::Effect.server.Run(this.explosionGroundFXPrefab.resourcePath, info.point, Vector3.up, null, true, null, 0, global::Effect.Type.Generic);
		}
	}

	// Token: 0x06005021 RID: 20513 RVA: 0x001CF454 File Offset: 0x001CD654
	private void CreateMapMarker()
	{
		global::BaseEntity baseEntity = this.mapMarkerInstanceRef.Get(base.isServer);
		if (baseEntity.IsValid())
		{
			baseEntity.Kill(global::BaseNetworkable.DestroyMode.None);
		}
		global::GameManager server = global::GameManager.server;
		global::GameObjectRef gameObjectRef = this.mapMarkerPrefab;
		global::BaseEntity baseEntity2 = server.CreateEntity((gameObjectRef != null) ? gameObjectRef.resourcePath : null, base.transform.position, Quaternion.identity, true);
		baseEntity2.OwnerID = base.OwnerID;
		baseEntity2.Spawn();
		baseEntity2.SetParent(this, true, false);
		this.mapMarkerInstanceRef.Set(baseEntity2);
	}

	// Token: 0x06005022 RID: 20514 RVA: 0x001CF4D8 File Offset: 0x001CD6D8
	public bool IsValidSAMTarget(bool staticRespawn)
	{
		return !staticRespawn;
	}

	// Token: 0x06005023 RID: 20515 RVA: 0x001CF4E0 File Offset: 0x001CD6E0
	public override Vector3 GetLocalVelocityServer()
	{
		return this.serverProjectile.CurrentVelocity;
	}

	// Token: 0x06005024 RID: 20516 RVA: 0x001CF4F0 File Offset: 0x001CD6F0
	private void OnTriggerEnter(Collider other)
	{
		if (!other.IsOnLayer(Layer.Trigger))
		{
			return;
		}
		if (other.CompareTag("MLRSRocketTrigger"))
		{
			this.Explode();
			global::TimedExplosive componentInParent = other.GetComponentInParent<global::TimedExplosive>();
			if (componentInParent != null)
			{
				componentInParent.Explode();
				return;
			}
		}
		else if (other.GetComponent<global::TriggerSafeZone>() != null)
		{
			base.Kill(global::BaseNetworkable.DestroyMode.None);
		}
	}

	// Token: 0x04003E30 RID: 15920
	[SerializeField]
	private global::GameObjectRef mapMarkerPrefab;

	// Token: 0x04003E31 RID: 15921
	[SerializeField]
	private global::GameObjectRef launchBlastFXPrefab;

	// Token: 0x04003E32 RID: 15922
	[SerializeField]
	private global::GameObjectRef explosionGroundFXPrefab;

	// Token: 0x04003E33 RID: 15923
	[SerializeField]
	private global::ServerProjectile serverProjectile;

	// Token: 0x04003E34 RID: 15924
	private global::EntityRef mapMarkerInstanceRef;

	// Token: 0x04003E35 RID: 15925
	public static List<global::MLRSRocket> serverList = new List<global::MLRSRocket>();
}
