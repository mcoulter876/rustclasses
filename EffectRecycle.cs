using System;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000A8F RID: 2703
public class EffectRecycle : global::BaseMonoBehaviour, IClientComponent, IRagdollInhert, global::IEffectRecycle
{
	// Token: 0x04004249 RID: 16969
	[FormerlySerializedAs("lifeTime")]
	[ReadOnly]
	public float detachTime;

	// Token: 0x0400424A RID: 16970
	[ReadOnly]
	[FormerlySerializedAs("lifeTime")]
	public float recycleTime;

	// Token: 0x0400424B RID: 16971
	public global::EffectRecycle.PlayMode playMode;

	// Token: 0x0400424C RID: 16972
	public global::EffectRecycle.ParentDestroyBehaviour onParentDestroyed;

	// Token: 0x0400424D RID: 16973
	[Range(1f, 50f)]
	public int WarmedUpAmount = 1;

	// Token: 0x02000A90 RID: 2704
	public enum PlayMode
	{
		// Token: 0x0400424F RID: 16975
		Once,
		// Token: 0x04004250 RID: 16976
		Looped
	}

	// Token: 0x02000A91 RID: 2705
	public enum ParentDestroyBehaviour
	{
		// Token: 0x04004252 RID: 16978
		Detach,
		// Token: 0x04004253 RID: 16979
		Destroy,
		// Token: 0x04004254 RID: 16980
		DetachWaitDestroy
	}
}
