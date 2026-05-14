using System;
using UnityEngine;

// Token: 0x02000AC9 RID: 2761
public class IgnoreRotation : MonoBehaviour
{
	// Token: 0x06005587 RID: 21895 RVA: 0x001E77C0 File Offset: 0x001E59C0
	private void LateUpdate()
	{
		if (this.ignoreType == global::IgnoreRotation.RotationType.None)
		{
			return;
		}
		if (this.ignoreType == global::IgnoreRotation.RotationType.X)
		{
			base.transform.localRotation = Quaternion.Euler(0f, this.parent.localRotation.eulerAngles.y, this.parent.localRotation.eulerAngles.z);
			return;
		}
		if (this.ignoreType == global::IgnoreRotation.RotationType.Y)
		{
			base.transform.localRotation = Quaternion.Euler(this.parent.localRotation.eulerAngles.x, 0f, this.parent.localRotation.eulerAngles.z);
			return;
		}
		if (this.ignoreType == global::IgnoreRotation.RotationType.Z)
		{
			base.transform.localRotation = Quaternion.Euler(this.parent.localRotation.eulerAngles.x, this.parent.localRotation.eulerAngles.y, 0f);
		}
	}

	// Token: 0x0400439E RID: 17310
	public global::IgnoreRotation.RotationType ignoreType;

	// Token: 0x0400439F RID: 17311
	public Transform parent;

	// Token: 0x02000ACA RID: 2762
	[Serializable]
	public enum RotationType
	{
		// Token: 0x040043A1 RID: 17313
		None,
		// Token: 0x040043A2 RID: 17314
		X,
		// Token: 0x040043A3 RID: 17315
		Y,
		// Token: 0x040043A4 RID: 17316
		Z
	}
}
