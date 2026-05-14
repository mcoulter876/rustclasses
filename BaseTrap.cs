using System;
using UnityEngine;

// Token: 0x02000937 RID: 2359
public class BaseTrap : global::DecayEntity
{
	// Token: 0x06004DED RID: 19949 RVA: 0x001C41F8 File Offset: 0x001C23F8
	public virtual void ObjectEntered(GameObject obj)
	{
	}

	// Token: 0x06004DEE RID: 19950 RVA: 0x001C41FC File Offset: 0x001C23FC
	public virtual void Arm()
	{
		base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06004DEF RID: 19951 RVA: 0x001C4210 File Offset: 0x001C2410
	public virtual void OnEmpty()
	{
	}
}
