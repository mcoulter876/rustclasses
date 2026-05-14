using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020007DD RID: 2013
public class PlayerBoatSounds : FacepunchBehaviour, IClientComponent
{
	// Token: 0x040033FA RID: 13306
	public global::PlayerBoat boat;

	// Token: 0x040033FB RID: 13307
	[Header("Ambience")]
	public List<global::PlayerBoatSounds.AmbientSting> ambientStings;

	// Token: 0x040033FC RID: 13308
	public float ambientStingCooldown = 2f;

	// Token: 0x040033FD RID: 13309
	public float ambientStingAngleDeltaThreshold = 0.01f;

	// Token: 0x040033FE RID: 13310
	public List<global::SoundDefinition> availableAmbientStings = new List<global::SoundDefinition>();

	// Token: 0x040033FF RID: 13311
	public List<global::SoundDefinition> availablePhysicsLurches = new List<global::SoundDefinition>();

	// Token: 0x04003400 RID: 13312
	public List<global::SoundDefinition> availableSteeringCreaks = new List<global::SoundDefinition>();

	// Token: 0x04003401 RID: 13313
	public List<global::BoatBuildingBlock> hullBlocks = new List<global::BoatBuildingBlock>();

	// Token: 0x04003402 RID: 13314
	[Header("Damage")]
	public global::SoundDefinition damagedStingSoundDef;

	// Token: 0x04003403 RID: 13315
	public float damagedStingIntervalMin = 2f;

	// Token: 0x04003404 RID: 13316
	public float damagedStingIntervalMax = 10f;

	// Token: 0x04003405 RID: 13317
	public float damagedStingIntervalVariance = 0.5f;

	// Token: 0x04003406 RID: 13318
	public float damagedStingThreshold = 0.2f;

	// Token: 0x04003407 RID: 13319
	public global::SoundDefinition sinkSoundDef;

	// Token: 0x04003408 RID: 13320
	[Header("Steering")]
	public float minSteeringCreakDelay;

	// Token: 0x04003409 RID: 13321
	public float maxSteeringCreakDelay = 1f;

	// Token: 0x0400340A RID: 13322
	public float steeringCreakCooldown = 2f;

	// Token: 0x0400340B RID: 13323
	public int steeringCreakCount = 3;

	// Token: 0x0400340C RID: 13324
	[Header("Water")]
	public global::SoundDefinition sideWaterIdleSoundDef;

	// Token: 0x0400340D RID: 13325
	public global::SoundDefinition sideWaterMovingSoundDef;

	// Token: 0x0400340E RID: 13326
	public global::SoundDefinition sideWaterMovingFastSoundDef;

	// Token: 0x0400340F RID: 13327
	public AnimationCurve waterMovementGainCurve;

	// Token: 0x04003410 RID: 13328
	public AnimationCurve waterEdgeDistanceGainCurve;

	// Token: 0x04003411 RID: 13329
	public float waterMovementGainChangeRate = 1f;

	// Token: 0x04003412 RID: 13330
	[Header("Physics")]
	public float physicsLurchHardnessThreshold = 0.25f;

	// Token: 0x020007DE RID: 2014
	[Serializable]
	public class AmbientSting
	{
		// Token: 0x04003413 RID: 13331
		public global::SoundDefinition soundDefinition;

		// Token: 0x04003414 RID: 13332
		public global::SoundDefinition lurchSoundDefinition;

		// Token: 0x04003415 RID: 13333
		public global::SoundDefinition steeringCreakDefinition;

		// Token: 0x04003416 RID: 13334
		public int minPieces;

		// Token: 0x04003417 RID: 13335
		public int maxPieces;
	}

	// Token: 0x020007DF RID: 2015
	private class SideWaterSound
	{
		// Token: 0x04003418 RID: 13336
		public Line line;

		// Token: 0x04003419 RID: 13337
		public global::Sound sound;

		// Token: 0x0400341A RID: 13338
		public global::SoundModulation.Modulator gainMod;
	}
}
