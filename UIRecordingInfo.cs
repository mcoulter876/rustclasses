using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020010EC RID: 4332
public class UIRecordingInfo : SingletonComponent<global::UIRecordingInfo>
{
	// Token: 0x06006BA5 RID: 27557 RVA: 0x0026D2E4 File Offset: 0x0026B4E4
	private void Start()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x04006092 RID: 24722
	public RustText CountdownText;

	// Token: 0x04006093 RID: 24723
	public Slider TapeProgressSlider;

	// Token: 0x04006094 RID: 24724
	public GameObject CountdownRoot;

	// Token: 0x04006095 RID: 24725
	public GameObject RecordingRoot;

	// Token: 0x04006096 RID: 24726
	public Transform Spinner;

	// Token: 0x04006097 RID: 24727
	public float SpinSpeed = 180f;

	// Token: 0x04006098 RID: 24728
	public Image CassetteImage;
}
