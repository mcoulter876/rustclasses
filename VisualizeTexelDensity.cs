using System;
using UnityEngine;

// Token: 0x0200138A RID: 5002
[ImageEffectAllowedInSceneView]
[ExecuteInEditMode]
[AddComponentMenu("Rendering/Visualize Texture Density")]
public class VisualizeTexelDensity : MonoBehaviour
{
	// Token: 0x170008F0 RID: 2288
	// (get) Token: 0x060072F3 RID: 29427 RVA: 0x00289D88 File Offset: 0x00287F88
	public static global::VisualizeTexelDensity Instance
	{
		get
		{
			return global::VisualizeTexelDensity.instance;
		}
	}

	// Token: 0x060072F4 RID: 29428 RVA: 0x00289D90 File Offset: 0x00287F90
	private void Awake()
	{
		global::VisualizeTexelDensity.instance = this;
		this.mainCamera = base.GetComponent<Camera>();
	}

	// Token: 0x060072F5 RID: 29429 RVA: 0x00289DA4 File Offset: 0x00287FA4
	private void OnEnable()
	{
		this.mainCamera = base.GetComponent<Camera>();
		this.screenWidth = Screen.width;
		this.screenHeight = Screen.height;
		this.LoadResources();
		this.initialized = true;
	}

	// Token: 0x060072F6 RID: 29430 RVA: 0x00289DD8 File Offset: 0x00287FD8
	private void OnDisable()
	{
		this.SafeDestroyViewTexelDensity();
		this.SafeDestroyViewTexelDensityRT();
		this.initialized = false;
	}

	// Token: 0x060072F7 RID: 29431 RVA: 0x00289DF0 File Offset: 0x00287FF0
	private void LoadResources()
	{
		if (this.texelDensityGradTex == null)
		{
			this.texelDensityGradTex = (Resources.Load("TexelDensityGrad") as Texture);
		}
		if (this.texelDensityOverlayMat == null)
		{
			this.texelDensityOverlayMat = new Material(Shader.Find("Hidden/TexelDensityOverlay"))
			{
				hideFlags = HideFlags.DontSave
			};
		}
	}

	// Token: 0x060072F8 RID: 29432 RVA: 0x00289E4C File Offset: 0x0028804C
	private void SafeDestroyViewTexelDensity()
	{
		if (this.texelDensityCamera != null)
		{
			UnityEngine.Object.DestroyImmediate(this.texelDensityCamera.gameObject);
			this.texelDensityCamera = null;
		}
		if (this.texelDensityGradTex != null)
		{
			Resources.UnloadAsset(this.texelDensityGradTex);
			this.texelDensityGradTex = null;
		}
		if (this.texelDensityOverlayMat != null)
		{
			UnityEngine.Object.DestroyImmediate(this.texelDensityOverlayMat);
			this.texelDensityOverlayMat = null;
		}
	}

	// Token: 0x060072F9 RID: 29433 RVA: 0x00289EC0 File Offset: 0x002880C0
	private void SafeDestroyViewTexelDensityRT()
	{
		if (this.texelDensityRT != null)
		{
			Graphics.SetRenderTarget(null);
			this.texelDensityRT.Release();
			UnityEngine.Object.DestroyImmediate(this.texelDensityRT);
			this.texelDensityRT = null;
		}
	}

	// Token: 0x060072FA RID: 29434 RVA: 0x00289EF4 File Offset: 0x002880F4
	private void UpdateViewTexelDensity(bool screenResized)
	{
		if (this.texelDensityCamera == null)
		{
			GameObject gameObject = new GameObject("Texel Density Camera", new Type[]
			{
				typeof(Camera)
			})
			{
				hideFlags = HideFlags.HideAndDontSave
			};
			gameObject.transform.parent = this.mainCamera.transform;
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			this.texelDensityCamera = gameObject.GetComponent<Camera>();
			this.texelDensityCamera.CopyFrom(this.mainCamera);
			this.texelDensityCamera.renderingPath = RenderingPath.Forward;
			this.texelDensityCamera.allowMSAA = false;
			this.texelDensityCamera.allowHDR = false;
			this.texelDensityCamera.clearFlags = CameraClearFlags.Skybox;
			this.texelDensityCamera.depthTextureMode = DepthTextureMode.None;
			this.texelDensityCamera.SetReplacementShader(this.shader, this.shaderTag);
			this.texelDensityCamera.enabled = false;
		}
		if (this.texelDensityRT == null || screenResized || !this.texelDensityRT.IsCreated())
		{
			this.texelDensityCamera.targetTexture = null;
			this.SafeDestroyViewTexelDensityRT();
			this.texelDensityRT = new RenderTexture(this.screenWidth, this.screenHeight, 24, RenderTextureFormat.ARGB32)
			{
				hideFlags = HideFlags.DontSave
			};
			this.texelDensityRT.name = "TexelDensityRT";
			this.texelDensityRT.filterMode = FilterMode.Point;
			this.texelDensityRT.wrapMode = TextureWrapMode.Clamp;
			this.texelDensityRT.Create();
		}
		if (this.texelDensityCamera.targetTexture != this.texelDensityRT)
		{
			this.texelDensityCamera.targetTexture = this.texelDensityRT;
		}
		Shader.SetGlobalFloat("global_TexelsPerMeter", (float)this.texelsPerMeter);
		Shader.SetGlobalTexture("global_TexelDensityGrad", this.texelDensityGradTex);
		this.texelDensityCamera.fieldOfView = this.mainCamera.fieldOfView;
		this.texelDensityCamera.nearClipPlane = this.mainCamera.nearClipPlane;
		this.texelDensityCamera.farClipPlane = this.mainCamera.farClipPlane;
		this.texelDensityCamera.cullingMask = this.mainCamera.cullingMask;
	}

