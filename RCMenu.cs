using System;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

// Token: 0x0200034A RID: 842
public class RCMenu : global::ComputerMenu
{
	// Token: 0x04001EEF RID: 7919
	public Image backgroundOpaque;

	// Token: 0x04001EF0 RID: 7920
	public InputField newBookmarkEntryField;

	// Token: 0x04001EF1 RID: 7921
	public global::NeedsCursor needsCursor;

	// Token: 0x04001EF2 RID: 7922
	public float hiddenOffset = -256f;

	// Token: 0x04001EF3 RID: 7923
	public RectTransform devicesPanel;

	// Token: 0x04001EF4 RID: 7924
	private Vector3 initialDevicesPosition;

	// Token: 0x04001EF5 RID: 7925
	public static bool isControllingCamera;

	// Token: 0x04001EF6 RID: 7926
	public CanvasGroup overExposure;

	// Token: 0x04001EF7 RID: 7927
	public CanvasGroup interference;

	// Token: 0x04001EF8 RID: 7928
	public float interferenceFadeDuration = 0.2f;

	// Token: 0x04001EF9 RID: 7929
	public float rangeInterferenceScale = 10000f;

	// Token: 0x04001EFA RID: 7930
	public Text timeText;

	// Token: 0x04001EFB RID: 7931
	public Text watchedDurationText;

	// Token: 0x04001EFC RID: 7932
	public Text deviceNameText;

	// Token: 0x04001EFD RID: 7933
	public Text noSignalText;

	// Token: 0x04001EFE RID: 7934
	public Text primaryActionPrompt;

	// Token: 0x04001EFF RID: 7935
	public Text hostileText;

	// Token: 0x04001F00 RID: 7936
	public Text healthText;

	// Token: 0x04001F01 RID: 7937
	public GameObject healthBarParent;

	// Token: 0x04001F02 RID: 7938
	public RectTransform healthBarBackground;

	// Token: 0x04001F03 RID: 7939
	public RectTransform healthBarFill;

	// Token: 0x04001F04 RID: 7940
	public global::SoundDefinition bookmarkPressedSoundDef;

	// Token: 0x04001F05 RID: 7941
	public GameObject[] hideIfStatic;

	// Token: 0x04001F06 RID: 7942
	public GameObject readOnlyIndicator;

	// Token: 0x04001F07 RID: 7943
	[FormerlySerializedAs("crosshair")]
	public GameObject aimCrosshair;

	// Token: 0x04001F08 RID: 7944
	public GameObject generalCrosshair;

	// Token: 0x04001F09 RID: 7945
	public float fogOverrideDensity = 0.1f;

	// Token: 0x04001F0A RID: 7946
	public float autoTurretFogDistance = 30f;

	// Token: 0x04001F0B RID: 7947
	public float autoTurretDotBaseScale = 2f;

	// Token: 0x04001F0C RID: 7948
	public float autoTurretDotGrowScale = 4f;

	// Token: 0x04001F0D RID: 7949
	public global::PingManager PingManager;

	// Token: 0x04001F0E RID: 7950
	public UnityEngine.UI.ScrollRectSettable scrollRect;

	// Token: 0x04001F0F RID: 7951
	public Translate.Phrase Phrase_NoSignal = new Translate.Phrase("no_signal", "No Signal");

	// Token: 0x04001F10 RID: 7952
	public Translate.Phrase Phrase_CameraDisabled = new Translate.Phrase("weak_signal", "Weak Signal");
}
