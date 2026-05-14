using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200101F RID: 4127
public class AspectRatioGuide : MonoBehaviour
{
	// Token: 0x06006A47 RID: 27207 RVA: 0x00269688 File Offset: 0x00267888
	private void Populate()
	{
		this.aspect = global::CameraMan.GuideAspect;
		this.ratio = Mathf.Max(global::CameraMan.GuideRatio, 1f);
		this.aspectRatioFitter.aspectRatio = this.aspect / this.ratio;
		this.label.text = string.Format("{0}:{1}", this.aspect, this.ratio);
	}

	// Token: 0x06006A48 RID: 27208 RVA: 0x002696F8 File Offset: 0x002678F8
	public void Awake()
	{
		this.Populate();
	}

	// Token: 0x06006A49 RID: 27209 RVA: 0x00269700 File Offset: 0x00267900
	public void Update()
	{
		this.Populate();
	}

	// Token: 0x04005AFD RID: 23293
	public AspectRatioFitter aspectRatioFitter;

	// Token: 0x04005AFE RID: 23294
	public RustText label;

	// Token: 0x04005AFF RID: 23295
	public float aspect;

	// Token: 0x04005B00 RID: 23296
	public float ratio;
}
