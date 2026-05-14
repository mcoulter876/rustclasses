using System;
using UnityEngine;

// Token: 0x020009E3 RID: 2531
public class LocomotiveExtraVisuals : MonoBehaviour
{
	// Token: 0x04003F65 RID: 16229
	[Header("Gauges")]
	[SerializeField]
	private global::TrainEngine trainEngine;

	// Token: 0x04003F66 RID: 16230
	[SerializeField]
	private Transform needleA;

	// Token: 0x04003F67 RID: 16231
	[SerializeField]
	private Transform needleB;

	// Token: 0x04003F68 RID: 16232
	[SerializeField]
	private Transform needleC;

	// Token: 0x04003F69 RID: 16233
	[SerializeField]
	private float maxAngle = 240f;

	// Token: 0x04003F6A RID: 16234
	[SerializeField]
	private float speedoMoveSpeed = 75f;

	// Token: 0x04003F6B RID: 16235
	[SerializeField]
	private float pressureMoveSpeed = 25f;

	// Token: 0x04003F6C RID: 16236
	[SerializeField]
	private float fanAcceleration = 50f;

	// Token: 0x04003F6D RID: 16237
	[SerializeField]
	private float fanMaxSpeed = 1000f;

	// Token: 0x04003F6E RID: 16238
	[SerializeField]
	private float speedoMax = 80f;

	// Token: 0x04003F6F RID: 16239
	[Header("Fans")]
	[SerializeField]
	private Transform[] engineFans;
}
