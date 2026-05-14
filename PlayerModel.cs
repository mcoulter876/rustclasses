using System;
using FIMSpace.FProceduralAnimation;
using UnityEngine;

// Token: 0x020008ED RID: 2285
public class PlayerModel : ListComponent<global::PlayerModel>
{
	// Token: 0x06004C95 RID: 19605 RVA: 0x001BDC40 File Offset: 0x001BBE40
	private static Vector3 GetFlat(Vector3 dir)
	{
		dir.y = 0f;
		return dir.normalized;
	}

	// Token: 0x06004C96 RID: 19606 RVA: 0x001BDC58 File Offset: 0x001BBE58
	public static void RebuildAll()
	{
	}

	// Token: 0x170005C5 RID: 1477
	// (get) Token: 0x06004C97 RID: 19607 RVA: 0x001BDC5C File Offset: 0x001BBE5C
	// (set) Token: 0x06004C98 RID: 19608 RVA: 0x001BDC64 File Offset: 0x001BBE64
	public ulong overrideSkinSeed { get; private set; }

	// Token: 0x170005C6 RID: 1478
	// (get) Token: 0x06004C99 RID: 19609 RVA: 0x001BDC70 File Offset: 0x001BBE70
	public bool IsFemale
	{
		get
		{
			return this.skinType == 1;
		}
	}

	// Token: 0x170005C7 RID: 1479
	// (get) Token: 0x06004C9A RID: 19610 RVA: 0x001BDC7C File Offset: 0x001BBE7C
	public global::SkinSetCollection SkinSet
	{
		get
		{
			if (this.IsMannequin)
			{
				return this.MannequinSkin;
			}
			if (!this.IsFemale)
			{
				return this.MaleSkin;
			}
			return this.FemaleSkin;
		}
	}

	// Token: 0x170005C8 RID: 1480
	// (get) Token: 0x06004C9B RID: 19611 RVA: 0x001BDCA4 File Offset: 0x001BBEA4
	// (set) Token: 0x06004C9C RID: 19612 RVA: 0x001BDCAC File Offset: 0x001BBEAC
	public Quaternion AimAngles { get; set; }

	// Token: 0x170005C9 RID: 1481
	// (get) Token: 0x06004C9D RID: 19613 RVA: 0x001BDCB8 File Offset: 0x001BBEB8
	// (set) Token: 0x06004C9E RID: 19614 RVA: 0x001BDCC0 File Offset: 0x001BBEC0
	public Quaternion LookAngles { get; set; }

	// Token: 0x170005CA RID: 1482
	// (get) Token: 0x06004C9F RID: 19615 RVA: 0x001BDCCC File Offset: 0x001BBECC
	// (set) Token: 0x06004CA0 RID: 19616 RVA: 0x001BDCD4 File Offset: 0x001BBED4
	public bool IsMannequin { get; set; }

	// Token: 0x06004CA1 RID: 19617 RVA: 0x001BDCE0 File Offset: 0x001BBEE0
	public bool TryGetPlayer(out global::BasePlayer player)
	{
		player = (base.gameObject.ToBaseEntity(false) as global::BasePlayer);
		return player != null;
	}

	// Token: 0x04003963 RID: 14691
	protected static int speed = Animator.StringToHash("speed");

	// Token: 0x04003964 RID: 14692
	protected static int acceleration = Animator.StringToHash("acceleration");

	// Token: 0x04003965 RID: 14693
	protected static int rotationYaw = Animator.StringToHash("rotationYaw");

	// Token: 0x04003966 RID: 14694
	protected static int forward = Animator.StringToHash("forward");

	// Token: 0x04003967 RID: 14695
	protected static int right = Animator.StringToHash("right");

	// Token: 0x04003968 RID: 14696
	protected static int up = Animator.StringToHash("up");

	// Token: 0x04003969 RID: 14697
	protected static int ducked = Animator.StringToHash("ducked");

	// Token: 0x0400396A RID: 14698
	protected static int grounded = Animator.StringToHash("grounded");

	// Token: 0x0400396B RID: 14699
	protected static int crawling = Animator.StringToHash("crawling");

