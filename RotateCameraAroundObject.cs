using System;
using UnityEngine;

// Token: 0x02001279 RID: 4729
public class RotateCameraAroundObject : MonoBehaviour
{
	// Token: 0x06006EE1 RID: 28385 RVA: 0x00275A64 File Offset: 0x00273C64
	private void FixedUpdate()
	{
		if (this.m_goObjectToRotateAround != null)
		{
			base.transform.LookAt(this.m_goObjectToRotateAround.transform.position + Vector3.up * 0.75f);
			base.transform.Translate(Vector3.right * this.m_flRotateSpeed * Time.deltaTime);
		}
	}

	// Token: 0x04006847 RID: 26695
	public GameObject m_goObjectToRotateAround;

	// Token: 0x04006848 RID: 26696
	public float m_flRotateSpeed = 10f;
}
