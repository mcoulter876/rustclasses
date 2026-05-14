using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

namespace VLB
{
	// Token: 0x020013A3 RID: 5027
	[HelpURL("http://saladgamer.com/vlb-doc/comp-lightbeam/")]
	[DisallowMultipleComponent]
	[ExecuteInEditMode]
	[SelectionBase]
	public class VolumetricLightBeam : MonoBehaviour
	{
		// Token: 0x17000906 RID: 2310
		// (get) Token: 0x06007373 RID: 29555 RVA: 0x0028C970 File Offset: 0x0028AB70
		public float coneAngle
		{
			get
			{
				return Mathf.Atan2(this.coneRadiusEnd - this.coneRadiusStart, this.fadeEnd) * 57.29578f * 2f;
			}
		}

		// Token: 0x17000907 RID: 2311
		// (get) Token: 0x06007374 RID: 29556 RVA: 0x0028C998 File Offset: 0x0028AB98
		public float coneRadiusEnd
		{
			get
			{
				return this.fadeEnd * Mathf.Tan(this.spotAngle * 0.017453292f * 0.5f);
			}
		}

		// Token: 0x17000908 RID: 2312
		// (get) Token: 0x06007375 RID: 29557 RVA: 0x0028C9B8 File Offset: 0x0028ABB8
		public float coneVolume
		{
			get
			{
				float num = this.coneRadiusStart;
				float coneRadiusEnd = this.coneRadiusEnd;
				return 1.0471976f * (num * num + num * coneRadiusEnd + coneRadiusEnd * coneRadiusEnd) * this.fadeEnd;
			}
		}

		// Token: 0x17000909 RID: 2313
		// (get) Token: 0x06007376 RID: 29558 RVA: 0x0028C9EC File Offset: 0x0028ABEC
		public float coneApexOffsetZ
		{
			get
			{
				float num = this.coneRadiusStart / this.coneRadiusEnd;
				if (num != 1f)
				{
					return this.fadeEnd * num / (1f - num);
				}
				return float.MaxValue;
			}
		}

		// Token: 0x1700090A RID: 2314
		// (get) Token: 0x06007377 RID: 29559 RVA: 0x0028CA28 File Offset: 0x0028AC28
		// (set) Token: 0x06007378 RID: 29560 RVA: 0x0028CA44 File Offset: 0x0028AC44
		public int geomSides
		{
			get
			{
				if (this.geomMeshType != MeshType.Custom)
				{
					return Config.Instance.sharedMeshSides;
				}
				return this.geomCustomSides;
			}
			set
			{
				this.geomCustomSides = value;
				Debug.LogWarning("The setter VLB.VolumetricLightBeam.geomSides is OBSOLETE and has been renamed to geomCustomSides.");
			}
		}

		// Token: 0x1700090B RID: 2315
		// (get) Token: 0x06007379 RID: 29561 RVA: 0x0028CA58 File Offset: 0x0028AC58
		// (set) Token: 0x0600737A RID: 29562 RVA: 0x0028CA74 File Offset: 0x0028AC74
		public int geomSegments
		{
			get
			{
				if (this.geomMeshType != MeshType.Custom)
				{
					return Config.Instance.sharedMeshSegments;
				}
				return this.geomCustomSegments;
			}
			set
			{
				this.geomCustomSegments = value;
				Debug.LogWarning("The setter VLB.VolumetricLightBeam.geomSegments is OBSOLETE and has been renamed to geomCustomSegments.");
			}
		}

		// Token: 0x1700090C RID: 2316
		// (get) Token: 0x0600737B RID: 29563 RVA: 0x0028CA88 File Offset: 0x0028AC88
		public float attenuationLerpLinearQuad
		{
			get
			{
				if (this.attenuationEquation == AttenuationEquation.Linear)
				{
					return 0f;
				}
				if (this.attenuationEquation == AttenuationEquation.Quadratic)
				{
					return 1f;
				}
				return this.attenuationCustomBlending;
			}
		}

		// Token: 0x1700090D RID: 2317
		// (get) Token: 0x0600737C RID: 29564 RVA: 0x0028CAB0 File Offset: 0x0028ACB0
		// (set) Token: 0x0600737D RID: 29565 RVA: 0x0028CAB8 File Offset: 0x0028ACB8
		public int sortingLayerID
		{
			get
			{
				return this._SortingLayerID;
			}
			set
			{
				this._SortingLayerID = value;
				if (this.m_BeamGeom)
				{
					this.m_BeamGeom.sortingLayerID = value;
				}
			}
		}

