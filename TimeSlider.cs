using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020011F3 RID: 4595
public class TimeSlider : MonoBehaviour
{
	// Token: 0x06006D79 RID: 28025 RVA: 0x00271FE0 File Offset: 0x002701E0
	private void Start()
	{
		this.slider = base.GetComponent<Slider>();
	}

	// Token: 0x06006D7A RID: 28026 RVA: 0x00271FF0 File Offset: 0x002701F0
	private void Update()
	{
		if (TOD_Sky.Instance == null)
		{
			return;
		}
		this.slider.value = TOD_Sky.Instance.Cycle.Hour;
	}

	// Token: 0x06006D7B RID: 28027 RVA: 0x0027201C File Offset: 0x0027021C
	public void OnValue(float f)
	{
		if (TOD_Sky.Instance == null)
		{
			return;
		}
		TOD_Sky.Instance.Cycle.Hour = f;
		TOD_Sky.Instance.UpdateAmbient();
		TOD_Sky.Instance.UpdateReflection();
		TOD_Sky.Instance.UpdateFog();
	}

	// Token: 0x0400668A RID: 26250
	private Slider slider;
}
