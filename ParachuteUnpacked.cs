using System;
using UnityEngine;

// Token: 0x020003FE RID: 1022
public class ParachuteUnpacked : global::DecayEntity
{
	// Token: 0x060036E3 RID: 14051 RVA: 0x0015A980 File Offset: 0x00158B80
	public override void ServerInit()
	{
		base.ServerInit();
		this.targetRigidbody.centerOfMass = this.centreOfMassRoot.localPosition;
	}

	// Token: 0x040022B5 RID: 8885
	public Rigidbody targetRigidbody;

	// Token: 0x040022B6 RID: 8886
	public Transform centreOfMassRoot;
}
