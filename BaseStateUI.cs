using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001003 RID: 4099
public class BaseStateUI : MonoBehaviour
{
	// Token: 0x04005AC8 RID: 23240
	public Rust.UI.Dropdown DropdownInputMemorySlot;

	// Token: 0x04005AC9 RID: 23241
	public Transform PrefabAddNewEvent;

	// Token: 0x04005ACA RID: 23242
	public Transform PrefabTimerEvent;

	// Token: 0x04005ACB RID: 23243
	public Transform PrefabPlayerDetectedEvent;

	// Token: 0x04005ACC RID: 23244
	public Transform PrefabStateErrorEvent;

	// Token: 0x04005ACD RID: 23245
	public Transform PrefabStateFinishedEvent;

	// Token: 0x04005ACE RID: 23246
	public Transform PrefabAttackedEvent;

	// Token: 0x04005ACF RID: 23247
	public Transform PrefabInAttackRangeEvent;

	// Token: 0x04005AD0 RID: 23248
	public Transform PrefabHealthBelowEvent;

	// Token: 0x04005AD1 RID: 23249
	public Transform PrefabInRangeEvent;

	// Token: 0x04005AD2 RID: 23250
	public Transform PrefabPerformedAttackEvent;

	// Token: 0x04005AD3 RID: 23251
	public Transform PrefabTirednessAboveEvent;

	// Token: 0x04005AD4 RID: 23252
	public Transform PrefabHungerAboveEvent;

	// Token: 0x04005AD5 RID: 23253
	public Transform PrefabThreatDetectevEvent;

	// Token: 0x04005AD6 RID: 23254
	public Transform PrefabTargetDetectevEvent;

	// Token: 0x04005AD7 RID: 23255
	public Transform PrefabAmmoBelowEvent;

	// Token: 0x04005AD8 RID: 23256
	public Transform PrefabBestTargetDetectedEvent;

	// Token: 0x04005AD9 RID: 23257
	public Transform PrefabIsVisibleEvent;

	// Token: 0x04005ADA RID: 23258
	public Transform PrefabAttackTickEvent;

	// Token: 0x04005ADB RID: 23259
	public Transform PrefabIsMountedEvent;

	// Token: 0x04005ADC RID: 23260
	public Transform PrefabAndEvent;

	// Token: 0x04005ADD RID: 23261
	public Transform PrefabChanceEvent;

	// Token: 0x04005ADE RID: 23262
	public Transform PrefabTargetLostEvent;

	// Token: 0x04005ADF RID: 23263
	public Transform PrefabTimeSinceThreatEvent;

	// Token: 0x04005AE0 RID: 23264
	public Transform PrefabOnPositionMemorySetEvent;

	// Token: 0x04005AE1 RID: 23265
	public Transform PrefabAggressionTimerEvent;

	// Token: 0x04005AE2 RID: 23266
	public Transform PrefabReloadingEvent;

	// Token: 0x04005AE3 RID: 23267
	public Transform PrefabInRangeOfHomeEvent;

	// Token: 0x04005AE4 RID: 23268
	public Transform PrefabIsBlindedEvent;

	// Token: 0x04005AE5 RID: 23269
	public RustText TextStateName;

	// Token: 0x04005AE6 RID: 23270
	public Transform EventContainer;

	// Token: 0x04005AE7 RID: 23271
	public ScrollRect Scroll;
}
