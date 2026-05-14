using System;
using System.Collections.Generic;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020010E6 RID: 4326
public class UICompass : MonoBehaviour
{
	// Token: 0x04006069 RID: 24681
	public Canvas compassCanvas;

	// Token: 0x0400606A RID: 24682
	public CanvasGroup compassGroup;

	// Token: 0x0400606B RID: 24683
	public RawImage compassStrip;

	// Token: 0x0400606C RID: 24684
	public List<global::CompassMapMarker> CompassMarkers;

	// Token: 0x0400606D RID: 24685
	public List<global::CompassMapMarker> TeamCompassMarkers;

	// Token: 0x0400606E RID: 24686
	public List<global::CompassMissionMarker> MissionMarkers;

	// Token: 0x0400606F RID: 24687
	public global::CompassMapMarker DeathMarker;

	// Token: 0x04006070 RID: 24688
	public global::CompassMapMarker DeepSeaExitMarker;

	// Token: 0x04006071 RID: 24689
	public static readonly Translate.Phrase IslandInfoPhrase = new Translate.Phrase("nexus.compass.island_info", "Continue for {distance} to travel to {zone}");

	// Token: 0x04006072 RID: 24690
	private static readonly int CompassScroll = Shader.PropertyToID("_CompassScroll");

	// Token: 0x04006073 RID: 24691
	public RectTransform IslandInfoContainer;

	// Token: 0x04006074 RID: 24692
	public RustText IslandInfoText;

	// Token: 0x04006075 RID: 24693
	public float IslandInfoDistanceThreshold = 250f;

	// Token: 0x04006076 RID: 24694
	public float IslandLookThreshold = -0.8f;

	// Token: 0x04006077 RID: 24695
	public RectTransform IslandInfoFullContainer;

	// Token: 0x04006078 RID: 24696
	public List<global::CompassMapMarker> LocalPings;

	// Token: 0x04006079 RID: 24697
	public List<global::CompassMapMarker> TeamPings;

	// Token: 0x0400607A RID: 24698
	public Image LeftPingPulse;

	// Token: 0x0400607B RID: 24699
	public Image RightPingPulse;
}
