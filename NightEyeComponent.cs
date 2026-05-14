using System;
using UnityEngine;

// Token: 0x020004E7 RID: 1255
public class NightEyeComponent : FacepunchBehaviour, IClientComponent
{
	// Token: 0x06003B9B RID: 15259 RVA: 0x0016D950 File Offset: 0x0016BB50
	private void OnEnable()
	{
		this.wasDayLastCheck = TOD_Sky.Instance.IsDay;
		Renderer[] array = this.nightEyes;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].gameObject.SetActive(TOD_Sky.Instance.IsNight);
		}
		base.InvokeRandomized(new Action(this.Tick), 5f, 5f, 2.5f);
	}

	// Token: 0x06003B9C RID: 15260 RVA: 0x0016D9BC File Offset: 0x0016BBBC
	private void OnDisable()
	{
		base.CancelInvoke(new Action(this.Tick));
	}

	// Token: 0x06003B9D RID: 15261 RVA: 0x0016D9D0 File Offset: 0x0016BBD0
	private void Tick()
	{
		using (TimeWarning.New("NightEyeComponent:Tick", 0))
		{
			if (this.wasDayLastCheck && TOD_Sky.Instance.IsNight)
			{
				Renderer[] array = this.nightEyes;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].gameObject.SetActive(true);
				}
			}
			else if (!this.wasDayLastCheck && TOD_Sky.Instance.IsDay)
			{
				Renderer[] array = this.nightEyes;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].gameObject.SetActive(false);
				}
			}
			this.wasDayLastCheck = TOD_Sky.Instance.IsDay;
		}
	}

	// Token: 0x040026A5 RID: 9893
	[SerializeField]
	private Renderer[] nightEyes;

	// Token: 0x040026A6 RID: 9894
	private bool wasDayLastCheck;
}