	// Token: 0x0400396C RID: 14700
	protected static int waterlevel = Animator.StringToHash("waterlevel");

	// Token: 0x0400396D RID: 14701
	protected static int attack = Animator.StringToHash("attack");

	// Token: 0x0400396E RID: 14702
	protected static int attack_alt = Animator.StringToHash("attack_alt");

	// Token: 0x0400396F RID: 14703
	protected static int deploy = Animator.StringToHash("deploy");

	// Token: 0x04003970 RID: 14704
	protected static int turnOn = Animator.StringToHash("turnOn");

	// Token: 0x04003971 RID: 14705
	protected static int turnOff = Animator.StringToHash("turnOff");

	// Token: 0x04003972 RID: 14706
	protected static int reload = Animator.StringToHash("reload");

	// Token: 0x04003973 RID: 14707
	protected static int throwWeapon = Animator.StringToHash("throw");

	// Token: 0x04003974 RID: 14708
	protected static int holster = Animator.StringToHash("holster");

	// Token: 0x04003975 RID: 14709
	protected static int aiming = Animator.StringToHash("aiming");

	// Token: 0x04003976 RID: 14710
	protected static int onLadder = Animator.StringToHash("onLadder");

	// Token: 0x04003977 RID: 14711
	protected static int posing = Animator.StringToHash("posing");

	// Token: 0x04003978 RID: 14712
	protected static int poseType = Animator.StringToHash("poseType");

	// Token: 0x04003979 RID: 14713
	protected static int relaxGunPose = Animator.StringToHash("relaxGunPose");

	// Token: 0x0400397A RID: 14714
	protected static int vehicle_aim_yaw = Animator.StringToHash("vehicleAimYaw");

	// Token: 0x0400397B RID: 14715
	protected static int vehicle_aim_speed = Animator.StringToHash("vehicleAimYawSpeed");

	// Token: 0x0400397C RID: 14716
	protected static int usePoseTransition = Animator.StringToHash("usePoseTransition");

	// Token: 0x0400397D RID: 14717
	protected static int onPhone = Animator.StringToHash("onPhone");

	// Token: 0x0400397E RID: 14718
	protected static int leftFootIK = Animator.StringToHash("leftFootIK");

	// Token: 0x0400397F RID: 14719
	protected static int rightFootIK = Animator.StringToHash("rightFootIK");

	// Token: 0x04003980 RID: 14720
	protected static int vehicleSteering = Animator.StringToHash("vehicleSteering");

	// Token: 0x04003981 RID: 14721
	protected static int playerBoatSteering = Animator.StringToHash("playerBoatSteering");

	// Token: 0x04003982 RID: 14722
	protected static int sitReaction = Animator.StringToHash("sitReaction");

	// Token: 0x04003983 RID: 14723
	protected static int forwardReaction = Animator.StringToHash("forwardReaction");

	// Token: 0x04003984 RID: 14724
	protected static int rightReaction = Animator.StringToHash("rightReaction");

	// Token: 0x04003985 RID: 14725
	protected static int ladderType = Animator.StringToHash("ladderType");

	// Token: 0x04003986 RID: 14726
	protected static int hasParachute = Animator.StringToHash("hasParachute");

	// Token: 0x04003987 RID: 14727
	protected static int nonGroundedTime = Animator.StringToHash("nonGroundedTime");

	// Token: 0x04003988 RID: 14728
	protected static int deployParachuteTrigger = Animator.StringToHash("deployParachute");

	// Token: 0x04003989 RID: 14729
	protected static int catching = Animator.StringToHash("waitingToCatch");

	// Token: 0x0400398A RID: 14730
	protected static int shieldBlockingParam = Animator.StringToHash("shieldBlocking");

	// Token: 0x0400398B RID: 14731
	protected static int shieldDeploy = Animator.StringToHash("ShieldDeploy");

	// Token: 0x0400398C RID: 14732
	protected static int shieldMeleeAttackParam = Animator.StringToHash("shieldMeleeAttack");

	// Token: 0x0400398D RID: 14733
	public BoxCollider collision;

	// Token: 0x0400398E RID: 14734
	public GameObject censorshipCube;

