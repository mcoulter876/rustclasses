using System;
using UnityEngine;

// Token: 0x020009B0 RID: 2480
public class MagnetSnap
{
	// Token: 0x0600506B RID: 20587 RVA: 0x001D0300 File Offset: 0x001CE500
	public MagnetSnap(Transform snapLocation)
	{
		this.snapLocation = snapLocation;
		this.prevSnapLocation = snapLocation.position;
	}

	// Token: 0x0600506C RID: 20588 RVA: 0x001D031C File Offset: 0x001CE51C
	public void FixedUpdate(Transform target)
	{
		this.PositionTarget(target);
		if (this.snapLocation.hasChanged)
		{
			this.prevSnapLocation = this.snapLocation.position;
			this.snapLocation.hasChanged = false;
		}
	}

	// Token: 0x0600506D RID: 20589 RVA: 0x001D0350 File Offset: 0x001CE550
	public void PositionTarget(Transform target)
	{
		if (target == null)
		{
			return;
		}
		Transform transform = target.transform;
		Quaternion quaternion = this.snapLocation.rotation;
		if (Vector3.Angle(transform.forward, this.snapLocation.forward) > 90f)
		{
			quaternion *= Quaternion.Euler(0f, 180f, 0f);
		}
		if (transform.position != this.snapLocation.position)
		{
			transform.position += this.snapLocation.position - this.prevSnapLocation;
			transform.position = Vector3.MoveTowards(transform.position, this.snapLocation.position, 1f * Time.fixedDeltaTime);
		}
		if (transform.rotation != quaternion)
		{
			transform.rotation = Quaternion.RotateTowards(transform.rotation, quaternion, 40f * Time.fixedDeltaTime);
		}
	}

	// Token: 0x04003E5D RID: 15965
	private Transform snapLocation;

	// Token: 0x04003E5E RID: 15966
	private Vector3 prevSnapLocation;
}
