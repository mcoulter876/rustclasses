using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using RustNative;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02001376 RID: 4982
[RequireComponent(typeof(Camera))]
[RequireComponent(typeof(Camera))]
public class OcclusionCulling : MonoBehaviour
{
	// Token: 0x170008DD RID: 2269
	// (get) Token: 0x06007248 RID: 29256 RVA: 0x00285308 File Offset: 0x00283508
	public static global::OcclusionCulling Instance
	{
		get
		{
			return global::OcclusionCulling.instance;
		}
	}

	// Token: 0x170008DE RID: 2270
	// (get) Token: 0x06007249 RID: 29257 RVA: 0x00285310 File Offset: 0x00283510
	public static bool Supported
	{
		get
		{
			return global::OcclusionCulling.supportedDeviceTypes.Contains(SystemInfo.graphicsDeviceType);
		}
	}

	// Token: 0x170008DF RID: 2271
	// (get) Token: 0x0600724A RID: 29258 RVA: 0x00285324 File Offset: 0x00283524
	// (set) Token: 0x0600724B RID: 29259 RVA: 0x0028532C File Offset: 0x0028352C
	public static bool Enabled
	{
		get
		{
			return global::OcclusionCulling._enabled;
		}
		set
		{
			global::OcclusionCulling._enabled = value;
			if (global::OcclusionCulling.instance != null)
			{
				global::OcclusionCulling.instance.enabled = value;
			}
		}
	}

	// Token: 0x170008E0 RID: 2272
	// (get) Token: 0x0600724C RID: 29260 RVA: 0x0028534C File Offset: 0x0028354C
	// (set) Token: 0x0600724D RID: 29261 RVA: 0x00285354 File Offset: 0x00283554
	public static bool SafeMode
	{
		get
		{
			return global::OcclusionCulling._safeMode;
		}
		set
		{
			global::OcclusionCulling._safeMode = value;
		}
	}

	// Token: 0x170008E1 RID: 2273
	// (get) Token: 0x0600724E RID: 29262 RVA: 0x0028535C File Offset: 0x0028355C
	// (set) Token: 0x0600724F RID: 29263 RVA: 0x00285364 File Offset: 0x00283564
	public static global::OcclusionCulling.DebugFilter DebugShow
	{
		get
		{
			return global::OcclusionCulling._debugShow;
		}
		set
		{
			global::OcclusionCulling._debugShow = value;
		}
	}

	// Token: 0x06007250 RID: 29264 RVA: 0x0028536C File Offset: 0x0028356C
	private static void GrowStatePool()
	{
		for (int i = 0; i < 2048; i++)
		{
			global::OcclusionCulling.statePool.Enqueue(new global::OccludeeState());
		}
	}

	// Token: 0x06007251 RID: 29265 RVA: 0x00285398 File Offset: 0x00283598
	private static global::OccludeeState Allocate()
	{
		if (global::OcclusionCulling.statePool.Count == 0)
		{
			global::OcclusionCulling.GrowStatePool();
		}
		return global::OcclusionCulling.statePool.Dequeue();
	}

	// Token: 0x06007252 RID: 29266 RVA: 0x002853B8 File Offset: 0x002835B8
	private static void Release(global::OccludeeState state)
	{
		global::OcclusionCulling.statePool.Enqueue(state);
	}

	// Token: 0x06007253 RID: 29267 RVA: 0x002853C8 File Offset: 0x002835C8
	private void Awake()
	{
		global::OcclusionCulling.instance = this;
		this.camera = base.GetComponent<Camera>();
		for (int i = 0; i < 6; i++)
		{
			this.frustumPropNames[i] = "_FrustumPlane" + i.ToString();
		}
	}

	// Token: 0x06007254 RID: 29268 RVA: 0x0028540C File Offset: 0x0028360C
	private void OnEnable()
	{
		if (!global::OcclusionCulling.Enabled)
		{
			global::OcclusionCulling.Enabled = false;
			return;
		}
		if (!global::OcclusionCulling.Supported)
		{
			Debug.LogWarning("[OcclusionCulling] Disabled due to graphics device type " + SystemInfo.graphicsDeviceType.ToString() + " not supported.");
			global::OcclusionCulling.Enabled = false;
			return;
		}
		this.usePixelShaderFallback = (this.usePixelShaderFallback || !SystemInfo.supportsComputeShaders || this.computeShader == null || !this.computeShader.HasKernel("compute_cull"));
		this.useNativePath = (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Direct3D11 && this.SupportsNativePath());
		this.useAsyncReadAPI = (!this.useNativePath && SystemInfo.supportsAsyncGPUReadback);
		if (!this.useNativePath && !this.useAsyncReadAPI)
		{
			Debug.LogWarning("[OcclusionCulling] Disabled due to unsupported Async GPU Reads on device " + SystemInfo.graphicsDeviceType.ToString());
			global::OcclusionCulling.Enabled = false;
			return;
		}
		for (int i = 0; i < global::OcclusionCulling.staticOccludees.Count; i++)
		{
			global::OcclusionCulling.staticChanged.Add(i);
		}
		for (int j = 0; j < global::OcclusionCulling.dynamicOccludees.Count; j++)
		{
			global::OcclusionCulling.dynamicChanged.Add(j);
		}
		if (this.usePixelShaderFallback)
		{
			this.fallbackMat = new Material(Shader.Find("Hidden/OcclusionCulling/Culling"))
			{
				hideFlags = HideFlags.HideAndDontSave
			};
		}
		global::OcclusionCulling.staticSet.Attach(this);
		global::OcclusionCulling.dynamicSet.Attach(this);
		global::OcclusionCulling.gridSet.Attach(this);
		this.depthCopyMat = new Material(Shader.Find("Hidden/OcclusionCulling/DepthCopy"))
		{
			hideFlags = HideFlags.HideAndDontSave
		};
		this.InitializeHiZMap();
		this.UpdateCameraMatrices(true);
	}

	// Token: 0x06007255 RID: 29269 RVA: 0x002855AC File Offset: 0x002837AC
	private bool SupportsNativePath()
	{
		bool result = true;
		try
		{
			global::OccludeeState.State state = default(global::OccludeeState.State);
			Color32 color = new Color32(0, 0, 0, 0);
			Vector4 zero = Vector4.zero;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			global::OcclusionCulling.ProcessOccludees_Native(ref state, ref num, 0, ref color, 0, ref num2, ref num3, ref zero, 0f, 0U);
		}
		catch (EntryPointNotFoundException)
		{
			Debug.Log("[OcclusionCulling] Fast native path not available. Reverting to managed fallback.");
			result = false;
		}
		return result;
	}

	// Token: 0x06007256 RID: 29270 RVA: 0x0028561C File Offset: 0x0028381C
	private void OnDisable()
	{
		if (this.fallbackMat != null)
		{
			UnityEngine.Object.DestroyImmediate(this.fallbackMat);
			this.fallbackMat = null;
		}
		if (this.depthCopyMat != null)
		{
			UnityEngine.Object.DestroyImmediate(this.depthCopyMat);
			this.depthCopyMat = null;
		}
		global::OcclusionCulling.staticSet.Dispose(true);
		global::OcclusionCulling.dynamicSet.Dispose(true);
		global::OcclusionCulling.gridSet.Dispose(true);
		this.FinalizeHiZMap();
	}

	// Token: 0x06007257 RID: 29271 RVA: 0x00285690 File Offset: 0x00283890
	public static void MakeAllVisible()
	{
		for (int i = 0; i < global::OcclusionCulling.staticOccludees.Count; i++)
		{
			if (global::OcclusionCulling.staticOccludees[i] != null)
			{
				global::OcclusionCulling.staticOccludees[i].MakeVisible();
			}
		}
		for (int j = 0; j < global::OcclusionCulling.dynamicOccludees.Count; j++)
		{
			if (global::OcclusionCulling.dynamicOccludees[j] != null)
			{
				global::OcclusionCulling.dynamicOccludees[j].MakeVisible();
			}
		}
	}

	// Token: 0x06007258 RID: 29272 RVA: 0x00285704 File Offset: 0x00283904
	private void Update()
	{
		if (!global::OcclusionCulling.Enabled)
		{
			base.enabled = false;
			return;
		}
		this.CheckResizeHiZMap();
		this.DebugUpdate();
		this.DebugDraw();
	}

	// Token: 0x06007259 RID: 29273 RVA: 0x00285728 File Offset: 0x00283928
	public static void RecursiveAddOccludees<T>(Transform transform, float minTimeVisible = 0.1f, bool isStatic = true, bool stickyGizmos = false) where T : global::Occludee
	{
		Renderer component = transform.GetComponent<Renderer>();
		Collider component2 = transform.GetComponent<Collider>();
		if (component != null && component2 != null)
		{
			T t = component.gameObject.GetComponent<T>();
			t = ((t == null) ? component.gameObject.AddComponent<T>() : t);
			t.minTimeVisible = minTimeVisible;
			t.isStatic = isStatic;
			t.stickyGizmos = stickyGizmos;
			t.Register();
		}
		foreach (object obj in transform)
		{
			global::OcclusionCulling.RecursiveAddOccludees<T>((Transform)obj, minTimeVisible, isStatic, stickyGizmos);
		}
	}

	// Token: 0x0600725A RID: 29274 RVA: 0x002857F8 File Offset: 0x002839F8
	private static int FindFreeSlot(global::OcclusionCulling.SimpleList<global::OccludeeState> occludees, global::OcclusionCulling.SimpleList<global::OccludeeState.State> states, Queue<int> recycled)
	{
		int result;
		if (recycled.Count > 0)
		{
			result = recycled.Dequeue();
		}
		else
		{
			if (occludees.Count == occludees.Capacity)
			{
				int num = Mathf.Min(occludees.Capacity + 2048, 1048576);
				if (num > 0)
				{
					occludees.Capacity = num;
					states.Capacity = num;
				}
			}
			if (occludees.Count < occludees.Capacity)
			{
				result = occludees.Count;
				occludees.Add(null);
				states.Add(default(global::OccludeeState.State));
			}
			else
			{
				result = -1;
			}
		}
		return result;
	}

	// Token: 0x0600725B RID: 29275 RVA: 0x00285880 File Offset: 0x00283A80
	public static global::OccludeeState GetStateById(int id)
	{
		if (id < 0 || id >= 2097152)
		{
			return null;
		}
		bool flag = id < 1048576;
		int index = flag ? id : (id - 1048576);
		if (flag)
		{
			return global::OcclusionCulling.staticOccludees[index];
		}
		return global::OcclusionCulling.dynamicOccludees[index];
	}

