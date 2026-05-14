using System;
using UnityEngine;

// Token: 0x0200065E RID: 1630
[ExecuteInEditMode]
public class MainCamera : global::RustCamera<global::MainCamera>
{
	// Token: 0x170004AD RID: 1197
	// (get) Token: 0x060040CA RID: 16586 RVA: 0x00187A80 File Offset: 0x00185C80
	public static bool isValid
	{
		get
		{
			return global::MainCamera.mainCamera != null && global::MainCamera.mainCameraTransform != null && global::MainCamera.mainCamera.enabled;
		}
	}

	// Token: 0x170004AE RID: 1198
	// (get) Token: 0x060040CB RID: 16587 RVA: 0x00187AA8 File Offset: 0x00185CA8
	// (set) Token: 0x060040CC RID: 16588 RVA: 0x00187AB0 File Offset: 0x00185CB0
	public static Vector3 velocity { get; private set; }

	// Token: 0x170004AF RID: 1199
	// (get) Token: 0x060040CD RID: 16589 RVA: 0x00187AB8 File Offset: 0x00185CB8
	// (set) Token: 0x060040CE RID: 16590 RVA: 0x00187AC4 File Offset: 0x00185CC4
	public static Vector3 position
	{
		get
		{
			return global::MainCamera.mainCameraTransform.position;
		}
		set
		{
			global::MainCamera.mainCameraTransform.position = value;
		}
	}

	// Token: 0x170004B0 RID: 1200
	// (get) Token: 0x060040CF RID: 16591 RVA: 0x00187AD4 File Offset: 0x00185CD4
	// (set) Token: 0x060040D0 RID: 16592 RVA: 0x00187AE0 File Offset: 0x00185CE0
	public static Vector3 forward
	{
		get
		{
			return global::MainCamera.mainCameraTransform.forward;
		}
		set
		{
			if (value.sqrMagnitude > 0f)
			{
				global::MainCamera.mainCameraTransform.forward = value;
			}
		}
	}

	// Token: 0x170004B1 RID: 1201
	// (get) Token: 0x060040D1 RID: 16593 RVA: 0x00187AFC File Offset: 0x00185CFC
	// (set) Token: 0x060040D2 RID: 16594 RVA: 0x00187B08 File Offset: 0x00185D08
	public static Vector3 right
	{
		get
		{
			return global::MainCamera.mainCameraTransform.right;
		}
		set
		{
			if (value.sqrMagnitude > 0f)
			{
				global::MainCamera.mainCameraTransform.right = value;
			}
		}
	}

	// Token: 0x170004B2 RID: 1202
	// (get) Token: 0x060040D3 RID: 16595 RVA: 0x00187B24 File Offset: 0x00185D24
	// (set) Token: 0x060040D4 RID: 16596 RVA: 0x00187B30 File Offset: 0x00185D30
	public static Vector3 up
	{
		get
		{
			return global::MainCamera.mainCameraTransform.up;
		}
		set
		{
			if (value.sqrMagnitude > 0f)
			{
				global::MainCamera.mainCamera.transform.up = value;
			}
		}
	}

	// Token: 0x170004B3 RID: 1203
	// (get) Token: 0x060040D5 RID: 16597 RVA: 0x00187B50 File Offset: 0x00185D50
	// (set) Token: 0x060040D6 RID: 16598 RVA: 0x00187B5C File Offset: 0x00185D5C
	public static Quaternion rotation
	{
		get
		{
			return global::MainCamera.mainCameraTransform.rotation;
		}
		set
		{
			global::MainCamera.mainCameraTransform.rotation = value;
		}
	}

	// Token: 0x170004B4 RID: 1204
	// (get) Token: 0x060040D7 RID: 16599 RVA: 0x00187B6C File Offset: 0x00185D6C
	public static Ray Ray
	{
		get
		{
			return new Ray(global::MainCamera.position, global::MainCamera.forward);
		}
	}

	// Token: 0x04002DB9 RID: 11705
	public static Camera mainCamera;

	// Token: 0x04002DBA RID: 11706
	public static Transform mainCameraTransform;

	// Token: 0x04002DBB RID: 11707
	public static Action PreCullCallback;
}
