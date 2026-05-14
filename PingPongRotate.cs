using System;
using UnityEngine;

// Token: 0x020006CC RID: 1740
public class PingPongRotate : MonoBehaviour
{
	// Token: 0x060042C7 RID: 17095 RVA: 0x00191B24 File Offset: 0x0018FD24
	private void Update()
	{
		Quaternion quaternion = Quaternion.identity;
		for (int i = 0; i < 3; i++)
		{
			quaternion *= this.GetRotation(i);
		}
		base.transform.rotation = quaternion;
	}

	// Token: 0x060042C8 RID: 17096 RVA: 0x00191B60 File Offset: 0x0018FD60
	public Quaternion GetRotation(int index)
	{
		Vector3 axis = Vector3.zero;
		if (index == 0)
		{
			axis = Vector3.right;
		}
		else if (index == 1)
		{
			axis = Vector3.up;
		}
		else if (index == 2)
		{
			axis = Vector3.forward;
		}
		return Quaternion.AngleAxis(Mathf.Sin((this.offset[index] + Time.time) * this.rotationSpeed[index]) * this.rotationAmount[index], axis);
	}

	// Token: 0x04002FB5 RID: 12213
	public Vector3 rotationSpeed = Vector3.zero;

	// Token: 0x04002FB6 RID: 12214
	public Vector3 offset = Vector3.zero;

	// Token: 0x04002FB7 RID: 12215
	public Vector3 rotationAmount = Vector3.zero;
}
