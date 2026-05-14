using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Token: 0x020010DC RID: 4316
public abstract class UINexusMapBase : global::BaseMonoBehaviour, IPointerDownHandler, IEventSystemHandler
{
	// Token: 0x06006B85 RID: 27525 RVA: 0x0026CBD0 File Offset: 0x0026ADD0
	public void OnPointerDown(PointerEventData eventData)
	{
	}

	// Token: 0x0400600E RID: 24590
	public RawImage BackgroundImage;

	// Token: 0x0400600F RID: 24591
	public RawImage BackgroundFillImage;

	// Token: 0x04006010 RID: 24592
	public RectTransform LoadingView;

	// Token: 0x04006011 RID: 24593
	public RectTransform MissingView;

	// Token: 0x04006012 RID: 24594
	public UnityEngine.UI.ScrollRectEx MapScrollRect;

	// Token: 0x04006013 RID: 24595
	public global::ScrollRectZoom MapScrollZoom;

	// Token: 0x04006014 RID: 24596
	public RectTransform CameraPositon;

	// Token: 0x04006015 RID: 24597
	public CanvasGroup ZoneNameCanvasGroup;

	// Token: 0x04006016 RID: 24598
	public RectTransform ZoneNameContainer;

	// Token: 0x04006017 RID: 24599
	public global::GameObjectRef ZoneNameMarkerPrefab;

	// Token: 0x04006018 RID: 24600
	[Header("Zone Details")]
	public CanvasGroup ZoneDetails;

	// Token: 0x04006019 RID: 24601
	public RustText ZoneName;

	// Token: 0x0400601A RID: 24602
	public RustText OnlineCount;

	// Token: 0x0400601B RID: 24603
	public RustText MaxCount;

	// Token: 0x0400601C RID: 24604
	public global::GameObjectRef ZoneNameLabelPrefab;

	// Token: 0x0400601D RID: 24605
	public GameObject InboundFerriesSection;

	// Token: 0x0400601E RID: 24606
	public RectTransform InboundFerriesList;

	// Token: 0x0400601F RID: 24607
	public GameObject OutboundFerriesSection;

	// Token: 0x04006020 RID: 24608
	public RectTransform OutboundFerriesList;

	// Token: 0x04006021 RID: 24609
	public GameObject ConnectionsSection;

	// Token: 0x04006022 RID: 24610
	public RectTransform ConnectionsList;

	// Token: 0x04006023 RID: 24611
	[Header("Behavior")]
	public bool ShowLocalPlayer;

	// Token: 0x04006024 RID: 24612
	public float OutOfBoundsScaleFactor = 5f;

	// Token: 0x04006025 RID: 24613
	public float ZoneNameAlphaPower = 100f;

	// Token: 0x04006026 RID: 24614
	public UnityEvent OnMapLoaded = new UnityEvent();

	// Token: 0x04006027 RID: 24615
	public UnityEvent OnClicked = new UnityEvent();
}
