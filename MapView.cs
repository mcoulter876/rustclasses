using System;
using System.Collections.Generic;
using Rust.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

// Token: 0x020010CB RID: 4299
public class MapView : FacepunchBehaviour, IPointerDownHandler, IEventSystemHandler
{
	// Token: 0x06006B63 RID: 27491 RVA: 0x0026C6D4 File Offset: 0x0026A8D4
	public void OnPointerDown(PointerEventData eventData)
	{
	}

	// Token: 0x04005F8B RID: 24459
	public RawImage mapImage;

	// Token: 0x04005F8C RID: 24460
	public Image cameraPositon;

	// Token: 0x04005F8D RID: 24461
	public GameObject cameraPositionDirectionIndicator;

	// Token: 0x04005F8E RID: 24462
	public GameObject cameraPositionNoDirectionIndicator;

	// Token: 0x04005F8F RID: 24463
	public UnityEngine.UI.ScrollRectEx scrollRect;

	// Token: 0x04005F90 RID: 24464
	public CanvasGroup contentCanvasGroup;

	// Token: 0x04005F91 RID: 24465
	public GameObject monumentMarkerContainer;

	// Token: 0x04005F92 RID: 24466
	public Transform clusterMarkerContainer;

	// Token: 0x04005F93 RID: 24467
	public global::GameObjectRef monumentMarkerPrefab;

	// Token: 0x04005F94 RID: 24468
	public GameObject missionMarkerContainer;

	// Token: 0x04005F95 RID: 24469
	public global::GameObjectRef missionMarkerPrefab;

	// Token: 0x04005F96 RID: 24470
	public Transform activeInteractionParent;

	// Token: 0x04005F97 RID: 24471
	public Transform localPlayerInterestPointRoot;

	// Token: 0x04005F98 RID: 24472
	public GameObject shelterMarkerContainer;

	// Token: 0x04005F99 RID: 24473
	public global::GameObjectRef shelterMapMarkerPrefab;

	// Token: 0x04005F9A RID: 24474
	[Space]
	public GameObject deepSeaMarkerContainer;

	// Token: 0x04005F9B RID: 24475
	public global::GameObjectRef deepSeaMapMarkerPrefab;

	// Token: 0x04005F9C RID: 24476
	[Space]
	public GameObject deepSeaExitContainer;

	// Token: 0x04005F9D RID: 24477
	public global::GameObjectRef deepSeaExitMarkerPrefab;

	// Token: 0x04005F9E RID: 24478
	[Space]
	public global::TeamMemberMapMarker[] teamPositions;

	// Token: 0x04005F9F RID: 24479
	public global::TeamMemberMapMarker[] clanPositions;

	// Token: 0x04005FA0 RID: 24480
	public List<global::PointOfInterestMapMarker> PointOfInterestMarkers;

	// Token: 0x04005FA1 RID: 24481
	public List<global::PointOfInterestMapMarker> TeamPointOfInterestMarkers;

	// Token: 0x04005FA2 RID: 24482
	public List<global::PointOfInterestMapMarker> LocalPings;

	// Token: 0x04005FA3 RID: 24483
	public List<global::PointOfInterestMapMarker> TeamPings;

	// Token: 0x04005FA4 RID: 24484
	public GameObject PlayerDeathMarker;

	// Token: 0x04005FA5 RID: 24485
	public List<global::SleepingBagMapMarker> SleepingBagMarkers = new List<global::SleepingBagMapMarker>();

	// Token: 0x04005FA6 RID: 24486
	public List<global::SleepingBagClusterMapMarker> SleepingBagClusters = new List<global::SleepingBagClusterMapMarker>();

	// Token: 0x04005FA7 RID: 24487
	public RectTransform FogIndependentInteractionRoot;

	// Token: 0x04005FA8 RID: 24488
	[FormerlySerializedAs("TrainLayer")]
	public RawImage UndergroundLayer;

	// Token: 0x04005FA9 RID: 24489
	public bool ShowGrid;

	// Token: 0x04005FAA RID: 24490
	public bool ShowPointOfInterestMarkers;

	// Token: 0x04005FAB RID: 24491
	public bool ShowDeathMarker = true;

	// Token: 0x04005FAC RID: 24492
	public bool ShowSleepingBags = true;

	// Token: 0x04005FAD RID: 24493
	public bool AllowSleepingBagDeletion;

	// Token: 0x04005FAE RID: 24494
	public bool ShowLocalPlayer = true;

	// Token: 0x04005FAF RID: 24495
	public bool ShowTeamMembers = true;

	// Token: 0x04005FB0 RID: 24496
	public bool ShowBagsOnBottom;

	// Token: 0x04005FB1 RID: 24497
	public bool CanShowDeepSea = true;

	// Token: 0x04005FB2 RID: 24498
	public bool ShowTrainLayer;

	// Token: 0x04005FB3 RID: 24499
	public bool ShowMissions;

	// Token: 0x04005FB4 RID: 24500
	public bool ForceShowVendingMachines;

	// Token: 0x04005FB5 RID: 24501
	[FormerlySerializedAs("ShowTrainLayer")]
	public bool ShowUndergroundLayers;

	// Token: 0x04005FB6 RID: 24502
	public bool MLRSMarkerMode;

	// Token: 0x04005FB7 RID: 24503
	public RustImageButton LockButton;

	// Token: 0x04005FB8 RID: 24504
	public RustImageButton OverworldButton;

	// Token: 0x04005FB9 RID: 24505
	public RustImageButton TrainButton;

	// Token: 0x04005FBA RID: 24506
	public RustImageButton[] UnderwaterButtons;

	// Token: 0x04005FBB RID: 24507
	public RustImageButton DungeonButton;

	// Token: 0x04005FBC RID: 24508
	public RustImageButton DeepSeaButton;

	// Token: 0x04005FBD RID: 24509
	public CanvasLineRenderer CargoPatrolPath;

	// Token: 0x04005FBE RID: 24510
	public CanvasLineRenderer[] HarborPaths;

	// Token: 0x04005FBF RID: 24511
	public CanvasLineRenderer FerryPath;

	// Token: 0x04005FC0 RID: 24512
	public CanvasLineRenderer HeliPath;

	// Token: 0x04005FC1 RID: 24513
	public global::PaintableImageGrid FogOfWarGrid;

	// Token: 0x04005FC2 RID: 24514
	public global::PaintableImageGrid DeepSeaFogOfWarGrid;

	// Token: 0x04005FC3 RID: 24515
	public Texture2D FogOfWarTex;

	// Token: 0x04005FC4 RID: 24516
	public UnityEvent onClicked;
}
