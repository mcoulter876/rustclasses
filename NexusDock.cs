using System;
using Facepunch.Extend;
using UnityEngine;

// Token: 0x02000041 RID: 65
public class NexusDock : SingletonComponent<global::NexusDock>
{
	// Token: 0x060000F8 RID: 248 RVA: 0x0000555C File Offset: 0x0000375C
	public Transform GetEntryPoint(global::NexusFerry ferry, out bool entered)
	{
		if (ferry == null)
		{
			throw new ArgumentNullException("ferry");
		}
		this.CleanupQueuedFerries();
		if (ferry == this.CurrentFerry)
		{
			entered = true;
			return this.Arrival;
		}
		int num = this.QueuedFerries.FindIndex(ferry, null);
		if (num < 0)
		{
			if (this.QueuedFerries[0] == null)
			{
				this.QueuedFerries[0] = ferry;
				entered = false;
				return this.QueuePoints[0];
			}
			entered = false;
			return this.FerryWaypoint;
		}
		else
		{
			int num2 = this.QueuedFerries.Length - 1;
			if (num == num2)
			{
				if (this.CurrentFerry == null)
				{
					this.QueuedFerries[num] = null;
					this.CurrentFerry = ferry;
					entered = true;
					return this.Arrival;
				}
				entered = false;
				return this.QueuePoints[num];
			}
			else
			{
				if (num >= num2)
				{
					entered = false;
					return this.QueuePoints[num];
				}
				if (this.QueuedFerries[num + 1] == null)
				{
					this.QueuedFerries[num] = null;
					this.QueuedFerries[num + 1] = ferry;
					entered = false;
					return this.QueuePoints[num + 1];
				}
				entered = false;
				return this.QueuePoints[num];
			}
		}
	}

	// Token: 0x060000F9 RID: 249 RVA: 0x00005670 File Offset: 0x00003870
	public bool Depart(global::NexusFerry ferry)
	{
		if (ferry != this.CurrentFerry)
		{
			return false;
		}
		this.CurrentFerry = null;
		return true;
	}

	// Token: 0x060000FA RID: 250 RVA: 0x0000568C File Offset: 0x0000388C
	public bool TryFindEjectionPosition(out Vector3 position, float radius = 5f)
	{
		if (this.EjectionZone == null)
		{
			Debug.LogError("EjectionZone is null, cannot find an eject position", this);
			position = Vector3.zero;
			return false;
		}
		Transform transform = this.EjectionZone.transform;
		Vector3 size = this.EjectionZone.size;
		float num = transform.position.y - size.y / 2f;
		for (int i = 0; i < 10; i++)
		{
			Vector3 position2 = size.Scale(UnityEngine.Random.value - 0.5f, 0f, UnityEngine.Random.value - 0.5f);
			Vector3 vector = transform.TransformPoint(position2);
			RaycastHit raycastHit;
			if (Physics.SphereCast(vector.WithY(num + this.TraceHeight), radius, Vector3.down, out raycastHit, this.TraceHeight + radius, this.TraceLayerMask, QueryTriggerInteraction.Ignore) && raycastHit.point.y >= vector.y - size.y && raycastHit.point.y <= vector.y + size.y)
			{
				float waterSurface = global::WaterLevel.GetWaterSurface(vector, false, false, null);
				if (raycastHit.point.y >= waterSurface)
				{
					position = raycastHit.point;
					return true;
				}
			}
		}
		position = Vector3.zero;
		return false;
	}

	// Token: 0x060000FB RID: 251 RVA: 0x000057D4 File Offset: 0x000039D4
	public void CleanupQueuedFerries()
	{
		Array.Resize<global::NexusFerry>(ref this.QueuedFerries, this.QueuePoints.Length);
		for (int i = 0; i < this.QueuedFerries.Length; i++)
		{
			if (!this.QueuedFerries[i])
			{
				this.QueuedFerries[i] = null;
			}
		}
		if (!this.CurrentFerry)
		{
			this.CurrentFerry = null;
		}
	}

	// Token: 0x040000BE RID: 190
	[Header("Targets")]
	public Transform FerryWaypoint;

	// Token: 0x040000BF RID: 191
	public Transform[] QueuePoints;

	// Token: 0x040000C0 RID: 192
	public Transform Arrival;

	// Token: 0x040000C1 RID: 193
	public Transform Docking;

	// Token: 0x040000C2 RID: 194
	public Transform Docked;

	// Token: 0x040000C3 RID: 195
	public Transform CastingOff;

	// Token: 0x040000C4 RID: 196
	public Transform Departure;

	// Token: 0x040000C5 RID: 197
	[Header("Ferry")]
	public float WaitTime = 30f;

	// Token: 0x040000C6 RID: 198
	[Header("Ejection")]
	public BoxCollider EjectionZone;

	// Token: 0x040000C7 RID: 199
	public float TraceHeight = 100f;

	// Token: 0x040000C8 RID: 200
	public LayerMask TraceLayerMask = 1503731969;

	// Token: 0x040000C9 RID: 201
	[NonSerialized]
	public global::NexusFerry[] QueuedFerries;

	// Token: 0x040000CA RID: 202
	[NonSerialized]
	public global::NexusFerry CurrentFerry;
}
