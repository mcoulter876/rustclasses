using System;
using UnityEngine;

// Token: 0x02000B45 RID: 2885
public struct SpawnIndividual
{
	// Token: 0x060056FB RID: 22267 RVA: 0x001EE258 File Offset: 0x001EC458
	public SpawnIndividual(uint prefabID, Vector3 position, Quaternion rotation)
	{
		this.PrefabID = prefabID;
		this.Position = position;
		this.Rotation = rotation;
	}

	// Token: 0x04004522 RID: 17698
	public uint PrefabID;

	// Token: 0x04004523 RID: 17699
	public Vector3 Position;

	// Token: 0x04004524 RID: 17700
	public Quaternion Rotation;
}