	// Token: 0x0400398F RID: 14735
	public GameObject censorshipCubeBreasts;

	// Token: 0x04003990 RID: 14736
	public GameObject jawBone;

	// Token: 0x04003991 RID: 14737
	public GameObject neckBone;

	// Token: 0x04003992 RID: 14738
	public GameObject headBone;

	// Token: 0x04003993 RID: 14739
	public global::EyeController eyeController;

	// Token: 0x04003994 RID: 14740
	public global::EyeBlink blinkController;

	// Token: 0x04003995 RID: 14741
	public Transform[] SpineBones;

	// Token: 0x04003996 RID: 14742
	public Transform leftFootBone;

	// Token: 0x04003997 RID: 14743
	public Transform rightFootBone;

	// Token: 0x04003998 RID: 14744
	public Transform leftHandPropBone;

	// Token: 0x04003999 RID: 14745
	public Transform rightHandPropBone;

	// Token: 0x0400399A RID: 14746
	public Vector3 rightHandTarget;

	// Token: 0x0400399B RID: 14747
	public bool isPreview;

	// Token: 0x0400399C RID: 14748
	[Header("IK")]
	public Vector3 leftHandTargetPosition;

	// Token: 0x0400399D RID: 14749
	public Quaternion leftHandTargetRotation;

	// Token: 0x0400399E RID: 14750
	public Vector3 rightHandTargetPosition;

	// Token: 0x0400399F RID: 14751
	public Quaternion rightHandTargetRotation;

	// Token: 0x040039A0 RID: 14752
	public float steeringTargetDegrees;

	// Token: 0x040039A1 RID: 14753
	public float playerBoatSteeringTargetDegrees;

	// Token: 0x040039A2 RID: 14754
	public Vector3 rightFootTargetPosition;

	// Token: 0x040039A3 RID: 14755
	public Quaternion rightFootTargetRotation;

	// Token: 0x040039A4 RID: 14756
	public Vector3 leftFootTargetPosition;

	// Token: 0x040039A5 RID: 14757
	public Quaternion leftFootTargetRotation;

	// Token: 0x040039A6 RID: 14758
	public FIMSpace.FProceduralAnimation.LegsAnimator legsAnimator;

	// Token: 0x040039A7 RID: 14759
	public AvatarMask upperBodyMask;

	// Token: 0x040039A8 RID: 14760
	public AvatarMask fullMask;

	// Token: 0x040039A9 RID: 14761
	public RuntimeAnimatorController CinematicAnimationController;

	// Token: 0x040039AA RID: 14762
	public Avatar DefaultAvatar;

	// Token: 0x040039AB RID: 14763
	public Avatar CinematicAvatar;

	// Token: 0x040039AC RID: 14764
	public RuntimeAnimatorController DefaultHoldType;

	// Token: 0x040039AD RID: 14765
	public RuntimeAnimatorController SleepGesture;

	// Token: 0x040039AE RID: 14766
	public RuntimeAnimatorController CrawlToIncapacitatedGesture;

	// Token: 0x040039AF RID: 14767
	public RuntimeAnimatorController CrawlToIncapacitatedGestureHandcuff;

	// Token: 0x040039B0 RID: 14768
	public RuntimeAnimatorController StandToIncapacitatedGesture;

	// Token: 0x040039B1 RID: 14769
	[NonSerialized]
	public RuntimeAnimatorController CurrentGesture;

	// Token: 0x040039B2 RID: 14770
	[Header("Skin")]
	public global::SkinSetCollection MaleSkin;

	// Token: 0x040039B3 RID: 14771
	public global::SkinSetCollection FemaleSkin;

	// Token: 0x040039B4 RID: 14772
	public global::SkinSetCollection MannequinSkin;

	// Token: 0x040039B5 RID: 14773
	public global::SubsurfaceProfile subsurfaceProfile;

	// Token: 0x040039B6 RID: 14774
	[Header("Parameters")]
	[Range(0f, 1f)]
	public float voiceVolume;

	// Token: 0x040039B7 RID: 14775
	[Range(0f, 1f)]
	public float skinColor = 1f;

