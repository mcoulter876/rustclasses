using System;
using UnityEngine;

// Token: 0x02000F26 RID: 3878
[Serializable]
public class VolumeCloudsCurlNoiseConfig
{
	// Token: 0x06006655 RID: 26197 RVA: 0x0024D820 File Offset: 0x0024BA20
	public void CopyFrom(global::VolumeCloudsCurlNoiseConfig copy)
	{
		this.Frequency = copy.Frequency;
		this.Strength = copy.Strength;
		this.Octaves = copy.Octaves;
	}

	// Token: 0x04005679 RID: 22137
	public Vector2 Frequency = Vector2.one;

	// Token: 0x0400567A RID: 22138
	public float Strength;

	// Token: 0x0400567B RID: 22139
	public int Octaves = 1;
}
