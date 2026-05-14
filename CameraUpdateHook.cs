using System;
using ConVar;
using UnityEngine;

// Token: 0x02001248 RID: 4680
[DisallowMultipleComponent]
public class CameraUpdateHook : MonoBehaviour
{
	// Token: 0x06006E44 RID: 28228 RVA: 0x00273DE0 File Offset: 0x00271FE0
	private void Awake()
	{
		foreach (global::CameraUpdateHook cameraUpdateHook in base.GetComponents<global::CameraUpdateHook>())
		{
			if (cameraUpdateHook != this)
			{
				UnityEngine.Object.DestroyImmediate(cameraUpdateHook);
			}
		}
		Camera.onPreRender = (Camera.CameraCallback)Delegate.Combine(Camera.onPreRender, new Camera.CameraCallback(delegate(Camera args)
		{
			Camera mainCamera = global::MainCamera.mainCamera;
			global::CameraUpdateHook.LastFrameFOV = ((mainCamera != null) ? mainCamera.fieldOfView : ConVar.Graphics.fov);
			Action preRender = global::CameraUpdateHook.PreRender;
			if (preRender == null)
			{
				return;
			}
			preRender();
		}));
		Camera.onPostRender = (Camera.CameraCallback)Delegate.Combine(Camera.onPostRender, new Camera.CameraCallback(delegate(Camera args)
		{
			Action postRender = global::CameraUpdateHook.PostRender;
			if (postRender == null)
			{
				return;
			}
			postRender();
		}));
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(delegate(Camera args)
		{
			Action preCull = global::CameraUpdateHook.PreCull;
			if (preCull == null)
			{
				return;
			}
			preCull();
		}));
	}

	// Token: 0x040067A5 RID: 26533
	public static Action PreCull;

	// Token: 0x040067A6 RID: 26534
	public static Action PreRender;

	// Token: 0x040067A7 RID: 26535
	public static Action PostRender;

	// Token: 0x040067A8 RID: 26536
	public static Action RustCamera_PreRender;

	// Token: 0x040067A9 RID: 26537
	public static float LastFrameFOV = ConVar.Graphics.fov;
}
