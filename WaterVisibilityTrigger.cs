using System;
using System.Collections.Generic;
using Rust;
using UnityEngine;

// Token: 0x02000ECD RID: 3789
public class WaterVisibilityTrigger : global::EnvironmentVolumeTrigger
{
	// Token: 0x06006578 RID: 25976 RVA: 0x00249508 File Offset: 0x00247708
	public static void ResetTrackedTriggers()
	{
		global::WaterVisibilityTrigger.ticks = 1L;
		global::WaterVisibilityTrigger.tracker.Clear();
	}

	// Token: 0x06006579 RID: 25977 RVA: 0x0024951C File Offset: 0x0024771C
	protected override void OnVolumeTriggerUpdate()
	{
		global::WaterSystem.Collision.VisibilityGrid.AddTrigger(this);
	}

	// Token: 0x0600657A RID: 25978 RVA: 0x00249530 File Offset: 0x00247730
	private void OnDisable()
	{
		if (Rust.Application.isQuitting)
		{
			return;
		}
		global::WaterSystem.Collision.VisibilityGrid.RemoveTrigger(this);
	}

	// Token: 0x0600657B RID: 25979 RVA: 0x0024954C File Offset: 0x0024774C
	protected void OnDestroy()
	{
		if (Rust.Application.isQuitting)
		{
			return;
		}
		global::WaterVisibilityTrigger.tracker.Remove(this.enteredTick);
	}

	// Token: 0x0600657C RID: 25980 RVA: 0x00249568 File Offset: 0x00247768
	private void ToggleVisibility()
	{
	}

	// Token: 0x0600657D RID: 25981 RVA: 0x0024956C File Offset: 0x0024776C
	private void ResetVisibility()
	{
	}

	// Token: 0x0600657E RID: 25982 RVA: 0x00249570 File Offset: 0x00247770
	private void ToggleCollision(Collider other)
	{
		if (this.togglePhysics && global::WaterSystem.Collision != null)
		{
			global::WaterSystem.Collision.SetIgnore(other, base.volume.trigger, true);
		}
	}

	// Token: 0x0600657F RID: 25983 RVA: 0x002495A0 File Offset: 0x002477A0
	private void ResetCollision(Collider other)
	{
		if (this.togglePhysics && global::WaterSystem.Collision != null)
		{
			global::WaterSystem.Collision.SetIgnore(other, base.volume.trigger, false);
		}
	}

	// Token: 0x06006580 RID: 25984 RVA: 0x002495D0 File Offset: 0x002477D0
	protected void OnTriggerEnter(Collider other)
	{
		bool flag = other.gameObject.GetComponent<global::PlayerWalkMovement>() != null;
		bool flag2 = other.gameObject.CompareTag("MainCamera");
		if ((flag || flag2) && !global::WaterVisibilityTrigger.tracker.ContainsValue(this))
		{
			long num = global::WaterVisibilityTrigger.ticks;
			global::WaterVisibilityTrigger.ticks = num + 1L;
			this.enteredTick = num;
			global::WaterVisibilityTrigger.tracker.Add(this.enteredTick, this);
			this.ToggleVisibility();
		}
		if (!flag2 && !other.isTrigger)
		{
			this.ToggleCollision(other);
		}
	}

	// Token: 0x06006581 RID: 25985 RVA: 0x00249650 File Offset: 0x00247850
	protected void OnTriggerExit(Collider other)
	{
		bool flag = other.gameObject.GetComponent<global::PlayerWalkMovement>() != null;
		bool flag2 = other.gameObject.CompareTag("MainCamera");
		if ((flag || flag2) && global::WaterVisibilityTrigger.tracker.ContainsValue(this))
		{
			global::WaterVisibilityTrigger.tracker.Remove(this.enteredTick);
			if (global::WaterVisibilityTrigger.tracker.Count > 0)
			{
				bool flag3 = false;
				using (IEnumerator<global::WaterVisibilityTrigger> enumerator = global::WaterVisibilityTrigger.tracker.Values.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.toggleVisuals)
						{
							flag3 = true;
							break;
						}
					}
				}
				if (flag3)
				{
					global::WaterVisibilityTrigger.tracker.Values[global::WaterVisibilityTrigger.tracker.Count - 1].ToggleVisibility();
				}
				else
				{
					this.ResetVisibility();
				}
			}
			else
			{
				this.ResetVisibility();
			}
		}
		if (!flag2 && !other.isTrigger)
		{
			this.ResetCollision(other);
		}
	}

	// Token: 0x0400549C RID: 21660
	public bool togglePhysics = true;

	// Token: 0x0400549D RID: 21661
	public bool toggleVisuals = true;

	// Token: 0x0400549E RID: 21662
	public bool IsDynamic;

	// Token: 0x0400549F RID: 21663
	private long enteredTick;

	// Token: 0x040054A0 RID: 21664
	private static long ticks = 1L;

	// Token: 0x040054A1 RID: 21665
	private static SortedList<long, global::WaterVisibilityTrigger> tracker = new SortedList<long, global::WaterVisibilityTrigger>();
}
