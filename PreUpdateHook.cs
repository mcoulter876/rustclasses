using System;
using System.Collections;
using UnityEngine;

// Token: 0x02001277 RID: 4727
[DisallowMultipleComponent]
public class PreUpdateHook : MonoBehaviour
{
	// Token: 0x06006ED4 RID: 28372 RVA: 0x00275948 File Offset: 0x00273B48
	private void Start()
	{
		base.StartCoroutine(this.AfterPhysicsUpdate());
	}

	// Token: 0x06006ED5 RID: 28373 RVA: 0x00275958 File Offset: 0x00273B58
	private void Update()
	{
		this.TryRunStartOfFrame();
		Action onUpdate = global::PreUpdateHook.OnUpdate;
		if (onUpdate == null)
		{
			return;
		}
		onUpdate();
	}

	// Token: 0x06006ED6 RID: 28374 RVA: 0x00275970 File Offset: 0x00273B70
	private void LateUpdate()
	{
		Action onLateUpdate = global::PreUpdateHook.OnLateUpdate;
		if (onLateUpdate == null)
		{
			return;
		}
		onLateUpdate();
	}

	// Token: 0x06006ED7 RID: 28375 RVA: 0x00275984 File Offset: 0x00273B84
	private void FixedUpdate()
	{
		this.TryRunStartOfFrame();
		Action onFixedUpdate = global::PreUpdateHook.OnFixedUpdate;
		if (onFixedUpdate == null)
		{
			return;
		}
		onFixedUpdate();
	}

	// Token: 0x06006ED8 RID: 28376 RVA: 0x0027599C File Offset: 0x00273B9C
	private void TryRunStartOfFrame()
	{
		int frameCount = Time.frameCount;
		if (global::PreUpdateHook.lastStartOfFrame != frameCount)
		{
			global::PreUpdateHook.lastStartOfFrame = frameCount;
			Action startOfFrame = global::PreUpdateHook.StartOfFrame;
			if (startOfFrame == null)
			{
				return;
			}
			startOfFrame();
		}
	}

	// Token: 0x06006ED9 RID: 28377 RVA: 0x002759CC File Offset: 0x00273BCC
	private IEnumerator AfterPhysicsUpdate()
	{
		while (Application.isPlaying)
		{
			yield return UnityEngine.CoroutineEx.waitForFixedUpdate;
			Action postPhysicsUpdate = global::PreUpdateHook.PostPhysicsUpdate;
			if (postPhysicsUpdate != null)
			{
				postPhysicsUpdate();
			}
		}
		yield break;
	}

	// Token: 0x0400683F RID: 26687
	public static Action OnUpdate;

	// Token: 0x04006840 RID: 26688
	public static Action OnLateUpdate;

	// Token: 0x04006841 RID: 26689
	public static Action OnFixedUpdate;

	// Token: 0x04006842 RID: 26690
	public static Action PostPhysicsUpdate;

	// Token: 0x04006843 RID: 26691
	public static Action StartOfFrame;

	// Token: 0x04006844 RID: 26692
	private static int lastStartOfFrame;
}