		// Token: 0x1700090E RID: 2318
		// (get) Token: 0x0600737E RID: 29566 RVA: 0x0028CADC File Offset: 0x0028ACDC
		// (set) Token: 0x0600737F RID: 29567 RVA: 0x0028CAEC File Offset: 0x0028ACEC
		public string sortingLayerName
		{
			get
			{
				return SortingLayer.IDToName(this.sortingLayerID);
			}
			set
			{
				this.sortingLayerID = SortingLayer.NameToID(value);
			}
		}

		// Token: 0x1700090F RID: 2319
		// (get) Token: 0x06007380 RID: 29568 RVA: 0x0028CAFC File Offset: 0x0028ACFC
		// (set) Token: 0x06007381 RID: 29569 RVA: 0x0028CB04 File Offset: 0x0028AD04
		public int sortingOrder
		{
			get
			{
				return this._SortingOrder;
			}
			set
			{
				this._SortingOrder = value;
				if (this.m_BeamGeom)
				{
					this.m_BeamGeom.sortingOrder = value;
				}
			}
		}

		// Token: 0x17000910 RID: 2320
		// (get) Token: 0x06007382 RID: 29570 RVA: 0x0028CB28 File Offset: 0x0028AD28
		// (set) Token: 0x06007383 RID: 29571 RVA: 0x0028CB30 File Offset: 0x0028AD30
		public bool trackChangesDuringPlaytime
		{
			get
			{
				return this._TrackChangesDuringPlaytime;
			}
			set
			{
				this._TrackChangesDuringPlaytime = value;
				this.StartPlaytimeUpdateIfNeeded();
			}
		}

		// Token: 0x17000911 RID: 2321
		// (get) Token: 0x06007384 RID: 29572 RVA: 0x0028CB40 File Offset: 0x0028AD40
		public bool isCurrentlyTrackingChanges
		{
			get
			{
				return this.m_CoPlaytimeUpdate != null;
			}
		}

		// Token: 0x17000912 RID: 2322
		// (get) Token: 0x06007385 RID: 29573 RVA: 0x0028CB4C File Offset: 0x0028AD4C
		public bool hasGeometry
		{
			get
			{
				return this.m_BeamGeom != null;
			}
		}

		// Token: 0x17000913 RID: 2323
		// (get) Token: 0x06007386 RID: 29574 RVA: 0x0028CB5C File Offset: 0x0028AD5C
		public Bounds bounds
		{
			get
			{
				if (!(this.m_BeamGeom != null))
				{
					return new Bounds(Vector3.zero, Vector3.zero);
				}
				return this.m_BeamGeom.meshRenderer.bounds;
			}
		}

		// Token: 0x06007387 RID: 29575 RVA: 0x0028CB8C File Offset: 0x0028AD8C
		public void SetClippingPlane(Plane planeWS)
		{
			if (this.m_BeamGeom)
			{
				this.m_BeamGeom.SetClippingPlane(planeWS);
			}
			this.m_PlaneWS = planeWS;
		}

		// Token: 0x06007388 RID: 29576 RVA: 0x0028CBB0 File Offset: 0x0028ADB0
		public void SetClippingPlaneOff()
		{
			if (this.m_BeamGeom)
			{
				this.m_BeamGeom.SetClippingPlaneOff();
			}
			this.m_PlaneWS = default(Plane);
		}

		// Token: 0x06007389 RID: 29577 RVA: 0x0028CBD8 File Offset: 0x0028ADD8
		public bool IsColliderHiddenByDynamicOccluder(Collider collider)
		{
			Debug.Assert(collider, "You should pass a valid Collider to VLB.VolumetricLightBeam.IsColliderHiddenByDynamicOccluder");
			return this.m_PlaneWS.IsValid() && !GeometryUtility.TestPlanesAABB(new Plane[]
			{
				this.m_PlaneWS
			}, collider.bounds);
		}

		// Token: 0x17000914 RID: 2324
		// (get) Token: 0x0600738A RID: 29578 RVA: 0x0028CC28 File Offset: 0x0028AE28
		public int blendingModeAsInt
		{
			get
			{
				return Mathf.Clamp((int)this.blendingMode, 0, Enum.GetValues(typeof(BlendingMode)).Length);
			}
		}

		// Token: 0x17000915 RID: 2325
		// (get) Token: 0x0600738B RID: 29579 RVA: 0x0028CC4C File Offset: 0x0028AE4C
		public MeshRenderer Renderer
		{
			get
			{
				if (!(this.m_BeamGeom != null))
				{
					return null;
				}
				return this.m_BeamGeom.meshRenderer;
			}
		}

