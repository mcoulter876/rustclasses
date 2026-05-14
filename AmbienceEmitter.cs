using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200055E RID: 1374
public class AmbienceEmitter : MonoBehaviour, IClientComponent, IComparable<global::AmbienceEmitter>
{
	// Token: 0x1700047A RID: 1146
	// (get) Token: 0x06003E32 RID: 15922 RVA: 0x0017A8A0 File Offset: 0x00178AA0
	// (set) Token: 0x06003E33 RID: 15923 RVA: 0x0017A8A8 File Offset: 0x00178AA8
	public TerrainTopology.Enum currentTopology { get; private set; }

	// Token: 0x1700047B RID: 1147
	// (get) Token: 0x06003E34 RID: 15924 RVA: 0x0017A8B4 File Offset: 0x00178AB4
	// (set) Token: 0x06003E35 RID: 15925 RVA: 0x0017A8BC File Offset: 0x00178ABC
	public TerrainBiome.Enum currentBiome { get; private set; }

	// Token: 0x06003E36 RID: 15926 RVA: 0x0017A8C8 File Offset: 0x00178AC8
	public int CompareTo(global::AmbienceEmitter other)
	{
		return this.cameraDistanceSq.CompareTo(other.cameraDistanceSq);
	}

	// Token: 0x04002906 RID: 10502
	public global::AmbienceDefinitionList baseAmbience;

	// Token: 0x04002907 RID: 10503
	public global::AmbienceDefinitionList stings;

	// Token: 0x04002908 RID: 10504
	public bool isStatic = true;

	// Token: 0x04002909 RID: 10505
	public bool followCamera;

	// Token: 0x0400290A RID: 10506
	public bool isBaseEmitter;

	// Token: 0x0400290B RID: 10507
	public bool active;

	// Token: 0x0400290C RID: 10508
	public float cameraDistanceSq = float.PositiveInfinity;

	// Token: 0x0400290D RID: 10509
	public BoundingSphere boundingSphere;

	// Token: 0x0400290E RID: 10510
	public float crossfadeTime = 2f;

	// Token: 0x04002911 RID: 10513
	public Dictionary<global::AmbienceDefinition, float> nextStingTime = new Dictionary<global::AmbienceDefinition, float>();

	// Token: 0x04002912 RID: 10514
	public float deactivateTime = float.PositiveInfinity;

	// Token: 0x04002913 RID: 10515
	public bool playUnderwater = true;

	// Token: 0x04002914 RID: 10516
	public bool playAbovewater = true;
}
