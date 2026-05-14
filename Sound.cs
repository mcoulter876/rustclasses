using System;
using UnityEngine;

// Token: 0x0200058F RID: 1423
public class Sound : MonoBehaviour, IClientComponent
{
	// Token: 0x17000487 RID: 1159
	// (get) Token: 0x06003EB7 RID: 16055 RVA: 0x0017C410 File Offset: 0x0017A610
	public global::SoundFade fade
	{
		get
		{
			return this._fade;
		}
	}

	// Token: 0x17000488 RID: 1160
	// (get) Token: 0x06003EB8 RID: 16056 RVA: 0x0017C418 File Offset: 0x0017A618
	public global::SoundModulation modulation
	{
		get
		{
			return this._modulation;
		}
	}

	// Token: 0x17000489 RID: 1161
	// (get) Token: 0x06003EB9 RID: 16057 RVA: 0x0017C420 File Offset: 0x0017A620
	public global::SoundOcclusion occlusion
	{
		get
		{
			return this._occlusion;
		}
	}

	// Token: 0x04002A59 RID: 10841
	public static float volumeExponent = Mathf.Log(Mathf.Sqrt(10f), 2f);

	// Token: 0x04002A5A RID: 10842
	public global::SoundDefinition definition;

	// Token: 0x04002A5B RID: 10843
	public global::SoundModifier[] modifiers;

	// Token: 0x04002A5C RID: 10844
	public global::SoundSource soundSource;

	// Token: 0x04002A5D RID: 10845
	public AudioSource[] audioSources = new AudioSource[2];

	// Token: 0x04002A5E RID: 10846
	[SerializeField]
	private global::SoundFade _fade;

	// Token: 0x04002A5F RID: 10847
	[SerializeField]
	private global::SoundModulation _modulation;

	// Token: 0x04002A60 RID: 10848
	[SerializeField]
	private global::SoundOcclusion _occlusion;
}