		// Token: 0x17000916 RID: 2326
		// (get) Token: 0x0600738C RID: 29580 RVA: 0x0028CC6C File Offset: 0x0028AE6C
		public string meshStats
		{
			get
			{
				Mesh mesh = this.m_BeamGeom ? this.m_BeamGeom.coneMesh : null;
				if (mesh)
				{
					return string.Format("Cone angle: {0:0.0} degrees\nMesh: {1} vertices, {2} triangles", this.coneAngle, mesh.vertexCount, mesh.triangles.Length / 3);
				}
				return "no mesh available";
			}
		}

		// Token: 0x17000917 RID: 2327
		// (get) Token: 0x0600738D RID: 29581 RVA: 0x0028CCD4 File Offset: 0x0028AED4
		public int meshVerticesCount
		{
			get
			{
				if (!this.m_BeamGeom || !this.m_BeamGeom.coneMesh)
				{
					return 0;
				}
				return this.m_BeamGeom.coneMesh.vertexCount;
			}
		}

		// Token: 0x17000918 RID: 2328
		// (get) Token: 0x0600738E RID: 29582 RVA: 0x0028CD08 File Offset: 0x0028AF08
		public int meshTrianglesCount
		{
			get
			{
				if (!this.m_BeamGeom || !this.m_BeamGeom.coneMesh)
				{
					return 0;
				}
				return this.m_BeamGeom.coneMesh.triangles.Length / 3;
			}
		}

		// Token: 0x17000919 RID: 2329
		// (get) Token: 0x0600738F RID: 29583 RVA: 0x0028CD40 File Offset: 0x0028AF40
		private Light lightSpotAttached
		{
			get
			{
				if (this._CachedLight == null)
				{
					this._CachedLight = base.GetComponent<Light>();
				}
				if (this._CachedLight && this._CachedLight.type == LightType.Spot)
				{
					return this._CachedLight;
				}
				return null;
			}
		}

		// Token: 0x06007390 RID: 29584 RVA: 0x0028CD80 File Offset: 0x0028AF80
		public float GetInsideBeamFactor(Vector3 posWS)
		{
			return this.GetInsideBeamFactorFromObjectSpacePos(base.transform.InverseTransformPoint(posWS));
		}

		// Token: 0x06007391 RID: 29585 RVA: 0x0028CD94 File Offset: 0x0028AF94
		public float GetInsideBeamFactorFromObjectSpacePos(Vector3 posOS)
		{
			if (posOS.z < 0f)
			{
				return -1f;
			}
			Vector2 normalized = new Vector2(posOS.xy().magnitude, posOS.z + this.coneApexOffsetZ).normalized;
			return Mathf.Clamp((Mathf.Abs(Mathf.Sin(this.coneAngle * 0.017453292f / 2f)) - Mathf.Abs(normalized.x)) / 0.1f, -1f, 1f);
		}

		// Token: 0x06007392 RID: 29586 RVA: 0x0028CE1C File Offset: 0x0028B01C
		[Obsolete("Use 'GenerateGeometry()' instead")]
		public void Generate()
		{
			this.GenerateGeometry();
		}

		// Token: 0x06007393 RID: 29587 RVA: 0x0028CE24 File Offset: 0x0028B024
		public virtual void GenerateGeometry()
		{
			this.HandleBackwardCompatibility(this.pluginVersion, 1510);
			this.pluginVersion = 1510;
			this.ValidateProperties();
			if (this.m_BeamGeom == null)
			{
				Shader beamShader = Config.Instance.beamShader;
				if (!beamShader)
				{
					Debug.LogError("Invalid BeamShader set in VLB Config");
					return;
				}
				this.m_BeamGeom = Utils.NewWithComponent<BeamGeometry>("Beam Geometry");
				this.m_BeamGeom.Initialize(this, beamShader);
			}
			this.m_BeamGeom.RegenerateMesh();
			this.m_BeamGeom.visible = base.enabled;
		}

		// Token: 0x06007394 RID: 29588 RVA: 0x0028CEB8 File Offset: 0x0028B0B8
		public virtual void UpdateAfterManualPropertyChange()
		{
			this.ValidateProperties();
			if (this.m_BeamGeom)
			{
				this.m_BeamGeom.UpdateMaterialAndBounds();
			}
		}

		// Token: 0x06007395 RID: 29589 RVA: 0x0028CED8 File Offset: 0x0028B0D8
		private void Start()
		{
			this.GenerateGeometry();
		}

		// Token: 0x06007396 RID: 29590 RVA: 0x0028CEE0 File Offset: 0x0028B0E0
		private void OnEnable()
		{
			if (this.m_BeamGeom)
			{
				this.m_BeamGeom.visible = true;
			}
			this.StartPlaytimeUpdateIfNeeded();
		}

