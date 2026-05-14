using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x020008A9 RID: 2217
public class PhysicsTumblingEntity : global::BaseEntity
{
	// Token: 0x06004B2E RID: 19246 RVA: 0x001B76A0 File Offset: 0x001B58A0
	public override void OnCollision(Collision collision, global::BaseEntity hitEntity)
	{
		if (this.rb == null)
		{
			this.rb = base.GetComponent<Rigidbody>();
		}
		if (hitEntity == null)
		{
			hitEntity = collision.collider.ToBaseEntity(false);
		}
		if (hitEntity == this || (hitEntity != null && hitEntity.isServer != base.isServer) || hitEntity is global::TimedExplosive)
		{
			return;
		}
		float d = UnityEngine.Random.Range(global::PhysicsTumblingEntity.min_tumbling_force, global::PhysicsTumblingEntity.max_tumbling_force);
		if (this.rb.velocity.magnitude < global::PhysicsTumblingEntity.velocity_threshold_for_tumbling_force)
		{
			return;
		}
		if (hitEntity == null)
		{
			this.RagdollPlayers(collision.contacts[0].point, -collision.impulse.normalized * global::PhysicsTumblingEntity.player_impulse_multiplier);
			return;
		}
		Vector3 vector = global::PhysicsTumblingEntity.RandomVectorInCone(collision.impulse.normalized, global::PhysicsTumblingEntity.tumbling_force_cone_angle);
		vector *= d;
		this.rb.AddForce(vector, ForceMode.Impulse);
		Debug.DrawLine(collision.contacts[0].point, collision.contacts[0].point + vector, Color.gray, 10f);
	}

	// Token: 0x06004B2F RID: 19247 RVA: 0x001B77D8 File Offset: 0x001B59D8
	public void FixedUpdate()
	{
		if (this.rb == null)
		{
			this.rb = base.GetComponent<Rigidbody>();
		}
		if (global::PhysicsTumblingEntity.drag_override != -1f && this.rb.drag != global::PhysicsTumblingEntity.drag_override)
		{
			this.rb.drag = global::PhysicsTumblingEntity.drag_override;
		}
		if (global::PhysicsTumblingEntity.angular_drag_override != -1f && this.rb.angularDrag != global::PhysicsTumblingEntity.angular_drag_override)
		{
			this.rb.angularDrag = global::PhysicsTumblingEntity.angular_drag_override;
		}
	}

	// Token: 0x06004B30 RID: 19248 RVA: 0x001B785C File Offset: 0x001B5A5C
	private void RagdollPlayers(Vector3 worldPosition, Vector3 impulse)
	{
		List<global::BasePlayer> list = Pool.Get<List<global::BasePlayer>>();
		global::Vis.Entities<global::BasePlayer>(worldPosition, 0.4f, list, 131072, QueryTriggerInteraction.Collide);
		foreach (global::BasePlayer basePlayer in list)
		{
			if (basePlayer.isServer && !basePlayer.IsDead() && !basePlayer.InSafeZone())
			{
				basePlayer.Ragdoll(basePlayer.GetWorldVelocity() + impulse, true, false, false, null);
			}
		}
		Pool.FreeUnmanaged<global::BasePlayer>(ref list);
	}

	// Token: 0x06004B31 RID: 19249 RVA: 0x001B78F0 File Offset: 0x001B5AF0
	public static Vector3 RandomVectorInCone(Vector3 normal, float coneAngle)
	{
		normal = normal.normalized;
		float angle = UnityEngine.Random.Range(0f, coneAngle);
		float angle2 = UnityEngine.Random.Range(0f, 360f);
		Vector3 vector = Vector3.Cross(normal, Vector3.up);
		if (vector.sqrMagnitude < 0.001f)
		{
			vector = Vector3.Cross(normal, Vector3.right);
		}
		vector.Normalize();
		vector = Quaternion.AngleAxis(angle2, normal) * vector;
		return (Quaternion.AngleAxis(angle, vector) * normal).normalized;
	}

	// Token: 0x040037C8 RID: 14280
	[ServerVar(Saved = true, Help = "Minimum force applied on collision to cause tumbling")]
	public static float min_tumbling_force = 600f;

	// Token: 0x040037C9 RID: 14281
	[ServerVar(Saved = true, Help = "Maximum force applied on collision to cause tumbling")]
	public static float max_tumbling_force = 1000f;

	// Token: 0x040037CA RID: 14282
	[ServerVar(Saved = true, Help = "Cone angle in degrees for randomizing tumbling force direction")]
	public static float tumbling_force_cone_angle = 30f;

	// Token: 0x040037CB RID: 14283
	[ServerVar(Saved = true, Help = "Override for rigidbody drag. Set to -1 to disable.")]
	public static float drag_override = -1f;

	// Token: 0x040037CC RID: 14284
	[ServerVar(Saved = true, Help = "Override for rigidbody angular drag. Set to -1 to disable.")]
	public static float angular_drag_override = -1f;

	// Token: 0x040037CD RID: 14285
	[ServerVar(Saved = true, Help = "Multiplier for impulse applied to players when ragdolled by this entity")]
	public static float player_impulse_multiplier = 10f;

	// Token: 0x040037CE RID: 14286
	[ServerVar(Saved = true, Help = "Minimum velocity required for an object to get tumbling force applied on collision")]
	public static float velocity_threshold_for_tumbling_force = 1.5f;

	// Token: 0x040037CF RID: 14287
	private Rigidbody rb;
}
