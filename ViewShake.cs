using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200069C RID: 1692
public class ViewShake
{
	// Token: 0x170004BC RID: 1212
	// (get) Token: 0x0600416F RID: 16751 RVA: 0x0018A354 File Offset: 0x00188554
	// (set) Token: 0x06004170 RID: 16752 RVA: 0x0018A35C File Offset: 0x0018855C
	public Vector3 PositionOffset { get; protected set; }

	// Token: 0x170004BD RID: 1213
	// (get) Token: 0x06004171 RID: 16753 RVA: 0x0018A368 File Offset: 0x00188568
	// (set) Token: 0x06004172 RID: 16754 RVA: 0x0018A370 File Offset: 0x00188570
	public Vector3 AnglesOffset { get; protected set; }

	// Token: 0x06004173 RID: 16755 RVA: 0x0018A37C File Offset: 0x0018857C
	public void AddShake(float amplitude, float frequency, float duration)
	{
		this.Entries.Add(new global::ViewShake.ShakeParameters
		{
			amplitude = amplitude,
			frequency = Mathf.Max(frequency, 0.01f),
			duration = duration,
			endTime = Time.time + duration,
			nextShake = 0f,
			angle = 0f,
			infinite = (duration <= 0f)
		});
	}

	// Token: 0x06004174 RID: 16756 RVA: 0x0018A3EC File Offset: 0x001885EC
	public void Update()
	{
		Vector3 a = Vector3.zero;
		Vector3 zero = Vector3.zero;
		this.Entries.RemoveAll((global::ViewShake.ShakeParameters i) => !i.infinite && Time.time > i.endTime);
		foreach (global::ViewShake.ShakeParameters shakeParameters in this.Entries)
		{
			if (Time.time > shakeParameters.nextShake)
			{
				shakeParameters.nextShake = Time.time + 1f / shakeParameters.frequency;
				shakeParameters.offset = new Vector3(UnityEngine.Random.Range(-shakeParameters.amplitude, shakeParameters.amplitude), UnityEngine.Random.Range(-shakeParameters.amplitude, shakeParameters.amplitude), UnityEngine.Random.Range(-shakeParameters.amplitude, shakeParameters.amplitude));
				shakeParameters.angle = UnityEngine.Random.Range(-shakeParameters.amplitude * 0.25f, shakeParameters.amplitude * 0.25f);
			}
			float num = 0f;
			float num2 = shakeParameters.infinite ? 1f : ((shakeParameters.endTime - Time.time) / shakeParameters.duration);
			if (num2 != 0f)
			{
				num = shakeParameters.frequency / num2;
			}
			num2 *= num2;
			float f = Time.time * num;
			num2 *= Mathf.Sin(f);
			a += shakeParameters.offset * num2;
			zero.z += shakeParameters.angle * num2;
			if (!shakeParameters.infinite)
			{
				shakeParameters.amplitude -= shakeParameters.amplitude * Time.deltaTime / (shakeParameters.duration * shakeParameters.frequency);
			}
		}
		this.PositionOffset = a * 0.01f;
		this.AnglesOffset = zero;
	}

	// Token: 0x06004175 RID: 16757 RVA: 0x0018A5D8 File Offset: 0x001887D8
	public void Stop()
	{
		this.Entries.Clear();
		this.PositionOffset = Vector3.zero;
		this.AnglesOffset = Vector3.zero;
	}

	// Token: 0x04002EE3 RID: 12003
	protected List<global::ViewShake.ShakeParameters> Entries = new List<global::ViewShake.ShakeParameters>();

	// Token: 0x0200069D RID: 1693
	protected class ShakeParameters
	{
		// Token: 0x04002EE4 RID: 12004
		public float endTime;

		// Token: 0x04002EE5 RID: 12005
		public float duration;

		// Token: 0x04002EE6 RID: 12006
		public float amplitude;

		// Token: 0x04002EE7 RID: 12007
		public float frequency;

		// Token: 0x04002EE8 RID: 12008
		public float nextShake;

		// Token: 0x04002EE9 RID: 12009
		public float angle;

		// Token: 0x04002EEA RID: 12010
		public Vector3 offset;

		// Token: 0x04002EEB RID: 12011
		public bool infinite;
	}
}
