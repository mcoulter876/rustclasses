using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace VLB
{
	// Token: 0x0200138E RID: 5006
	[HelpURL("http://saladgamer.com/vlb-doc/comp-lightbeam/")]
	[ExecuteInEditMode]
	[AddComponentMenu("")]
	public class BeamGeometry : MonoBehaviour
	{
		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x06007304 RID: 29444 RVA: 0x0028A54C File Offset: 0x0028874C
		// (set) Token: 0x06007305 RID: 29445 RVA: 0x0028A554 File Offset: 0x00288754
		public MeshRenderer meshRenderer { get; private set; }

		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x06007306 RID: 29446 RVA: 0x0028A560 File Offset: 0x00288760
		// (set) Token: 0x06007307 RID: 29447 RVA: 0x0028A568 File Offset: 0x00288768
		public MeshFilter meshFilter { get; private set; }

		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x06007308 RID: 29448 RVA: 0x0028A574 File Offset: 0x00288774
		// (set) Token: 0x06007309 RID: 29449 RVA: 0x0028A57C File Offset: 0x0028877C
		public Material material { get; private set; }

		// Token: 0x170008F4 RID: 2292
		// (get) Token: 0x0600730A RID: 29450 RVA: 0x0028A588 File Offset: 0x00288788
		// (set) Token: 0x0600730B RID: 29451 RVA: 0x0028A590 File Offset: 0x00288790
		public Mesh coneMesh { get; private set; }

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x0600730C RID: 29452 RVA: 0x0028A59C File Offset: 0x0028879C
		// (set) Token: 0x0600730D RID: 29453 RVA: 0x0028A5AC File Offset: 0x002887AC
		public bool visible
		{
			get
			{
				return this.meshRenderer.enabled;
			}
			set
			{
				this.meshRenderer.enabled = value;
			}
		}

		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x0600730E RID: 29454 RVA: 0x0028A5BC File Offset: 0x002887BC
		// (set) Token: 0x0600730F RID: 29455 RVA: 0x0028A5CC File Offset: 0x002887CC
		public int sortingLayerID
		{
			get
			{
				return this.meshRenderer.sortingLayerID;
			}
			set
			{
				this.meshRenderer.sortingLayerID = value;
			}
		}

		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x06007310 RID: 29456 RVA: 0x0028A5DC File Offset: 0x002887DC
		// (set) Token: 0x06007311 RID: 29457 RVA: 0x0028A5EC File Offset: 0x002887EC
		public int sortingOrder
		{
			get
			{
				return this.meshRenderer.sortingOrder;
			}
			set
			{
				this.meshRenderer.sortingOrder = value;
			}
		}

		// Token: 0x06007312 RID: 29458 RVA: 0x0028A5FC File Offset: 0x002887FC
		private void Start()
		{
		}

		// Token: 0x06007313 RID: 29459 RVA: 0x0028A600 File Offset: 0x00288800
		private void OnDestroy()
		{
			if (this.material)
			{
				UnityEngine.Object.DestroyImmediate(this.material);
				this.material = null;
			}
		}

		// Token: 0x06007314 RID: 29460 RVA: 0x0028A624 File Offset: 0x00288824
		private static bool IsUsingCustomRenderPipeline()
		{
			return RenderPipelineManager.currentPipeline != null || GraphicsSettings.renderPipelineAsset != null;
		}

		// Token: 0x06007315 RID: 29461 RVA: 0x0028A63C File Offset: 0x0028883C
		private void OnEnable()
		{
			if (BeamGeometry.IsUsingCustomRenderPipeline())
			{
				RenderPipelineManager.beginCameraRendering += this.OnBeginCameraRendering;
			}
		}

		// Token: 0x06007316 RID: 29462 RVA: 0x0028A658 File Offset: 0x00288858
		private void OnDisable()
		{
			if (BeamGeometry.IsUsingCustomRenderPipeline())
			{
				RenderPipelineManager.beginCameraRendering -= this.OnBeginCameraRendering;
			}
		}

		// Token: 0x06007317 RID: 29463 RVA: 0x0028A674 File Offset: 0x00288874
		public void Initialize(VolumetricLightBeam master, Shader shader)
		{
			HideFlags proceduralObjectsHideFlags = Consts.ProceduralObjectsHideFlags;
			this.m_Master = master;
			base.transform.SetParent(master.transform, false);
			this.material = new Material(shader);
			this.material.hideFlags = proceduralObjectsHideFlags;
			this.meshRenderer = base.gameObject.GetOrAddComponent<MeshRenderer>();
			this.meshRenderer.hideFlags = proceduralObjectsHideFlags;
			this.meshRenderer.material = this.material;
			this.meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
			this.meshRenderer.receiveShadows = false;
			this.meshRenderer.lightProbeUsage = LightProbeUsage.Off;
			if (SortingLayer.IsValid(this.m_Master.sortingLayerID))
			{
				this.sortingLayerID = this.m_Master.sortingLayerID;
			}
			else
			{
				Debug.LogError(string.Format("Beam '{0}' has an invalid sortingLayerID ({1}). Please fix it by setting a valid layer.", Utils.GetPath(this.m_Master.transform), this.m_Master.sortingLayerID));
			}
			this.sortingOrder = this.m_Master.sortingOrder;
			this.meshFilter = base.gameObject.GetOrAddComponent<MeshFilter>();
			this.meshFilter.hideFlags = proceduralObjectsHideFlags;
			base.gameObject.hideFlags = proceduralObjectsHideFlags;
		}

		// Token: 0x06007318 RID: 29464 RVA: 0x0028A798 File Offset: 0x00288998
		public void RegenerateMesh()
		{
			Debug.Assert(this.m_Master);
			base.gameObject.layer = Config.Instance.geometryLayerID;
			base.gameObject.tag = Config.Instance.geometryTag;
			if (this.coneMesh && this.m_CurrentMeshType == MeshType.Custom)
			{
				UnityEngine.Object.DestroyImmediate(this.coneMesh);
			}
			this.m_CurrentMeshType = this.m_Master.geomMeshType;
			MeshType geomMeshType = this.m_Master.geomMeshType;
			if (geomMeshType != MeshType.Shared)
			{
				if (geomMeshType == MeshType.Custom)
				{
					this.coneMesh = MeshGenerator.GenerateConeZ_Radius(1f, 1f, 1f, this.m_Master.geomCustomSides, this.m_Master.geomCustomSegments, this.m_Master.geomCap);
					this.coneMesh.hideFlags = Consts.ProceduralObjectsHideFlags;
					this.meshFilter.mesh = this.coneMesh;
				}
				else
				{
					Debug.LogError("Unsupported MeshType");
				}
			}
			else
			{
				this.coneMesh = GlobalMesh.mesh;
				this.meshFilter.sharedMesh = this.coneMesh;
			}
			this.UpdateMaterialAndBounds();
		}

		// Token: 0x06007319 RID: 29465 RVA: 0x0028A8B0 File Offset: 0x00288AB0
		private void ComputeLocalMatrix()
		{
			float num = Mathf.Max(this.m_Master.coneRadiusStart, this.m_Master.coneRadiusEnd);
			base.transform.localScale = new Vector3(num, num, this.m_Master.fadeEnd);
		}

		// Token: 0x0600731A RID: 29466 RVA: 0x0028A8F8 File Offset: 0x00288AF8
		public void UpdateMaterialAndBounds()
		{
			Debug.Assert(this.m_Master);
			this.material.renderQueue = Config.Instance.geometryRenderQueue;
			float f = this.m_Master.coneAngle * 0.017453292f / 2f;
			this.material.SetVector("_ConeSlopeCosSin", new Vector2(Mathf.Cos(f), Mathf.Sin(f)));
			Vector2 v = new Vector2(Mathf.Max(this.m_Master.coneRadiusStart, 0.0001f), Mathf.Max(this.m_Master.coneRadiusEnd, 0.0001f));
			this.material.SetVector("_ConeRadius", v);
			float value = Mathf.Sign(this.m_Master.coneApexOffsetZ) * Mathf.Max(Mathf.Abs(this.m_Master.coneApexOffsetZ), 0.0001f);
			this.material.SetFloat("_ConeApexOffsetZ", value);
			if (this.m_Master.colorMode == ColorMode.Gradient)
			{
				Utils.FloatPackingPrecision floatPackingPrecision = Utils.GetFloatPackingPrecision();
				this.material.EnableKeyword((floatPackingPrecision == Utils.FloatPackingPrecision.High) ? "VLB_COLOR_GRADIENT_MATRIX_HIGH" : "VLB_COLOR_GRADIENT_MATRIX_LOW");
				this.m_ColorGradientMatrix = this.m_Master.colorGradient.SampleInMatrix((int)floatPackingPrecision);
			}
			else
			{
				this.material.DisableKeyword("VLB_COLOR_GRADIENT_MATRIX_HIGH");
				this.material.DisableKeyword("VLB_COLOR_GRADIENT_MATRIX_LOW");
				this.material.SetColor("_ColorFlat", this.m_Master.color);
			}
			if (Consts.BlendingMode_AlphaAsBlack[this.m_Master.blendingModeAsInt])
			{
				this.material.EnableKeyword("ALPHA_AS_BLACK");
			}
			else
			{
				this.material.DisableKeyword("ALPHA_AS_BLACK");
			}
			this.material.SetInt("_BlendSrcFactor", (int)Consts.BlendingMode_SrcFactor[this.m_Master.blendingModeAsInt]);
			this.material.SetInt("_BlendDstFactor", (int)Consts.BlendingMode_DstFactor[this.m_Master.blendingModeAsInt]);
			this.material.SetFloat("_AlphaInside", this.m_Master.alphaInside);
			this.material.SetFloat("_AlphaOutside", this.m_Master.alphaOutside);
			this.material.SetFloat("_AttenuationLerpLinearQuad", this.m_Master.attenuationLerpLinearQuad);
			this.material.SetFloat("_DistanceFadeStart", this.m_Master.fadeStart);
			this.material.SetFloat("_DistanceFadeEnd", this.m_Master.fadeEnd);
			this.material.SetFloat("_DistanceCamClipping", this.m_Master.cameraClippingDistance);
			this.material.SetFloat("_FresnelPow", Mathf.Max(0.001f, this.m_Master.fresnelPow));
			this.material.SetFloat("_GlareBehind", this.m_Master.glareBehind);
			this.material.SetFloat("_GlareFrontal", this.m_Master.glareFrontal);
			this.material.SetFloat("_DrawCap", (float)(this.m_Master.geomCap ? 1 : 0));
			if (this.m_Master.depthBlendDistance > 0f)
			{
				this.material.EnableKeyword("VLB_DEPTH_BLEND");
				this.material.SetFloat("_DepthBlendDistance", this.m_Master.depthBlendDistance);
			}
			else
			{
				this.material.DisableKeyword("VLB_DEPTH_BLEND");
			}
			if (this.m_Master.noiseEnabled && this.m_Master.noiseIntensity > 0f && Noise3D.isSupported)
			{
				Noise3D.LoadIfNeeded();
				this.material.EnableKeyword("VLB_NOISE_3D");
				this.material.SetVector("_NoiseLocal", new Vector4(this.m_Master.noiseVelocityLocal.x, this.m_Master.noiseVelocityLocal.y, this.m_Master.noiseVelocityLocal.z, this.m_Master.noiseScaleLocal));
				this.material.SetVector("_NoiseParam", new Vector3(this.m_Master.noiseIntensity, this.m_Master.noiseVelocityUseGlobal ? 1f : 0f, this.m_Master.noiseScaleUseGlobal ? 1f : 0f));
			}
			else
			{
				this.material.DisableKeyword("VLB_NOISE_3D");
			}
			this.ComputeLocalMatrix();
		}

		// Token: 0x0600731B RID: 29467 RVA: 0x0028AD58 File Offset: 0x00288F58
		public void SetClippingPlane(Plane planeWS)
		{
			Vector3 normal = planeWS.normal;
			this.material.EnableKeyword("VLB_CLIPPING_PLANE");
			this.material.SetVector("_ClippingPlaneWS", new Vector4(normal.x, normal.y, normal.z, planeWS.distance));
		}

		// Token: 0x0600731C RID: 29468 RVA: 0x0028ADAC File Offset: 0x00288FAC
		public void SetClippingPlaneOff()
		{
			this.material.DisableKeyword("VLB_CLIPPING_PLANE");
		}

		// Token: 0x0600731D RID: 29469 RVA: 0x0028ADC0 File Offset: 0x00288FC0
		private void OnBeginCameraRendering(ScriptableRenderContext context, Camera cam)
		{
			this.UpdateCameraRelatedProperties(cam);
		}

		// Token: 0x0600731E RID: 29470 RVA: 0x0028ADCC File Offset: 0x00288FCC
		private void OnWillRenderObject()
		{
			if (!BeamGeometry.IsUsingCustomRenderPipeline())
			{
				Camera current = Camera.current;
				if (current != null)
				{
					this.UpdateCameraRelatedProperties(current);
				}
			}
		}

		// Token: 0x0600731F RID: 29471 RVA: 0x0028ADF8 File Offset: 0x00288FF8
		private void UpdateCameraRelatedProperties(Camera cam)
		{
			if (cam && this.m_Master)
			{
				if (this.material)
				{
					Vector3 vector = this.m_Master.transform.InverseTransformPoint(cam.transform.position);
					this.material.SetVector("_CameraPosObjectSpace", vector);
					Vector3 normalized = base.transform.InverseTransformDirection(cam.transform.forward).normalized;
					float w = cam.orthographic ? -1f : this.m_Master.GetInsideBeamFactorFromObjectSpacePos(vector);
					this.material.SetVector("_CameraParams", new Vector4(normalized.x, normalized.y, normalized.z, w));
					if (this.m_Master.colorMode == ColorMode.Gradient)
					{
						this.material.SetMatrix("_ColorGradientMatrix", this.m_ColorGradientMatrix);
					}
				}
				if (this.m_Master.depthBlendDistance > 0f)
				{
					cam.depthTextureMode |= DepthTextureMode.Depth;
				}
			}
		}

		// Token: 0x04006CA2 RID: 27810
		private VolumetricLightBeam m_Master;

		// Token: 0x04006CA3 RID: 27811
		private Matrix4x4 m_ColorGradientMatrix;

		// Token: 0x04006CA4 RID: 27812
		private MeshType m_CurrentMeshType;
	}
}