		// Token: 0x06007397 RID: 29591 RVA: 0x0028CF04 File Offset: 0x0028B104
		private void OnDisable()
		{
			if (this.m_BeamGeom)
			{
				this.m_BeamGeom.visible = false;
			}
			this.m_CoPlaytimeUpdate = null;
		}

		// Token: 0x06007398 RID: 29592 RVA: 0x0028CF28 File Offset: 0x0028B128
		private void StartPlaytimeUpdateIfNeeded()
		{
		}

		// Token: 0x06007399 RID: 29593 RVA: 0x0028CF2C File Offset: 0x0028B12C
		private IEnumerator CoPlaytimeUpdate()
		{
			while (this.trackChangesDuringPlaytime && base.enabled)
			{
				this.UpdateAfterManualPropertyChange();
				yield return null;
			}
			this.m_CoPlaytimeUpdate = null;
			yield break;
		}

		// Token: 0x0600739A RID: 29594 RVA: 0x0028CF3C File Offset: 0x0028B13C
		private void OnDestroy()
		{
			this.DestroyBeam();
		}

		// Token: 0x0600739B RID: 29595 RVA: 0x0028CF44 File Offset: 0x0028B144
		private void DestroyBeam()
		{
			if (this.m_BeamGeom)
			{
				UnityEngine.Object.DestroyImmediate(this.m_BeamGeom.gameObject);
			}
			this.m_BeamGeom = null;
		}

		// Token: 0x0600739C RID: 29596 RVA: 0x0028CF6C File Offset: 0x0028B16C
		private void AssignPropertiesFromSpotLight(Light lightSpot)
		{
			if (lightSpot && lightSpot.type == LightType.Spot)
			{
				if (this.fadeEndFromLight)
				{
					this.fadeEnd = lightSpot.range;
				}
				if (this.spotAngleFromLight)
				{
					this.spotAngle = lightSpot.spotAngle;
				}
				if (this.colorFromLight)
				{
					this.colorMode = ColorMode.Flat;
					this.color = lightSpot.color;
				}
			}
		}

		// Token: 0x0600739D RID: 29597 RVA: 0x0028CFCC File Offset: 0x0028B1CC
		private void ClampProperties()
		{
			this.alphaInside = Mathf.Clamp01(this.alphaInside);
			this.alphaOutside = Mathf.Clamp01(this.alphaOutside);
			this.attenuationCustomBlending = Mathf.Clamp01(this.attenuationCustomBlending);
			this.fadeEnd = Mathf.Max(0.01f, this.fadeEnd);
			this.fadeStart = Mathf.Clamp(this.fadeStart, 0f, this.fadeEnd - 0.01f);
			this.spotAngle = Mathf.Clamp(this.spotAngle, 0.1f, 179.9f);
			this.coneRadiusStart = Mathf.Max(this.coneRadiusStart, 0f);
			this.depthBlendDistance = Mathf.Max(this.depthBlendDistance, 0f);
			this.cameraClippingDistance = Mathf.Max(this.cameraClippingDistance, 0f);
			this.geomCustomSides = Mathf.Clamp(this.geomCustomSides, 3, 256);
			this.geomCustomSegments = Mathf.Clamp(this.geomCustomSegments, 0, 64);
			this.fresnelPow = Mathf.Max(0f, this.fresnelPow);
			this.glareBehind = Mathf.Clamp01(this.glareBehind);
			this.glareFrontal = Mathf.Clamp01(this.glareFrontal);
			this.noiseIntensity = Mathf.Clamp(this.noiseIntensity, 0f, 1f);
		}

		// Token: 0x0600739E RID: 29598 RVA: 0x0028D120 File Offset: 0x0028B320
		private void ValidateProperties()
		{
			this.AssignPropertiesFromSpotLight(this.lightSpotAttached);
			this.ClampProperties();
		}

		// Token: 0x0600739F RID: 29599 RVA: 0x0028D134 File Offset: 0x0028B334
		private void HandleBackwardCompatibility(int serializedVersion, int newVersion)
		{
			if (serializedVersion == -1)
			{
				return;
			}
			if (serializedVersion == newVersion)
			{
				return;
			}
			if (serializedVersion < 1301)
			{
				this.attenuationEquation = AttenuationEquation.Linear;
			}
			if (serializedVersion < 1501)
			{
				this.geomMeshType = MeshType.Custom;
				this.geomCustomSegments = 5;
			}
			Utils.MarkCurrentSceneDirty();
		}

		// Token: 0x04006D3D RID: 27965
		public bool colorFromLight = true;

