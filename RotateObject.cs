using System;
using UnityEngine;

// Token: 0x020006CD RID: 1741
public class RotateObject : MonoBehaviour
{
	// Token: 0x060042CA RID: 17098 RVA: 0x00191BF8 File Offset: 0x0018FDF8
	private void Start()
	{
		if (this.randomizeRotation)
		{
			this.rotateSpeed_Y = UnityEngine.Random.Range(-Mathf.Abs(this.rotateSpeed_X), Mathf.Abs(this.rotateSpeed_X));
			this.rotateSpeed_Z = UnityEngine.Random.Range(-Mathf.Abs(this.rotateSpeed_X), Mathf.Abs(this.rotateSpeed_X));
		}
		this.rotateSpeed_X *= 1f + UnityEngine.Random.Range(-this.randomVariationRange.x, this.randomVariationRange.x);
		this.rotateSpeed_Y *= 1f + UnityEngine.Random.Range(-this.randomVariationRange.y, this.randomVariationRange.y);
		this.rotateSpeed_Z *= 1f + UnityEngine.Random.Range(-this.randomVariationRange.z, this.randomVariationRange.z);
	}

	// Token: 0x060042CB RID: 17099 RVA: 0x00191CE0 File Offset: 0x0018FEE0
	protected void Update()
	{
		if (this.localSpace)
		{
			Vector3 a = new Vector3(this.rotateSpeed_X, this.rotateSpeed_Y, this.rotateSpeed_Z);
			base.transform.Rotate(a * Time.deltaTime, Space.Self);
			return;
		}
		if (this.rotateSpeed_X != 0f)
		{
			base.transform.Rotate(Vector3.up, Time.deltaTime * this.rotateSpeed_X);
		}
		if (this.rotateSpeed_Y != 0f)
		{
			base.transform.Rotate(base.transform.forward, Time.deltaTime * this.rotateSpeed_Y);
		}
		if (this.rotateSpeed_Z != 0f)
		{
			base.transform.Rotate(base.transform.right, Time.deltaTime * this.rotateSpeed_Z);
		}
	}

	// Token: 0x04002FB8 RID: 12216
	public float rotateSpeed_X = 1f;

	// Token: 0x04002FB9 RID: 12217
	public float rotateSpeed_Y = 1f;

	// Token: 0x04002FBA RID: 12218
	public float rotateSpeed_Z = 1f;

	// Token: 0x04002FBB RID: 12219
	public bool localSpace;

	// Token: 0x04002FBC RID: 12220
	public bool randomizeRotation;

	// Token: 0x04002FBD RID: 12221
	public Vector3 randomVariationRange = new Vector3(0.5f, 0.5f, 0.5f);
}
