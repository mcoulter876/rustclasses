using System;
using UnityEngine;

// Token: 0x02000718 RID: 1816
public class MuzzleFlash_Flamelet : MonoBehaviour
{
	// Token: 0x06004376 RID: 17270 RVA: 0x00195538 File Offset: 0x00193738
	private void OnEnable()
	{
		this.flameletParticle.shape.angle = (float)UnityEngine.Random.Range(6, 13);
		float num = UnityEngine.Random.Range(7f, 9f);
		this.flameletParticle.startSpeed = UnityEngine.Random.Range(2.5f, num);
		this.flameletParticle.startSize = UnityEngine.Random.Range(0.05f, num * 0.015f);
	}

	// Token: 0x040030CE RID: 12494
	public ParticleSystem flameletParticle;
}
