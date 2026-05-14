using System;
using UnityEngine;

// Token: 0x02000964 RID: 2404
public class TugboatSounds : MonoBehaviour, IClientComponent
{
	// Token: 0x04003C11 RID: 15377
	[SerializeField]
	private global::Tugboat tugboat;

	// Token: 0x04003C12 RID: 15378
	[SerializeField]
	private float roughHalfWidth = 5f;

	// Token: 0x04003C13 RID: 15379
	[SerializeField]
	private float roughHalfLength = 10f;

	// Token: 0x04003C14 RID: 15380
	private float soundCullDistanceSq;

	// Token: 0x04003C15 RID: 15381
	[Header("Engine")]
	[SerializeField]
	private global::SoundDefinition engineLoopDef;

	// Token: 0x04003C16 RID: 15382
	private global::Sound engineLoop;

	// Token: 0x04003C17 RID: 15383
	private global::SoundModulation.Modulator engineGainMod;

	// Token: 0x04003C18 RID: 15384
	private global::SoundModulation.Modulator enginePitchMod;

	// Token: 0x04003C19 RID: 15385
	[SerializeField]
	private global::SoundDefinition engineStartDef;

	// Token: 0x04003C1A RID: 15386
	[SerializeField]
	private global::SoundDefinition engineStartBridgeDef;

	// Token: 0x04003C1B RID: 15387
	[SerializeField]
	private global::SoundDefinition engineStopDef;

	// Token: 0x04003C1C RID: 15388
	[SerializeField]
	private global::SoundDefinition engineStopBridgeDef;

	// Token: 0x04003C1D RID: 15389
	[SerializeField]
	private float engineGainChangeRate = 1f;

	// Token: 0x04003C1E RID: 15390
	[SerializeField]
	private float enginePitchChangeRate = 0.5f;

	// Token: 0x04003C1F RID: 15391
	[SerializeField]
	private Transform engineTransform;

	// Token: 0x04003C20 RID: 15392
	[SerializeField]
	private Transform bridgeControlsTransform;

	// Token: 0x04003C21 RID: 15393
	[Header("Water")]
	[SerializeField]
	private global::SoundDefinition waterIdleDef;

	// Token: 0x04003C22 RID: 15394
	[SerializeField]
	private global::SoundDefinition waterSideMovementSlowDef;

	// Token: 0x04003C23 RID: 15395
	[SerializeField]
	private global::SoundDefinition waterSideMovementFastDef;

	// Token: 0x04003C24 RID: 15396
	[SerializeField]
	private global::SoundDefinition waterSternMovementDef;

	// Token: 0x04003C25 RID: 15397
	[SerializeField]
	private global::SoundDefinition waterInteriorIdleDef;

	// Token: 0x04003C26 RID: 15398
	[SerializeField]
	private global::SoundDefinition waterInteriorDef;

	// Token: 0x04003C27 RID: 15399
	[SerializeField]
	private AnimationCurve waterMovementGainCurve;

	// Token: 0x04003C28 RID: 15400
	[SerializeField]
	private float waterMovementGainChangeRate = 0.5f;

	// Token: 0x04003C29 RID: 15401
	[SerializeField]
	private AnimationCurve waterDistanceGainCurve;

	// Token: 0x04003C2A RID: 15402
	private global::Sound leftWaterSound;

	// Token: 0x04003C2B RID: 15403
	private global::SoundModulation.Modulator leftWaterGainMod;

	// Token: 0x04003C2C RID: 15404
	private global::Sound rightWaterSound;

	// Token: 0x04003C2D RID: 15405
	private global::SoundModulation.Modulator rightWaterGainMod;

	// Token: 0x04003C2E RID: 15406
	private global::Sound sternWaterSound;

	// Token: 0x04003C2F RID: 15407
	private global::SoundModulation.Modulator sternWaterGainMod;

	// Token: 0x04003C30 RID: 15408
	[SerializeField]
	private Transform wakeTransform;

	// Token: 0x04003C31 RID: 15409
	[SerializeField]
	private Vector3 sideSoundLineStern;

	// Token: 0x04003C32 RID: 15410
	[SerializeField]
	private Vector3 sideSoundLineBow;

	// Token: 0x04003C33 RID: 15411
	[SerializeField]
	[Header("Ambient")]
	private global::SoundDefinition ambientActiveLoopDef;

	// Token: 0x04003C34 RID: 15412
	private global::Sound ambientActiveSound;

	// Token: 0x04003C35 RID: 15413
	[SerializeField]
	private global::SoundDefinition hullGroanDef;

	// Token: 0x04003C36 RID: 15414
	[SerializeField]
	private float hullGroanCooldown = 1f;

	// Token: 0x04003C37 RID: 15415
	private float lastHullGroan;

	// Token: 0x04003C38 RID: 15416
	[SerializeField]
	private global::SoundDefinition chainRattleDef;

	// Token: 0x04003C39 RID: 15417
	[SerializeField]
	private float chainRattleCooldown = 1f;

	// Token: 0x04003C3A RID: 15418
	[SerializeField]
	private Transform[] chainRattleLocations;

	// Token: 0x04003C3B RID: 15419
	[SerializeField]
	private float chainRattleAngleDeltaThreshold = 1f;

	// Token: 0x04003C3C RID: 15420
	private float lastChainRattle;

	// Token: 0x04003C3D RID: 15421
	[Header("Horn")]
	[SerializeField]
	private global::SoundDefinition hornLoop;

	// Token: 0x04003C3E RID: 15422
	[SerializeField]
	private global::SoundDefinition hornStart;

	// Token: 0x04003C3F RID: 15423
	[SerializeField]
	private global::SoundDefinition hornStop;

	// Token: 0x04003C40 RID: 15424
	[Tooltip("The maximum amount of time a looped horn can last. If 0s then this is ignored.")]
	[Min(0f)]
	[SerializeField]
	private float maxHornTime;

	// Token: 0x04003C41 RID: 15425
	[SerializeField]
	[Tooltip("Used for rate limiting. This defines the maximum number of horn spams that can be invoked one after another.")]
	[Min(0f)]
	private int hornTokenCapacity = 3;

	// Token: 0x04003C42 RID: 15426
	[Min(0f)]
	[Tooltip("Used for rate limiting. This defines how quickly a new token regenerates, permitting another horn honk.")]
	[SerializeField]
	private float hornTokenRegenerationTime = 1f;

	// Token: 0x04003C43 RID: 15427
	private Line leftSoundLine;

	// Token: 0x04003C44 RID: 15428
	private Line rightSoundLine;

	// Token: 0x04003C45 RID: 15429
	[Header("Runtime")]
	public bool engineOn;

	// Token: 0x04003C46 RID: 15430
	public bool throttleOn;

	// Token: 0x04003C47 RID: 15431
	public bool inWater = true;
}
