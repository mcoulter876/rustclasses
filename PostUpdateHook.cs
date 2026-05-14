using System;
using System.Collections;
using Facepunch.Rust.Profiling;
using UnityEngine;

// Token: 0x02001270 RID: 4720
[DisallowMultipleComponent]
public class PostUpdateHook : MonoBehaviour
{
	// Token: 0x06006EAB RID: 28331 RVA: 0x002753C0 File Offset: 0x002735C0
	private void Update()
	{
		Action onUpdate = global::PostUpdateHook.OnUpdate;
		if (onUpdate != null)
		{
			onUpdate();
		}
		Facepunch.Rust.Profiling.RuntimeProfiler.Update();
	}

	// Token: 0x06006EAC RID: 28332 RVA: 0x002753D8 File Offset: 0x002735D8
	private void LateUpdate()
	{
		Action onLateUpdate = global::PostUpdateHook.OnLateUpdate;
		if (onLateUpdate == null)
		{
			return;
		}
		onLateUpdate();
	}

	// Token: 0x06006EAD RID: 28333 RVA: 0x002753EC File Offset: 0x002735EC
	private void FixedUpdate()
	{
		Action onFixedUpdate = global::PostUpdateHook.OnFixedUpdate;
		if (onFixedUpdate == null)
		{
			return;
		}
		onFixedUpdate();
	}

	// Token: 0x06006EAE RID: 28334 RVA: 0x00275400 File Offset: 0x00273600
	private void Start()
	{
		base.StartCoroutine(this.EndOfFrameRoutine());
	}

	// Token: 0x06006EAF RID: 28335 RVA: 0x00275410 File Offset: 0x00273610
	private IEnumerator EndOfFrameRoutine()
	{
		while (Application.isPlaying)
		{
			yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
			Action endOfFrame = global::PostUpdateHook.EndOfFrame;
			if (endOfFrame != null)
			{
				endOfFrame();
			}
		}
		yield break;
	}

	// Token: 0x04006819 RID: 26649
	public static Action OnUpdate;

	// Token: 0x0400681A RID: 26650
	public static Action OnLateUpdate;

	// Token: 0x0400681B RID: 26651
	public static Action OnFixedUpdate;

	// Token: 0x0400681C RID: 26652
	public static Action EndOfFrame;
}
