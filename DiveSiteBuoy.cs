using System;
using UnityEngine;

// Token: 0x020003CC RID: 972
public class DiveSiteBuoy : global::BaseEntity
{
	// Token: 0x170003CD RID: 973
	// (get) Token: 0x06003619 RID: 13849 RVA: 0x001566B8 File Offset: 0x001548B8
	private Action updateAction
	{
		get
		{
			return this._updateAction ?? new Action(this.UpdateMovement);
		}
	}

	// Token: 0x0600361A RID: 13850 RVA: 0x001566D0 File Offset: 0x001548D0
	public override void ServerInit()
	{
		base.ServerInit();
		if (!global::BaseNetworkable.HasCloseConnections(base.transform.position, this.InitialSpawnRange))
		{
			this.UpdateMovement();
		}
		base.InvokeRandomized(new Action(this.CheckForNearbyPlayers), 0f, 10f, 5f);
	}

	// Token: 0x0600361B RID: 13851 RVA: 0x00156724 File Offset: 0x00154924
	private void CheckForNearbyPlayers()
	{
		bool flag = global::BaseNetworkable.HasCloseConnections(base.transform.position, this.UpdateCullRange);
		if (flag && !base.IsInvoking(this.updateAction))
		{
			base.InvokeRepeating(this.updateAction, 0f, 0f);
		}
		else if (!flag && base.IsInvoking(this.updateAction))
		{
			base.CancelInvoke(this.updateAction);
		}
		base.ToggleNetworkPositionTick(flag);
	}

	// Token: 0x0600361C RID: 13852 RVA: 0x00156798 File Offset: 0x00154998
	private void UpdateMovement()
	{
		Vector3 position = base.transform.position;
		Quaternion quaternion = base.transform.rotation;
		position.y = global::WaterLevel.GetWaterSurface(position, true, false, null) + Mathf.Sin(Time.time * 3f) * 0.075f;
		quaternion *= Quaternion.Euler(this.RotationRate * Time.deltaTime);
		base.transform.SetPositionAndRotation(position, quaternion);
	}

	// Token: 0x04002199 RID: 8601
	public float UpdateCullRange = 128f;

	// Token: 0x0400219A RID: 8602
	public Vector3 RotationRate;

	// Token: 0x0400219B RID: 8603
	public float InitialSpawnRange = 32f;

	// Token: 0x0400219C RID: 8604
	private Action _updateAction;
}