	// Token: 0x0600725C RID: 29276 RVA: 0x002858CC File Offset: 0x00283ACC
	public static int RegisterOccludee(Vector3 center, float radius, bool isVisible, float minTimeVisible, bool isStatic, int layer, global::OcclusionCulling.OnVisibilityChanged onVisibilityChanged = null)
	{
		int num;
		if (isStatic)
		{
			num = global::OcclusionCulling.RegisterOccludee(center, radius, isVisible, minTimeVisible, isStatic, layer, onVisibilityChanged, global::OcclusionCulling.staticOccludees, global::OcclusionCulling.staticStates, global::OcclusionCulling.staticRecycled, global::OcclusionCulling.staticChanged, global::OcclusionCulling.staticSet, global::OcclusionCulling.staticVisibilityChanged);
		}
		else
		{
			num = global::OcclusionCulling.RegisterOccludee(center, radius, isVisible, minTimeVisible, isStatic, layer, onVisibilityChanged, global::OcclusionCulling.dynamicOccludees, global::OcclusionCulling.dynamicStates, global::OcclusionCulling.dynamicRecycled, global::OcclusionCulling.dynamicChanged, global::OcclusionCulling.dynamicSet, global::OcclusionCulling.dynamicVisibilityChanged);
		}
		if (num >= 0 && !isStatic)
		{
			return num + 1048576;
		}
		return num;
	}

	// Token: 0x0600725D RID: 29277 RVA: 0x00285950 File Offset: 0x00283B50
	private static int RegisterOccludee(Vector3 center, float radius, bool isVisible, float minTimeVisible, bool isStatic, int layer, global::OcclusionCulling.OnVisibilityChanged onVisibilityChanged, global::OcclusionCulling.SimpleList<global::OccludeeState> occludees, global::OcclusionCulling.SimpleList<global::OccludeeState.State> states, Queue<int> recycled, List<int> changed, global::OcclusionCulling.BufferSet set, global::OcclusionCulling.SimpleList<int> visibilityChanged)
	{
		int num = global::OcclusionCulling.FindFreeSlot(occludees, states, recycled);
		if (num >= 0)
		{
			Vector4 sphereBounds = new Vector4(center.x, center.y, center.z, radius);
			global::OccludeeState occludeeState = global::OcclusionCulling.Allocate().Initialize(states, set, num, sphereBounds, isVisible, minTimeVisible, isStatic, layer, onVisibilityChanged);
			occludeeState.cell = global::OcclusionCulling.RegisterToGrid(occludeeState);
			occludees[num] = occludeeState;
			changed.Add(num);
			if (states.array[num].isVisible > 0 != occludeeState.cell.isVisible)
			{
				visibilityChanged.Add(num);
			}
		}
		return num;
	}

	// Token: 0x0600725E RID: 29278 RVA: 0x002859E8 File Offset: 0x00283BE8
	public static void UnregisterOccludee(int id)
	{
		if (id >= 0 && id < 2097152)
		{
			bool flag = id < 1048576;
			int slot = flag ? id : (id - 1048576);
			if (flag)
			{
				global::OcclusionCulling.UnregisterOccludee(slot, global::OcclusionCulling.staticOccludees, global::OcclusionCulling.staticRecycled, global::OcclusionCulling.staticChanged);
				return;
			}
			global::OcclusionCulling.UnregisterOccludee(slot, global::OcclusionCulling.dynamicOccludees, global::OcclusionCulling.dynamicRecycled, global::OcclusionCulling.dynamicChanged);
		}
	}

	// Token: 0x0600725F RID: 29279 RVA: 0x00285A44 File Offset: 0x00283C44
	private static void UnregisterOccludee(int slot, global::OcclusionCulling.SimpleList<global::OccludeeState> occludees, Queue<int> recycled, List<int> changed)
	{
		global::OccludeeState occludeeState = occludees[slot];
		global::OcclusionCulling.UnregisterFromGrid(occludeeState);
		recycled.Enqueue(slot);
		changed.Add(slot);
		global::OcclusionCulling.Release(occludeeState);
		occludees[slot] = null;
		occludeeState.Invalidate();
	}

	// Token: 0x06007260 RID: 29280 RVA: 0x00285A74 File Offset: 0x00283C74
	public static void UpdateDynamicOccludee(int id, Vector3 center, float radius)
	{
		int num = id - 1048576;
		if (num >= 0 && num < 1048576)
		{
			global::OcclusionCulling.dynamicStates.array[num].sphereBounds = new Vector4(center.x, center.y, center.z, radius);
			global::OcclusionCulling.dynamicChanged.Add(num);
		}
	}

	// Token: 0x06007261 RID: 29281 RVA: 0x00285AD0 File Offset: 0x00283CD0
	private void UpdateBuffers(global::OcclusionCulling.SimpleList<global::OccludeeState> occludees, global::OcclusionCulling.SimpleList<global::OccludeeState.State> states, global::OcclusionCulling.BufferSet set, List<int> changed, bool isStatic)
	{
		int count = occludees.Count;
		bool flag = changed.Count > 0;
		set.CheckResize(count, 2048);
		for (int i = 0; i < changed.Count; i++)
		{
			int num = changed[i];
			global::OccludeeState occludeeState = occludees[num];
			if (occludeeState != null)
			{
				if (!isStatic)
				{
					global::OcclusionCulling.UpdateInGrid(occludeeState);
				}
				set.inputData[num] = states[num].sphereBounds;
			}
			else
			{
				set.inputData[num] = Vector4.zero;
			}
		}
		changed.Clear();
		if (flag)
		{
			set.UploadData();
		}
	}

	// Token: 0x06007262 RID: 29282 RVA: 0x00285B74 File Offset: 0x00283D74
	private void UpdateCameraMatrices(bool starting = false)
	{
		if (!starting)
		{
			this.prevViewProjMatrix = this.viewProjMatrix;
		}
		Matrix4x4 proj = Matrix4x4.Perspective(this.camera.fieldOfView, this.camera.aspect, this.camera.nearClipPlane, this.camera.farClipPlane);
		this.viewMatrix = this.camera.worldToCameraMatrix;
		this.projMatrix = GL.GetGPUProjectionMatrix(proj, false);
		this.viewProjMatrix = this.projMatrix * this.viewMatrix;
		this.invViewProjMatrix = Matrix4x4.Inverse(this.viewProjMatrix);
		if (starting)
		{
			this.prevViewProjMatrix = this.viewProjMatrix;
		}
	}

	// Token: 0x06007263 RID: 29283 RVA: 0x00285C18 File Offset: 0x00283E18
	private void OnPreCull()
	{
		this.UpdateCameraMatrices(false);
		this.GenerateHiZMipChain();
		this.PrepareAndDispatch();
		this.IssueRead();
		if (global::OcclusionCulling.grid.Size <= global::OcclusionCulling.gridSet.resultData.Length)
		{
			this.RetrieveAndApplyVisibility();
			return;
		}
		Debug.LogWarning("[OcclusionCulling] Grid size and result capacity are out of sync: " + global::OcclusionCulling.grid.Size.ToString() + ", " + global::OcclusionCulling.gridSet.resultData.Length.ToString());
	}

	// Token: 0x06007264 RID: 29284 RVA: 0x00285C98 File Offset: 0x00283E98
	private void OnPostRender()
	{
		bool sRGBWrite = GL.sRGBWrite;
		RenderBuffer activeColorBuffer = UnityEngine.Graphics.activeColorBuffer;
		RenderBuffer activeDepthBuffer = UnityEngine.Graphics.activeDepthBuffer;
		this.GrabDepthTexture();
		UnityEngine.Graphics.SetRenderTarget(activeColorBuffer, activeDepthBuffer);
		GL.sRGBWrite = sRGBWrite;
	}

	// Token: 0x06007265 RID: 29285 RVA: 0x00285CC8 File Offset: 0x00283EC8
	private float[] MatrixToFloatArray(Matrix4x4 m)
	{
		int i = 0;
		int num = 0;
		while (i < 4)
		{
			for (int j = 0; j < 4; j++)
			{
				this.matrixToFloatTemp[num++] = m[j, i];
			}
			i++;
		}
		return this.matrixToFloatTemp;
	}

	// Token: 0x06007266 RID: 29286 RVA: 0x00285D0C File Offset: 0x00283F0C
	private void PrepareAndDispatch()
	{
		Vector2 v = new Vector2((float)this.hiZWidth, (float)this.hiZHeight);
		global::OcclusionCulling.ExtractFrustum(this.viewProjMatrix, ref this.frustumPlanes);
		bool flag = true;
		if (this.usePixelShaderFallback)
		{
			this.fallbackMat.SetTexture("_HiZMap", this.hiZTexture);
			this.fallbackMat.SetFloat("_HiZMaxLod", (float)(this.hiZLevelCount - 1));
			this.fallbackMat.SetMatrix("_ViewMatrix", this.viewMatrix);
			this.fallbackMat.SetMatrix("_ProjMatrix", this.projMatrix);
			this.fallbackMat.SetMatrix("_ViewProjMatrix", this.viewProjMatrix);
			this.fallbackMat.SetVector("_CameraWorldPos", base.transform.position);
			this.fallbackMat.SetVector("_ViewportSize", v);
			this.fallbackMat.SetFloat("_FrustumCull", flag ? 0f : 1f);
			for (int i = 0; i < 6; i++)
			{
				this.fallbackMat.SetVector(this.frustumPropNames[i], this.frustumPlanes[i]);
			}
		}
		else
		{
			this.computeShader.SetTexture(0, "_HiZMap", this.hiZTexture);
			this.computeShader.SetFloat("_HiZMaxLod", (float)(this.hiZLevelCount - 1));
			this.computeShader.SetFloats("_ViewMatrix", this.MatrixToFloatArray(this.viewMatrix));
			this.computeShader.SetFloats("_ProjMatrix", this.MatrixToFloatArray(this.projMatrix));
			this.computeShader.SetFloats("_ViewProjMatrix", this.MatrixToFloatArray(this.viewProjMatrix));
			this.computeShader.SetVector("_CameraWorldPos", base.transform.position);
			this.computeShader.SetVector("_ViewportSize", v);
			this.computeShader.SetFloat("_FrustumCull", flag ? 0f : 1f);
			for (int j = 0; j < 6; j++)
			{
				this.computeShader.SetVector(this.frustumPropNames[j], this.frustumPlanes[j]);
			}
		}
		if (global::OcclusionCulling.staticOccludees.Count > 0)
		{
			this.UpdateBuffers(global::OcclusionCulling.staticOccludees, global::OcclusionCulling.staticStates, global::OcclusionCulling.staticSet, global::OcclusionCulling.staticChanged, true);
			global::OcclusionCulling.staticSet.Dispatch(global::OcclusionCulling.staticOccludees.Count);
		}
		if (global::OcclusionCulling.dynamicOccludees.Count > 0)
		{
			this.UpdateBuffers(global::OcclusionCulling.dynamicOccludees, global::OcclusionCulling.dynamicStates, global::OcclusionCulling.dynamicSet, global::OcclusionCulling.dynamicChanged, false);
			global::OcclusionCulling.dynamicSet.Dispatch(global::OcclusionCulling.dynamicOccludees.Count);
		}
		this.UpdateGridBuffers();
		global::OcclusionCulling.gridSet.Dispatch(global::OcclusionCulling.grid.Size);
	}

	// Token: 0x06007267 RID: 29287 RVA: 0x00285FD8 File Offset: 0x002841D8
	private void IssueRead()
	{
		if (global::OcclusionCulling.staticOccludees.Count > 0)
		{
			global::OcclusionCulling.staticSet.IssueRead();
		}
		if (global::OcclusionCulling.dynamicOccludees.Count > 0)
		{
			global::OcclusionCulling.dynamicSet.IssueRead();
		}
		if (global::OcclusionCulling.grid.Count > 0)
		{
			global::OcclusionCulling.gridSet.IssueRead();
		}
		GL.IssuePluginEvent(RustNative.Graphics.GetRenderEventFunc(), 2);
	}

