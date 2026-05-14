using System;
using UnityEngine;

// Token: 0x020012FD RID: 4861
public class flamethrowerFire : MonoBehaviour
{
	// Token: 0x06007115 RID: 28949 RVA: 0x0027FDA4 File Offset: 0x0027DFA4
	public void PilotLightOn()
	{
		this.pilotLightFX.enableEmission = true;
		this.SetFlameStatus(false);
	}

	// Token: 0x06007116 RID: 28950 RVA: 0x0027FDBC File Offset: 0x0027DFBC
	public void SetFlameStatus(bool status)
	{
		ParticleSystem[] array = this.flameFX;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].enableEmission = status;
		}
	}

	// Token: 0x06007117 RID: 28951 RVA: 0x0027FDE8 File Offset: 0x0027DFE8
	public void ShutOff()
	{
		this.pilotLightFX.enableEmission = false;
		this.SetFlameStatus(false);
	}

	// Token: 0x06007118 RID: 28952 RVA: 0x0027FE00 File Offset: 0x0027E000
	public void FlameOn()
	{
		this.pilotLightFX.enableEmission = false;
		this.SetFlameStatus(true);
	}

	// Token: 0x06007119 RID: 28953 RVA: 0x0027FE18 File Offset: 0x0027E018
	private void Start()
	{
		this.previousflameState = (this.flameState = global::flamethrowerState.OFF);
		this.ShutOff();
	}

	// Token: 0x0600711A RID: 28954 RVA: 0x0027FE3C File Offset: 0x0027E03C
	private void Update()
	{
		if (this.previousflameState != this.flameState)
		{
			switch (this.flameState)
			{
			case global::flamethrowerState.OFF:
				this.ShutOff();
				break;
			case global::flamethrowerState.PILOT_LIGHT:
				this.PilotLightOn();
				break;
			case global::flamethrowerState.FLAME_ON:
				this.FlameOn();
				break;
			}
			this.previousflameState = this.flameState;
			this.jet.SetOn(this.flameState == global::flamethrowerState.FLAME_ON);
		}
	}

	// Token: 0x0400698E RID: 27022
	public ParticleSystem pilotLightFX;

	// Token: 0x0400698F RID: 27023
	public ParticleSystem[] flameFX;

	// Token: 0x04006990 RID: 27024
	public global::FlameJet jet;

	// Token: 0x04006991 RID: 27025
	public AudioSource oneShotSound;

	// Token: 0x04006992 RID: 27026
	public AudioSource loopSound;

	// Token: 0x04006993 RID: 27027
	public AudioClip pilotlightIdle;

	// Token: 0x04006994 RID: 27028
	public AudioClip flameLoop;

	// Token: 0x04006995 RID: 27029
	public AudioClip flameStart;

	// Token: 0x04006996 RID: 27030
	public global::flamethrowerState flameState;

	// Token: 0x04006997 RID: 27031
	private global::flamethrowerState previousflameState;
}
