using System;
using System.Collections.Generic;
using Spatial;
using UnityEngine;

// Token: 0x020008B3 RID: 2227
public class SmokeGrenadeManager : SingletonComponent<global::SmokeGrenadeManager>
{
	// Token: 0x06004B60 RID: 19296 RVA: 0x001B83E0 File Offset: 0x001B65E0
	public void Add(global::BaseEntity smoke)
	{
		if (!global::SmokeGrenadeManager.IsSmokeGrenade(smoke))
		{
			return;
		}
		this.smokeGrid.Add(smoke, smoke.transform.position.x, smoke.transform.position.z);
	}

	// Token: 0x06004B61 RID: 19297 RVA: 0x001B8418 File Offset: 0x001B6618
	public void Move(global::BaseEntity smoke)
	{
		using (TimeWarning.New("SmokeGrenadeManager.Move", 0))
		{
			if (global::SmokeGrenadeManager.IsSmokeGrenade(smoke))
			{
				Vector3 position = smoke.transform.position;
				this.smokeGrid.Move(smoke, position.x, position.z);
			}
		}
	}

	// Token: 0x06004B62 RID: 19298 RVA: 0x001B847C File Offset: 0x001B667C
	public void Remove(global::BaseEntity smoke)
	{
		if (!global::SmokeGrenadeManager.IsSmokeGrenade(smoke))
		{
			return;
		}
		this.smokeGrid.Remove(smoke);
	}

	// Token: 0x06004B63 RID: 19299 RVA: 0x001B8494 File Offset: 0x001B6694
	public void GetSmokeAround(Vector3 position, float range, List<global::BaseEntity> results)
	{
		using (TimeWarning.New("SmokeGrenadeManager.GetSmokeAround", 0))
		{
			if (this.smokeGrid != null)
			{
				this.smokeGrid.Query(position.x, position.z, range, results);
			}
		}
	}

	// Token: 0x06004B64 RID: 19300 RVA: 0x001B84EC File Offset: 0x001B66EC
	public static bool IsSmokeGrenade(global::BaseEntity entity)
	{
		return entity is global::SmokeGrenade;
	}

	// Token: 0x04003800 RID: 14336
	private const float worldSize = 8096f;

	// Token: 0x04003801 RID: 14337
	private const int cellSize = 32;

	// Token: 0x04003802 RID: 14338
	private Grid<global::BaseEntity> smokeGrid = new Grid<global::BaseEntity>(32, 8096f);
}
