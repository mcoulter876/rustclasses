using System;
using UnityEngine;

// Token: 0x02000927 RID: 2343
public class SiegeWeaponVehicleAudio : global::GroundVehicleAudio
{
	// Token: 0x04003AB2 RID: 15026
	[Header("Reload")]
	public global::SoundDefinition reloadProgressDef;

	// Token: 0x04003AB3 RID: 15027
	public global::SoundDefinition reloadStartDef;

	// Token: 0x04003AB4 RID: 15028
	public global::SoundDefinition reloadStopDef;

	// Token: 0x04003AB5 RID: 15029
	public global::SoundDefinition reloadCompleteDef;

	// Token: 0x04003AB6 RID: 15030
	[SerializeField]
	[Header("Rattles")]
	private global::SoundDefinition movementRattleLoop;

	// Token: 0x04003AB7 RID: 15031
	[SerializeField]
	private float movementRattleMaxSpeed = 10f;

	// Token: 0x04003AB8 RID: 15032
	[SerializeField]
	private float movementRattleIdleGain = 0.3f;

	// Token: 0x04003AB9 RID: 15033
	[SerializeField]
	private float movementRattleGainChangeSpeed = 1f;

	// Token: 0x04003ABA RID: 15034
	[SerializeField]
	[Header("Wheels")]
	private global::SoundDefinition tyreRollingSoundDef;

	// Token: 0x04003ABB RID: 15035
	[SerializeField]
	private global::SoundDefinition tyreRollingWaterSoundDef;

	// Token: 0x04003ABC RID: 15036
	[SerializeField]
	private global::SoundDefinition tyreRollingGrassSoundDef;

	// Token: 0x04003ABD RID: 15037
	[SerializeField]
	private global::SoundDefinition tyreRollingSnowSoundDef;

	// Token: 0x04003ABE RID: 15038
	[SerializeField]
	private AnimationCurve tyreRollGainCurve;
}
