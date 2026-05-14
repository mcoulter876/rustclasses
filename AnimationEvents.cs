using System;
using UnityEngine;

// Token: 0x020006FB RID: 1787
public class AnimationEvents : global::BaseMonoBehaviour
{
	// Token: 0x06004342 RID: 17218 RVA: 0x001944F4 File Offset: 0x001926F4
	protected void OnEnable()
	{
		if (this.rootObject == null)
		{
			this.rootObject = base.transform;
		}
	}

	// Token: 0x04003066 RID: 12390
	public Transform rootObject;

	// Token: 0x04003067 RID: 12391
	public global::HeldEntity targetEntity;

	// Token: 0x04003068 RID: 12392
	[Tooltip("Path to the effect folder for these animations. Relative to this object.")]
	public string effectFolder;

	// Token: 0x04003069 RID: 12393
	public bool enforceClipWeights;

	// Token: 0x0400306A RID: 12394
	public string localFolder;

	// Token: 0x0400306B RID: 12395
	[Tooltip("If true the localFolder field won't update with manifest updates, use for custom paths")]
	public bool customLocalFolder;

	// Token: 0x0400306C RID: 12396
	public global::HeldEntity worldModelEntity;

	// Token: 0x0400306D RID: 12397
	public bool IsBusy;
}
