using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02001266 RID: 4710
public class ParticleSystemContainer : MonoBehaviour, IPrefabPreProcess
{
	// Token: 0x06006E8C RID: 28300 RVA: 0x00274D78 File Offset: 0x00272F78
	public void Play()
	{
	}

	// Token: 0x06006E8D RID: 28301 RVA: 0x00274D7C File Offset: 0x00272F7C
	public void Pause()
	{
	}

	// Token: 0x06006E8E RID: 28302 RVA: 0x00274D80 File Offset: 0x00272F80
	public void Stop()
	{
	}

	// Token: 0x06006E8F RID: 28303 RVA: 0x00274D84 File Offset: 0x00272F84
	public void Clear()
	{
	}

	// Token: 0x06006E90 RID: 28304 RVA: 0x00274D88 File Offset: 0x00272F88
	private void SetLights(bool on)
	{
		Light[] componentsInChildren;
		global::LightEx[] componentsInChildren2;
		if (this.precached)
		{
			componentsInChildren = this.lights;
			componentsInChildren2 = this.lightExs;
		}
		else
		{
			componentsInChildren = base.GetComponentsInChildren<Light>();
			componentsInChildren2 = base.GetComponentsInChildren<global::LightEx>();
		}
		global::LightEx[] array = componentsInChildren2;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].enabled = on;
		}
		Light[] array2 = componentsInChildren;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].enabled = on;
		}
	}

	// Token: 0x1700088E RID: 2190
	// (get) Token: 0x06006E91 RID: 28305 RVA: 0x00274DF0 File Offset: 0x00272FF0
	bool IPrefabPreProcess.CanRunDuringBundling
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06006E92 RID: 28306 RVA: 0x00274DF4 File Offset: 0x00272FF4
	public void PreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		if (this.precached && clientside)
		{
			List<global::ParticleSystemContainer.ParticleSystemGroup> list = new List<global::ParticleSystemContainer.ParticleSystemGroup>();
			foreach (ParticleSystem particleSystem in base.GetComponentsInChildren<ParticleSystem>())
			{
				global::LODComponentParticleSystem[] components = particleSystem.GetComponents<global::LODComponentParticleSystem>();
				global::ParticleSystemContainer.ParticleSystemGroup item = new global::ParticleSystemContainer.ParticleSystemGroup
				{
					system = particleSystem,
					lodComponents = components
				};
				list.Add(item);
			}
			this.particleGroups = list.ToArray();
			if (this.includeLights)
			{
				this.lights = base.GetComponentsInChildren<Light>();
				this.lightExs = base.GetComponentsInChildren<global::LightEx>();
			}
		}
	}

	// Token: 0x06006E93 RID: 28307 RVA: 0x00274E84 File Offset: 0x00273084
	public bool IsPlaying()
	{
		global::ParticleSystemContainer.ParticleSystemGroup[] array = this.particleGroups;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].system.isPlaying)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x040067FD RID: 26621
	public bool precached;

	// Token: 0x040067FE RID: 26622
	public bool includeLights;

	// Token: 0x040067FF RID: 26623
	[SerializeField]
	[HideInInspector]
	private global::ParticleSystemContainer.ParticleSystemGroup[] particleGroups;

	// Token: 0x04006800 RID: 26624
	[SerializeField]
	[HideInInspector]
	private Light[] lights;

	// Token: 0x04006801 RID: 26625
	[SerializeField]
	[HideInInspector]
	private global::LightEx[] lightExs;

	// Token: 0x02001267 RID: 4711
	[Serializable]
	public struct ParticleSystemGroup
	{
		// Token: 0x04006802 RID: 26626
		public ParticleSystem system;

		// Token: 0x04006803 RID: 26627
		public global::LODComponentParticleSystem[] lodComponents;
	}
}
