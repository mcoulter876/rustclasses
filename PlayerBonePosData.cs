using System;
using Facepunch;
using UnityEngine;

// Token: 0x02000FCF RID: 4047
[CreateAssetMenu(menuName = "Rust/Player/Player Bone Pos Data", fileName = "Player Bone Pos Data")]
public class PlayerBonePosData : ScriptableObject
{
	// Token: 0x060069AE RID: 27054 RVA: 0x00267AA8 File Offset: 0x00265CA8
	public global::PlayerBonePosData.BonePosData GetBonePositionData(global::BasePlayer.PlayerFlags flagsOnDeath, ModelState modelState)
	{
		if (flagsOnDeath.HasFlag(global::BasePlayer.PlayerFlags.Sleeping))
		{
			return this.sleeping;
		}
		if (flagsOnDeath.HasFlag(global::BasePlayer.PlayerFlags.Incapacitated))
		{
			return this.incapacitated;
		}
		if (flagsOnDeath.HasFlag(global::BasePlayer.PlayerFlags.Wounded))
		{
			return this.crawling;
		}
		if (modelState.onLadder)
		{
			return this.onladder;
		}
		if (modelState.ducked)
		{
			return this.ducking;
		}
		if (modelState.waterLevel >= 0.75f)
		{
			return this.swimming;
		}
		if (!modelState.mounted)
		{
			return this.standing;
		}
		if (modelState.poseType < this.mountedPoses.Length)
		{
			return this.mountedPoses[modelState.poseType];
		}
		if (modelState.poseType == 128)
		{
			return this.standing;
		}
		Debug.LogWarning(string.Format("PlayerCorpse GetBonePositionData: No saved bone position data for mount pose {0}. Falling back to SitGeneric. Please update the 'Server Side Ragdoll Bone Pos Data' file with the new mount pose.", modelState.poseType));
		return this.mountedPoses[7];
	}

	// Token: 0x040059BF RID: 22975
	public SkeletonDefinition skeletonDef;

	// Token: 0x040059C0 RID: 22976
	public global::GameObjectRef playerModel;

	// Token: 0x040059C1 RID: 22977
	[ReadOnly]
	public string[] boneNames;

	// Token: 0x040059C2 RID: 22978
	public global::PlayerBonePosData.BonePosData crawling;

	// Token: 0x040059C3 RID: 22979
	public global::PlayerBonePosData.BonePosData ducking;

	// Token: 0x040059C4 RID: 22980
	public global::PlayerBonePosData.BonePosData incapacitated;

	// Token: 0x040059C5 RID: 22981
	public global::PlayerBonePosData.BonePosData onladder;

	// Token: 0x040059C6 RID: 22982
	public global::PlayerBonePosData.BonePosData sleeping;

	// Token: 0x040059C7 RID: 22983
	public global::PlayerBonePosData.BonePosData standing;

	// Token: 0x040059C8 RID: 22984
	public global::PlayerBonePosData.BonePosData swimming;

	// Token: 0x040059C9 RID: 22985
	public global::PlayerBonePosData.BonePosData[] mountedPoses;

	// Token: 0x02000FD0 RID: 4048
	[Serializable]
	public class BonePosData
	{
		// Token: 0x040059CA RID: 22986
		public AnimationClip sourceAnim;

		// Token: 0x040059CB RID: 22987
		public float animStartTime;

		// Token: 0x040059CC RID: 22988
		public Vector3 rootRotationOffset;

		// Token: 0x040059CD RID: 22989
		[ReadOnly]
		public Vector3[] bonePositions;

		// Token: 0x040059CE RID: 22990
		[ReadOnly]
		public Quaternion[] boneRotations;
	}
}