	// Token: 0x06007268 RID: 29288 RVA: 0x00286038 File Offset: 0x00284238
	public void ResetTiming(global::OcclusionCulling.SmartList bucket)
	{
		for (int i = 0; i < bucket.Size; i++)
		{
			global::OccludeeState occludeeState = bucket[i];
			if (occludeeState != null)
			{
				occludeeState.states.array[occludeeState.slot].waitTime = 0f;
			}
		}
	}

	// Token: 0x06007269 RID: 29289 RVA: 0x00286084 File Offset: 0x00284284
	public void ResetTiming()
	{
		for (int i = 0; i < global::OcclusionCulling.grid.Size; i++)
		{
			global::OcclusionCulling.Cell cell = global::OcclusionCulling.grid[i];
			if (cell != null)
			{
				this.ResetTiming(cell.staticBucket);
				this.ResetTiming(cell.dynamicBucket);
			}
		}
	}

	// Token: 0x0600726A RID: 29290 RVA: 0x002860D0 File Offset: 0x002842D0
	private void ProcessCallbacks(global::OcclusionCulling.SimpleList<global::OccludeeState> occludees, global::OcclusionCulling.SimpleList<global::OccludeeState.State> states, global::OcclusionCulling.SimpleList<int> changed)
	{
		for (int i = 0; i < changed.Count; i++)
		{
			int num = changed[i];
			global::OccludeeState occludeeState = occludees[num];
			if (occludeeState != null)
			{
				bool flag = states.array[num].isVisible == 0;
				global::OcclusionCulling.OnVisibilityChanged onVisibilityChanged = occludeeState.onVisibilityChanged;
				if (onVisibilityChanged != null && (UnityEngine.Object)onVisibilityChanged.Target != null)
				{
					onVisibilityChanged(flag);
				}
				if (occludeeState.slot >= 0)
				{
					states.array[occludeeState.slot].isVisible = (flag ? 1 : 0);
				}
			}
		}
		changed.Clear();
	}

	// Token: 0x0600726B RID: 29291 RVA: 0x00286170 File Offset: 0x00284370
	public void RetrieveAndApplyVisibility()
	{
		if (global::OcclusionCulling.staticOccludees.Count > 0)
		{
			global::OcclusionCulling.staticSet.GetResults();
		}
		if (global::OcclusionCulling.dynamicOccludees.Count > 0)
		{
			global::OcclusionCulling.dynamicSet.GetResults();
		}
		if (global::OcclusionCulling.grid.Count > 0)
		{
			global::OcclusionCulling.gridSet.GetResults();
		}
		if (this.debugSettings.showAllVisible)
		{
			for (int i = 0; i < global::OcclusionCulling.staticSet.resultData.Length; i++)
			{
				global::OcclusionCulling.staticSet.resultData[i].r = 1;
			}
			for (int j = 0; j < global::OcclusionCulling.dynamicSet.resultData.Length; j++)
			{
				global::OcclusionCulling.dynamicSet.resultData[j].r = 1;
			}
			for (int k = 0; k < global::OcclusionCulling.gridSet.resultData.Length; k++)
			{
				global::OcclusionCulling.gridSet.resultData[k].r = 1;
			}
		}
		global::OcclusionCulling.staticVisibilityChanged.EnsureCapacity(global::OcclusionCulling.staticOccludees.Count);
		global::OcclusionCulling.dynamicVisibilityChanged.EnsureCapacity(global::OcclusionCulling.dynamicOccludees.Count);
		float time = Time.time;
		uint frameCount = (uint)Time.frameCount;
		if (!global::OcclusionCulling.Passthrough)
		{
			if (this.useNativePath)
			{
				this.ApplyVisibility_Native(time, frameCount);
			}
			else
			{
				this.ApplyVisibility_Fast(time, frameCount);
			}
		}
		else
		{
			this.ApplyVisibility_Passthrough(time, frameCount);
		}
		this.ProcessCallbacks(global::OcclusionCulling.staticOccludees, global::OcclusionCulling.staticStates, global::OcclusionCulling.staticVisibilityChanged);
		this.ProcessCallbacks(global::OcclusionCulling.dynamicOccludees, global::OcclusionCulling.dynamicStates, global::OcclusionCulling.dynamicVisibilityChanged);
	}

	// Token: 0x0600726C RID: 29292 RVA: 0x002862E8 File Offset: 0x002844E8
	public static bool DebugFilterIsDynamic(int filter)
	{
		return filter == 1 || filter == 4;
	}

	// Token: 0x0600726D RID: 29293 RVA: 0x002862F4 File Offset: 0x002844F4
	public static bool DebugFilterIsStatic(int filter)
	{
		return filter == 2 || filter == 4;
	}

	// Token: 0x0600726E RID: 29294 RVA: 0x00286300 File Offset: 0x00284500
	public static bool DebugFilterIsGrid(int filter)
	{
		return filter == 3 || filter == 4;
	}

	// Token: 0x0600726F RID: 29295 RVA: 0x0028630C File Offset: 0x0028450C
	private void DebugInitialize()
	{
		this.debugMipMat = new Material(Shader.Find("Hidden/OcclusionCulling/DebugMip"))
		{
			hideFlags = HideFlags.HideAndDontSave
		};
	}

	// Token: 0x06007270 RID: 29296 RVA: 0x0028632C File Offset: 0x0028452C
	private void DebugShutdown()
	{
		if (this.debugMipMat != null)
		{
			UnityEngine.Object.DestroyImmediate(this.debugMipMat);
			this.debugMipMat = null;
		}
	}

	// Token: 0x06007271 RID: 29297 RVA: 0x00286350 File Offset: 0x00284550
	private void DebugUpdate()
	{
		if (this.HiZReady)
		{
			this.debugSettings.showMainLod = Mathf.Clamp(this.debugSettings.showMainLod, 0, this.hiZLevels.Length - 1);
		}
	}

	// Token: 0x06007272 RID: 29298 RVA: 0x00286380 File Offset: 0x00284580
	private void DebugDraw()
	{
	}

	// Token: 0x06007273 RID: 29299 RVA: 0x00286384 File Offset: 0x00284584
	public static void NormalizePlane(ref Vector4 plane)
	{
		float num = Mathf.Sqrt(plane.x * plane.x + plane.y * plane.y + plane.z * plane.z);
		plane.x /= num;
		plane.y /= num;
		plane.z /= num;
		plane.w /= num;
	}

	// Token: 0x06007274 RID: 29300 RVA: 0x002863EC File Offset: 0x002845EC
	public static void ExtractFrustum(Matrix4x4 viewProjMatrix, ref Vector4[] planes)
	{
		planes[0].x = viewProjMatrix.m30 + viewProjMatrix.m00;
		planes[0].y = viewProjMatrix.m31 + viewProjMatrix.m01;
		planes[0].z = viewProjMatrix.m32 + viewProjMatrix.m02;
		planes[0].w = viewProjMatrix.m33 + viewProjMatrix.m03;
		global::OcclusionCulling.NormalizePlane(ref planes[0]);
		planes[1].x = viewProjMatrix.m30 - viewProjMatrix.m00;
		planes[1].y = viewProjMatrix.m31 - viewProjMatrix.m01;
		planes[1].z = viewProjMatrix.m32 - viewProjMatrix.m02;
		planes[1].w = viewProjMatrix.m33 - viewProjMatrix.m03;
		global::OcclusionCulling.NormalizePlane(ref planes[1]);
		planes[2].x = viewProjMatrix.m30 - viewProjMatrix.m10;
		planes[2].y = viewProjMatrix.m31 - viewProjMatrix.m11;
		planes[2].z = viewProjMatrix.m32 - viewProjMatrix.m12;
		planes[2].w = viewProjMatrix.m33 - viewProjMatrix.m13;
		global::OcclusionCulling.NormalizePlane(ref planes[2]);
		planes[3].x = viewProjMatrix.m30 + viewProjMatrix.m10;
		planes[3].y = viewProjMatrix.m31 + viewProjMatrix.m11;
		planes[3].z = viewProjMatrix.m32 + viewProjMatrix.m12;
		planes[3].w = viewProjMatrix.m33 + viewProjMatrix.m13;
		global::OcclusionCulling.NormalizePlane(ref planes[3]);
		planes[4].x = viewProjMatrix.m20;
		planes[4].y = viewProjMatrix.m21;
		planes[4].z = viewProjMatrix.m22;
		planes[4].w = viewProjMatrix.m23;
		global::OcclusionCulling.NormalizePlane(ref planes[4]);
		planes[5].x = viewProjMatrix.m30 - viewProjMatrix.m20;
		planes[5].y = viewProjMatrix.m31 - viewProjMatrix.m21;
		planes[5].z = viewProjMatrix.m32 - viewProjMatrix.m22;
		planes[5].w = viewProjMatrix.m33 - viewProjMatrix.m23;
		global::OcclusionCulling.NormalizePlane(ref planes[5]);
	}

	// Token: 0x170008E2 RID: 2274
	// (get) Token: 0x06007275 RID: 29301 RVA: 0x0028669C File Offset: 0x0028489C
	public bool HiZReady
	{
		get
		{
			return this.hiZTexture != null && this.hiZWidth > 0 && this.hiZHeight > 0;
		}
	}

	// Token: 0x06007276 RID: 29302 RVA: 0x002866C0 File Offset: 0x002848C0
	public void CheckResizeHiZMap()
	{
		int pixelWidth = this.camera.pixelWidth;
		int pixelHeight = this.camera.pixelHeight;
		if (pixelWidth > 0 && pixelHeight > 0)
		{
			int num = pixelWidth / 4;
			int num2 = pixelHeight / 4;
			if (this.hiZLevels == null || this.hiZWidth != num || this.hiZHeight != num2)
			{
				this.InitializeHiZMap(num, num2);
				this.hiZWidth = num;
				this.hiZHeight = num2;
				if (this.debugSettings.log)
				{
					Debug.Log("[OcclusionCulling] Resized HiZ Map to " + this.hiZWidth.ToString() + " x " + this.hiZHeight.ToString());
				}
			}
		}
	}

	// Token: 0x06007277 RID: 29303 RVA: 0x0028675C File Offset: 0x0028495C
	private void InitializeHiZMap()
	{
		Shader shader = Shader.Find("Hidden/OcclusionCulling/DepthDownscale");
		Shader shader2 = Shader.Find("Hidden/OcclusionCulling/BlitCopy");
		this.downscaleMat = new Material(shader)
		{
			hideFlags = HideFlags.HideAndDontSave
		};
		this.blitCopyMat = new Material(shader2)
		{
			hideFlags = HideFlags.HideAndDontSave
		};
		this.CheckResizeHiZMap();
	}

	// Token: 0x06007278 RID: 29304 RVA: 0x002867B0 File Offset: 0x002849B0
	private void FinalizeHiZMap()
	{
		this.DestroyHiZMap();
		if (this.downscaleMat != null)
		{
			UnityEngine.Object.DestroyImmediate(this.downscaleMat);
			this.downscaleMat = null;
		}
		if (this.blitCopyMat != null)
		{
			UnityEngine.Object.DestroyImmediate(this.blitCopyMat);
			this.blitCopyMat = null;
		}
	}

