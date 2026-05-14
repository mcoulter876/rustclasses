using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000D7D RID: 3453
public class DungeonBaseLink : MonoBehaviour
{
	// Token: 0x17000787 RID: 1927
	// (get) Token: 0x06006079 RID: 24697 RVA: 0x00223D40 File Offset: 0x00221F40
	internal List<global::DungeonBaseSocket> Sockets
	{
		get
		{
			if (this.sockets == null)
			{
				this.sockets = new List<global::DungeonBaseSocket>();
				base.GetComponentsInChildren<global::DungeonBaseSocket>(true, this.sockets);
			}
			return this.sockets;
		}
	}

	// Token: 0x17000788 RID: 1928
	// (get) Token: 0x0600607A RID: 24698 RVA: 0x00223D68 File Offset: 0x00221F68
	internal List<global::DungeonVolume> Volumes
	{
		get
		{
			if (this.volumes == null)
			{
				this.volumes = new List<global::DungeonVolume>();
				base.GetComponentsInChildren<global::DungeonVolume>(true, this.volumes);
			}
			return this.volumes;
		}
	}

	// Token: 0x0600607B RID: 24699 RVA: 0x00223D90 File Offset: 0x00221F90
	protected void Awake()
	{
		if (global::TerrainMeta.Path)
		{
			global::TerrainMeta.Path.DungeonBaseLinks.Add(this);
		}
	}

	// Token: 0x0600607C RID: 24700 RVA: 0x00223DB0 File Offset: 0x00221FB0
	internal void Initialize()
	{
		if (global::TerrainMeta.Path == null)
		{
			return;
		}
		this.Dungeon = global::TerrainMeta.Path.FindClosest<global::DungeonBaseInfo>(global::TerrainMeta.Path.DungeonBaseEntrances, base.transform.position);
		if (this.Dungeon == null)
		{
			return;
		}
		this.Dungeon.Add(this);
	}

	// Token: 0x04004F7E RID: 20350
	public global::DungeonBaseLinkType Type;

	// Token: 0x04004F7F RID: 20351
	public int Cost = 1;

	// Token: 0x04004F80 RID: 20352
	public int MaxFloor = -1;

	// Token: 0x04004F81 RID: 20353
	public int MaxCountLocal = -1;

	// Token: 0x04004F82 RID: 20354
	public int MaxCountGlobal = -1;

	// Token: 0x04004F83 RID: 20355
	[Tooltip("If set to a positive number, all segments with the same MaxCountIdentifier are counted towards MaxCountLocal and MaxCountGlobal")]
	public int MaxCountIdentifier = -1;

	// Token: 0x04004F84 RID: 20356
	public global::DungeonBaseInfo Dungeon;

	// Token: 0x04004F85 RID: 20357
	public global::RendererLOD[] MapRendererLods = new global::RendererLOD[0];

	// Token: 0x04004F86 RID: 20358
	private List<global::DungeonBaseSocket> sockets;

	// Token: 0x04004F87 RID: 20359
	private List<global::DungeonVolume> volumes;
}
