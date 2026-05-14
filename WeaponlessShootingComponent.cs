using System;
using ConVar;
using Facepunch;
using Network;
using Rust;
using Rust.Ai.Gen2;
using UnityEngine;

// Token: 0x02000311 RID: 785
[global::SoftRequireComponent(typeof(Rust.Ai.Gen2.SenseComponent))]
public class WeaponlessShootingComponent : global::EntityComponent<global::BaseEntity>
{
	// Token: 0x0600325E RID: 12894 RVA: 0x00143108 File Offset: 0x00141308
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("WeaponlessShootingComponent.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x1700039C RID: 924
	// (get) Token: 0x0600325F RID: 12895 RVA: 0x00143148 File Offset: 0x00141348
	// (set) Token: 0x06003260 RID: 12896 RVA: 0x00143150 File Offset: 0x00141350
	public global::BaseEntity LastDamagedEntity { get; private set; }

	// Token: 0x1700039D RID: 925
	// (get) Token: 0x06003261 RID: 12897 RVA: 0x0014315C File Offset: 0x0014135C
	// (set) Token: 0x06003262 RID: 12898 RVA: 0x00143164 File Offset: 0x00141364
	public double? LastDamagedTime { get; private set; }

	// Token: 0x06003263 RID: 12899 RVA: 0x00143170 File Offset: 0x00141370
	public bool Shoot(Vector3 origin, Vector3 location, float bulletDamage)
	{
		Vector3 normalized = (location - origin).normalized;
		bool result;
		using (PooledList<RaycastHit> pooledList = Facepunch.Pool.Get<PooledList<RaycastHit>>())
		{
			global::GamePhysics.TraceAll(new Ray(origin, normalized), 0f, pooledList, 300f, 1220225809, QueryTriggerInteraction.UseGlobal, null);
			Vector3? vector = null;
			if (pooledList.Count > 0 && pooledList[0].distance < (location - origin).magnitude - 1f)
			{
				result = false;
			}
			else
			{
				for (int i = 0; i < pooledList.Count; i++)
				{
					RaycastHit hit = pooledList[i];
					global::BaseEntity entity = hit.GetEntity();
					if (entity == null)
					{
						break;
					}
					if (entity.isServer && !(entity is global::Shield) && !(entity == base.baseEntity) && !entity.EqualNetID(base.baseEntity))
					{
						global::BaseCombatEntity entity2;
						if (entity.Is(out entity2))
						{
							Rust.Ai.Gen2.SenseComponent senseComponent;
							if (this.onlyDamageTargetableEntities && base.baseEntity.TryGetComponent<Rust.Ai.Gen2.SenseComponent>(out senseComponent) && !senseComponent.CanTarget(entity2))
							{
								goto IL_122;
							}
							this.ApplyDamage(entity2, hit.point, normalized, bulletDamage);
						}
						vector = new Vector3?(hit.point);
						if (entity.ShouldBlockProjectiles())
						{
							break;
						}
					}
					IL_122:;
				}
				Vector3 vector2 = origin + normalized * 300f;
				base.baseEntity.ClientRPC(global::RpcTarget.NetworkGroup("CL_WeaponlessShot"), (vector != null) ? vector.Value : vector2);
				result = true;
			}
		}
		return result;
	}

	// Token: 0x06003264 RID: 12900 RVA: 0x0014331C File Offset: 0x0014151C
	private void ApplyDamage(global::BaseCombatEntity entity, Vector3 point, Vector3 normal, float bulletDamage)
	{
		this.LastDamagedEntity = entity;
		this.LastDamagedTime = new double?(UnityEngine.Time.timeAsDouble);
		if (ConVar.Server.pveBulletDamageMultiplier > 0f)
		{
			global::HitInfo info = new global::HitInfo(base.baseEntity, entity, Rust.DamageType.Bullet, bulletDamage * ConVar.Server.pveBulletDamageMultiplier, point);
			entity.OnAttacked(info, false);
		}
		global::BasePlayer basePlayer;
		global::BaseNpc baseNpc;
		Rust.Ai.Gen2.BaseNPC2 baseNPC;
		if (entity.Is(out basePlayer) || entity.Is(out baseNpc) || entity.Is(out baseNPC))
		{
			global::Effect.server.ImpactEffect(new global::HitInfo
			{
				HitPositionWorld = point,
				HitNormalWorld = -normal,
				HitMaterial = global::StringPool.Get("Flesh")
			}, null);
		}
	}

	// Token: 0x04001D76 RID: 7542
	[SerializeField]
	private float bulletSpeed = 200f;

	// Token: 0x04001D77 RID: 7543
	public Transform muzzleTransform;

	// Token: 0x04001D78 RID: 7544
	[SerializeField]
	private bool onlyDamageTargetableEntities = true;

	// Token: 0x04001D79 RID: 7545
	private const float maxRange = 300f;

	// Token: 0x04001D7C RID: 7548
	public global::GameObjectRef gunFireEffect;

	// Token: 0x04001D7D RID: 7549
	[SerializeField]
	private global::GameObjectRef bulletEffect;
}