	// Token: 0x06007279 RID: 29305 RVA: 0x00286804 File Offset: 0x00284A04
	private void InitializeHiZMap(int width, int height)
	{
		this.DestroyHiZMap();
		width = Mathf.Clamp(width, 1, 65536);
		height = Mathf.Clamp(height, 1, 65536);
		int num = Mathf.Min(width, height);
		this.hiZLevelCount = (int)(Mathf.Log((float)num, 2f) + 1f);
		this.hiZLevels = new RenderTexture[this.hiZLevelCount];
		this.depthTexture = this.CreateDepthTexture("DepthTex", width, height, false);
		this.hiZTexture = this.CreateDepthTexture("HiZMapTex", width, height, true);
		for (int i = 0; i < this.hiZLevelCount; i++)
		{
			this.hiZLevels[i] = this.CreateDepthTextureMip("HiZMap" + i.ToString(), width, height, i);
		}
	}

	// Token: 0x0600727A RID: 29306 RVA: 0x002868C0 File Offset: 0x00284AC0
	private void DestroyHiZMap()
	{
		if (this.depthTexture != null)
		{
			RenderTexture.active = null;
			UnityEngine.Object.DestroyImmediate(this.depthTexture);
			this.depthTexture = null;
		}
		if (this.hiZTexture != null)
		{
			RenderTexture.active = null;
			UnityEngine.Object.DestroyImmediate(this.hiZTexture);
			this.hiZTexture = null;
		}
		if (this.hiZLevels != null)
		{
			for (int i = 0; i < this.hiZLevels.Length; i++)
			{
				UnityEngine.Object.DestroyImmediate(this.hiZLevels[i]);
			}
			this.hiZLevels = null;
		}
	}

	// Token: 0x0600727B RID: 29307 RVA: 0x00286948 File Offset: 0x00284B48
	private RenderTexture CreateDepthTexture(string name, int width, int height, bool mips = false)
	{
		RenderTexture renderTexture = new RenderTexture(width, height, 0, RenderTextureFormat.RFloat, RenderTextureReadWrite.Linear);
		renderTexture.name = name;
		renderTexture.useMipMap = mips;
		renderTexture.autoGenerateMips = false;
		renderTexture.wrapMode = TextureWrapMode.Clamp;
		renderTexture.filterMode = FilterMode.Point;
		renderTexture.Create();
		return renderTexture;
	}

	// Token: 0x0600727C RID: 29308 RVA: 0x00286980 File Offset: 0x00284B80
	private RenderTexture CreateDepthTextureMip(string name, int width, int height, int mip)
	{
		int width2 = width >> mip;
		int height2 = height >> mip;
		RenderTexture renderTexture = new RenderTexture(width2, height2, 0, RenderTextureFormat.RFloat, RenderTextureReadWrite.Linear);
		renderTexture.name = name;
		renderTexture.useMipMap = false;
		renderTexture.wrapMode = TextureWrapMode.Clamp;
		renderTexture.filterMode = FilterMode.Point;
		renderTexture.Create();
		return renderTexture;
	}

	// Token: 0x0600727D RID: 29309 RVA: 0x002869CC File Offset: 0x00284BCC
	public void GrabDepthTexture()
	{
		if (this.depthTexture != null)
		{
			UnityEngine.Graphics.Blit(null, this.depthTexture, this.depthCopyMat, 0);
		}
	}

	// Token: 0x0600727E RID: 29310 RVA: 0x002869F0 File Offset: 0x00284BF0
	public void GenerateHiZMipChain()
	{
		if (this.HiZReady)
		{
			bool flag = true;
			this.depthCopyMat.SetMatrix("_CameraReprojection", this.prevViewProjMatrix * this.invViewProjMatrix);
			this.depthCopyMat.SetFloat("_FrustumNoDataDepth", flag ? 1f : 0f);
			UnityEngine.Graphics.Blit(this.depthTexture, this.hiZLevels[0], this.depthCopyMat, 1);
			for (int i = 1; i < this.hiZLevels.Length; i++)
			{
				RenderTexture renderTexture = this.hiZLevels[i - 1];
				RenderTexture dest = this.hiZLevels[i];
				int pass = ((renderTexture.width & 1) == 0 && (renderTexture.height & 1) == 0) ? 0 : 1;
				this.downscaleMat.SetTexture("_MainTex", renderTexture);
				UnityEngine.Graphics.Blit(renderTexture, dest, this.downscaleMat, pass);
			}
			for (int j = 0; j < this.hiZLevels.Length; j++)
			{
				UnityEngine.Graphics.SetRenderTarget(this.hiZTexture, j);
				UnityEngine.Graphics.Blit(this.hiZLevels[j], this.blitCopyMat);
			}
		}
	}

	// Token: 0x0600727F RID: 29311 RVA: 0x00286B00 File Offset: 0x00284D00
	private void DebugDrawGizmos()
	{
		Camera component = base.GetComponent<Camera>();
		Gizmos.color = new Color(0.75f, 0.75f, 0f, 0.5f);
		Gizmos.matrix = Matrix4x4.TRS(base.transform.position, base.transform.rotation, Vector3.one);
		Gizmos.DrawFrustum(Vector3.zero, component.fieldOfView, component.farClipPlane, component.nearClipPlane, component.aspect);
		Gizmos.color = Color.red;
		Gizmos.matrix = Matrix4x4.identity;
		Matrix4x4 worldToCameraMatrix = component.worldToCameraMatrix;
		Matrix4x4 matrix4x = GL.GetGPUProjectionMatrix(component.projectionMatrix, false) * worldToCameraMatrix;
		Vector4[] array = new Vector4[6];
		global::OcclusionCulling.ExtractFrustum(matrix4x, ref array);
		for (int i = 0; i < array.Length; i++)
		{
			Vector3 a = new Vector3(array[i].x, array[i].y, array[i].z);
			float w = array[i].w;
			Vector3 vector = -a * w;
			Gizmos.DrawLine(vector, vector * 2f);
		}
	}

	// Token: 0x06007280 RID: 29312 RVA: 0x00286C18 File Offset: 0x00284E18
	private static int floor(float x)
	{
		int num = (int)x;
		if (x >= (float)num)
		{
			return num;
		}
		return num - 1;
	}

	// Token: 0x06007281 RID: 29313 RVA: 0x00286C34 File Offset: 0x00284E34
	public static global::OcclusionCulling.Cell RegisterToGrid(global::OccludeeState occludee)
	{
		int num = global::OcclusionCulling.floor(occludee.states.array[occludee.slot].sphereBounds.x * 0.01f);
		int num2 = global::OcclusionCulling.floor(occludee.states.array[occludee.slot].sphereBounds.y * 0.01f);
		int num3 = global::OcclusionCulling.floor(occludee.states.array[occludee.slot].sphereBounds.z * 0.01f);
		int num4 = Mathf.Clamp(num, -1048575, 1048575);
		int num5 = Mathf.Clamp(num2, -1048575, 1048575);
		int num6 = Mathf.Clamp(num3, -1048575, 1048575);
		ulong num7 = (ulong)((long)((num4 >= 0) ? num4 : (num4 + 1048575)));
		ulong num8 = (ulong)((long)((num5 >= 0) ? num5 : (num5 + 1048575)));
		ulong num9 = (ulong)((long)((num6 >= 0) ? num6 : (num6 + 1048575)));
		ulong key = num7 << 42 | num8 << 21 | num9;
		global::OcclusionCulling.Cell cell;
		bool flag = global::OcclusionCulling.grid.TryGetValue(key, out cell);
		if (!flag)
		{
			Vector3 center = default(Vector3);
			center.x = (float)num * 100f + 50f;
			center.y = (float)num2 * 100f + 50f;
			center.z = (float)num3 * 100f + 50f;
			Vector3 size = new Vector3(100f, 100f, 100f);
			cell = global::OcclusionCulling.grid.Add(key, 16).Initialize(num, num2, num3, new Bounds(center, size));
		}
		global::OcclusionCulling.SmartList smartList = occludee.isStatic ? cell.staticBucket : cell.dynamicBucket;
		if (!flag || !smartList.Contains(occludee))
		{
			occludee.cell = cell;
			smartList.Add(occludee, 16);
			global::OcclusionCulling.gridChanged.Enqueue(cell);
		}
		return cell;
	}

	// Token: 0x06007282 RID: 29314 RVA: 0x00286E14 File Offset: 0x00285014
	public static void UpdateInGrid(global::OccludeeState occludee)
	{
		int num = global::OcclusionCulling.floor(occludee.states.array[occludee.slot].sphereBounds.x * 0.01f);
		int num2 = global::OcclusionCulling.floor(occludee.states.array[occludee.slot].sphereBounds.y * 0.01f);
		int num3 = global::OcclusionCulling.floor(occludee.states.array[occludee.slot].sphereBounds.z * 0.01f);
		if (num != occludee.cell.x || num2 != occludee.cell.y || num3 != occludee.cell.z)
		{
			global::OcclusionCulling.UnregisterFromGrid(occludee);
			global::OcclusionCulling.RegisterToGrid(occludee);
		}
	}

	// Token: 0x06007283 RID: 29315 RVA: 0x00286EDC File Offset: 0x002850DC
	public static void UnregisterFromGrid(global::OccludeeState occludee)
	{
		global::OcclusionCulling.Cell cell = occludee.cell;
		global::OcclusionCulling.SmartList smartList = occludee.isStatic ? cell.staticBucket : cell.dynamicBucket;
		global::OcclusionCulling.gridChanged.Enqueue(cell);
		smartList.Remove(occludee);
		if (cell.staticBucket.Count == 0 && cell.dynamicBucket.Count == 0)
		{
			global::OcclusionCulling.grid.Remove(cell);
			cell.Reset();
		}
		occludee.cell = null;
	}

	// Token: 0x06007284 RID: 29316 RVA: 0x00286F4C File Offset: 0x0028514C
	public void UpdateGridBuffers()
	{
		if (global::OcclusionCulling.gridSet.CheckResize(global::OcclusionCulling.grid.Size, 256))
		{
			if (this.debugSettings.log)
			{
				Debug.Log("[OcclusionCulling] Resized grid to " + global::OcclusionCulling.grid.Size.ToString());
			}
			for (int i = 0; i < global::OcclusionCulling.grid.Size; i++)
			{
				if (global::OcclusionCulling.grid[i] != null)
				{
					global::OcclusionCulling.gridChanged.Enqueue(global::OcclusionCulling.grid[i]);
				}
			}
		}
		bool flag = global::OcclusionCulling.gridChanged.Count > 0;
		while (global::OcclusionCulling.gridChanged.Count > 0)
		{
			global::OcclusionCulling.Cell cell = global::OcclusionCulling.gridChanged.Dequeue();
			global::OcclusionCulling.gridSet.inputData[cell.hashedPoolIndex] = cell.sphereBounds;
		}
		if (flag)
		{
			global::OcclusionCulling.gridSet.UploadData();
		}
	}

