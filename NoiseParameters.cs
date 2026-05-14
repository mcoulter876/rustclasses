using System;

// Token: 0x02000D49 RID: 3401
[Serializable]
public struct NoiseParameters
{
	// Token: 0x06005F89 RID: 24457 RVA: 0x0021D9A0 File Offset: 0x0021BBA0
	public NoiseParameters(int octaves, float frequency, float amplitude, float offset)
	{
		this.Octaves = octaves;
		this.Frequency = frequency;
		this.Amplitude = amplitude;
		this.Offset = offset;
	}

	// Token: 0x04004E58 RID: 20056
	public int Octaves;

	// Token: 0x04004E59 RID: 20057
	public float Frequency;

	// Token: 0x04004E5A RID: 20058
	public float Amplitude;

	// Token: 0x04004E5B RID: 20059
	public float Offset;
}