	// Token: 0x040039B8 RID: 14776
	[Range(0f, 1f)]
	public float skinNumber = 1f;

	// Token: 0x040039B9 RID: 14777
	[Range(0f, 1f)]
	public float meshNumber;

	// Token: 0x040039BA RID: 14778
	[Range(0f, 1f)]
	public float hairNumber;

	// Token: 0x040039BB RID: 14779
	[Range(0f, 1f)]
	public int skinType;

	// Token: 0x040039BC RID: 14780
	public global::MovementSounds movementSounds;

	// Token: 0x040039BD RID: 14781
	public bool showSash;

	// Token: 0x040039BE RID: 14782
	public int tempPoseType;

	// Token: 0x040039BF RID: 14783
	public uint underwearSkin;

	// Token: 0x040039C0 RID: 14784
	[NonSerialized]
	public int paintballColor;

	// Token: 0x040039C5 RID: 14789
	public Transform[] Shoulders;

	// Token: 0x040039C6 RID: 14790
	public Transform[] AdditionalSpineBones;

	// Token: 0x020008EE RID: 2286
	public enum MountPoses
	{
		// Token: 0x040039C8 RID: 14792
		Chair,
		// Token: 0x040039C9 RID: 14793
		Driving,
		// Token: 0x040039CA RID: 14794
		Horseback,
		// Token: 0x040039CB RID: 14795
		HeliUnarmed,
		// Token: 0x040039CC RID: 14796
		HeliArmed,
		// Token: 0x040039CD RID: 14797
		HandMotorBoat,
		// Token: 0x040039CE RID: 14798
		MotorBoatPassenger,
		// Token: 0x040039CF RID: 14799
		SitGeneric,
		// Token: 0x040039D0 RID: 14800
		SitRaft,
		// Token: 0x040039D1 RID: 14801
		StandDrive,
		// Token: 0x040039D2 RID: 14802
		SitShootingGeneric,
		// Token: 0x040039D3 RID: 14803
		SitMinicopter_Pilot,
		// Token: 0x040039D4 RID: 14804
		SitMinicopter_Passenger,
		// Token: 0x040039D5 RID: 14805
		ArcadeLeft,
		// Token: 0x040039D6 RID: 14806
		ArcadeRight,
		// Token: 0x040039D7 RID: 14807
		SitSummer_Ring,
		// Token: 0x040039D8 RID: 14808
		SitSummer_BoogieBoard,
		// Token: 0x040039D9 RID: 14809
		SitCarPassenger,
		// Token: 0x040039DA RID: 14810
		SitSummer_Chair,
		// Token: 0x040039DB RID: 14811
		SitRaft_NoPaddle,
		// Token: 0x040039DC RID: 14812
		Sit_SecretLab,
		// Token: 0x040039DD RID: 14813
		Sit_Workcart,
		// Token: 0x040039DE RID: 14814
		Sit_Cardgame,
		// Token: 0x040039DF RID: 14815
		Sit_Crane,
		// Token: 0x040039E0 RID: 14816
		Sit_Snowmobile_Shooting,
		// Token: 0x040039E1 RID: 14817
		Sit_RetroSnowmobile_Shooting,
		// Token: 0x040039E2 RID: 14818
		Driving_Snowmobile,
		// Token: 0x040039E3 RID: 14819
		ZiplineHold,
		// Token: 0x040039E4 RID: 14820
		Sit_Locomotive,
		// Token: 0x040039E5 RID: 14821
		Sit_Throne,
		// Token: 0x040039E6 RID: 14822
		Parachute,
		// Token: 0x040039E7 RID: 14823
		Sit_DPV,
		// Token: 0x040039E8 RID: 14824
		Standing_Ballista,
		// Token: 0x040039E9 RID: 14825
		Sit_BatteringRam,
		// Token: 0x040039EA RID: 14826
		VineSwinging,
		// Token: 0x040039EB RID: 14827
		Sit_Ejectorseat,
		// Token: 0x040039EC RID: 14828
		Sit_Beanbag,
		// Token: 0x040039ED RID: 14829
		Steering_Boat,
		// Token: 0x040039EE RID: 14830
		Standing = 128
	}
}
