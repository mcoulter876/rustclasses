using System;
using UnityEngine;

// Token: 0x0200048D RID: 1165
public class HolosightReticlePositioning : MonoBehaviour
{
	// Token: 0x17000415 RID: 1045
	// (get) Token: 0x0600396F RID: 14703 RVA: 0x0016561C File Offset: 0x0016381C
	public RectTransform rectTransform
	{
		get
		{
			return base.transform as RectTransform;
		}
	}

	// Token: 0x06003970 RID: 14704 RVA: 0x0016562C File Offset: 0x0016382C
	private void Update()
	{
		if (global::MainCamera.isValid)
		{
			this.UpdatePosition(global::MainCamera.mainCamera);
		}
	}

	// Token: 0x06003971 RID: 14705 RVA: 0x00165640 File Offset: 0x00163840
	private void UpdatePosition(Camera cam)
	{
		Vector3 position = this.aimPoint.targetPoint.transform.position;
		Vector2 vector = RectTransformUtility.WorldToScreenPoint(cam, position);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(this.rectTransform.parent as RectTransform, vector, cam, out vector);
		vector.x /= (this.rectTransform.parent as RectTransform).rect.width * 0.5f;
		vector.y /= (this.rectTransform.parent as RectTransform).rect.height * 0.5f;
		this.rectTransform.anchoredPosition = vector;
	}

	// Token: 0x04002561 RID: 9569
	public global::IronsightAimPoint aimPoint;
}
