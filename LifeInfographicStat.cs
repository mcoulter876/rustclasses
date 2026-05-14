using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001168 RID: 4456
public class LifeInfographicStat : MonoBehaviour
{
	// Token: 0x0400636E RID: 25454
	public global::LifeInfographicStat.DataType dataSource;

	// Token: 0x0400636F RID: 25455
	[Header("Generic Stats")]
	public string genericStatKey;

	// Token: 0x04006370 RID: 25456
	[Header("Weapon Info")]
	public string targetWeaponName;

	// Token: 0x04006371 RID: 25457
	public global::LifeInfographicStat.WeaponInfoType weaponInfoType;

	// Token: 0x04006372 RID: 25458
	public TextMeshProUGUI targetText;

	// Token: 0x04006373 RID: 25459
	public Image StatImage;

	// Token: 0x02001169 RID: 4457
	public enum DataType
	{
		// Token: 0x04006375 RID: 25461
		None,
		// Token: 0x04006376 RID: 25462
		AliveTime_Short,
		// Token: 0x04006377 RID: 25463
		SleepingTime_Short,
		// Token: 0x04006378 RID: 25464
		KillerName,
		// Token: 0x04006379 RID: 25465
		KillerWeapon,
		// Token: 0x0400637A RID: 25466
		AliveTime_Long,
		// Token: 0x0400637B RID: 25467
		KillerDistance,
		// Token: 0x0400637C RID: 25468
		GenericStat,
		// Token: 0x0400637D RID: 25469
		DistanceTravelledWalk,
		// Token: 0x0400637E RID: 25470
		DistanceTravelledRun,
		// Token: 0x0400637F RID: 25471
		DamageTaken,
		// Token: 0x04006380 RID: 25472
		DamageHealed,
		// Token: 0x04006381 RID: 25473
		WeaponInfo,
		// Token: 0x04006382 RID: 25474
		SecondsWilderness,
		// Token: 0x04006383 RID: 25475
		SecondsSwimming,
		// Token: 0x04006384 RID: 25476
		SecondsInBase,
		// Token: 0x04006385 RID: 25477
		SecondsInMonument,
		// Token: 0x04006386 RID: 25478
		SecondsFlying,
		// Token: 0x04006387 RID: 25479
		SecondsBoating,
		// Token: 0x04006388 RID: 25480
		PlayersKilled,
		// Token: 0x04006389 RID: 25481
		ScientistsKilled,
		// Token: 0x0400638A RID: 25482
		AnimalsKilled,
		// Token: 0x0400638B RID: 25483
		SecondsDriving
	}

	// Token: 0x0200116A RID: 4458
	public enum WeaponInfoType
	{
		// Token: 0x0400638D RID: 25485
		TotalShots,
		// Token: 0x0400638E RID: 25486
		ShotsHit,
		// Token: 0x0400638F RID: 25487
		ShotsMissed,
		// Token: 0x04006390 RID: 25488
		AccuracyPercentage
	}
}
