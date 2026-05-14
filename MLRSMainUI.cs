using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

// Token: 0x020009A7 RID: 2471
public class MLRSMainUI : MonoBehaviour
{
	// Token: 0x04003E18 RID: 15896
	[SerializeField]
	private bool isFullscreen;

	// Token: 0x04003E19 RID: 15897
	[SerializeField]
	private GameObject noAimingModuleModeGO;

	// Token: 0x04003E1A RID: 15898
	[SerializeField]
	private GameObject activeModeGO;

	// Token: 0x04003E1B RID: 15899
	[SerializeField]
	private global::MLRSAmmoUI noAimingModuleAmmoUI;

	// Token: 0x04003E1C RID: 15900
	[SerializeField]
	private global::MLRSAmmoUI activeAmmoUI;

	// Token: 0x04003E1D RID: 15901
	[SerializeField]
	private global::MLRSVelocityUI velocityUI;

	// Token: 0x04003E1E RID: 15902
	[SerializeField]
	private RustText titleText;

	// Token: 0x04003E1F RID: 15903
	[SerializeField]
	private RustText usernameText;

	// Token: 0x04003E20 RID: 15904
	[SerializeField]
	private global::TokenisedPhrase readyStatus;

	// Token: 0x04003E21 RID: 15905
	[SerializeField]
	private global::TokenisedPhrase realigningStatus;

	// Token: 0x04003E22 RID: 15906
	[SerializeField]
	private global::TokenisedPhrase firingStatus;

	// Token: 0x04003E23 RID: 15907
	[SerializeField]
	private RustText statusText;

	// Token: 0x04003E24 RID: 15908
	[SerializeField]
	private global::MapView mapView;

	// Token: 0x04003E25 RID: 15909
	[SerializeField]
	private UnityEngine.UI.ScrollRectEx mapScrollRect;

	// Token: 0x04003E26 RID: 15910
	[SerializeField]
	private global::ScrollRectZoom mapScrollRectZoom;

	// Token: 0x04003E27 RID: 15911
	[SerializeField]
	private RectTransform mapBaseRect;

	// Token: 0x04003E28 RID: 15912
	[SerializeField]
	private RectTransform minRangeCircle;

	// Token: 0x04003E29 RID: 15913
	[SerializeField]
	private RectTransform targetAimRect;

	// Token: 0x04003E2A RID: 15914
	[SerializeField]
	private RectTransform trueAimRect;

	// Token: 0x04003E2B RID: 15915
	[SerializeField]
	private UnityEngine.UI.Extensions.UILineRenderer connectingLine;

	// Token: 0x04003E2C RID: 15916
	[SerializeField]
	private GameObject noTargetCirclePrefab;

	// Token: 0x04003E2D RID: 15917
	[SerializeField]
	private Transform noTargetCircleParent;

	// Token: 0x04003E2E RID: 15918
	[SerializeField]
	private global::SoundDefinition changeTargetSoundDef;

	// Token: 0x04003E2F RID: 15919
	[SerializeField]
	private global::SoundDefinition readyToFireSoundDef;
}
