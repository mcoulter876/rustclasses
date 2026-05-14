using System;
using System.Collections.Generic;
using Rust;
using UnityEngine;

// Token: 0x02000724 RID: 1828
public abstract class BaseScreenShake : MonoBehaviour
{
	// Token: 0x06004395 RID: 17301 RVA: 0x00195D04 File Offset: 0x00193F04
	public static void Apply(Camera cam, global::BaseViewModel vm)
	{
		global::CachedTransform<Camera> cachedTransform = new global::CachedTransform<Camera>(cam);
		global::CachedTransform<global::BaseViewModel> cachedTransform2 = new global::CachedTransform<global::BaseViewModel>(vm);
		for (int i = 0; i < global::BaseScreenShake.list.Count; i++)
		{
			global::BaseScreenShake.list[i].Run(ref cachedTransform, ref cachedTransform2);
		}
		cachedTransform.Apply();
		cachedTransform2.Apply();
	}

	// Token: 0x06004396 RID: 17302 RVA: 0x00195D58 File Offset: 0x00193F58
	protected void OnEnable()
	{
		global::BaseScreenShake.list.Add(this);
		this.timeTaken = 0f;
		this.Setup();
	}

	// Token: 0x06004397 RID: 17303 RVA: 0x00195D78 File Offset: 0x00193F78
	protected void OnDisable()
	{
		if (Rust.Application.isQuitting)
		{
			return;
		}
		global::BaseScreenShake.list.Remove(this);
	}

	// Token: 0x06004398 RID: 17304 RVA: 0x00195D90 File Offset: 0x00193F90
	public void Run(ref global::CachedTransform<Camera> cam, ref global::CachedTransform<global::BaseViewModel> vm)
	{
		if (this.timeTaken > this.length)
		{
			return;
		}
		if (Time.frameCount != this.currentFrame)
		{
			this.timeTaken += Time.deltaTime;
			this.currentFrame = Time.frameCount;
		}
		float delta = Mathf.InverseLerp(0f, this.length, this.timeTaken);
		this.Run(delta, ref cam, ref vm);
	}

	// Token: 0x06004399 RID: 17305
	public abstract void Setup();

	// Token: 0x0600439A RID: 17306
	public abstract void Run(float delta, ref global::CachedTransform<Camera> cam, ref global::CachedTransform<global::BaseViewModel> vm);

	// Token: 0x0400310D RID: 12557
	public static List<global::BaseScreenShake> list = new List<global::BaseScreenShake>();

	// Token: 0x0400310E RID: 12558
	internal static float punchFadeScale = 0f;

	// Token: 0x0400310F RID: 12559
	internal static float bobScale = 0f;

	// Token: 0x04003110 RID: 12560
	internal static float animPunchMagnitude = 10f;

	// Token: 0x04003111 RID: 12561
	internal static AnimationCurve InverseCurve = AnimationCurve.Linear(0f, 1f, 1f, 0.05f);

	// Token: 0x04003112 RID: 12562
	public float length = 2f;

	// Token: 0x04003113 RID: 12563
	internal float timeTaken;

	// Token: 0x04003114 RID: 12564
	private int currentFrame = -1;
}
