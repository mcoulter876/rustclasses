using System;
using UnityEngine;

// Token: 0x020012FA RID: 4858
public class FishingRodViewmodel : MonoBehaviour
{
	// Token: 0x0400697D RID: 27005
	public Transform PitchTransform;

	// Token: 0x0400697E RID: 27006
	public Transform YawTransform;

	// Token: 0x0400697F RID: 27007
	public float YawLerpSpeed = 1f;

	// Token: 0x04006980 RID: 27008
	public float PitchLerpSpeed = 1f;

	// Token: 0x04006981 RID: 27009
	public Transform LineRendererStartPos;

	// Token: 0x04006982 RID: 27010
	public ParticleSystem[] StrainParticles;

	// Token: 0x04006983 RID: 27011
	public bool ApplyTransformRotation = true;

	// Token: 0x04006984 RID: 27012
	public GameObject CatchRoot;

	// Token: 0x04006985 RID: 27013
	public Transform CatchLinePoint;

	// Token: 0x04006986 RID: 27014
	public global::FishingRodViewmodel.FishViewmodel[] FishViewmodels;

	// Token: 0x04006987 RID: 27015
	public float ShakeMaxScale = 0.1f;

	// Token: 0x020012FB RID: 4859
	[Serializable]
	public struct FishViewmodel
	{
		// Token: 0x04006988 RID: 27016
		public global::ItemDefinition Item;

		// Token: 0x04006989 RID: 27017
		public GameObject Root;
	}
}
