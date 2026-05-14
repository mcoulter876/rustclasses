using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200006D RID: 109
public class RHIBScreen : MonoBehaviour, IClientComponent
{
	// Token: 0x04000261 RID: 609
	[SerializeField]
	private UnityEngine.UI.ScrollRectEx _scrollRect;

	// Token: 0x04000262 RID: 610
	[SerializeField]
	private Image _backingImage;

	// Token: 0x04000263 RID: 611
	[SerializeField]
	private Canvas _canvas;
}
