using System;
using UnityEngine;

// Token: 0x02000899 RID: 2201
public class M2BradleyPhysics : MonoBehaviour
{
	// Token: 0x0400371D RID: 14109
	private global::m2bradleyAnimator m2Animator;

	// Token: 0x0400371E RID: 14110
	public WheelCollider[] Wheels;

	// Token: 0x0400371F RID: 14111
	public WheelCollider[] TurningWheels;

	// Token: 0x04003720 RID: 14112
	public Rigidbody mainRigidbody;

	// Token: 0x04003721 RID: 14113
	public Transform[] waypoints;

	// Token: 0x04003722 RID: 14114
	private Vector3 currentWaypoint;

	// Token: 0x04003723 RID: 14115
	private Vector3 nextWaypoint;
}
