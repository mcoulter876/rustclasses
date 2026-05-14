using System;
using FIMSpace.FProceduralAnimation;
using UnityEngine;

// Token: 0x02000997 RID: 2455
[DefaultExecutionOrder(-1302)]
public class RidableHorseAnimation : global::EntityComponent<global::RidableHorse>, IClientComponent
{
	// Token: 0x17000602 RID: 1538
	// (get) Token: 0x06004FDC RID: 20444 RVA: 0x001CEA70 File Offset: 0x001CCC70
	private float HeadBlend
	{
		get
		{
			return this.headBlend * this.headSecondaryBlend;
		}
	}

	// Token: 0x17000603 RID: 1539
	// (get) Token: 0x06004FDD RID: 20445 RVA: 0x001CEA80 File Offset: 0x001CCC80
	private float SpineBlend
	{
		get
		{
			return this.spineBlend * this.spineSecondaryBlend;
		}
	}

	// Token: 0x04003DAF RID: 15791
	[SerializeField]
	private global::RidableHorse horse;

	// Token: 0x04003DB0 RID: 15792
	[SerializeField]
	private Animator animator;

	// Token: 0x04003DB1 RID: 15793
	[SerializeField]
	public FIMSpace.FProceduralAnimation.LegsAnimator legsAnimator;

	// Token: 0x04003DB2 RID: 15794
	[Space]
	[SerializeField]
	private Transform backHipTransform;

	// Token: 0x04003DB3 RID: 15795
	[SerializeField]
	private Vector3 skiddingHipPosition;

	// Token: 0x04003DB4 RID: 15796
	[SerializeField]
	private Vector3 skiddingHipRotation;

	// Token: 0x04003DB5 RID: 15797
	[SerializeField]
	[Range(0f, 1f)]
	[Header("Head")]
	private float headBlend = 1f;

	// Token: 0x04003DB6 RID: 15798
	[ReadOnly]
	public float headSecondaryBlend = 1f;

	// Token: 0x04003DB7 RID: 15799
	public Transform[] neckBones;

	// Token: 0x04003DB8 RID: 15800
	public AnimationCurve rotationResponsivenessCurve;

	// Token: 0x04003DB9 RID: 15801
	public float yawInertiaFactor = 15f;

	// Token: 0x04003DBA RID: 15802
	public float maxYawAngle = 10f;

	// Token: 0x04003DBB RID: 15803
	public Vector2 minMaxStiffness;

	// Token: 0x04003DBC RID: 15804
	public Vector2 minMaxDamping;

	// Token: 0x04003DBD RID: 15805
	public float headTurnSpeed = 3.5f;

	// Token: 0x04003DBE RID: 15806
	public Vector3 headLookOffset = Vector3.zero;

	// Token: 0x04003DBF RID: 15807
	[Header("Spine")]
	[Range(0f, 1f)]
	[SerializeField]
	private float spineBlend = 0.5f;

	// Token: 0x04003DC0 RID: 15808
	[ReadOnly]
	public float spineSecondaryBlend = 1f;

	// Token: 0x04003DC1 RID: 15809
	public Transform[] spineBones;

	// Token: 0x04003DC2 RID: 15810
	public float spineTurnSpeed = 3.5f;

	// Token: 0x04003DC3 RID: 15811
	public float spineYawInertiaFactor = 150f;

	// Token: 0x04003DC4 RID: 15812
	[SerializeField]
	[ReadOnly]
	private Quaternion[] targetNeckRotations;

	// Token: 0x04003DC5 RID: 15813
	[SerializeField]
	[ReadOnly]
	private Quaternion[] targetSpineRotations;

	// Token: 0x04003DC6 RID: 15814
	[SerializeField]
	[ReadOnly]
	private Vector3[] localSpinePositions;

	// Token: 0x04003DC7 RID: 15815
	[ReadOnly]
	[SerializeField]
	private Vector3 originalHipPosition;

	// Token: 0x04003DC8 RID: 15816
	[ReadOnly]
	[SerializeField]
	private Quaternion originalHipRotation;

	// Token: 0x04003DC9 RID: 15817
	public Vector3 spineOffset;
}