	// Token: 0x060072FB RID: 29435 RVA: 0x0028A114 File Offset: 0x00288314
	private bool CheckScreenResized(int width, int height)
	{
		if (this.screenWidth != width || this.screenHeight != height)
		{
			this.screenWidth = width;
			this.screenHeight = height;
			return true;
		}
		return false;
	}

	// Token: 0x060072FC RID: 29436 RVA: 0x0028A13C File Offset: 0x0028833C
	private void OnPreCull()
	{
		if (this.texelDensityCamera != null)
		{
			this.texelDensityCamera.Render();
		}
	}

	// Token: 0x060072FD RID: 29437 RVA: 0x0028A158 File Offset: 0x00288358
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this.initialized)
		{
			this.UpdateViewTexelDensity(this.CheckScreenResized(source.width, source.height));
			this.texelDensityOverlayMat.SetTexture("_TexelDensityMap", this.texelDensityRT);
			this.texelDensityOverlayMat.SetFloat("_Opacity", this.overlayOpacity);
			Graphics.Blit(source, destination, this.texelDensityOverlayMat, 0);
			return;
		}
		Graphics.Blit(source, destination);
	}

	// Token: 0x060072FE RID: 29438 RVA: 0x0028A1C8 File Offset: 0x002883C8
	private void DrawGUIText(float x, float y, Vector2 size, string text, GUIStyle fontStyle)
	{
		fontStyle.normal.textColor = Color.black;
		GUI.Label(new Rect(x - 1f, y + 1f, size.x, size.y), text, fontStyle);
		GUI.Label(new Rect(x + 1f, y - 1f, size.x, size.y), text, fontStyle);
		GUI.Label(new Rect(x + 1f, y + 1f, size.x, size.y), text, fontStyle);
		GUI.Label(new Rect(x - 1f, y - 1f, size.x, size.y), text, fontStyle);
		fontStyle.normal.textColor = Color.white;
		GUI.Label(new Rect(x, y, size.x, size.y), text, fontStyle);
	}

	// Token: 0x060072FF RID: 29439 RVA: 0x0028A2B4 File Offset: 0x002884B4
	private void OnGUI()
	{
		if (this.initialized && this.showHUD)
		{
			string text = "Texels Per Meter";
			string text2 = "0";
			string text3 = this.texelsPerMeter.ToString();
			string text4 = (this.texelsPerMeter << 1).ToString() + "+";
			float num = (float)this.texelDensityGradTex.width;
			float num2 = (float)(this.texelDensityGradTex.height * 2);
			float num3 = (float)((Screen.width - this.texelDensityGradTex.width) / 2);
			float num4 = 32f;
			GL.PushMatrix();
			GL.LoadPixelMatrix(0f, (float)Screen.width, (float)Screen.height, 0f);
			Graphics.DrawTexture(new Rect(num3 - 2f, num4 - 2f, num + 4f, num2 + 4f), Texture2D.whiteTexture);
			Graphics.DrawTexture(new Rect(num3, num4, num, num2), this.texelDensityGradTex);
			GL.PopMatrix();
			GUIStyle guistyle = new GUIStyle();
			guistyle.fontSize = 13;
			Vector2 vector = guistyle.CalcSize(new GUIContent(text));
			Vector2 size = guistyle.CalcSize(new GUIContent(text2));
			Vector2 vector2 = guistyle.CalcSize(new GUIContent(text3));
			Vector2 vector3 = guistyle.CalcSize(new GUIContent(text4));
			this.DrawGUIText(((float)Screen.width - vector.x) / 2f, num4 - vector.y - 5f, vector, text, guistyle);
			this.DrawGUIText(num3, num4 + num2 + 6f, size, text2, guistyle);
			this.DrawGUIText(((float)Screen.width - vector2.x) / 2f, num4 + num2 + 6f, vector2, text3, guistyle);
			this.DrawGUIText(num3 + num - vector3.x, num4 + num2 + 6f, vector3, text4, guistyle);
		}
	}

	// Token: 0x04006C8D RID: 27789
	public Shader shader;

	// Token: 0x04006C8E RID: 27790
	public string shaderTag = "RenderType";

	// Token: 0x04006C8F RID: 27791
	[Range(1f, 1024f)]
	public int texelsPerMeter = 256;

	// Token: 0x04006C90 RID: 27792
	[Range(0f, 1f)]
	public float overlayOpacity = 0.5f;

	// Token: 0x04006C91 RID: 27793
	public bool showHUD = true;

	// Token: 0x04006C92 RID: 27794
	private Camera mainCamera;

	// Token: 0x04006C93 RID: 27795
	private bool initialized;

	// Token: 0x04006C94 RID: 27796
	private int screenWidth;

	// Token: 0x04006C95 RID: 27797
	private int screenHeight;

	// Token: 0x04006C96 RID: 27798
	private Camera texelDensityCamera;

	// Token: 0x04006C97 RID: 27799
	private RenderTexture texelDensityRT;

	// Token: 0x04006C98 RID: 27800
	private Texture texelDensityGradTex;

	// Token: 0x04006C99 RID: 27801
	private Material texelDensityOverlayMat;

	// Token: 0x04006C9A RID: 27802
	private static global::VisualizeTexelDensity instance;
}
