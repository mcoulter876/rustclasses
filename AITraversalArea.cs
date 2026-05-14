using System;
using UnityEngine;

// Token: 0x020004FA RID: 1274
public class AITraversalArea : global::TriggerBase
{
	// Token: 0x06003C0E RID: 15374 RVA: 0x00170134 File Offset: 0x0016E334
	public void OnValidate()
	{
		this.movementArea.center = base.transform.position;
	}

	// Token: 0x06003C0F RID: 15375 RVA: 0x0017014C File Offset: 0x0016E34C
	public override GameObject InterestedInObject(GameObject obj)
	{
		obj = base.InterestedInObject(obj);
		if (obj == null)
		{
			return null;
		}
		global::BaseEntity baseEntity = obj.ToBaseEntity(false);
		if (baseEntity == null)
		{
			return null;
		}
		if (baseEntity.isClient)
		{
			return null;
		}
		if (!baseEntity.IsNpc)
		{
			return null;
		}
		return baseEntity.gameObject;
	}

	// Token: 0x06003C10 RID: 15376 RVA: 0x0017019C File Offset: 0x0016E39C
	public bool CanTraverse(global::BaseEntity ent)
	{
		return Time.time > this.nextFreeTime;
	}

	// Token: 0x06003C11 RID: 15377 RVA: 0x001701AC File Offset: 0x0016E3AC
	public Transform GetClosestEntry(Vector3 position)
	{
		float num = Vector3.Distance(position, this.entryPoint1.position);
		float num2 = Vector3.Distance(position, this.entryPoint2.position);
		if (num < num2)
		{
			return this.entryPoint1;
		}
		return this.entryPoint2;
	}

	// Token: 0x06003C12 RID: 15378 RVA: 0x001701EC File Offset: 0x0016E3EC
	public Transform GetFarthestEntry(Vector3 position)
	{
		float num = Vector3.Distance(position, this.entryPoint1.position);
		float num2 = Vector3.Distance(position, this.entryPoint2.position);
		if (num > num2)
		{
			return this.entryPoint1;
		}
		return this.entryPoint2;
	}

	// Token: 0x06003C13 RID: 15379 RVA: 0x0017022C File Offset: 0x0016E42C
	public void SetBusyFor(float dur = 1f)
	{
		this.nextFreeTime = Time.time + dur;
	}

	// Token: 0x06003C14 RID: 15380 RVA: 0x0017023C File Offset: 0x0016E43C
	public bool CanUse(Vector3 dirFrom)
	{
		return Time.time > this.nextFreeTime;
	}

	// Token: 0x06003C15 RID: 15381 RVA: 0x0017024C File Offset: 0x0016E44C
	public override void OnEntityEnter(global::BaseEntity ent)
	{
		base.OnEntityEnter(ent);
	}

	// Token: 0x06003C16 RID: 15382 RVA: 0x00170258 File Offset: 0x0016E458
	public global::AITraversalWaitPoint GetEntryPointNear(Vector3 pos)
	{
		Vector3 position = this.GetClosestEntry(pos).position;
		Vector3 position2 = this.GetFarthestEntry(pos).position;
		new global::BaseEntity[1];
		global::AITraversalWaitPoint result = null;
		float num = 0f;
		foreach (global::AITraversalWaitPoint aitraversalWaitPoint in this.waitPoints)
		{
			if (!aitraversalWaitPoint.Occupied())
			{
				Vector3 position3 = aitraversalWaitPoint.transform.position;
				float num2 = Vector3.Distance(position, position3);
				if (Vector3.Distance(position2, position3) >= num2)
				{
					float value = Vector3.Distance(position3, pos);
					float num3 = (1f - Mathf.InverseLerp(0f, 20f, value)) * 100f;
					if (num3 > num)
					{
						num = num3;
						result = aitraversalWaitPoint;
					}
				}
			}
		}
		return result;
	}

	// Token: 0x06003C17 RID: 15383 RVA: 0x00170314 File Offset: 0x0016E514
	public bool EntityFilter(global::BaseEntity ent)
	{
		return ent.IsNpc && ent.isServer;
	}

	// Token: 0x06003C18 RID: 15384 RVA: 0x00170328 File Offset: 0x0016E528
	public override void OnEntityLeave(global::BaseEntity ent)
	{
		base.OnEntityLeave(ent);
	}

	// Token: 0x06003C19 RID: 15385 RVA: 0x00170334 File Offset: 0x0016E534
	public void OnDrawGizmos()
	{
		Gizmos.color = Color.magenta;
		Gizmos.DrawCube(this.entryPoint1.position + Vector3.up * 0.125f, new Vector3(0.5f, 0.25f, 0.5f));
		Gizmos.DrawCube(this.entryPoint2.position + Vector3.up * 0.125f, new Vector3(0.5f, 0.25f, 0.5f));
		Gizmos.color = new Color(0.2f, 1f, 0.2f, 0.5f);
		Gizmos.DrawCube(this.movementArea.center, this.movementArea.size);
		Gizmos.color = Color.magenta;
		global::AITraversalWaitPoint[] array = this.waitPoints;
		for (int i = 0; i < array.Length; i++)
		{
			global::GizmosUtil.DrawCircleY(array[i].transform.position, 0.5f);
		}
	}

	// Token: 0x040026F6 RID: 9974
	public Transform entryPoint1;

	// Token: 0x040026F7 RID: 9975
	public Transform entryPoint2;

	// Token: 0x040026F8 RID: 9976
	public global::AITraversalWaitPoint[] waitPoints;

	// Token: 0x040026F9 RID: 9977
	public Bounds movementArea;

	// Token: 0x040026FA RID: 9978
	public Transform activeEntryPoint;

	// Token: 0x040026FB RID: 9979
	public float nextFreeTime;
}
