using System;

// Token: 0x02000D48 RID: 3400
public static class Noise
{
	// Token: 0x06005F78 RID: 24440 RVA: 0x0021D84C File Offset: 0x0021BA4C
	public static float SimplexSigned(float x)
	{
		return global::NativeNoise.Simplex1D(x);
	}

	// Token: 0x06005F79 RID: 24441 RVA: 0x0021D854 File Offset: 0x0021BA54
	public static float SimplexSigned(float x, float y)
	{
		return global::NativeNoise.Simplex2D(x, y);
	}

	// Token: 0x06005F7A RID: 24442 RVA: 0x0021D860 File Offset: 0x0021BA60
	public static float SimplexUnsigned(float x)
	{
		return global::NativeNoise.Simplex1D(x) * 0.5f + 1f;
	}

	// Token: 0x06005F7B RID: 24443 RVA: 0x0021D874 File Offset: 0x0021BA74
	public static float SimplexUnsigned(float x, float y)
	{
		return global::NativeNoise.Simplex2D(x, y) * 0.5f + 1f;
	}

	// Token: 0x06005F7C RID: 24444 RVA: 0x0021D88C File Offset: 0x0021BA8C
	public static float Turbulence(float x, float y, int octaves = 1, float frequency = 1f, float amplitude = 1f, float lacunarity = 2f, float gain = 0.5f)
	{
		return global::NativeNoise.Turbulence(x, y, octaves, frequency, amplitude, lacunarity, gain);
	}

	// Token: 0x06005F7D RID: 24445 RVA: 0x0021D8A0 File Offset: 0x0021BAA0
	public static float Billow(float x, float y, int octaves = 1, float frequency = 1f, float amplitude = 1f, float lacunarity = 2f, float gain = 0.5f)
	{
		return global::NativeNoise.Billow(x, y, octaves, frequency, amplitude, lacunarity, gain);
	}

	// Token: 0x06005F7E RID: 24446 RVA: 0x0021D8B4 File Offset: 0x0021BAB4
	public static float Ridge(float x, float y, int octaves = 1, float frequency = 1f, float amplitude = 1f, float lacunarity = 2f, float gain = 0.5f)
	{
		return global::NativeNoise.Ridge(x, y, octaves, frequency, amplitude, lacunarity, gain);
	}

	// Token: 0x06005F7F RID: 24447 RVA: 0x0021D8C8 File Offset: 0x0021BAC8
	public static float Sharp(float x, float y, int octaves = 1, float frequency = 1f, float amplitude = 1f, float lacunarity = 2f, float gain = 0.5f)
	{
		return global::NativeNoise.Sharp(x, y, octaves, frequency, amplitude, lacunarity, gain);
	}

	// Token: 0x06005F80 RID: 24448 RVA: 0x0021D8DC File Offset: 0x0021BADC
	public static float TurbulenceIQ(float x, float y, int octaves = 1, float frequency = 1f, float amplitude = 1f, float lacunarity = 2f, float gain = 0.5f)
	{
		return global::NativeNoise.TurbulenceIQ(x, y, octaves, frequency, amplitude, lacunarity, gain);
	}

	// Token: 0x06005F81 RID: 24449 RVA: 0x0021D8F0 File Offset: 0x0021BAF0
	public static float BillowIQ(float x, float y, int octaves = 1, float frequency = 1f, float amplitude = 1f, float lacunarity = 2f, float gain = 0.5f)
	{
		return global::NativeNoise.BillowIQ(x, y, octaves, frequency, amplitude, lacunarity, gain);
	}

	// Token: 0x06005F82 RID: 24450 RVA: 0x0021D904 File Offset: 0x0021BB04
	public static float RidgeIQ(float x, float y, int octaves = 1, float frequency = 1f, float amplitude = 1f, float lacunarity = 2f, float gain = 0.5f)
	{
		return global::NativeNoise.RidgeIQ(x, y, octaves, frequency, amplitude, lacunarity, gain);
	}

	// Token: 0x06005F83 RID: 24451 RVA: 0x0021D918 File Offset: 0x0021BB18
	public static float SharpIQ(float x, float y, int octaves = 1, float frequency = 1f, float amplitude = 1f, float lacunarity = 2f, float gain = 0.5f)
	{
		return global::NativeNoise.SharpIQ(x, y, octaves, frequency, amplitude, lacunarity, gain);
	}

	// Token: 0x06005F84 RID: 24452 RVA: 0x0021D92C File Offset: 0x0021BB2C
	public static float TurbulenceWarp(float x, float y, int octaves = 1, float frequency = 1f, float amplitude = 1f, float lacunarity = 2f, float gain = 0.5f, float warp = 0.25f)
	{
		return global::NativeNoise.TurbulenceWarp(x, y, octaves, frequency, amplitude, lacunarity, gain, warp);
	}

	// Token: 0x06005F85 RID: 24453 RVA: 0x0021D940 File Offset: 0x0021BB40
	public static float BillowWarp(float x, float y, int octaves = 1, float frequency = 1f, float amplitude = 1f, float lacunarity = 2f, float gain = 0.5f, float warp = 0.25f)
	{
		return global::NativeNoise.BillowWarp(x, y, octaves, frequency, amplitude, lacunarity, gain, warp);
	}

	// Token: 0x06005F86 RID: 24454 RVA: 0x0021D954 File Offset: 0x0021BB54
	public static float RidgeWarp(float x, float y, int octaves = 1, float frequency = 1f, float amplitude = 1f, float lacunarity = 2f, float gain = 0.5f, float warp = 0.25f)
	{
		return global::NativeNoise.RidgeWarp(x, y, octaves, frequency, amplitude, lacunarity, gain, warp);
	}

	// Token: 0x06005F87 RID: 24455 RVA: 0x0021D968 File Offset: 0x0021BB68
	public static float SharpWarp(float x, float y, int octaves = 1, float frequency = 1f, float amplitude = 1f, float lacunarity = 2f, float gain = 0.5f, float warp = 0.25f)
	{
		return global::NativeNoise.SharpWarp(x, y, octaves, frequency, amplitude, lacunarity, gain, warp);
	}

	// Token: 0x06005F88 RID: 24456 RVA: 0x0021D97C File Offset: 0x0021BB7C
	public static float Jordan(float x, float y, int octaves = 1, float frequency = 1f, float amplitude = 1f, float lacunarity = 2f, float gain = 0.5f, float warp = 1f, float damp = 1f, float damp_scale = 1f)
	{
		return global::NativeNoise.Jordan(x, y, octaves, frequency, amplitude, lacunarity, gain, warp, damp, damp_scale);
	}

	// Token: 0x04004E56 RID: 20054
	public const float MIN = -1000000f;

	// Token: 0x04004E57 RID: 20055
	public const float MAX = 1000000f;
}
