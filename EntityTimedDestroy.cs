using System;
using UnityEngine;

// Token: 0x02000804 RID: 2052
public class EntityTimedDestroy : global::EntityComponent<global::BaseEntity>
{
	// Token: 0x0600480D RID: 18445 RVA: 0x001A8CF0 File Offset: 0x001A6EF0
	private void OnEnable()
	{
		base.Invoke(new Action(this.TimedDestroy), this.secondsTillDestroy);
	}

	// Token: 0x0600480E RID: 18446 RVA: 0x001A8D0C File Offset: 0x001A6F0C
	public void SetTime(float newTime)
	{
		base.CancelInvoke(new Action(this.TimedDestroy));
		this.secondsTillDestroy = newTime;
		base.Invoke(new Action(this.TimedDestroy), this.secondsTillDestroy);
	}

	// Token: 0x0600480F RID: 18447 RVA: 0x001A8D40 File Offset: 0x001A6F40
	private void TimedDestroy()
	{
		if (base.baseEntity != null)
		{
			base.baseEntity.Kill(global::BaseNetworkable.DestroyMode.None);
			return;
		}
		Debug.LogWarning("EntityTimedDestroy failed, baseEntity was already null!");
	}

	// Token: 0x0400348D RID: 13453
	public float secondsTillDestroy = 1f;
}
