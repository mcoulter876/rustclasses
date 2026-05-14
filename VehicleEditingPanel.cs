using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001156 RID: 4438
public class VehicleEditingPanel : global::LootPanel
{
	// Token: 0x04006305 RID: 25349
	[SerializeField]
	[Range(0f, 1f)]
	private float disabledAlpha = 0.25f;

	// Token: 0x04006306 RID: 25350
	[SerializeField]
	[Header("Edit Vehicle")]
	private CanvasGroup editGroup;

	// Token: 0x04006307 RID: 25351
	[SerializeField]
	private GameObject moduleInternalItemsGroup;

	// Token: 0x04006308 RID: 25352
	[SerializeField]
	private GameObject moduleInternalLiquidsGroup;

	// Token: 0x04006309 RID: 25353
	[SerializeField]
	private GameObject destroyChassisGroup;

	// Token: 0x0400630A RID: 25354
	[SerializeField]
	private Button itemTakeButton;

	// Token: 0x0400630B RID: 25355
	[SerializeField]
	private Button liquidTakeButton;

	// Token: 0x0400630C RID: 25356
	[SerializeField]
	private GameObject liquidHelp;

	// Token: 0x0400630D RID: 25357
	[SerializeField]
	private GameObject liquidButton;

	// Token: 0x0400630E RID: 25358
	[SerializeField]
	private Color gotColor;

	// Token: 0x0400630F RID: 25359
	[SerializeField]
	private Color notGotColor;

	// Token: 0x04006310 RID: 25360
	[SerializeField]
	private Text generalInfoText;

	// Token: 0x04006311 RID: 25361
	[SerializeField]
	private Text generalWarningText;

	// Token: 0x04006312 RID: 25362
	[SerializeField]
	private Image generalWarningImage;

	// Token: 0x04006313 RID: 25363
	[SerializeField]
	private Text repairInfoText;

	// Token: 0x04006314 RID: 25364
	[SerializeField]
	private Button repairButton;

	// Token: 0x04006315 RID: 25365
	[SerializeField]
	private Text destroyChassisButtonText;

	// Token: 0x04006316 RID: 25366
	[SerializeField]
	private Text destroyChassisCountdown;

	// Token: 0x04006317 RID: 25367
	[SerializeField]
	private Translate.Phrase phraseEditingInfo;

	// Token: 0x04006318 RID: 25368
	[SerializeField]
	private Translate.Phrase phraseNoOccupant;

	// Token: 0x04006319 RID: 25369
	[SerializeField]
	private Translate.Phrase phraseBadOccupant;

	// Token: 0x0400631A RID: 25370
	[SerializeField]
	private Translate.Phrase phrasePlayerObstructing;

	// Token: 0x0400631B RID: 25371
	[SerializeField]
	private Translate.Phrase phraseNotDriveable;

	// Token: 0x0400631C RID: 25372
	[SerializeField]
	private Translate.Phrase phraseNotRepairable;

	// Token: 0x0400631D RID: 25373
	[SerializeField]
	private Translate.Phrase phraseRepairNotNeeded;

	// Token: 0x0400631E RID: 25374
	[SerializeField]
	private Translate.Phrase phraseRepairSelectInfo;

	// Token: 0x0400631F RID: 25375
	[SerializeField]
	private Translate.Phrase phraseRepairEnactInfo;

	// Token: 0x04006320 RID: 25376
	[SerializeField]
	private Translate.Phrase phraseHasLock;

	// Token: 0x04006321 RID: 25377
	[SerializeField]
	private Translate.Phrase phraseHasNoLock;

	// Token: 0x04006322 RID: 25378
	[SerializeField]
	private Translate.Phrase phraseAddLock;

	// Token: 0x04006323 RID: 25379
	[SerializeField]
	private Translate.Phrase phraseAddLockButton;

	// Token: 0x04006324 RID: 25380
	[SerializeField]
	private Translate.Phrase phraseChangeLockCodeButton;

	// Token: 0x04006325 RID: 25381
	[SerializeField]
	private Text carLockInfoText;

	// Token: 0x04006326 RID: 25382
	[SerializeField]
	private RustText carLockButtonText;

	// Token: 0x04006327 RID: 25383
	[SerializeField]
	private Button actionLockButton;

	// Token: 0x04006328 RID: 25384
	[SerializeField]
	private Button removeLockButton;

	// Token: 0x04006329 RID: 25385
	[SerializeField]
	private global::GameObjectRef keyEnterDialog;

	// Token: 0x0400632A RID: 25386
	[SerializeField]
	private Translate.Phrase phraseEmptyStorage;

	// Token: 0x0400632B RID: 25387
	[Header("Create Chassis")]
	[SerializeField]
	private global::VehicleEditingPanel.CreateChassisEntry[] chassisOptions;

	// Token: 0x02001157 RID: 4439
	[Serializable]
	private class CreateChassisEntry
	{
		// Token: 0x06006C3C RID: 27708 RVA: 0x0026E81C File Offset: 0x0026CA1C
		public global::ItemDefinition GetChassisItemDef(global::ModularCarGarage garage)
		{
			return garage.chassisBuildOptions[(int)this.garageChassisIndex].itemDef;
		}

		// Token: 0x0400632C RID: 25388
		public byte garageChassisIndex;

		// Token: 0x0400632D RID: 25389
		public Button craftButton;

		// Token: 0x0400632E RID: 25390
		public Text craftButtonText;

		// Token: 0x0400632F RID: 25391
		public Text requirementsText;
	}
}
