using System;
using UnityEngine;

// Token: 0x02000587 RID: 1415
public class MusicUtil
{
	// Token: 0x06003E99 RID: 16025 RVA: 0x0017BFE8 File Offset: 0x0017A1E8
	public static double BeatsToSeconds(float tempo, float beats)
	{
		return 60.0 / (double)tempo * (double)beats;
	}

	// Token: 0x06003E9A RID: 16026 RVA: 0x0017BFFC File Offset: 0x0017A1FC
	public static double BarsToSeconds(float tempo, float bars)
	{
		return global::MusicUtil.BeatsToSeconds(tempo, bars * 4f);
	}

	// Token: 0x06003E9B RID: 16027 RVA: 0x0017C00C File Offset: 0x0017A20C
	public static int SecondsToSamples(double seconds)
	{
		return global::MusicUtil.SecondsToSamples(seconds, UnityEngine.AudioSettings.outputSampleRate);
	}

	// Token: 0x06003E9C RID: 16028 RVA: 0x0017C01C File Offset: 0x0017A21C
	public static int SecondsToSamples(double seconds, int sampleRate)
	{
		return (int)((double)sampleRate * seconds);
	}

	// Token: 0x06003E9D RID: 16029 RVA: 0x0017C024 File Offset: 0x0017A224
	public static int SecondsToSamples(float seconds)
	{
		return global::MusicUtil.SecondsToSamples(seconds, UnityEngine.AudioSettings.outputSampleRate);
	}

	// Token: 0x06003E9E RID: 16030 RVA: 0x0017C034 File Offset: 0x0017A234
	public static int SecondsToSamples(float seconds, int sampleRate)
	{
		return (int)((float)sampleRate * seconds);
	}

	// Token: 0x06003E9F RID: 16031 RVA: 0x0017C03C File Offset: 0x0017A23C
	public static int BarsToSamples(float tempo, float bars, int sampleRate)
	{
		return global::MusicUtil.SecondsToSamples(global::MusicUtil.BarsToSeconds(tempo, bars), sampleRate);
	}

	// Token: 0x06003EA0 RID: 16032 RVA: 0x0017C04C File Offset: 0x0017A24C
	public static int BarsToSamples(float tempo, float bars)
	{
		return global::MusicUtil.SecondsToSamples(global::MusicUtil.BarsToSeconds(tempo, bars));
	}

	// Token: 0x06003EA1 RID: 16033 RVA: 0x0017C05C File Offset: 0x0017A25C
	public static int BeatsToSamples(float tempo, float beats)
	{
		return global::MusicUtil.SecondsToSamples(global::MusicUtil.BeatsToSeconds(tempo, beats));
	}

	// Token: 0x06003EA2 RID: 16034 RVA: 0x0017C06C File Offset: 0x0017A26C
	public static float SecondsToBeats(float tempo, double seconds)
	{
		return tempo / 60f * (float)seconds;
	}

	// Token: 0x06003EA3 RID: 16035 RVA: 0x0017C078 File Offset: 0x0017A278
	public static float SecondsToBars(float tempo, double seconds)
	{
		return global::MusicUtil.SecondsToBeats(tempo, seconds) / 4f;
	}

	// Token: 0x06003EA4 RID: 16036 RVA: 0x0017C088 File Offset: 0x0017A288
	public static float Quantize(float position, float gridSize)
	{
		return Mathf.Round(position / gridSize) * gridSize;
	}

	// Token: 0x06003EA5 RID: 16037 RVA: 0x0017C094 File Offset: 0x0017A294
	public static float FlooredQuantize(float position, float gridSize)
	{
		return Mathf.Floor(position / gridSize) * gridSize;
	}

	// Token: 0x04002A20 RID: 10784
	public const float OneSixteenth = 0.0625f;
}
