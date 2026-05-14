using System;
using UnityEngine;

// Token: 0x020003D5 RID: 981
public class JiggleBone : global::BaseMonoBehaviour
{
	// Token: 0x06003650 RID: 13904 RVA: 0x0015793C File Offset: 0x00155B3C
	private void Awake()
	{
		Vector3 vector = base.transform.position + base.transform.TransformDirection(new Vector3(this.boneAxis.x * this.targetDistance, this.boneAxis.y * this.targetDistance, this.boneAxis.z * this.targetDistance));
		this.dynamicPos = vector;
	}

	// Token: 0x06003651 RID: 13905 RVA: 0x001579A8 File Offset: 0x00155BA8
	private void LateUpdate()
	{
		base.transform.rotation = default(Quaternion);
		Vector3 dir = base.transform.TransformDirection(new Vector3(this.boneAxis.x * this.targetDistance, this.boneAxis.y * this.targetDistance, this.boneAxis.z * this.targetDistance));
		Vector3 vector = base.transform.TransformDirection(new Vector3(0f, 1f, 0f));
		Vector3 vector2 = base.transform.position + base.transform.TransformDirection(new Vector3(this.boneAxis.x * this.targetDistance, this.boneAxis.y * this.targetDistance, this.boneAxis.z * this.targetDistance));
		this.force.x = (vector2.x - this.dynamicPos.x) * this.bStiffness;
		this.acc.x = this.force.x / this.bMass;
		this.vel.x = this.vel.x + this.acc.x * (1f - this.bDamping);
		this.force.y = (vector2.y - this.dynamicPos.y) * this.bStiffness;
		this.force.y = this.force.y - this.bGravity / 10f;
		this.acc.y = this.force.y / this.bMass;
		this.vel.y = this.vel.y + this.acc.y * (1f - this.bDamping);
		this.force.z = (vector2.z - this.dynamicPos.z) * this.bStiffness;
		this.acc.z = this.force.z / this.bMass;
		this.vel.z = this.vel.z + this.acc.z * (1f - this.bDamping);
		this.dynamicPos += this.vel + this.force;
		base.transform.LookAt(this.dynamicPos, vector);
		if (this.SquashAndStretch)
		{
			float magnitude = (this.dynamicPos - vector2).magnitude;
			float x;
			if (this.boneAxis.x == 0f)
			{
				x = 1f + -magnitude * this.sideStretch;
			}
			else
			{
				x = 1f + magnitude * this.frontStretch;
			}
			float y;
			if (this.boneAxis.y == 0f)
			{
				y = 1f + -magnitude * this.sideStretch;
			}
			else
			{
				y = 1f + magnitude * this.frontStretch;
			}
			float z;
			if (this.boneAxis.z == 0f)
			{
				z = 1f + -magnitude * this.sideStretch;
			}
			else
			{
				z = 1f + magnitude * this.frontStretch;
			}
			base.transform.localScale = new Vector3(x, y, z);
		}
		if (this.debugMode)
		{
			Debug.DrawRay(base.transform.position, dir, Color.blue);
			Debug.DrawRay(base.transform.position, vector, Color.green);
			Debug.DrawRay(vector2, Vector3.up * 0.2f, Color.yellow);
			Debug.DrawRay(this.dynamicPos, Vector3.up * 0.2f, Color.red);
		}
	}

	// Token: 0x040021C7 RID: 8647
	public bool debugMode = true;

	// Token: 0x040021C8 RID: 8648
	private Vector3 targetPos;

	// Token: 0x040021C9 RID: 8649
	private Vector3 dynamicPos;

	// Token: 0x040021CA RID: 8650
	public Vector3 boneAxis = new Vector3(0f, 0f, 1f);

	// Token: 0x040021CB RID: 8651
	public float targetDistance = 2f;

	// Token: 0x040021CC RID: 8652
	public float bStiffness = 0.1f;

	// Token: 0x040021CD RID: 8653
	public float bMass = 0.9f;

	// Token: 0x040021CE RID: 8654
	public float bDamping = 0.75f;

	// Token: 0x040021CF RID: 8655
	public float bGravity = 0.75f;

	// Token: 0x040021D0 RID: 8656
	private Vector3 force;

	// Token: 0x040021D1 RID: 8657
	private Vector3 acc;

	// Token: 0x040021D2 RID: 8658
	private Vector3 vel;

	// Token: 0x040021D3 RID: 8659
	public bool SquashAndStretch = true;

	// Token: 0x040021D4 RID: 8660
	public float sideStretch = 0.15f;

	// Token: 0x040021D5 RID: 8661
	public float frontStretch = 0.2f;

	// Token: 0x040021D6 RID: 8662
	public float disableDistance = 20f;
}
