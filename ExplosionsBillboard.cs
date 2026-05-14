using System;
using UnityEngine;

// Token: 0x02001365 RID: 4965
public class ExplosionsBillboard : MonoBehaviour
{
	// Token: 0x06007204 RID: 29188 RVA: 0x002841B0 File Offset: 0x002823B0
	private void Awake()
	{
		if (this.AutoInitCamera)
		{
			this.Camera = Camera.main;
			this.Active = true;
		}
		this.t = base.transform;
		Vector3 localScale = this.t.parent.transform.localScale;
		localScale.z = localScale.x;
		this.t.parent.transform.localScale = localScale;
		this.camT = this.Camera.transform;
		Transform parent = this.t.parent;
		this.myContainer = new GameObject
		{
			name = "Billboard_" + this.t.gameObject.name
		};
		this.contT = this.myContainer.transform;
		this.contT.position = this.t.position;
		this.t.parent = this.myContainer.transform;
		this.contT.parent = parent;
	}

	// Token: 0x06007205 RID: 29189 RVA: 0x002842B0 File Offset: 0x002824B0
	private void Update()
	{
		if (this.Active)
		{
			this.contT.LookAt(this.contT.position + this.camT.rotation * Vector3.back, this.camT.rotation * Vector3.up);
		}
	}

	// Token: 0x04006B6A RID: 27498
	public Camera Camera;

	// Token: 0x04006B6B RID: 27499
	public bool Active = true;

	// Token: 0x04006B6C RID: 27500
	public bool AutoInitCamera = true;

	// Token: 0x04006B6D RID: 27501
	private GameObject myContainer;

	// Token: 0x04006B6E RID: 27502
	private Transform t;

	// Token: 0x04006B6F RID: 27503
	private Transform camT;

	// Token: 0x04006B70 RID: 27504
	private Transform contT;
}
