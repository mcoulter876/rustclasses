using System;
using System.Collections.Generic;
using Facepunch;
using Oxide.Core;
using UnityEngine;

// Token: 0x020008C4 RID: 2244
public class WaterBall : global::BaseEntity
{
	// Token: 0x06004BB4 RID: 19380 RVA: 0x001B9C54 File Offset: 0x001B7E54
	public override void ServerInit()
	{
		base.ServerInit();
		base.Invoke(new Action(this.Extinguish), 10f);
	}

	// Token: 0x06004BB5 RID: 19381 RVA: 0x001B9C74 File Offset: 0x001B7E74
	public void Extinguish()
	{
		base.CancelInvoke(new Action(this.Extinguish));
		if (!base.IsDestroyed)
		{
			base.Kill(global::BaseNetworkable.DestroyMode.None);
		}
	}

	// Token: 0x06004BB6 RID: 19382 RVA: 0x001B9C98 File Offset: 0x001B7E98
	public void FixedUpdate()
	{
		if (base.isServer && this.myRigidBody != null)
		{
			this.myRigidBody.AddForce(Physics.gravity, ForceMode.Acceleration);
		}
	}

	// Token: 0x06004BB7 RID: 19383 RVA: 0x001B9CC4 File Offset: 0x001B7EC4
	public static bool DoSplash(Vector3 position, float radius, global::ItemDefinition liquidDef, int amount, bool funWater = false)
	{
		object obj = Interface.CallHook("CanWaterBallSplash", liquidDef, position, radius, amount, funWater);
		if (obj is bool)
		{
			return (bool)obj;
		}
		List<global::BaseEntity> list = Pool.Get<List<global::BaseEntity>>();
		global::Vis.Entities<global::BaseEntity>(position, radius, list, 1220225811, QueryTriggerInteraction.Collide);
		int num = 0;
		int num2 = amount;
		bool flag = false;
		while (amount > 0 && num < 3)
		{
			List<global::ISplashable> list2 = Pool.Get<List<global::ISplashable>>();
			foreach (global::BaseEntity baseEntity in list)
			{
				if (!baseEntity.isClient)
				{
					global::ISplashable splashable = baseEntity as global::ISplashable;
					if (splashable != null && !list2.Contains(splashable) && splashable.WantsSplash(liquidDef, amount))
					{
						bool flag2 = true;
						bool flag3 = baseEntity is global::PlanterBox;
						bool flag4 = baseEntity is global::TimedExplosive;
						if (flag3 || flag4)
						{
							Vector3 b = Vector3.zero;
							if (flag3)
							{
								b = Vector3.up;
							}
							if (!global::GamePhysics.LineOfSight(baseEntity.transform.position + b, position, 2097152, null))
							{
								flag2 = false;
							}
							if (flag2)
							{
								flag = true;
							}
						}
						if (flag2)
						{
							list2.Add(splashable);
						}
					}
				}
			}
			if (list2.Count == 0)
			{
				break;
			}
			int b2 = Mathf.CeilToInt((float)(amount / list2.Count));
			foreach (global::ISplashable splashable2 in list2)
			{
				if (!flag || !(splashable2 is global::BasePlayer))
				{
					global::BasePlayer basePlayer = splashable2 as global::BasePlayer;
					int num3;
					if (basePlayer != null && funWater)
					{
						num3 = basePlayer.DoSplashFunWater(liquidDef, Mathf.Min(amount, b2));
					}
					else
					{
						num3 = splashable2.DoSplash(liquidDef, Mathf.Min(amount, b2));
					}
					amount -= num3;
					if (amount <= 0)
					{
						break;
					}
				}
			}
			Pool.FreeUnmanaged<global::ISplashable>(ref list2);
			num++;
		}
		Pool.FreeUnmanaged<global::BaseEntity>(ref list);
		return amount < num2;
	}

	// Token: 0x06004BB8 RID: 19384 RVA: 0x001B9EDC File Offset: 0x001B80DC
	private void OnCollisionEnter(Collision collision)
	{
		if (base.isClient)
		{
			return;
		}
		if (this.myRigidBody.isKinematic)
		{
			return;
		}
		float num = 2.5f;
		Vector3 position = base.transform.position;
		float num2 = num * 0.75f;
		RaycastHit raycastHit;
		if (global::GamePhysics.Trace(new Ray(position, Vector3.up), 0.05f, out raycastHit, num2, 1084293377, QueryTriggerInteraction.UseGlobal, null))
		{
			num2 = raycastHit.distance;
		}
		global::WaterBall.DoSplash(position + new Vector3(0f, num2, 0f), num, this.liquidType, this.waterAmount, false);
		global::Effect.server.Run(this.waterExplosion.resourcePath, position, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
		this.myRigidBody.isKinematic = true;
		this.waterCollider.enabled = false;
		base.Invoke(new Action(this.Extinguish), 2f);
	}

	// Token: 0x04003858 RID: 14424
	public global::ItemDefinition liquidType;

	// Token: 0x04003859 RID: 14425
	public int waterAmount;

	// Token: 0x0400385A RID: 14426
	public global::GameObjectRef waterExplosion;

	// Token: 0x0400385B RID: 14427
	public Collider waterCollider;

	// Token: 0x0400385C RID: 14428
	public Rigidbody myRigidBody;
}
