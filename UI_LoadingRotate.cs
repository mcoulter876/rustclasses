using System;
using UnityEngine;

// Token: 0x0200003D RID: 61
public class UI_LoadingRotate : MonoBehaviour
{
	// Token: 0x060000EB RID: 235 RVA: 0x000053A4 File Offset: 0x000035A4
	public void Toggle()
	{
		this._keepRotating = !this._keepRotating;
	}

	// Token: 0x060000EC RID: 236 RVA: 0x000053B8 File Offset: 0x000035B8
	public void ContinuouslyRotate(bool state)
	{
		this._keepRotating = state;
	}

	// Token: 0x060000ED RID: 237 RVA: 0x000053C4 File Offset: 0x000035C4
	public void Update()
	{
		if (!this._keepRotating || this.RotateImage == null)
		{
			return;
		}
		this.RotateImage.transform.localEulerAngles = new Vector3(0f, 0f, this.RotateImage.localEulerAngles.z - Time.deltaTime * 500f);
	}

	// Token: 0x060000EE RID: 238 RVA: 0x00005424 File Offset: 0x00003624
	public void RotateOnce()
	{
		float z = this.RotateImage.localEulerAngles.z;
		float to = z + 360f;
		LeanTween.value(this.RotateImage.gameObject, z, to, 0.5f).setEase(LeanTweenType.linear).setOnUpdate(delegate(float angle, object obj)
		{
			Transform transform = obj as Transform;
			if (transform != null)
			{
				transform.localEulerAngles = new Vector3(0f, 0f, angle);
			}
		}, this.RotateImage);
	}

	// Token: 0x060000EF RID: 239 RVA: 0x00005494 File Offset: 0x00003694
	public void Reset()
	{
		this.RotateImage.localEulerAngles = Vector3.zero;
	}

	// Token: 0x040000B0 RID: 176
	[SerializeField]
	private Transform RotateImage;

	// Token: 0x040000B1 RID: 177
	private bool _keepRotating;
}
