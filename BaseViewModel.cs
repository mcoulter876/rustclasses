using System;
using System.Collections.Generic;
using Rust.Workshop;
using UnityEngine;

// Token: 0x020012F4 RID: 4852
public class BaseViewModel : FacepunchBehaviour, IPrefabPreProcess, IViewmodelWorkshopPreview, IWorkshopPreview
{
	// Token: 0x170008CB RID: 2251
	// (get) Token: 0x0600710E RID: 28942 RVA: 0x0027FD04 File Offset: 0x0027DF04
	bool IPrefabPreProcess.CanRunDuringBundling
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600710F RID: 28943 RVA: 0x0027FD08 File Offset: 0x0027DF08
	public void PreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
	}

	// Token: 0x04006969 RID: 26985
	[Header("BaseViewModel")]
	public global::LazyAimProperties lazyaimRegular;

	// Token: 0x0400696A RID: 26986
	public global::LazyAimProperties lazyaimIronsights;

	// Token: 0x0400696B RID: 26987
	public Transform pivot;

	// Token: 0x0400696C RID: 26988
	public bool useViewModelCamera = true;

	// Token: 0x0400696D RID: 26989
	public bool wantsHeldItemFlags;

	// Token: 0x0400696E RID: 26990
	public GameObject[] hideSightMeshes;

	// Token: 0x0400696F RID: 26991
	public global::BaseViewModel.ViewmodelType viewmodelType;

	// Token: 0x04006970 RID: 26992
	public Transform MuzzlePoint;

	// Token: 0x04006971 RID: 26993
	[Header("Skin")]
	public global::SubsurfaceProfile subsurfaceProfile;

	// Token: 0x04006972 RID: 26994
	[HideInInspector]
	public List<SkinnedMeshRenderer> baseSkinPieces = new List<SkinnedMeshRenderer>();

	// Token: 0x04006973 RID: 26995
	[Header("Shield Overrides")]
	public AnimationCurve leftArmShieldHideCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	// Token: 0x020012F5 RID: 4853
	public enum ViewmodelType
	{
		// Token: 0x04006975 RID: 26997
		Regular,
		// Token: 0x04006976 RID: 26998
		Gesture,
		// Token: 0x04006977 RID: 26999
		Shield,
		// Token: 0x04006978 RID: 27000
		Turret
	}
}
