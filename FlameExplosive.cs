using System;
using Oxide.Core;
using UnityEngine;

// Token: 0x0200084F RID: 2127
public class FlameExplosive : global::TimedExplosive
{
	// Token: 0x06004964 RID: 18788 RVA: 0x001AD6C4 File Offset: 0x001AB8C4
	public override void Explode()
	{
		this.FlameExplode(this.forceUpForExplosion ? Vector3.up : (-base.transform.forward));
	}

	// Token: 0x06004965 RID: 18789 RVA: 0x001AD6EC File Offset: 0x001AB8EC
	public void FlameExplode(Vector3 surfaceNormal)
	{
		if (!base.isServer)
		{
			return;
		}
		Vector3 position = base.transform.position;
		if (this.blockCreateUnderwater && global::WaterLevel.Test(position, true, false, null))
		{
			base.Explode();
			return;
		}
		Collider component = base.GetComponent<Collider>();
		if (component)
		{
			component.enabled = false;
		}
		int num = 0;
		while ((float)num < this.numToCreate)
		{
			global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.createOnExplode.resourcePath, position, default(Quaternion), true);
			if (baseEntity)
			{
				float num2 = (float)num / this.numToCreate;
				Vector3 modifiedAimConeDirection = global::AimConeUtil.GetModifiedAimConeDirection(this.spreadAngle * this.spreadCurve.Evaluate(num2), surfaceNormal, true);
				float y = UnityEngine.Random.Range(0f, 360f);
				Quaternion rotation = Quaternion.Euler(0f, y, 0f);
				baseEntity.transform.SetPositionAndRotation(position, rotation);
				baseEntity.creatorEntity = ((this.creatorEntity == null) ? baseEntity : this.creatorEntity);
				baseEntity.Spawn();
				Interface.CallHook("OnFlameExplosion", this, component);
				Vector3 vector = modifiedAimConeDirection.normalized * UnityEngine.Random.Range(this.minVelocity, this.maxVelocity) * this.velocityCurve.Evaluate(num2 * UnityEngine.Random.Range(1f, 1.1f));
				global::FireBall component2 = baseEntity.GetComponent<global::FireBall>();
				if (component2 != null)
				{
					component2.SetDelayedVelocity(vector);
				}
				else
				{
					baseEntity.SetVelocity(vector);
				}
			}
			num++;
		}
		base.Explode();
	}

	// Token: 0x06004966 RID: 18790 RVA: 0x001AD87C File Offset: 0x001ABA7C
	public override void ProjectileImpact(RaycastHit info, Vector3 rayOrigin)
	{
		this.hitNormal = new Vector3?(info.normal);
		this.FlameExplode(info.normal);
	}

	// Token: 0x0400357D RID: 13693
	public global::GameObjectRef createOnExplode;

	// Token: 0x0400357E RID: 13694
	public bool blockCreateUnderwater;

	// Token: 0x0400357F RID: 13695
	public float numToCreate = 10f;

	// Token: 0x04003580 RID: 13696
	public float minVelocity = 2f;

	// Token: 0x04003581 RID: 13697
	public float maxVelocity = 5f;

	// Token: 0x04003582 RID: 13698
	public float spreadAngle = 90f;

	// Token: 0x04003583 RID: 13699
	public bool forceUpForExplosion;

	// Token: 0x04003584 RID: 13700
	public AnimationCurve velocityCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 1f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x04003585 RID: 13701
	public AnimationCurve spreadCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 1f),
		new Keyframe(1f, 1f)
	});
}
