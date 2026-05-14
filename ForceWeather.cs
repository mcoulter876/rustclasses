using System;
using UnityEngine;
using UnityEngine.UI;

namespace Rust.UI.Utility
{
	// Token: 0x02001924 RID: 6436
	[RequireComponent(typeof(Toggle))]
	internal class ForceWeather : MonoBehaviour
	{
		// Token: 0x060093E4 RID: 37860 RVA: 0x003496B0 File Offset: 0x003478B0
		public void OnEnable()
		{
			this.component = base.GetComponent<Toggle>();
		}

		// Token: 0x060093E5 RID: 37861 RVA: 0x003496C0 File Offset: 0x003478C0
		public void Update()
		{
			if (SingletonComponent<global::Climate>.Instance == null)
			{
				return;
			}
			if (this.Rain)
			{
				SingletonComponent<global::Climate>.Instance.Overrides.Rain = Mathf.MoveTowards(SingletonComponent<global::Climate>.Instance.Overrides.Rain, (float)(this.component.isOn ? 1 : 0), Time.deltaTime / 2f);
			}
			if (this.Fog)
			{
				SingletonComponent<global::Climate>.Instance.Overrides.Fog = Mathf.MoveTowards(SingletonComponent<global::Climate>.Instance.Overrides.Fog, (float)(this.component.isOn ? 1 : 0), Time.deltaTime / 2f);
			}
			if (this.Wind)
			{
				SingletonComponent<global::Climate>.Instance.Overrides.Wind = Mathf.MoveTowards(SingletonComponent<global::Climate>.Instance.Overrides.Wind, (float)(this.component.isOn ? 1 : 0), Time.deltaTime / 2f);
			}
			if (this.Clouds)
			{
				SingletonComponent<global::Climate>.Instance.Overrides.Clouds = Mathf.MoveTowards(SingletonComponent<global::Climate>.Instance.Overrides.Clouds, (float)(this.component.isOn ? 1 : 0), Time.deltaTime / 2f);
			}
		}

		// Token: 0x04008D9B RID: 36251
		private Toggle component;

		// Token: 0x04008D9C RID: 36252
		public bool Rain;

		// Token: 0x04008D9D RID: 36253
		public bool Fog;

		// Token: 0x04008D9E RID: 36254
		public bool Wind;

		// Token: 0x04008D9F RID: 36255
		public bool Clouds;
	}
}
