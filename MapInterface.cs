using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020010C7 RID: 4295
public class MapInterface : SingletonComponent<global::MapInterface>
{
	// Token: 0x04005F63 RID: 24419
	public static bool IsOpen;

	// Token: 0x04005F64 RID: 24420
	public static bool HasPreviouslyOpenedInThisSession;

	// Token: 0x04005F65 RID: 24421
	public Image cameraPositon;

	// Token: 0x04005F66 RID: 24422
	public UnityEngine.UI.ScrollRectEx scrollRect;

	// Token: 0x04005F67 RID: 24423
	public global::ScrollRectZoom scrollRectZoom;

	// Token: 0x04005F68 RID: 24424
	public RustButton showGridToggle;

	// Token: 0x04005F69 RID: 24425
	public RustButton FocusButton;

	// Token: 0x04005F6A RID: 24426
	public CanvasGroup CanvasGroup;

	// Token: 0x04005F6B RID: 24427
	public global::SoundDefinition PlaceMarkerSound;

	// Token: 0x04005F6C RID: 24428
	public global::SoundDefinition ClearMarkerSound;

	// Token: 0x04005F6D RID: 24429
	public global::MapView View;

	// Token: 0x04005F6E RID: 24430
	public global::UINexusMap NexusMap;

	// Token: 0x04005F6F RID: 24431
	public GameObject NexusButtonGroup;

	// Token: 0x04005F70 RID: 24432
	public RustButton NexusToggle;

	// Token: 0x04005F71 RID: 24433
	public Color[] PointOfInterestColours;

	// Token: 0x04005F72 RID: 24434
	public global::MapInterface.PointOfInterestSpriteConfig[] PointOfInterestSprites;

	// Token: 0x04005F73 RID: 24435
	public Sprite PingBackground;

	// Token: 0x04005F74 RID: 24436
	public bool DebugStayOpen;

	// Token: 0x04005F75 RID: 24437
	public GameObject MarkerListSection;

	// Token: 0x04005F76 RID: 24438
	public GameObject ControlsRoot;

	// Token: 0x04005F77 RID: 24439
	public global::GameObjectRef MarkerListPrefab;

	// Token: 0x04005F78 RID: 24440
	public GameObject MarkerHeader;

	// Token: 0x04005F79 RID: 24441
	public Transform LocalPlayerMarkerListParent;

	// Token: 0x04005F7A RID: 24442
	public Transform TeamMarkerListParent;

	// Token: 0x04005F7B RID: 24443
	public GameObject TeamLeaderHeader;

	// Token: 0x04005F7C RID: 24444
	public GameObject MissionListHeader;

	// Token: 0x04005F7D RID: 24445
	public Transform MissionListContent;

	// Token: 0x04005F7E RID: 24446
	public global::GameObjectRef MissionListPrefab;

	// Token: 0x04005F7F RID: 24447
	public global::VendorList VendorList;

	// Token: 0x04005F80 RID: 24448
	public RustButton HideTeamLeaderMarkersToggle;

	// Token: 0x04005F81 RID: 24449
	public CanvasGroup TeamMarkersCanvas;

	// Token: 0x04005F82 RID: 24450
	public RustImageButton ShowSleepingBagsButton;

	// Token: 0x04005F83 RID: 24451
	public RustImageButton ShowVendingMachinesButton;

	// Token: 0x04005F84 RID: 24452
	public RustImageButton ShowMissionProvidersButton;

	// Token: 0x04005F85 RID: 24453
	public global::UIEscapeCapture EscapeCapture;

	// Token: 0x020010C8 RID: 4296
	[Serializable]
	public struct PointOfInterestSpriteConfig
	{
		// Token: 0x04005F86 RID: 24454
		public Sprite inner;

		// Token: 0x04005F87 RID: 24455
		public Sprite outer;
	}
}
