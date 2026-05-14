using System;
using UnityEngine;

// Token: 0x020011B6 RID: 4534
public class UI_SkinViewerControls : MonoBehaviour
{
	// Token: 0x04006526 RID: 25894
	[SerializeField]
	private Canvas canvas;

	// Token: 0x04006527 RID: 25895
	[SerializeField]
	private CoverImage coverImage;

	// Token: 0x04006528 RID: 25896
	[SerializeField]
	private float maxYaw = 8f;

	// Token: 0x04006529 RID: 25897
	[SerializeField]
	private float maxPitch = 4f;

	// Token: 0x0400652A RID: 25898
	[SerializeField]
	private float lerpSpeed = 6f;

	// Token: 0x0400652B RID: 25899
	[SerializeField]
	private float responseCurve = 1.5f;

	// Token: 0x0400652C RID: 25900
	[SerializeField]
	[Header("Drag")]
	private float inertiaDecay = 5f;

	// Token: 0x0400652D RID: 25901
	[SerializeField]
	private float rotationSpeed = 300f;

	// Token: 0x0400652E RID: 25902
	[Header("Pan")]
	[SerializeField]
	private Vector2 panLimitX = new Vector2(-1f, 1f);

	// Token: 0x0400652F RID: 25903
	[SerializeField]
	private Vector2 panLimitY = new Vector2(-1f, 1f);

	// Token: 0x04006530 RID: 25904
	[SerializeField]
	private float panSpeed = 0.005f;

	// Token: 0x04006531 RID: 25905
	[Header("Zoom")]
	[SerializeField]
	private float zoomSpeed = 0.1f;

	// Token: 0x04006532 RID: 25906
	[SerializeField]
	private Vector2 minMaxFov = new Vector2(20f, 8f);

	// Token: 0x04006533 RID: 25907
	[Header("Idle")]
	[SerializeField]
	private float idleSwaySpeed = 1f;

	// Token: 0x04006534 RID: 25908
	[SerializeField]
	private float idleSwayAmount = 1.5f;

	// Token: 0x04006535 RID: 25909
	[SerializeField]
	private float swayEaseSpeed = 1f;

	// Token: 0x04006536 RID: 25910
	[SerializeField]
	private float swayDelay = 0.3f;

	// Token: 0x04006537 RID: 25911
	[Space]
	[SerializeField]
	private bool fullScreenOnly;
}
