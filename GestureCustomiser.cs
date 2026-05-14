using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

// Token: 0x020010B2 RID: 4274
public class GestureCustomiser : MonoBehaviour
{
	// Token: 0x04005EEA RID: 24298
	public global::CustomGestureWidget[] Shapes;

	// Token: 0x04005EEB RID: 24299
	public float Padding = 1f;

	// Token: 0x04005EEC RID: 24300
	public float Offset;

	// Token: 0x04005EED RID: 24301
	public RustText SelectedGestureName;

	// Token: 0x04005EEE RID: 24302
	public Image SelectedGestureIcon;

	// Token: 0x04005EEF RID: 24303
	public Translate.Phrase EmptySlotName = new Translate.Phrase("empty_gesture_slot", "Empty Slot");

	// Token: 0x04005EF0 RID: 24304
	public Sprite EmptySlotIcon;

	// Token: 0x04005EF1 RID: 24305
	public GameObject PickerRoot;

	// Token: 0x04005EF2 RID: 24306
	public global::GameObjectRef PickerPrefab;

	// Token: 0x04005EF3 RID: 24307
	public Transform PickerContent;

	// Token: 0x04005EF4 RID: 24308
	public RustText WheelHeader;

	// Token: 0x04005EF5 RID: 24309
	public RustButton WheelRightButton;

	// Token: 0x04005EF6 RID: 24310
	public RustButton WheelLeftButton;

	// Token: 0x04005EF7 RID: 24311
	public VideoPlayer PreviewVideo;

	// Token: 0x04005EF8 RID: 24312
	public RawImage VideoImage;

	// Token: 0x04005EF9 RID: 24313
	public GameObject NoValidGesturesText;

	// Token: 0x04005EFA RID: 24314
	public GameObject EmptySlotInputHelp;

	// Token: 0x04005EFB RID: 24315
	public GameObject FilledSlotInputHelp;
}
