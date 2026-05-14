using System;
using UnityEngine;

// Token: 0x0200128E RID: 4750
public static class ParticleSystemEx
{
	// Token: 0x06006F19 RID: 28441 RVA: 0x00276E70 File Offset: 0x00275070
	public static void SetPlayingState(this ParticleSystem ps, bool play)
	{
		if (ps == null)
		{
			return;
		}
		if (play && !ps.isPlaying)
		{
			ps.Play();
			return;
		}
		if (!play && ps.isPlaying)
		{
			ps.Stop();
		}
	}

	// Token: 0x06006F1A RID: 28442 RVA: 0x00276EA0 File Offset: 0x002750A0
	public static void SetEmitterState(this ParticleSystem ps, bool enable)
	{
		if (enable != ps.emission.enabled)
		{
			ps.emission.enabled = enable;
		}
	}
}
