using System;
using UnityEngine;

// Token: 0x02000467 RID: 1127
public class MapMarkerExplosion : global::MapMarker
{
	// Token: 0x060038DE RID: 14558 RVA: 0x00163604 File Offset: 0x00161804
	public void SetDuration(float newDuration)
	{
		this.duration = newDuration;
		if (base.IsInvoking(new Action(this.DelayedDestroy)))
		{
			base.CancelInvoke(new Action(this.DelayedDestroy));
		}
		base.Invoke(new Action(this.DelayedDestroy), this.duration * 60f);
	}

	// Token: 0x060038DF RID: 14559 RVA: 0x0016365C File Offset: 0x0016185C
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.fromDisk)
		{
			Debug.LogWarning("Loaded explosion marker from disk, cleaning up");
			base.Invoke(new Action(this.DelayedDestroy), 3f);
		}
	}

	// Token: 0x060038E0 RID: 14560 RVA: 0x00163690 File Offset: 0x00161890
	public void DelayedDestroy()
	{
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x040024C1 RID: 9409
	private float duration = 10f;
}
