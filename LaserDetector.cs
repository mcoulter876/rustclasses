using System;
using Facepunch;
using UnityEngine;

// Token: 0x02000367 RID: 871
public class LaserDetector : global::BaseDetector
{
	// Token: 0x060034C4 RID: 13508 RVA: 0x00150DE8 File Offset: 0x0014EFE8
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		if (!base.HasFlag(global::BaseEntity.Flags.Reserved12))
		{
			return 0;
		}
		return this.currentEnergy;
	}

	// Token: 0x060034C5 RID: 13509 RVA: 0x00150E00 File Offset: 0x0014F000
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		if (this.IsPowered() && next.HasFlag(global::BaseEntity.Flags.Reserved1))
		{
			base.InvokeRepeating(new Action(this.VisibilityCheck), 0f, 1f);
			return;
		}
		base.CancelInvoke(new Action(this.VisibilityCheck));
	}

	// Token: 0x060034C6 RID: 13510 RVA: 0x00150E64 File Offset: 0x0014F064
	private void VisibilityCheck()
	{
		if (this.myTrigger.entityContents == null)
		{
			return;
		}
		bool b = false;
		foreach (global::BaseEntity baseEntity in this.myTrigger.entityContents)
		{
			if (!baseEntity.isClient && this.CanSee(baseEntity))
			{
				b = true;
				break;
			}
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved12, b, false, true);
		this.MarkDirty();
	}

	// Token: 0x060034C7 RID: 13511 RVA: 0x00150EF0 File Offset: 0x0014F0F0
	public override void OnEmpty()
	{
		base.OnEmpty();
		base.SetFlag(global::BaseEntity.Flags.Reserved12, false, false, true);
		this.MarkDirty();
	}

	// Token: 0x060034C8 RID: 13512 RVA: 0x00150F0C File Offset: 0x0014F10C
	public bool CanSee(global::BaseEntity ent)
	{
		bool result;
		using (PooledList<RaycastHit> pooledList = Pool.Get<PooledList<RaycastHit>>())
		{
			Vector3 vector = base.transform.position + base.transform.forward * 0.25f;
			global::GamePhysics.TraceAll(new Ray(vector, base.transform.forward), 0.12f, pooledList, 12f, 1218519297 | this.myTrigger.InterestLayers, QueryTriggerInteraction.Ignore, this);
			foreach (RaycastHit hit in pooledList)
			{
				global::BaseEntity entity = hit.GetEntity();
				if (!(entity == null) && !entity.isClient)
				{
					return entity == ent;
				}
			}
			if (!(ent is global::BaseVehicle))
			{
				result = false;
			}
			else
			{
				Vector3 worldVelocity = ent.GetWorldVelocity();
				if (worldVelocity.magnitude > 5f)
				{
					Vector3 normalized = (ent.transform.position + worldVelocity * Time.fixedDeltaTime - vector).normalized;
					pooledList.Clear();
					global::GamePhysics.TraceAll(new Ray(vector, normalized), 0.25f, pooledList, 20f, 1218519297 | this.myTrigger.InterestLayers, QueryTriggerInteraction.Ignore, this);
					foreach (RaycastHit hit2 in pooledList)
					{
						global::BaseEntity entity2 = hit2.GetEntity();
						if (!(entity2 == null) && !entity2.isClient && entity2 == ent)
						{
							return true;
						}
					}
				}
				result = false;
			}
		}
		return result;
	}

	// Token: 0x060034C9 RID: 13513 RVA: 0x0015110C File Offset: 0x0014F30C
	public override void UpdateHasPower(int inputAmount, int inputSlot)
	{
		base.UpdateHasPower(inputAmount, inputSlot);
		if (inputAmount == 0)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved12, false, false, true);
		}
	}

	// Token: 0x04001F77 RID: 8055
	public const global::BaseEntity.Flags Flag_Triggered = global::BaseEntity.Flags.Reserved12;
}
