using System;
using System.Globalization;
using Rust;
using Rust.UI;
using UnityEngine;
using UnityEngine.Events;

// Token: 0x020011E8 RID: 4584
public class SliderCookie : MonoBehaviour
{
	// Token: 0x06006D5B RID: 27995 RVA: 0x00271B40 File Offset: 0x0026FD40
	public void OnEnable()
	{
		RustSlider rustSlider;
		if (base.TryGetComponent<RustSlider>(out rustSlider))
		{
			float num2;
			float num = float.TryParse(PlayerPrefs.GetString("SliderCookie_" + base.name), NumberStyles.Float, CultureInfo.InvariantCulture, out num2) ? num2 : rustSlider.ValueInternal;
			rustSlider.ValueInternal = num + 1f;
			rustSlider.Value = num;
			rustSlider.OnChanged.AddListener(new UnityAction<float>(this.OnSliderChanged));
		}
	}

	// Token: 0x06006D5C RID: 27996 RVA: 0x00271BB4 File Offset: 0x0026FDB4
	public void OnDisable()
	{
		if (Rust.Application.isQuitting)
		{
			return;
		}
		RustSlider rustSlider;
		if (base.TryGetComponent<RustSlider>(out rustSlider))
		{
			rustSlider.OnChanged.RemoveListener(new UnityAction<float>(this.OnSliderChanged));
		}
	}

	// Token: 0x06006D5D RID: 27997 RVA: 0x00271BEC File Offset: 0x0026FDEC
	private void OnSliderChanged(float v)
	{
		PlayerPrefs.SetString("SliderCookie_" + base.name, v.ToString(CultureInfo.InvariantCulture));
	}
}
