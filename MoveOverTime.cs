using System;
using UnityEngine;

// Token: 0x02000CE5 RID: 3301
public class MoveOverTime : MonoBehaviour
{
	// Token: 0x06005E1A RID: 24090 RVA: 0x00214AF0 File Offset: 0x00212CF0
	private void Update()
	{
		base.transform.rotation = Quaternion.Euler(base.transform.rotation.eulerAngles + this.rotation * this.speed * Time.deltaTime);
		base.transform.localScale += this.scale * this.speed * Time.deltaTime;
		base.transform.localPosition += this.position * this.speed * Time.deltaTime;
	}

	// Token: 0x04004CEA RID: 19690
	[Range(-10f, 10f)]
	public float speed = 1f;

	// Token: 0x04004CEB RID: 19691
	public Vector3 position;

	// Token: 0x04004CEC RID: 19692
	public Vector3 rotation;

	// Token: 0x04004CED RID: 19693
	public Vector3 scale;
}
