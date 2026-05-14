using System;
using UnityEngine;

// Token: 0x020008A1 RID: 2209
public class LockedByEntCrate : global::LootContainer
{
	// Token: 0x06004A9C RID: 19100 RVA: 0x001B396C File Offset: 0x001B1B6C
	public void SetLockingEnt(GameObject ent)
	{
		base.CancelInvoke(new Action(this.Think));
		this.SetLocked(false);
		this.lockingEnt = ent;
		if (this.lockingEnt != null)
		{
			base.InvokeRepeating(new Action(this.Think), UnityEngine.Random.Range(0f, 1f), 1f);
			this.SetLocked(true);
		}
	}

	// Token: 0x06004A9D RID: 19101 RVA: 0x001B39D4 File Offset: 0x001B1BD4
	public void SetLocked(bool isLocked)
	{
		base.SetFlag(global::BaseEntity.Flags.OnFire, isLocked, false, true);
		base.SetFlag(global::BaseEntity.Flags.Locked, isLocked, false, true);
	}

	// Token: 0x06004A9E RID: 19102 RVA: 0x001B39EC File Offset: 0x001B1BEC
	public void Think()
	{
		if (this.lockingEnt == null && base.IsLocked())
		{
			this.SetLockingEnt(null);
		}
	}

	// Token: 0x04003750 RID: 14160
	public GameObject lockingEnt;
}
