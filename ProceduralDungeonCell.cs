using System;
using UnityEngine;

// Token: 0x0200042D RID: 1069
public class ProceduralDungeonCell : global::BaseMonoBehaviour
{
	// Token: 0x0600379F RID: 14239 RVA: 0x0015DF80 File Offset: 0x0015C180
	public void Awake()
	{
		this.spawnGroups = base.GetComponentsInChildren<global::SpawnGroup>();
	}

	// Token: 0x0400238B RID: 9099
	public bool north;

	// Token: 0x0400238C RID: 9100
	public bool east;

	// Token: 0x0400238D RID: 9101
	public bool south;

	// Token: 0x0400238E RID: 9102
	public bool west;

	// Token: 0x0400238F RID: 9103
	public bool entrance;

	// Token: 0x04002390 RID: 9104
	public bool hasSpawn;

	// Token: 0x04002391 RID: 9105
	public Transform exitPointHack;

	// Token: 0x04002392 RID: 9106
	public global::SpawnGroup[] spawnGroups;

	// Token: 0x04002393 RID: 9107
	public global::RendererLOD[] mapRendererLods;
}
