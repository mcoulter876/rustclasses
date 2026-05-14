using System;
using UnityEngine;

// Token: 0x0200085D RID: 2141
public class InstrumentIKController : MonoBehaviour
{
	// Token: 0x040035A0 RID: 13728
	public Vector3 HitRotationVector = Vector3.forward;

	// Token: 0x040035A1 RID: 13729
	public Transform[] LeftHandIkTargets = new Transform[0];

	// Token: 0x040035A2 RID: 13730
	public Transform[] LeftHandIKTargetHitRotations = new Transform[0];

	// Token: 0x040035A3 RID: 13731
	public Transform[] RightHandIkTargets = new Transform[0];

	// Token: 0x040035A4 RID: 13732
	public Transform[] RightHandIKTargetHitRotations = new Transform[0];

	// Token: 0x040035A5 RID: 13733
	public Transform[] RightFootIkTargets = new Transform[0];

	// Token: 0x040035A6 RID: 13734
	public AnimationCurve HandHeightCurve = AnimationCurve.Constant(0f, 1f, 0f);

	// Token: 0x040035A7 RID: 13735
	public float HandHeightMultiplier = 1f;

	// Token: 0x040035A8 RID: 13736
	public float HandMoveLerpSpeed = 50f;

	// Token: 0x040035A9 RID: 13737
	public bool DebugHitRotation;

	// Token: 0x040035AA RID: 13738
	public AnimationCurve HandHitCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	// Token: 0x040035AB RID: 13739
	public float NoteHitTime = 0.5f;

	// Token: 0x040035AC RID: 13740
	[Header("Look IK")]
	public float BodyLookWeight;

	// Token: 0x040035AD RID: 13741
	public float HeadLookWeight;

	// Token: 0x040035AE RID: 13742
	public float LookWeightLimit;

	// Token: 0x040035AF RID: 13743
	public bool HoldHandsAtPlay;
}
