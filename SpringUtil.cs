using System;
using UnityEngine;

// Token: 0x02000FF0 RID: 4080
public class SpringUtil
{
	// Token: 0x06006A07 RID: 27143 RVA: 0x002691C0 File Offset: 0x002673C0
	public static void SimpleDampedSpring(ref Vector3 val, ref Vector3 velocity, Vector3 targetValue, float dampening, float frequency, float delta)
	{
		global::SpringUtil.SimpleDampedSpring(ref val.x, ref velocity.x, targetValue.x, dampening, frequency, delta);
		global::SpringUtil.SimpleDampedSpring(ref val.y, ref velocity.y, targetValue.y, dampening, frequency, delta);
		global::SpringUtil.SimpleDampedSpring(ref val.z, ref velocity.z, targetValue.z, dampening, frequency, delta);
	}

	// Token: 0x06006A08 RID: 27144 RVA: 0x00269224 File Offset: 0x00267424
	public static void SimpleDampedSpring(ref float val, ref float velocity, float targetValue, float dampening, float frequency, float delta)
	{
		float num = 1f + 2f * delta * dampening * frequency;
		float num2 = frequency * frequency;
		float num3 = delta * num2;
		float num4 = delta * num3;
		float num5 = 1f / (num + num4);
		float num6 = num * val + delta * velocity + num4 * targetValue;
		float num7 = velocity + num3 * (targetValue - val);
		val = num6 * num5;
		velocity = num7 * num5;
	}

	// Token: 0x06006A09 RID: 27145 RVA: 0x0026928C File Offset: 0x0026748C
	public static void DampedSpring(ref float val, ref float velocity, float targetValue, float reductionAmount, float reductionDuration, float frequency, float delta)
	{
		float num = global::SpringUtil.FrequencyInHertz(frequency);
		float dampening = global::SpringUtil.DampeningInDuration(reductionAmount, reductionDuration, num);
		global::SpringUtil.SimpleDampedSpring(ref val, ref velocity, targetValue, dampening, num, delta);
	}

	// Token: 0x06006A0A RID: 27146 RVA: 0x002692B8 File Offset: 0x002674B8
	public static void DampedSpring(ref Vector3 val, ref Vector3 velocity, Vector3 targetValue, float reductionAmount, float reductionDuration, float frequency, float delta)
	{
		float num = global::SpringUtil.FrequencyInHertz(frequency);
		float dampening = global::SpringUtil.DampeningInDuration(reductionAmount, reductionDuration, num);
		global::SpringUtil.SimpleDampedSpring(ref val.x, ref velocity.x, targetValue.x, dampening, num, delta);
		global::SpringUtil.SimpleDampedSpring(ref val.y, ref velocity.y, targetValue.y, dampening, num, delta);
		global::SpringUtil.SimpleDampedSpring(ref val.z, ref velocity.z, targetValue.z, dampening, num, delta);
	}

	// Token: 0x06006A0B RID: 27147 RVA: 0x00269328 File Offset: 0x00267528
	private static float FrequencyInHertz(float rawFrequency)
	{
		return 6.2831855f * rawFrequency;
	}

	// Token: 0x06006A0C RID: 27148 RVA: 0x00269334 File Offset: 0x00267534
	private static float DampeningInDuration(float reductionRate, float duration, float freqHertz)
	{
		float num = Mathf.Log(reductionRate);
		float num2 = freqHertz * -duration;
		return num / num2;
	}
}
