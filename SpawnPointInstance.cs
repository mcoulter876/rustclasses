using System;
using Rust;
using UnityEngine;

// Token: 0x02000B5C RID: 2908
public class SpawnPointInstance : MonoBehaviour
{
	// Token: 0x06005784 RID: 22404 RVA: 0x001F01D8 File Offset: 0x001EE3D8
	public void Notify()
	{
		if (!this.parentSpawnPointUser.IsUnityNull<global::ISpawnPointUser>())
		{
			this.parentSpawnPointUser.ObjectSpawned(this);
		}
		if (this.parentSpawnPoint)
		{
			this.parentSpawnPoint.ObjectSpawned(this);
		}
	}

	// Token: 0x06005785 RID: 22405 RVA: 0x001F020C File Offset: 0x001EE40C
	public void Retire()
	{
		if (!this.parentSpawnPointUser.IsUnityNull<global::ISpawnPointUser>())
		{
			this.parentSpawnPointUser.ObjectRetired(this);
		}
		if (this.parentSpawnPoint)
		{
			this.parentSpawnPoint.ObjectRetired(this);
		}
	}

	// Token: 0x06005786 RID: 22406 RVA: 0x001F0240 File Offset: 0x001EE440
	protected void OnDestroy()
	{
		if (Rust.Application.isQuitting)
		{
			return;
		}
		this.Retire();
	}

	// Token: 0x04004593 RID: 17811
	internal global::BaseEntity Entity;

	// Token: 0x04004594 RID: 17812
	public global::ISpawnPointUser parentSpawnPointUser;

	// Token: 0x04004595 RID: 17813
	public global::BaseSpawnPoint parentSpawnPoint;
}
