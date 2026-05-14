using System;
using UnityEngine;

// Token: 0x02000717 RID: 1815
public class Muzzleflash_AlphaRandom : MonoBehaviour
{
	// Token: 0x06004373 RID: 17267 RVA: 0x0019537C File Offset: 0x0019357C
	private void Start()
	{
	}

	// Token: 0x06004374 RID: 17268 RVA: 0x00195380 File Offset: 0x00193580
	private void OnEnable()
	{
		this.gck[0].color = Color.white;
		this.gck[0].time = 0f;
		this.gck[1].color = Color.white;
		this.gck[1].time = 0.6f;
		this.gck[2].color = Color.black;
		this.gck[2].time = 0.75f;
		float alpha = UnityEngine.Random.Range(0.2f, 0.85f);
		this.gak[0].alpha = alpha;
		this.gak[0].time = 0f;
		this.gak[1].alpha = alpha;
		this.gak[1].time = 0.45f;
		this.gak[2].alpha = 0f;
		this.gak[2].time = 0.5f;
		this.grad.SetKeys(this.gck, this.gak);
		foreach (ParticleSystem particleSystem in this.muzzleflashParticles)
		{
			if (particleSystem == null)
			{
				Debug.LogWarning("Muzzleflash_AlphaRandom : null particle system in " + base.gameObject.name);
			}
			else
			{
				particleSystem.colorOverLifetime.color = this.grad;
			}
		}
	}

	// Token: 0x040030CA RID: 12490
	public ParticleSystem[] muzzleflashParticles;

	// Token: 0x040030CB RID: 12491
	private Gradient grad = new Gradient();

	// Token: 0x040030CC RID: 12492
	private GradientColorKey[] gck = new GradientColorKey[3];

	// Token: 0x040030CD RID: 12493
	private GradientAlphaKey[] gak = new GradientAlphaKey[3];
}
