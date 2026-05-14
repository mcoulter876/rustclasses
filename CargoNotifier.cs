using System;
using UnityEngine;

// Token: 0x02000062 RID: 98
public class CargoNotifier : MonoBehaviour, IServerComponent
{
	// Token: 0x060001DC RID: 476 RVA: 0x0000B688 File Offset: 0x00009888
	private void Start()
	{
		global::CargoShip.RegisterHarbor(this.cargoPath, base.transform.parent.transform);
	}

	// Token: 0x040001EA RID: 490
	[SerializeField]
	private global::BasePath cargoPath;
}
