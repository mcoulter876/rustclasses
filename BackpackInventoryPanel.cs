using System;
using UnityEngine;

// Token: 0x020010F4 RID: 4340
public class BackpackInventoryPanel : MonoBehaviour
{
	// Token: 0x040060CF RID: 24783
	private global::ItemIcon icon;

	// Token: 0x040060D0 RID: 24784
	public GameObject[] ShowWhenSelected;

	// Token: 0x040060D1 RID: 24785
	public GameObject[] HideWhenSelected;

	// Token: 0x040060D2 RID: 24786
	public Vector3 BackpackTargetRotation = new Vector3(0f, 0f, 0f);

	// Token: 0x040060D3 RID: 24787
	public Vector3 BackpackTargetUIShift = new Vector2(160f, 0f);

	// Token: 0x040060D4 RID: 24788
	public AnimationCurve BackpackModelRotateCurve;

	// Token: 0x040060D5 RID: 24789
	public AnimationCurve BackpackUIShiftCurve;

	// Token: 0x040060D6 RID: 24790
	public AnimationCurve BackpackTransparencyCurve;

	// Token: 0x040060D7 RID: 24791
	public AnimationCurve FadeOutWhenOpenCurve;

	// Token: 0x040060D8 RID: 24792
	public float OpenScale = 1f;

	// Token: 0x040060D9 RID: 24793
	public float CloseScale = 1f;

	// Token: 0x040060DA RID: 24794
	public float BackpackAlphaActiveThreshold = 1f;

	// Token: 0x040060DB RID: 24795
	public RectTransform PreviewModelRectTransform;

	// Token: 0x040060DC RID: 24796
	public CanvasGroup BackpackInventoryCanvas;

	// Token: 0x040060DD RID: 24797
	public CanvasGroup[] FadeOutWhenOpen;
}
