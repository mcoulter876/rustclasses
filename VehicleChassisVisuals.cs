using System;
using UnityEngine;

// Token: 0x020009FD RID: 2557
public abstract class VehicleChassisVisuals<T> : MonoBehaviour where T : global::BaseEntity, global::VehicleChassisVisuals<T>.IClientWheelUser
{
	// Token: 0x020009FE RID: 2558
	public interface IClientWheelUser
	{
		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x060051C0 RID: 20928
		Vector3 Velocity { get; }

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x060051C1 RID: 20929
		float DriveWheelVelocity { get; }

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x060051C2 RID: 20930
		float SteerAngle { get; }

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x060051C3 RID: 20931
		float MaxSteerAngle { get; }

		// Token: 0x060051C4 RID: 20932
		float GetThrottleInput();
	}
}