		// Token: 0x04006D3E RID: 27966
		public ColorMode colorMode;

		// Token: 0x04006D3F RID: 27967
		[FormerlySerializedAs("colorValue")]
		[ColorUsage(true, true)]
		public Color color = Consts.FlatColor;

		// Token: 0x04006D40 RID: 27968
		public Gradient colorGradient;

		// Token: 0x04006D41 RID: 27969
		[Range(0f, 1f)]
		public float alphaInside = 1f;

		// Token: 0x04006D42 RID: 27970
		[FormerlySerializedAs("alpha")]
		[Range(0f, 1f)]
		public float alphaOutside = 1f;

		// Token: 0x04006D43 RID: 27971
		public BlendingMode blendingMode;

		// Token: 0x04006D44 RID: 27972
		[FormerlySerializedAs("angleFromLight")]
		public bool spotAngleFromLight = true;

		// Token: 0x04006D45 RID: 27973
		[Range(0.1f, 179.9f)]
		public float spotAngle = 35f;

		// Token: 0x04006D46 RID: 27974
		[FormerlySerializedAs("radiusStart")]
		public float coneRadiusStart = 0.1f;

		// Token: 0x04006D47 RID: 27975
		public MeshType geomMeshType;

		// Token: 0x04006D48 RID: 27976
		[FormerlySerializedAs("geomSides")]
		public int geomCustomSides = 18;

		// Token: 0x04006D49 RID: 27977
		public int geomCustomSegments = 5;

		// Token: 0x04006D4A RID: 27978
		public bool geomCap;

		// Token: 0x04006D4B RID: 27979
		public bool fadeEndFromLight = true;

		// Token: 0x04006D4C RID: 27980
		public AttenuationEquation attenuationEquation = AttenuationEquation.Quadratic;

		// Token: 0x04006D4D RID: 27981
		[Range(0f, 1f)]
		public float attenuationCustomBlending = 0.5f;

		// Token: 0x04006D4E RID: 27982
		public float fadeStart;

		// Token: 0x04006D4F RID: 27983
		public float fadeEnd = 3f;

		// Token: 0x04006D50 RID: 27984
		public float depthBlendDistance = 2f;

		// Token: 0x04006D51 RID: 27985
		public float cameraClippingDistance = 0.5f;

		// Token: 0x04006D52 RID: 27986
		[Range(0f, 1f)]
		public float glareFrontal = 0.5f;

		// Token: 0x04006D53 RID: 27987
		[Range(0f, 1f)]
		public float glareBehind = 0.5f;

		// Token: 0x04006D54 RID: 27988
		[Obsolete("Use 'glareFrontal' instead")]
		public float boostDistanceInside = 0.5f;

		// Token: 0x04006D55 RID: 27989
		[Obsolete("This property has been merged with 'fresnelPow'")]
		public float fresnelPowInside = 6f;

		// Token: 0x04006D56 RID: 27990
		[FormerlySerializedAs("fresnelPowOutside")]
		public float fresnelPow = 8f;

		// Token: 0x04006D57 RID: 27991
		public bool noiseEnabled;

		// Token: 0x04006D58 RID: 27992
		[Range(0f, 1f)]
		public float noiseIntensity = 0.5f;

		// Token: 0x04006D59 RID: 27993
		public bool noiseScaleUseGlobal = true;

		// Token: 0x04006D5A RID: 27994
		[Range(0.01f, 2f)]
		public float noiseScaleLocal = 0.5f;

		// Token: 0x04006D5B RID: 27995
		public bool noiseVelocityUseGlobal = true;

		// Token: 0x04006D5C RID: 27996
		public Vector3 noiseVelocityLocal = Consts.NoiseVelocityDefault;

		// Token: 0x04006D5D RID: 27997
		private Plane m_PlaneWS;

		// Token: 0x04006D5E RID: 27998
		[SerializeField]
		private int pluginVersion = -1;

		// Token: 0x04006D5F RID: 27999
		[SerializeField]
		[FormerlySerializedAs("trackChangesDuringPlaytime")]
		private bool _TrackChangesDuringPlaytime;

		// Token: 0x04006D60 RID: 28000
		[SerializeField]
		private int _SortingLayerID;

		// Token: 0x04006D61 RID: 28001
		[SerializeField]
		private int _SortingOrder;

		// Token: 0x04006D62 RID: 28002
		private BeamGeometry m_BeamGeom;

		// Token: 0x04006D63 RID: 28003
		private Coroutine m_CoPlaytimeUpdate;

		// Token: 0x04006D64 RID: 28004
		private Light _CachedLight;
	}
}
