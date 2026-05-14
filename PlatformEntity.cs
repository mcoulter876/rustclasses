using System;
using UnityEngine;

// Token: 0x020008E4 RID: 2276
public class PlatformEntity : global::BaseEntity
{
	// Token: 0x06004C5F RID: 19551 RVA: 0x001BCC78 File Offset: 0x001BAE78
	protected void FixedUpdate()
	{
		if (base.isClient)
		{
			return;
		}
		if (this.targetPosition == Vector3.zero || Vector3.Distance(base.transform.position, this.targetPosition) < 0.01f)
		{
			Vector2 vector = UnityEngine.Random.insideUnitCircle * 10f;
			this.targetPosition = base.transform.position + new Vector3(vector.x, 0f, vector.y);
			this.targetPosition.y = global::WaterLevel.GetWaterOrTerrainSurface(this.targetPosition, false, false, null) + 1f;
			this.targetRotation = Quaternion.LookRotation(this.targetPosition - base.transform.position);
		}
		base.transform.SetPositionAndRotation(Vector3.MoveTowards(base.transform.position, this.targetPosition, Time.fixedDeltaTime * 1f), Quaternion.RotateTowards(base.transform.rotation, this.targetRotation, Time.fixedDeltaTime * 10f));
	}

	// Token: 0x06004C60 RID: 19552 RVA: 0x001BCD88 File Offset: 0x001BAF88
	public override float GetNetworkTime()
	{
		return Time.fixedTime;
	}

	// Token: 0x04003942 RID: 14658
	private const float movementSpeed = 1f;

	// Token: 0x04003943 RID: 14659
	private const float rotationSpeed = 10f;

	// Token: 0x04003944 RID: 14660
	private const float radius = 10f;

	// Token: 0x04003945 RID: 14661
	private Vector3 targetPosition = Vector3.zero;

	// Token: 0x04003946 RID: 14662
	private Quaternion targetRotation = Quaternion.identity;
}
