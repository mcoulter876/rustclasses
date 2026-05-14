using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001171 RID: 4465
public class LookAtIOEnt : MonoBehaviour
{
	// Token: 0x040063B0 RID: 25520
	public RustText objectTitle;

	// Token: 0x040063B1 RID: 25521
	public RectTransform slotToolTip;

	// Token: 0x040063B2 RID: 25522
	public Text slotTitle;

	// Token: 0x040063B3 RID: 25523
	public RustText slotConnectionText;

	// Token: 0x040063B4 RID: 25524
	public RustText slotPowerText;

	// Token: 0x040063B5 RID: 25525
	public RustText powerText;

	// Token: 0x040063B6 RID: 25526
	public RustText passthroughText;

	// Token: 0x040063B7 RID: 25527
	public RustText chargeLeftText;

	// Token: 0x040063B8 RID: 25528
	public RustText capacityText;

	// Token: 0x040063B9 RID: 25529
	public RustText maxOutputText;

	// Token: 0x040063BA RID: 25530
	public RustText activeOutputText;

	// Token: 0x040063BB RID: 25531
	public RustText turretInterferenceText;

	// Token: 0x040063BC RID: 25532
	public RustText creativeModeText;

	// Token: 0x040063BD RID: 25533
	public global::IOEntityUISlotEntry[] inputEntries;

	// Token: 0x040063BE RID: 25534
	public global::IOEntityUISlotEntry[] outputEntries;

	// Token: 0x040063BF RID: 25535
	public Color NoPowerColor;

	// Token: 0x040063C0 RID: 25536
	public GameObject ShortCircuitWarning;

	// Token: 0x040063C1 RID: 25537
	public GameObject GravityWarning;

	// Token: 0x040063C2 RID: 25538
	public GameObject DistanceWarning;

	// Token: 0x040063C3 RID: 25539
	public GameObject LineOfSightWarning;

	// Token: 0x040063C4 RID: 25540
	public GameObject TooManyInputsWarning;

	// Token: 0x040063C5 RID: 25541
	public GameObject TooManyOutputsWarning;

	// Token: 0x040063C6 RID: 25542
	public GameObject BuildPrivilegeWarning;

	// Token: 0x040063C7 RID: 25543
	public GameObject InfinitePowerText;

	// Token: 0x040063C8 RID: 25544
	[Space]
	public CanvasGroup group;

	// Token: 0x040063C9 RID: 25545
	public global::LookAtIOEnt.HandleSet[] handleSets;

	// Token: 0x040063CA RID: 25546
	public RectTransform clearNotification;

	// Token: 0x040063CB RID: 25547
	public CanvasGroup wireInfoGroup;

	// Token: 0x040063CC RID: 25548
	public RustText wireLengthText;

	// Token: 0x040063CD RID: 25549
	public RustText wireClipsText;

	// Token: 0x040063CE RID: 25550
	public RustText errorReasonTextTooFar;

	// Token: 0x040063CF RID: 25551
	public RustText errorReasonTextNoSurface;

	// Token: 0x040063D0 RID: 25552
	public RawImage ConnectionTypeIcon;

	// Token: 0x040063D1 RID: 25553
	public Texture ElectricSprite;

	// Token: 0x040063D2 RID: 25554
	public Texture FluidSprite;

	// Token: 0x040063D3 RID: 25555
	public Texture IndustrialSprite;

	// Token: 0x040063D4 RID: 25556
	public GameObject IndustrialIcon;

	// Token: 0x02001172 RID: 4466
	[Serializable]
	public struct HandleSet
	{
		// Token: 0x040063D5 RID: 25557
		public global::IOEntity.IOType ForIO;

		// Token: 0x040063D6 RID: 25558
		public global::GameObjectRef handlePrefab;

		// Token: 0x040063D7 RID: 25559
		public global::GameObjectRef handleOccupiedPrefab;

		// Token: 0x040063D8 RID: 25560
		public global::GameObjectRef selectedHandlePrefab;

		// Token: 0x040063D9 RID: 25561
		public global::GameObjectRef pluggedHandlePrefab;
	}
}
