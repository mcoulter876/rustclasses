using System;
using UnityEngine;

// Token: 0x02000058 RID: 88
public class PatternFireworkStar : MonoBehaviour, IClientComponent
{
	// Token: 0x0600017A RID: 378 RVA: 0x00008F20 File Offset: 0x00007120
	public void Initialize(Color color)
	{
		if (this.Pixel != null)
		{
			this.Pixel.SetActive(true);
		}
		if (this.Explosion != null)
		{
			this.Explosion.SetActive(false);
		}
		if (this.ParticleSystems != null)
		{
			foreach (ParticleSystem particleSystem in this.ParticleSystems)
			{
				if (!(particleSystem == null))
				{
					particleSystem.main.startColor = new ParticleSystem.MinMaxGradient(color);
				}
			}
		}
	}

	// Token: 0x0600017B RID: 379 RVA: 0x00008FA0 File Offset: 0x000071A0
	public void Explode()
	{
		if (this.Pixel != null)
		{
			this.Pixel.SetActive(false);
		}
		if (this.Explosion != null)
		{
			this.Explosion.SetActive(true);
		}
	}

	// Token: 0x0400017A RID: 378
	public GameObject Pixel;

	// Token: 0x0400017B RID: 379
	public GameObject Explosion;

	// Token: 0x0400017C RID: 380
	public ParticleSystem[] ParticleSystems;
}