	// Token: 0x06007285 RID: 29317 RVA: 0x00287030 File Offset: 0x00285230
	private static bool FrustumCull(Vector4[] planes, Vector4 testSphere)
	{
		for (int i = 0; i < 6; i++)
		{
			if (planes[i].x * testSphere.x + planes[i].y * testSphere.y + planes[i].z * testSphere.z + planes[i].w < -testSphere.w)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06007286 RID: 29318 RVA: 0x002870A0 File Offset: 0x002852A0
	private static int ProcessOccludees_Safe(global::OcclusionCulling.SimpleList<global::OccludeeState.State> states, global::OcclusionCulling.SmartList bucket, Color32[] results, global::OcclusionCulling.SimpleList<int> changed, Vector4[] frustumPlanes, float time, uint frame)
	{
		int num = 0;
		for (int i = 0; i < bucket.Size; i++)
		{
			global::OccludeeState occludeeState = bucket[i];
			if (occludeeState != null && occludeeState.slot < results.Length)
			{
				int slot = occludeeState.slot;
				global::OccludeeState.State state = states[slot];
				bool flag = global::OcclusionCulling.FrustumCull(frustumPlanes, state.sphereBounds);
				bool flag2 = results[slot].r > 0 && flag;
				if (flag2 || frame < state.waitFrame)
				{
					state.waitTime = time + state.minTimeVisible;
				}
				if (!flag2)
				{
					flag2 = (time < state.waitTime);
				}
				if (flag2 != state.isVisible > 0)
				{
					if (state.callback != 0)
					{
						changed.Add(slot);
					}
					else
					{
						state.isVisible = (flag2 ? 1 : 0);
					}
				}
				states[slot] = state;
				num += (int)state.isVisible;
			}
		}
		return num;
	}

	// Token: 0x06007287 RID: 29319 RVA: 0x0028718C File Offset: 0x0028538C
	private static int ProcessOccludees_Fast(global::OccludeeState.State[] states, int[] bucket, int bucketCount, Color32[] results, int resultCount, int[] changed, ref int changedCount, Vector4[] frustumPlanes, float time, uint frame)
	{
		int num = 0;
		for (int i = 0; i < bucketCount; i++)
		{
			int num2 = bucket[i];
			if (num2 >= 0 && num2 < resultCount && states[num2].active != 0)
			{
				global::OccludeeState.State state = states[num2];
				bool flag = global::OcclusionCulling.FrustumCull(frustumPlanes, state.sphereBounds);
				bool flag2 = results[num2].r > 0 && flag;
				if (flag2 || frame < state.waitFrame)
				{
					state.waitTime = time + state.minTimeVisible;
				}
				if (!flag2)
				{
					flag2 = (time < state.waitTime);
				}
				if (flag2 != state.isVisible > 0)
				{
					if (state.callback != 0)
					{
						int num3 = changedCount;
						changedCount = num3 + 1;
						changed[num3] = num2;
					}
					else
					{
						state.isVisible = (flag2 ? 1 : 0);
					}
				}
				states[num2] = state;
				num += (flag2 ? 0 : 1);
			}
		}
		return num;
	}

	// Token: 0x06007288 RID: 29320
	[DllImport("Renderer", EntryPoint = "CULL_ProcessOccludees")]
	private static extern int ProcessOccludees_Native(ref global::OccludeeState.State states, ref int bucket, int bucketCount, ref Color32 results, int resultCount, ref int changed, ref int changedCount, ref Vector4 frustumPlanes, float time, uint frame);

	// Token: 0x06007289 RID: 29321 RVA: 0x00287278 File Offset: 0x00285478
	private void ApplyVisibility_Safe(float time, uint frame)
	{
		bool ready = global::OcclusionCulling.staticSet.Ready;
		bool ready2 = global::OcclusionCulling.dynamicSet.Ready;
		for (int i = 0; i < global::OcclusionCulling.grid.Size; i++)
		{
			global::OcclusionCulling.Cell cell = global::OcclusionCulling.grid[i];
			if (cell != null && global::OcclusionCulling.gridSet.resultData.Length != 0)
			{
				bool flag = global::OcclusionCulling.FrustumCull(this.frustumPlanes, cell.sphereBounds);
				bool flag2 = global::OcclusionCulling.gridSet.resultData[i].r > 0 && flag;
				if (cell.isVisible || flag2)
				{
					int num = 0;
					int num2 = 0;
					if (ready && cell.staticBucket.Count > 0)
					{
						num = global::OcclusionCulling.ProcessOccludees_Safe(global::OcclusionCulling.staticStates, cell.staticBucket, global::OcclusionCulling.staticSet.resultData, global::OcclusionCulling.staticVisibilityChanged, this.frustumPlanes, time, frame);
					}
					if (ready2 && cell.dynamicBucket.Count > 0)
					{
						num2 = global::OcclusionCulling.ProcessOccludees_Safe(global::OcclusionCulling.dynamicStates, cell.dynamicBucket, global::OcclusionCulling.dynamicSet.resultData, global::OcclusionCulling.dynamicVisibilityChanged, this.frustumPlanes, time, frame);
					}
					cell.isVisible = (flag2 || num < cell.staticBucket.Count || num2 < cell.dynamicBucket.Count);
				}
			}
		}
	}

	// Token: 0x0600728A RID: 29322 RVA: 0x002873BC File Offset: 0x002855BC
	private void ApplyVisibility_Fast(float time, uint frame)
	{
		bool ready = global::OcclusionCulling.staticSet.Ready;
		bool ready2 = global::OcclusionCulling.dynamicSet.Ready;
		for (int i = 0; i < global::OcclusionCulling.grid.Size; i++)
		{
			global::OcclusionCulling.Cell cell = global::OcclusionCulling.grid[i];
			if (cell != null && global::OcclusionCulling.gridSet.resultData.Length != 0)
			{
				bool flag = global::OcclusionCulling.FrustumCull(this.frustumPlanes, cell.sphereBounds);
				bool flag2 = global::OcclusionCulling.gridSet.resultData[i].r > 0 && flag;
				if (cell.isVisible || flag2)
				{
					int num = 0;
					int num2 = 0;
					if (ready && cell.staticBucket.Count > 0)
					{
						num = global::OcclusionCulling.ProcessOccludees_Fast(global::OcclusionCulling.staticStates.array, cell.staticBucket.Slots, cell.staticBucket.Size, global::OcclusionCulling.staticSet.resultData, global::OcclusionCulling.staticSet.resultData.Length, global::OcclusionCulling.staticVisibilityChanged.array, ref global::OcclusionCulling.staticVisibilityChanged.count, this.frustumPlanes, time, frame);
					}
					if (ready2 && cell.dynamicBucket.Count > 0)
					{
						num2 = global::OcclusionCulling.ProcessOccludees_Fast(global::OcclusionCulling.dynamicStates.array, cell.dynamicBucket.Slots, cell.dynamicBucket.Size, global::OcclusionCulling.dynamicSet.resultData, global::OcclusionCulling.dynamicSet.resultData.Length, global::OcclusionCulling.dynamicVisibilityChanged.array, ref global::OcclusionCulling.dynamicVisibilityChanged.count, this.frustumPlanes, time, frame);
					}
					cell.isVisible = (flag2 || num < cell.staticBucket.Count || num2 < cell.dynamicBucket.Count);
				}
			}
		}
	}

	// Token: 0x0600728B RID: 29323 RVA: 0x00287560 File Offset: 0x00285760
	private void ApplyVisibility_Native(float time, uint frame)
	{
		bool ready = global::OcclusionCulling.staticSet.Ready;
		bool ready2 = global::OcclusionCulling.dynamicSet.Ready;
		for (int i = 0; i < global::OcclusionCulling.grid.Size; i++)
		{
			global::OcclusionCulling.Cell cell = global::OcclusionCulling.grid[i];
			if (cell != null && global::OcclusionCulling.gridSet.resultData.Length != 0)
			{
				bool flag = global::OcclusionCulling.FrustumCull(this.frustumPlanes, cell.sphereBounds);
				bool flag2 = global::OcclusionCulling.gridSet.resultData[i].r > 0 && flag;
				if (cell.isVisible || flag2)
				{
					int num = 0;
					int num2 = 0;
					if (ready && cell.staticBucket.Count > 0)
					{
						num = global::OcclusionCulling.ProcessOccludees_Native(ref global::OcclusionCulling.staticStates.array[0], ref cell.staticBucket.Slots[0], cell.staticBucket.Size, ref global::OcclusionCulling.staticSet.resultData[0], global::OcclusionCulling.staticSet.resultData.Length, ref global::OcclusionCulling.staticVisibilityChanged.array[0], ref global::OcclusionCulling.staticVisibilityChanged.count, ref this.frustumPlanes[0], time, frame);
					}
					if (ready2 && cell.dynamicBucket.Count > 0)
					{
						num2 = global::OcclusionCulling.ProcessOccludees_Native(ref global::OcclusionCulling.dynamicStates.array[0], ref cell.dynamicBucket.Slots[0], cell.dynamicBucket.Size, ref global::OcclusionCulling.dynamicSet.resultData[0], global::OcclusionCulling.dynamicSet.resultData.Length, ref global::OcclusionCulling.dynamicVisibilityChanged.array[0], ref global::OcclusionCulling.dynamicVisibilityChanged.count, ref this.frustumPlanes[0], time, frame);
					}
					cell.isVisible = (flag2 || num < cell.staticBucket.Count || num2 < cell.dynamicBucket.Count);
				}
			}
		}
	}

	// Token: 0x0600728C RID: 29324 RVA: 0x00287748 File Offset: 0x00285948
	private void ApplyVisibility_Passthrough(float time, uint frame)
	{
		global::OccludeeState.State[] array = global::OcclusionCulling.staticStates.array;
		global::OccludeeState.State[] array2 = global::OcclusionCulling.dynamicStates.array;
		for (int i = 0; i < global::OcclusionCulling.grid.Size; i++)
		{
			global::OcclusionCulling.Cell cell = global::OcclusionCulling.grid[i];
			if (cell != null)
			{
				int[] slots = cell.staticBucket.Slots;
				int size = cell.staticBucket.Size;
				int num = global::OcclusionCulling.staticSet.resultData.Length;
				for (int j = 0; j < size; j++)
				{
					int num2 = slots[j];
					if (num2 >= 0 && num2 < num && array[num2].active != 0 && array[num2].isVisible == 0)
					{
						if (array[num2].callback != 0)
						{
							int[] array3 = global::OcclusionCulling.staticVisibilityChanged.array;
							global::OcclusionCulling.SimpleList<int> simpleList = global::OcclusionCulling.staticVisibilityChanged;
							int count = simpleList.count;
							simpleList.count = count + 1;
							array3[count] = num2;
						}
						else
						{
							array[num2].isVisible = 1;
						}
					}
				}
				int[] slots2 = cell.dynamicBucket.Slots;
				int size2 = cell.dynamicBucket.Size;
				int num3 = global::OcclusionCulling.dynamicSet.resultData.Length;
				for (int k = 0; k < size2; k++)
				{
					int num4 = slots2[k];
					if (num4 >= 0 && num4 < num3 && array2[num4].active != 0 && array2[num4].isVisible == 0)
					{
						if (array2[num4].callback != 0)
						{
							int[] array4 = global::OcclusionCulling.dynamicVisibilityChanged.array;
							global::OcclusionCulling.SimpleList<int> simpleList2 = global::OcclusionCulling.dynamicVisibilityChanged;
							int count = simpleList2.count;
							simpleList2.count = count + 1;
							array4[count] = num4;
						}
						else
						{
							array2[num4].isVisible = 1;
						}
					}
				}
				cell.isVisible = true;
			}
		}
	}

	// Token: 0x04006BD5 RID: 27605
	public ComputeShader computeShader;

	// Token: 0x04006BD6 RID: 27606
	public bool usePixelShaderFallback = true;

	// Token: 0x04006BD7 RID: 27607
	public bool useAsyncReadAPI;

	// Token: 0x04006BD8 RID: 27608
	private Camera camera;

	// Token: 0x04006BD9 RID: 27609
	private const int ComputeThreadsPerGroup = 64;

	// Token: 0x04006BDA RID: 27610
	private const int InputBufferStride = 16;

	// Token: 0x04006BDB RID: 27611
	private const int ResultBufferStride = 4;

	// Token: 0x04006BDC RID: 27612
	private const int OccludeeMaxSlotsPerPool = 1048576;

	// Token: 0x04006BDD RID: 27613
	private const int OccludeePoolGranularity = 2048;

	// Token: 0x04006BDE RID: 27614
	private const int StateBufferGranularity = 2048;

	// Token: 0x04006BDF RID: 27615
	private const int GridBufferGranularity = 256;

	// Token: 0x04006BE0 RID: 27616
	private static Queue<global::OccludeeState> statePool = new Queue<global::OccludeeState>();

	// Token: 0x04006BE1 RID: 27617
	private static global::OcclusionCulling.SimpleList<global::OccludeeState> staticOccludees = new global::OcclusionCulling.SimpleList<global::OccludeeState>(2048);

	// Token: 0x04006BE2 RID: 27618
	private static global::OcclusionCulling.SimpleList<global::OccludeeState.State> staticStates = new global::OcclusionCulling.SimpleList<global::OccludeeState.State>(2048);

	// Token: 0x04006BE3 RID: 27619
	private static global::OcclusionCulling.SimpleList<int> staticVisibilityChanged = new global::OcclusionCulling.SimpleList<int>(1024);

	// Token: 0x04006BE4 RID: 27620
	private static global::OcclusionCulling.SimpleList<global::OccludeeState> dynamicOccludees = new global::OcclusionCulling.SimpleList<global::OccludeeState>(2048);

	// Token: 0x04006BE5 RID: 27621
	private static global::OcclusionCulling.SimpleList<global::OccludeeState.State> dynamicStates = new global::OcclusionCulling.SimpleList<global::OccludeeState.State>(2048);

	// Token: 0x04006BE6 RID: 27622
	private static global::OcclusionCulling.SimpleList<int> dynamicVisibilityChanged = new global::OcclusionCulling.SimpleList<int>(1024);

	// Token: 0x04006BE7 RID: 27623
	private static List<int> staticChanged = new List<int>(256);

	// Token: 0x04006BE8 RID: 27624
	private static Queue<int> staticRecycled = new Queue<int>();

	// Token: 0x04006BE9 RID: 27625
	private static List<int> dynamicChanged = new List<int>(1024);

	// Token: 0x04006BEA RID: 27626
	private static Queue<int> dynamicRecycled = new Queue<int>();

	// Token: 0x04006BEB RID: 27627
	private static global::OcclusionCulling.BufferSet staticSet = new global::OcclusionCulling.BufferSet();

	// Token: 0x04006BEC RID: 27628
	private static global::OcclusionCulling.BufferSet dynamicSet = new global::OcclusionCulling.BufferSet();

	// Token: 0x04006BED RID: 27629
	private static global::OcclusionCulling.BufferSet gridSet = new global::OcclusionCulling.BufferSet();

	// Token: 0x04006BEE RID: 27630
	private Vector4[] frustumPlanes = new Vector4[6];

	// Token: 0x04006BEF RID: 27631
	private string[] frustumPropNames = new string[6];

	// Token: 0x04006BF0 RID: 27632
	private float[] matrixToFloatTemp = new float[16];

	// Token: 0x04006BF1 RID: 27633
	private Material fallbackMat;

	// Token: 0x04006BF2 RID: 27634
	private Material depthCopyMat;

	// Token: 0x04006BF3 RID: 27635
	private Matrix4x4 viewMatrix;

	// Token: 0x04006BF4 RID: 27636
	private Matrix4x4 projMatrix;

	// Token: 0x04006BF5 RID: 27637
	private Matrix4x4 viewProjMatrix;

	// Token: 0x04006BF6 RID: 27638
	private Matrix4x4 prevViewProjMatrix;

	// Token: 0x04006BF7 RID: 27639
	private Matrix4x4 invViewProjMatrix;

	// Token: 0x04006BF8 RID: 27640
	private bool useNativePath = true;

	// Token: 0x04006BF9 RID: 27641
	private static global::OcclusionCulling instance;

	// Token: 0x04006BFA RID: 27642
	public static bool Passthrough = false;

	// Token: 0x04006BFB RID: 27643
	private static GraphicsDeviceType[] supportedDeviceTypes = new GraphicsDeviceType[]
	{
		GraphicsDeviceType.Direct3D11
	};

	// Token: 0x04006BFC RID: 27644
	private static bool _enabled = false;

	// Token: 0x04006BFD RID: 27645
	private static bool _safeMode = false;

	// Token: 0x04006BFE RID: 27646
	private static global::OcclusionCulling.DebugFilter _debugShow = global::OcclusionCulling.DebugFilter.Off;

	// Token: 0x04006BFF RID: 27647
	public global::OcclusionCulling.DebugSettings debugSettings = new global::OcclusionCulling.DebugSettings();

	// Token: 0x04006C00 RID: 27648
	private Material debugMipMat;

	// Token: 0x04006C01 RID: 27649
	private const float debugDrawDuration = 0.0334f;

	// Token: 0x04006C02 RID: 27650
	private Material downscaleMat;

	// Token: 0x04006C03 RID: 27651
	private Material blitCopyMat;

	// Token: 0x04006C04 RID: 27652
	private int hiZLevelCount;

	// Token: 0x04006C05 RID: 27653
	private int hiZWidth;

	// Token: 0x04006C06 RID: 27654
	private int hiZHeight;

	// Token: 0x04006C07 RID: 27655
	private RenderTexture depthTexture;

	// Token: 0x04006C08 RID: 27656
	private RenderTexture hiZTexture;

	// Token: 0x04006C09 RID: 27657
	private RenderTexture[] hiZLevels;

	// Token: 0x04006C0A RID: 27658
	private const int GridCellsPerAxis = 2097152;

	// Token: 0x04006C0B RID: 27659
	private const int GridHalfCellsPerAxis = 1048576;

	// Token: 0x04006C0C RID: 27660
	private const int GridMinHalfCellsPerAxis = -1048575;

	// Token: 0x04006C0D RID: 27661
	private const int GridMaxHalfCellsPerAxis = 1048575;

	// Token: 0x04006C0E RID: 27662
	private const float GridCellSize = 100f;

	// Token: 0x04006C0F RID: 27663
	private const float GridHalfCellSize = 50f;

	// Token: 0x04006C10 RID: 27664
	private const float GridRcpCellSize = 0.01f;

	// Token: 0x04006C11 RID: 27665
	private const int GridPoolCapacity = 16384;

	// Token: 0x04006C12 RID: 27666
	private const int GridPoolGranularity = 4096;

	// Token: 0x04006C13 RID: 27667
	private static global::OcclusionCulling.HashedPool<global::OcclusionCulling.Cell> grid = new global::OcclusionCulling.HashedPool<global::OcclusionCulling.Cell>(16384, 4096);

	// Token: 0x04006C14 RID: 27668
	private static Queue<global::OcclusionCulling.Cell> gridChanged = new Queue<global::OcclusionCulling.Cell>();

	// Token: 0x02001377 RID: 4983
	public class BufferSet
	{
		// Token: 0x170008E3 RID: 2275
		// (get) Token: 0x0600728F RID: 29327 RVA: 0x00287A58 File Offset: 0x00285C58
		public bool Ready
		{
			get
			{
				return this.resultData.Length != 0;
			}
		}

		// Token: 0x06007290 RID: 29328 RVA: 0x00287A64 File Offset: 0x00285C64
		public void Attach(global::OcclusionCulling culling)
		{
			this.culling = culling;
		}

		// Token: 0x06007291 RID: 29329 RVA: 0x00287A70 File Offset: 0x00285C70
		public void Dispose(bool data = true)
		{
			if (this.inputBuffer != null)
			{
				this.inputBuffer.Dispose();
				this.inputBuffer = null;
			}
			if (this.resultBuffer != null)
			{
				this.resultBuffer.Dispose();
				this.resultBuffer = null;
			}
			if (this.inputTexture != null)
			{
				UnityEngine.Object.DestroyImmediate(this.inputTexture);
				this.inputTexture = null;
			}
			if (this.resultTexture != null)
			{
				RenderTexture.active = null;
				this.resultTexture.Release();
				UnityEngine.Object.DestroyImmediate(this.resultTexture);
				this.resultTexture = null;
			}
			if (this.resultReadTexture != null)
			{
				UnityEngine.Object.DestroyImmediate(this.resultReadTexture);
				this.resultReadTexture = null;
			}
			if (this.readbackInst != IntPtr.Zero)
			{
				RustNative.Graphics.BufferReadback.Destroy(this.readbackInst);
				this.readbackInst = IntPtr.Zero;
			}
			if (data)
			{
				this.inputData = new Color[0];
				this.resultData = new Color32[0];
				this.capacity = 0;
				this.count = 0;
			}
		}

		// Token: 0x06007292 RID: 29330 RVA: 0x00287B74 File Offset: 0x00285D74
		public bool CheckResize(int count, int granularity)
		{
			if (count > this.capacity || (this.culling.usePixelShaderFallback && this.resultTexture != null && !this.resultTexture.IsCreated()))
			{
				this.Dispose(false);
				int num = this.capacity;
				int num2 = count / granularity * granularity + granularity;
				if (this.culling.usePixelShaderFallback)
				{
					this.width = Mathf.CeilToInt(Mathf.Sqrt((float)num2));
					this.height = Mathf.CeilToInt((float)num2 / (float)this.width);
					this.inputTexture = new Texture2D(this.width, this.height, TextureFormat.RGBAFloat, false, true);
					this.inputTexture.name = "_Input";
					this.inputTexture.filterMode = FilterMode.Point;
					this.inputTexture.wrapMode = TextureWrapMode.Clamp;
					this.resultTexture = new RenderTexture(this.width, this.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
					this.resultTexture.name = "_Result";
					this.resultTexture.filterMode = FilterMode.Point;
					this.resultTexture.wrapMode = TextureWrapMode.Clamp;
					this.resultTexture.useMipMap = false;
					this.resultTexture.Create();
					this.resultReadTexture = new Texture2D(this.width, this.height, TextureFormat.ARGB32, false, true);
					this.resultReadTexture.name = "_ResultRead";
					this.resultReadTexture.filterMode = FilterMode.Point;
					this.resultReadTexture.wrapMode = TextureWrapMode.Clamp;
					if (!this.culling.useAsyncReadAPI)
					{
						this.readbackInst = RustNative.Graphics.BufferReadback.CreateForTexture(this.resultTexture.GetNativeTexturePtr(), (uint)this.width, (uint)this.height, (uint)this.resultTexture.format);
					}
					this.capacity = this.width * this.height;
				}
				else
				{
					this.inputBuffer = new ComputeBuffer(num2, 16);
					this.resultBuffer = new ComputeBuffer(num2, 4);
					if (!this.culling.useAsyncReadAPI)
					{
						uint size = (uint)(this.capacity * 4);
						this.readbackInst = RustNative.Graphics.BufferReadback.CreateForBuffer(this.resultBuffer.GetNativeBufferPtr(), size);
					}
					this.capacity = num2;
				}
				Array.Resize<Color>(ref this.inputData, this.capacity);
				Array.Resize<Color32>(ref this.resultData, this.capacity);
				Color32 color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
				for (int i = num; i < this.capacity; i++)
				{
					this.resultData[i] = color;
				}
				this.count = count;
				return true;
			}
			return false;
		}

		// Token: 0x06007293 RID: 29331 RVA: 0x00287DE8 File Offset: 0x00285FE8
		public void UploadData()
		{
			if (this.culling.usePixelShaderFallback)
			{
				this.inputTexture.SetPixels(this.inputData);
				this.inputTexture.Apply();
				return;
			}
			this.inputBuffer.SetData(this.inputData);
		}

		// Token: 0x06007294 RID: 29332 RVA: 0x00287E28 File Offset: 0x00286028
		private int AlignDispatchSize(int dispatchSize)
		{
			return (dispatchSize + 63) / 64;
		}

		// Token: 0x06007295 RID: 29333 RVA: 0x00287E34 File Offset: 0x00286034
		public void Dispatch(int count)
		{
			if (this.culling.usePixelShaderFallback)
			{
				RenderBuffer activeColorBuffer = UnityEngine.Graphics.activeColorBuffer;
				RenderBuffer activeDepthBuffer = UnityEngine.Graphics.activeDepthBuffer;
				this.culling.fallbackMat.SetTexture("_Input", this.inputTexture);
				UnityEngine.Graphics.Blit(this.inputTexture, this.resultTexture, this.culling.fallbackMat, 0);
				UnityEngine.Graphics.SetRenderTarget(activeColorBuffer, activeDepthBuffer);
				return;
			}
			if (this.inputBuffer != null)
			{
				this.culling.computeShader.SetBuffer(0, "_Input", this.inputBuffer);
				this.culling.computeShader.SetBuffer(0, "_Result", this.resultBuffer);
				this.culling.computeShader.Dispatch(0, this.AlignDispatchSize(count), 1, 1);
			}
		}

		// Token: 0x06007296 RID: 29334 RVA: 0x00287EF4 File Offset: 0x002860F4
		public void IssueRead()
		{
			if (!global::OcclusionCulling.SafeMode)
			{
				if (this.culling.useAsyncReadAPI)
				{
					if (this.asyncRequests.Count < 10)
					{
						AsyncGPUReadbackRequest item;
						if (this.culling.usePixelShaderFallback)
						{
							item = AsyncGPUReadback.Request(this.resultTexture, 0, null);
						}
						else
						{
							item = AsyncGPUReadback.Request(this.resultBuffer, null);
						}
						this.asyncRequests.Enqueue(item);
						return;
					}
				}
				else if (this.readbackInst != IntPtr.Zero)
				{
					RustNative.Graphics.BufferReadback.IssueRead(this.readbackInst);
				}
			}
		}

		// Token: 0x06007297 RID: 29335 RVA: 0x00287F78 File Offset: 0x00286178
		public void GetResults()
		{
			if (this.resultData != null && this.resultData.Length != 0)
			{
				if (!global::OcclusionCulling.SafeMode)
				{
					if (this.culling.useAsyncReadAPI)
					{
						while (this.asyncRequests.Count > 0)
						{
							AsyncGPUReadbackRequest asyncGPUReadbackRequest = this.asyncRequests.Peek();
							if (asyncGPUReadbackRequest.hasError)
							{
								this.asyncRequests.Dequeue();
							}
							else
							{
								if (!asyncGPUReadbackRequest.done)
								{
									return;
								}
								NativeArray<Color32> data = asyncGPUReadbackRequest.GetData<Color32>(0);
								for (int i = 0; i < data.Length; i++)
								{
									this.resultData[i] = data[i];
								}
								this.asyncRequests.Dequeue();
							}
						}
						return;
					}
					if (this.readbackInst != IntPtr.Zero)
					{
						RustNative.Graphics.BufferReadback.GetData(this.readbackInst, ref this.resultData[0]);
						return;
					}
				}
				else
				{
					if (this.culling.usePixelShaderFallback)
					{
						RenderTexture.active = this.resultTexture;
						this.resultReadTexture.ReadPixels(new Rect(0f, 0f, (float)this.width, (float)this.height), 0, 0);
						this.resultReadTexture.Apply();
						Array.Copy(this.resultReadTexture.GetPixels32(), this.resultData, this.resultData.Length);
						return;
					}
					this.resultBuffer.GetData(this.resultData);
				}
			}
		}

		// Token: 0x04006C15 RID: 27669
		public ComputeBuffer inputBuffer;

		// Token: 0x04006C16 RID: 27670
		public ComputeBuffer resultBuffer;

		// Token: 0x04006C17 RID: 27671
		public int width;

		// Token: 0x04006C18 RID: 27672
		public int height;

		// Token: 0x04006C19 RID: 27673
		public int capacity;

		// Token: 0x04006C1A RID: 27674
		public int count;

		// Token: 0x04006C1B RID: 27675
		public Texture2D inputTexture;

		// Token: 0x04006C1C RID: 27676
		public RenderTexture resultTexture;

		// Token: 0x04006C1D RID: 27677
		public Texture2D resultReadTexture;

		// Token: 0x04006C1E RID: 27678
		public Color[] inputData = new Color[0];

		// Token: 0x04006C1F RID: 27679
		public Color32[] resultData = new Color32[0];

		// Token: 0x04006C20 RID: 27680
		private global::OcclusionCulling culling;

		// Token: 0x04006C21 RID: 27681
		private const int MaxAsyncGPUReadbackRequests = 10;

		// Token: 0x04006C22 RID: 27682
		private Queue<AsyncGPUReadbackRequest> asyncRequests = new Queue<AsyncGPUReadbackRequest>();

		// Token: 0x04006C23 RID: 27683
		public IntPtr readbackInst = IntPtr.Zero;
	}

	// Token: 0x02001378 RID: 4984
	// (Invoke) Token: 0x0600729A RID: 29338
	public delegate void OnVisibilityChanged(bool visible);

	// Token: 0x02001379 RID: 4985
	public enum DebugFilter
	{
		// Token: 0x04006C25 RID: 27685
		Off,
		// Token: 0x04006C26 RID: 27686
		Dynamic,
		// Token: 0x04006C27 RID: 27687
		Static,
		// Token: 0x04006C28 RID: 27688
		Grid,
		// Token: 0x04006C29 RID: 27689
		All
	}

	// Token: 0x0200137A RID: 4986
	[Flags]
	public enum DebugMask
	{
		// Token: 0x04006C2B RID: 27691
		Off = 0,
		// Token: 0x04006C2C RID: 27692
		Dynamic = 1,
		// Token: 0x04006C2D RID: 27693
		Static = 2,
		// Token: 0x04006C2E RID: 27694
		Grid = 4,
		// Token: 0x04006C2F RID: 27695
		All = 7
	}

	// Token: 0x0200137B RID: 4987
	[Serializable]
	public class DebugSettings
	{
		// Token: 0x04006C30 RID: 27696
		public bool log;

		// Token: 0x04006C31 RID: 27697
		public bool showAllVisible;

		// Token: 0x04006C32 RID: 27698
		public bool showMipChain;

		// Token: 0x04006C33 RID: 27699
		public bool showMain;

		// Token: 0x04006C34 RID: 27700
		public int showMainLod;

		// Token: 0x04006C35 RID: 27701
		public bool showFallback;

		// Token: 0x04006C36 RID: 27702
		public bool showStats;

		// Token: 0x04006C37 RID: 27703
		public bool showScreenBounds;

		// Token: 0x04006C38 RID: 27704
		public global::OcclusionCulling.DebugMask showMask;

		// Token: 0x04006C39 RID: 27705
		public LayerMask layerFilter = -1;
	}

	// Token: 0x0200137C RID: 4988
	public class HashedPoolValue
	{
		// Token: 0x04006C3A RID: 27706
		public ulong hashedPoolKey = ulong.MaxValue;

		// Token: 0x04006C3B RID: 27707
		public int hashedPoolIndex = -1;
	}

	// Token: 0x0200137D RID: 4989
	public class HashedPool<TValueType> where TValueType : global::OcclusionCulling.HashedPoolValue, new()
	{
		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x0600729F RID: 29343 RVA: 0x0028813C File Offset: 0x0028633C
		public int Size
		{
			get
			{
				return this.list.Count;
			}
		}

		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x060072A0 RID: 29344 RVA: 0x0028814C File Offset: 0x0028634C
		public int Count
		{
			get
			{
				return this.dict.Count;
			}
		}

		// Token: 0x170008E6 RID: 2278
		public TValueType this[int i]
		{
			get
			{
				return this.list[i];
			}
			set
			{
				this.list[i] = value;
			}
		}

		// Token: 0x060072A3 RID: 29347 RVA: 0x0028817C File Offset: 0x0028637C
		public HashedPool(int capacity, int granularity)
		{
			this.granularity = granularity;
			this.dict = new Dictionary<ulong, TValueType>(capacity);
			this.pool = new List<TValueType>(capacity);
			this.list = new List<TValueType>(capacity);
			this.recycled = new Queue<TValueType>();
		}

		// Token: 0x060072A4 RID: 29348 RVA: 0x002881BC File Offset: 0x002863BC
		public void Clear()
		{
			this.dict.Clear();
			this.pool.Clear();
			this.list.Clear();
			this.recycled.Clear();
		}

		// Token: 0x060072A5 RID: 29349 RVA: 0x002881EC File Offset: 0x002863EC
		public TValueType Add(ulong key, int capacityGranularity = 16)
		{
			TValueType tvalueType;
			if (this.recycled.Count > 0)
			{
				tvalueType = this.recycled.Dequeue();
				this.list[tvalueType.hashedPoolIndex] = tvalueType;
			}
			else
			{
				int count = this.pool.Count;
				if (count == this.pool.Capacity)
				{
					this.pool.Capacity += this.granularity;
				}
				tvalueType = Activator.CreateInstance<TValueType>();
				tvalueType.hashedPoolIndex = count;
				this.pool.Add(tvalueType);
				this.list.Add(tvalueType);
			}
			tvalueType.hashedPoolKey = key;
			this.dict.Add(key, tvalueType);
			return tvalueType;
		}

		// Token: 0x060072A6 RID: 29350 RVA: 0x002882A4 File Offset: 0x002864A4
		public void Remove(TValueType value)
		{
			this.dict.Remove(value.hashedPoolKey);
			this.list[value.hashedPoolIndex] = default(TValueType);
			this.recycled.Enqueue(value);
			value.hashedPoolKey = ulong.MaxValue;
		}

		// Token: 0x060072A7 RID: 29351 RVA: 0x00288300 File Offset: 0x00286500
		public bool TryGetValue(ulong key, out TValueType value)
		{
			return this.dict.TryGetValue(key, out value);
		}

		// Token: 0x060072A8 RID: 29352 RVA: 0x00288310 File Offset: 0x00286510
		public bool ContainsKey(ulong key)
		{
			return this.dict.ContainsKey(key);
		}

		// Token: 0x04006C3C RID: 27708
		private int granularity;

		// Token: 0x04006C3D RID: 27709
		private Dictionary<ulong, TValueType> dict;

		// Token: 0x04006C3E RID: 27710
		private List<TValueType> pool;

		// Token: 0x04006C3F RID: 27711
		private List<TValueType> list;

		// Token: 0x04006C40 RID: 27712
		private Queue<TValueType> recycled;
	}

	// Token: 0x0200137E RID: 4990
	public class SimpleList<T>
	{
		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x060072A9 RID: 29353 RVA: 0x00288320 File Offset: 0x00286520
		public int Count
		{
			get
			{
				return this.count;
			}
		}

		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x060072AA RID: 29354 RVA: 0x00288328 File Offset: 0x00286528
		// (set) Token: 0x060072AB RID: 29355 RVA: 0x00288334 File Offset: 0x00286534
		public int Capacity
		{
			get
			{
				return this.array.Length;
			}
			set
			{
				if (value != this.array.Length)
				{
					if (value > 0)
					{
						T[] destinationArray = new T[value];
						if (this.count > 0)
						{
							Array.Copy(this.array, 0, destinationArray, 0, this.count);
						}
						this.array = destinationArray;
						return;
					}
					this.array = global::OcclusionCulling.SimpleList<T>.emptyArray;
				}
			}
		}

		// Token: 0x170008E9 RID: 2281
		public T this[int index]
		{
			get
			{
				return this.array[index];
			}
			set
			{
				this.array[index] = value;
			}
		}

		// Token: 0x060072AE RID: 29358 RVA: 0x002883A8 File Offset: 0x002865A8
		public SimpleList()
		{
			this.array = global::OcclusionCulling.SimpleList<T>.emptyArray;
		}

		// Token: 0x060072AF RID: 29359 RVA: 0x002883BC File Offset: 0x002865BC
		public SimpleList(int capacity)
		{
			this.array = ((capacity == 0) ? global::OcclusionCulling.SimpleList<T>.emptyArray : new T[capacity]);
		}

		// Token: 0x060072B0 RID: 29360 RVA: 0x002883DC File Offset: 0x002865DC
		public void Add(T item)
		{
			if (this.count == this.array.Length)
			{
				this.EnsureCapacity(this.count + 1);
			}
			T[] array = this.array;
			int num = this.count;
			this.count = num + 1;
			array[num] = item;
		}

		// Token: 0x060072B1 RID: 29361 RVA: 0x00288424 File Offset: 0x00286624
		public void Clear()
		{
			if (this.count > 0)
			{
				Array.Clear(this.array, 0, this.count);
				this.count = 0;
			}
		}

		// Token: 0x060072B2 RID: 29362 RVA: 0x00288448 File Offset: 0x00286648
		public bool Contains(T item)
		{
			for (int i = 0; i < this.count; i++)
			{
				if (this.array[i].Equals(item))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060072B3 RID: 29363 RVA: 0x0028848C File Offset: 0x0028668C
		public void CopyTo(T[] array)
		{
			Array.Copy(this.array, 0, array, 0, this.count);
		}

		// Token: 0x060072B4 RID: 29364 RVA: 0x002884A4 File Offset: 0x002866A4
		public void EnsureCapacity(int min)
		{
			if (this.array.Length < min)
			{
				int num = (this.array.Length == 0) ? 16 : (this.array.Length * 2);
				num = ((num < min) ? min : num);
				this.Capacity = num;
			}
		}

		// Token: 0x04006C41 RID: 27713
		private const int defaultCapacity = 16;

		// Token: 0x04006C42 RID: 27714
		private static readonly T[] emptyArray = new T[0];

		// Token: 0x04006C43 RID: 27715
		public T[] array;

		// Token: 0x04006C44 RID: 27716
		public int count;
	}

	// Token: 0x0200137F RID: 4991
	public class SmartListValue
	{
		// Token: 0x04006C45 RID: 27717
		public int hashedListIndex = -1;
	}

	// Token: 0x02001380 RID: 4992
	public class SmartList
	{
		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x060072B7 RID: 29367 RVA: 0x00288504 File Offset: 0x00286704
		public global::OccludeeState[] List
		{
			get
			{
				return this.list;
			}
		}

		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x060072B8 RID: 29368 RVA: 0x0028850C File Offset: 0x0028670C
		public int[] Slots
		{
			get
			{
				return this.slots;
			}
		}

		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x060072B9 RID: 29369 RVA: 0x00288514 File Offset: 0x00286714
		public int Size
		{
			get
			{
				return this.count;
			}
		}

		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x060072BA RID: 29370 RVA: 0x0028851C File Offset: 0x0028671C
		public int Count
		{
			get
			{
				return this.count - this.recycled.Count;
			}
		}

		// Token: 0x170008EE RID: 2286
		public global::OccludeeState this[int i]
		{
			get
			{
				return this.list[i];
			}
			set
			{
				this.list[i] = value;
			}
		}

		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x060072BD RID: 29373 RVA: 0x00288548 File Offset: 0x00286748
		// (set) Token: 0x060072BE RID: 29374 RVA: 0x00288554 File Offset: 0x00286754
		public int Capacity
		{
			get
			{
				return this.list.Length;
			}
			set
			{
				if (value != this.list.Length)
				{
					if (value > 0)
					{
						global::OccludeeState[] destinationArray = new global::OccludeeState[value];
						int[] destinationArray2 = new int[value];
						if (this.count > 0)
						{
							Array.Copy(this.list, destinationArray, this.count);
							Array.Copy(this.slots, destinationArray2, this.count);
						}
						this.list = destinationArray;
						this.slots = destinationArray2;
						return;
					}
					this.list = global::OcclusionCulling.SmartList.emptyList;
					this.slots = global::OcclusionCulling.SmartList.emptySlots;
				}
			}
		}

		// Token: 0x060072BF RID: 29375 RVA: 0x002885D0 File Offset: 0x002867D0
		public SmartList(int capacity)
		{
			this.list = new global::OccludeeState[capacity];
			this.slots = new int[capacity];
			this.recycled = new Queue<int>();
			this.count = 0;
		}

		// Token: 0x060072C0 RID: 29376 RVA: 0x00288604 File Offset: 0x00286804
		public void Add(global::OccludeeState value, int capacityGranularity = 16)
		{
			int num;
			if (this.recycled.Count > 0)
			{
				num = this.recycled.Dequeue();
				this.list[num] = value;
				this.slots[num] = value.slot;
			}
			else
			{
				num = this.count;
				if (num == this.list.Length)
				{
					this.EnsureCapacity(this.count + 1);
				}
				this.list[num] = value;
				this.slots[num] = value.slot;
				this.count++;
			}
			value.hashedListIndex = num;
		}

		// Token: 0x060072C1 RID: 29377 RVA: 0x00288690 File Offset: 0x00286890
		public void Remove(global::OccludeeState value)
		{
			int hashedListIndex = value.hashedListIndex;
			this.list[hashedListIndex] = null;
			this.slots[hashedListIndex] = -1;
			this.recycled.Enqueue(hashedListIndex);
			value.hashedListIndex = -1;
		}

		// Token: 0x060072C2 RID: 29378 RVA: 0x002886CC File Offset: 0x002868CC
		public bool Contains(global::OccludeeState value)
		{
			int hashedListIndex = value.hashedListIndex;
			return hashedListIndex >= 0 && this.list[hashedListIndex] != null;
		}

		// Token: 0x060072C3 RID: 29379 RVA: 0x002886F4 File Offset: 0x002868F4
		public void EnsureCapacity(int min)
		{
			if (this.list.Length < min)
			{
				int num = (this.list.Length == 0) ? 16 : (this.list.Length * 2);
				num = ((num < min) ? min : num);
				this.Capacity = num;
			}
		}

		// Token: 0x04006C46 RID: 27718
		private const int defaultCapacity = 16;

		// Token: 0x04006C47 RID: 27719
		private static readonly global::OccludeeState[] emptyList = new global::OccludeeState[0];

		// Token: 0x04006C48 RID: 27720
		private static readonly int[] emptySlots = new int[0];

		// Token: 0x04006C49 RID: 27721
		private global::OccludeeState[] list;

		// Token: 0x04006C4A RID: 27722
		private int[] slots;

		// Token: 0x04006C4B RID: 27723
		private Queue<int> recycled;

		// Token: 0x04006C4C RID: 27724
		private int count;
	}

	// Token: 0x02001381 RID: 4993
	[Serializable]
	public class Cell : global::OcclusionCulling.HashedPoolValue
	{
		// Token: 0x060072C5 RID: 29381 RVA: 0x0028874C File Offset: 0x0028694C
		public void Reset()
		{
			this.x = (this.y = (this.z = 0));
			this.bounds = default(Bounds);
			this.sphereBounds = Vector4.zero;
			this.isVisible = true;
			this.staticBucket = null;
			this.dynamicBucket = null;
		}

		// Token: 0x060072C6 RID: 29382 RVA: 0x002887A0 File Offset: 0x002869A0
		public global::OcclusionCulling.Cell Initialize(int x, int y, int z, Bounds bounds)
		{
			this.x = x;
			this.y = y;
			this.z = z;
			this.bounds = bounds;
			this.sphereBounds = new Vector4(bounds.center.x, bounds.center.y, bounds.center.z, bounds.extents.magnitude);
			this.isVisible = true;
			this.staticBucket = new global::OcclusionCulling.SmartList(32);
			this.dynamicBucket = new global::OcclusionCulling.SmartList(32);
			return this;
		}

		// Token: 0x04006C4D RID: 27725
		public int x;

		// Token: 0x04006C4E RID: 27726
		public int y;

		// Token: 0x04006C4F RID: 27727
		public int z;

		// Token: 0x04006C50 RID: 27728
		public Bounds bounds;

		// Token: 0x04006C51 RID: 27729
		public Vector4 sphereBounds;

		// Token: 0x04006C52 RID: 27730
		public bool isVisible;

		// Token: 0x04006C53 RID: 27731
		public global::OcclusionCulling.SmartList staticBucket;

		// Token: 0x04006C54 RID: 27732
		public global::OcclusionCulling.SmartList dynamicBucket;
	}

	// Token: 0x02001382 RID: 4994
	public struct Sphere
	{
		// Token: 0x060072C8 RID: 29384 RVA: 0x00288834 File Offset: 0x00286A34
		public bool IsValid()
		{
			return this.radius > 0f;
		}

		// Token: 0x060072C9 RID: 29385 RVA: 0x00288844 File Offset: 0x00286A44
		public Sphere(Vector3 position, float radius)
		{
			this.position = position;
			this.radius = radius;
		}

		// Token: 0x04006C55 RID: 27733
		public Vector3 position;

		// Token: 0x04006C56 RID: 27734
		public float radius;
	}
}
