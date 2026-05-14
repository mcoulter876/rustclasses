using System;
using ConVar;
using UnityEngine;

// Token: 0x02000690 RID: 1680
[ExecuteAlways]
public class SunSettings : MonoBehaviour, IClientComponent
{
	// Token: 0x06004155 RID: 16725 RVA: 0x001898A4 File Offset: 0x00187AA4
	private void OnEnable()
	{
		this.light = base.GetComponent<Light>();
	}

	// Token: 0x06004156 RID: 16726 RVA: 0x001898B4 File Offset: 0x00187AB4
	private void Update()
	{
		if (Application.isPlaying)
		{
			LightShadows lightShadows = (LightShadows)Mathf.Clamp(ConVar.Graphics.shadowmode, 1, 2);
			if (this.light.shadows != lightShadows)
			{
				this.light.shadows = lightShadows;
			}
		}
		if (this.light != null)
		{
			Shader.SetGlobalColor(global::SunSettings.mainLightColorId, this.light.color.linear * this.light.intensity);
			Shader.SetGlobalVector(global::SunSettings.mainLightDirectionId, this.light.transform.forward);
		}
	}

	// Token: 0x04002ECA RID: 11978
	private static readonly int mainLightDirectionId = Shader.PropertyToID("_MainLightDir");

	// Token: 0x04002ECB RID: 11979
	private static readonly int mainLightColorId = Shader.PropertyToID("_MainLightColor");

	// Token: 0x04002ECC RID: 11980
	private Light light;
}
