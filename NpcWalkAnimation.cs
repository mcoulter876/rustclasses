using System;
using UnityEngine;

// Token: 0x02000612 RID: 1554
public class NpcWalkAnimation : MonoBehaviour, IClientComponent
{
	// Token: 0x04002CB7 RID: 11447
	public Vector3 HipFudge = new Vector3(-90f, 0f, 90f);

	// Token: 0x04002CB8 RID: 11448
	public global::BaseNpc Npc;

	// Token: 0x04002CB9 RID: 11449
	public Animator Animator;

	// Token: 0x04002CBA RID: 11450
	public Transform HipBone;

	// Token: 0x04002CBB RID: 11451
	public Transform LookBone;

	// Token: 0x04002CBC RID: 11452
	public bool UpdateWalkSpeed = true;

	// Token: 0x04002CBD RID: 11453
	public bool UpdateFacingDirection = true;

	// Token: 0x04002CBE RID: 11454
	public bool UpdateGroundNormal = true;

	// Token: 0x04002CBF RID: 11455
	public Transform alignmentRoot;

	// Token: 0x04002CC0 RID: 11456
	public bool LaggyAss = true;

	// Token: 0x04002CC1 RID: 11457
	public bool LookAtTarget;

	// Token: 0x04002CC2 RID: 11458
	public float MaxLaggyAssRotation = 70f;

	// Token: 0x04002CC3 RID: 11459
	public float MaxWalkAnimSpeed = 25f;

	// Token: 0x04002CC4 RID: 11460
	public bool UseDirectionBlending;

	// Token: 0x04002CC5 RID: 11461
	public bool useTurnPosing;

	// Token: 0x04002CC6 RID: 11462
	public float turnPoseScale = 0.5f;

	// Token: 0x04002CC7 RID: 11463
	public float laggyAssLerpScale = 15f;

	// Token: 0x04002CC8 RID: 11464
	public bool skeletonChainInverted;
}
