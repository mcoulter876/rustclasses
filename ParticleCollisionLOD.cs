using System;

// Token: 0x02000AFE RID: 2814
public class ParticleCollisionLOD : global::LODComponentParticleSystem
{
	// Token: 0x04004401 RID: 17409
	[Horizontal(1, 0)]
	public global::ParticleCollisionLOD.State[] States;

	// Token: 0x02000AFF RID: 2815
	public enum QualityLevel
	{
		// Token: 0x04004403 RID: 17411
		Disabled = -1,
		// Token: 0x04004404 RID: 17412
		HighQuality,
		// Token: 0x04004405 RID: 17413
		MediumQuality,
		// Token: 0x04004406 RID: 17414
		LowQuality
	}

	// Token: 0x02000B00 RID: 2816
	[Serializable]
	public class State
	{
		// Token: 0x04004407 RID: 17415
		public float distance;

		// Token: 0x04004408 RID: 17416
		public global::ParticleCollisionLOD.QualityLevel quality = global::ParticleCollisionLOD.QualityLevel.Disabled;
	}
}
