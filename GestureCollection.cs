using System;
using UnityEngine;

// Token: 0x02000BE1 RID: 3041
[CreateAssetMenu(menuName = "Rust/Gestures/Gesture Collection")]
public class GestureCollection : global::BaseScriptableObject
{
	// Token: 0x170006FF RID: 1791
	// (get) Token: 0x060059CE RID: 22990 RVA: 0x001FDAC4 File Offset: 0x001FBCC4
	public static global::GestureCollection Instance
	{
		get
		{
			if (global::GestureCollection._instance == null)
			{
				global::GestureCollection._instance = FileSystem.Load<global::GestureCollection>("assets/prefabs/player/gestures/gesturecollection.asset", true);
			}
			return global::GestureCollection._instance;
		}
	}

	// Token: 0x060059CF RID: 22991 RVA: 0x001FDAE8 File Offset: 0x001FBCE8
	public global::GestureConfig IdToGesture(uint id)
	{
		foreach (global::GestureConfig gestureConfig in this.AllGestures)
		{
			if (gestureConfig.gestureId == id)
			{
				return gestureConfig;
			}
		}
		return null;
	}

	// Token: 0x060059D0 RID: 22992 RVA: 0x001FDB1C File Offset: 0x001FBD1C
	public global::GestureConfig StringToGesture(string gestureName)
	{
		if (string.IsNullOrEmpty(gestureName))
		{
			return null;
		}
		foreach (global::GestureConfig gestureConfig in this.AllGestures)
		{
			if (gestureConfig.convarName == gestureName)
			{
				return gestureConfig;
			}
		}
		return null;
	}

	// Token: 0x040047BC RID: 18364
	public static uint HeavyLandingId = 3204230781U;

	// Token: 0x040047BD RID: 18365
	private static global::GestureCollection _instance = null;

	// Token: 0x040047BE RID: 18366
	public global::GestureConfig[] AllGestures;

	// Token: 0x040047BF RID: 18367
	public float GestureVmInDuration = 0.25f;

	// Token: 0x040047C0 RID: 18368
	public AnimationCurve GestureInCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	// Token: 0x040047C1 RID: 18369
	public float GestureVmOutDuration = 0.25f;

	// Token: 0x040047C2 RID: 18370
	public AnimationCurve GestureOutCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	// Token: 0x040047C3 RID: 18371
	public float GestureViewmodelDeployDelay = 0.25f;

	// Token: 0x040047C4 RID: 18372
	public Sprite EmptyGestureSlotSprite;

	// Token: 0x040047C5 RID: 18373
	public Translate.Phrase EmptySlotTitle;

	// Token: 0x040047C6 RID: 18374
	public Translate.Phrase EmptySlotDescription;
}
