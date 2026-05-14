using System;
using UnityEngine;

namespace VLB
{
	// Token: 0x020013A1 RID: 5025
	[ExecuteInEditMode]
	[DisallowMultipleComponent]
	[RequireComponent(typeof(VolumetricLightBeam))]
	[HelpURL("http://saladgamer.com/vlb-doc/comp-dustparticles/")]
	public class VolumetricDustParticles : MonoBehaviour
	{
		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x06007362 RID: 29538 RVA: 0x0028C358 File Offset: 0x0028A558
		// (set) Token: 0x06007363 RID: 29539 RVA: 0x0028C360 File Offset: 0x0028A560
		public bool isCulled { get; private set; }

		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x06007364 RID: 29540 RVA: 0x0028C36C File Offset: 0x0028A56C
		public bool particlesAreInstantiated
		{
			get
			{
				return this.m_Particles;
			}
		}

		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x06007365 RID: 29541 RVA: 0x0028C37C File Offset: 0x0028A57C
		public int particlesCurrentCount
		{
			get
			{
				if (!this.m_Particles)
				{
					return 0;
				}
				return this.m_Particles.particleCount;
			}
		}

		// Token: 0x17000904 RID: 2308
		// (get) Token: 0x06007366 RID: 29542 RVA: 0x0028C398 File Offset: 0x0028A598
		public int particlesMaxCount
		{
			get
			{
				if (!this.m_Particles)
				{
					return 0;
				}
				return this.m_Particles.main.maxParticles;
			}
		}

		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x06007367 RID: 29543 RVA: 0x0028C3C8 File Offset: 0x0028A5C8
		public Camera mainCamera
		{
			get
			{
				if (!VolumetricDustParticles.ms_MainCamera)
				{
					VolumetricDustParticles.ms_MainCamera = Camera.main;
					if (!VolumetricDustParticles.ms_MainCamera && !VolumetricDustParticles.ms_NoMainCameraLogged)
					{
						Debug.LogErrorFormat(base.gameObject, "In order to use 'VolumetricDustParticles' culling, you must have a MainCamera defined in your scene.", Array.Empty<object>());
						VolumetricDustParticles.ms_NoMainCameraLogged = true;
					}
				}
				return VolumetricDustParticles.ms_MainCamera;
			}
		}

		// Token: 0x06007368 RID: 29544 RVA: 0x0028C420 File Offset: 0x0028A620
		private void Start()
		{
			this.isCulled = false;
			this.m_Master = base.GetComponent<VolumetricLightBeam>();
			Debug.Assert(this.m_Master);
			this.InstantiateParticleSystem();
			this.SetActiveAndPlay();
		}

		// Token: 0x06007369 RID: 29545 RVA: 0x0028C454 File Offset: 0x0028A654
		private void InstantiateParticleSystem()
		{
			ParticleSystem[] componentsInChildren = base.GetComponentsInChildren<ParticleSystem>(true);
			for (int i = componentsInChildren.Length - 1; i >= 0; i--)
			{
				UnityEngine.Object.DestroyImmediate(componentsInChildren[i].gameObject);
			}
			this.m_Particles = Config.Instance.NewVolumetricDustParticles();
			if (this.m_Particles)
			{
				this.m_Particles.transform.SetParent(base.transform, false);
				this.m_Renderer = this.m_Particles.GetComponent<ParticleSystemRenderer>();
			}
		}

		// Token: 0x0600736A RID: 29546 RVA: 0x0028C4CC File Offset: 0x0028A6CC
		private void OnEnable()
		{
			this.SetActiveAndPlay();
		}

		// Token: 0x0600736B RID: 29547 RVA: 0x0028C4D4 File Offset: 0x0028A6D4
		private void SetActiveAndPlay()
		{
			if (this.m_Particles)
			{
				this.m_Particles.gameObject.SetActive(true);
				this.SetParticleProperties();
				this.m_Particles.Play(true);
			}
		}

		// Token: 0x0600736C RID: 29548 RVA: 0x0028C508 File Offset: 0x0028A708
		private void OnDisable()
		{
			if (this.m_Particles)
			{
				this.m_Particles.gameObject.SetActive(false);
			}
		}

		// Token: 0x0600736D RID: 29549 RVA: 0x0028C528 File Offset: 0x0028A728
		private void OnDestroy()
		{
			if (this.m_Particles)
			{
				UnityEngine.Object.DestroyImmediate(this.m_Particles.gameObject);
			}
			this.m_Particles = null;
		}

		// Token: 0x0600736E RID: 29550 RVA: 0x0028C550 File Offset: 0x0028A750
		private void Update()
		{
			if (Application.isPlaying)
			{
				this.UpdateCulling();
			}
			this.SetParticleProperties();
		}

		// Token: 0x0600736F RID: 29551 RVA: 0x0028C568 File Offset: 0x0028A768
		private void SetParticleProperties()
		{
			if (this.m_Particles && this.m_Particles.gameObject.activeSelf)
			{
				float t = Mathf.Clamp01(1f - this.m_Master.fresnelPow / 10f);
				float num = this.m_Master.fadeEnd * this.spawnMaxDistance;
				float num2 = num * this.density;
				int maxParticles = (int)(num2 * 4f);
				ParticleSystem.MainModule main = this.m_Particles.main;
				ParticleSystem.MinMaxCurve startLifetime = main.startLifetime;
				startLifetime.mode = ParticleSystemCurveMode.TwoConstants;
				startLifetime.constantMin = 4f;
				startLifetime.constantMax = 6f;
				main.startLifetime = startLifetime;
				ParticleSystem.MinMaxCurve startSize = main.startSize;
				startSize.mode = ParticleSystemCurveMode.TwoConstants;
				startSize.constantMin = this.size * 0.9f;
				startSize.constantMax = this.size * 1.1f;
				main.startSize = startSize;
				ParticleSystem.MinMaxGradient startColor = main.startColor;
				if (this.m_Master.colorMode == ColorMode.Flat)
				{
					startColor.mode = ParticleSystemGradientMode.Color;
					Color color = this.m_Master.color;
					color.a *= this.alpha;
					startColor.color = color;
				}
				else
				{
					startColor.mode = ParticleSystemGradientMode.Gradient;
					Gradient colorGradient = this.m_Master.colorGradient;
					GradientColorKey[] colorKeys = colorGradient.colorKeys;
					GradientAlphaKey[] alphaKeys = colorGradient.alphaKeys;
					for (int i = 0; i < alphaKeys.Length; i++)
					{
						GradientAlphaKey[] array = alphaKeys;
						int num3 = i;
						array[num3].alpha = array[num3].alpha * this.alpha;
					}
					Gradient gradient = new Gradient();
					gradient.SetKeys(colorKeys, alphaKeys);
					startColor.gradient = gradient;
				}
				main.startColor = startColor;
				ParticleSystem.MinMaxCurve startSpeed = main.startSpeed;
				startSpeed.constant = this.speed;
				main.startSpeed = startSpeed;
				main.maxParticles = maxParticles;
				ParticleSystem.ShapeModule shape = this.m_Particles.shape;
				shape.shapeType = ParticleSystemShapeType.ConeVolume;
				shape.radius = this.m_Master.coneRadiusStart * Mathf.Lerp(0.3f, 1f, t);
				shape.angle = this.m_Master.coneAngle * 0.5f * Mathf.Lerp(0.7f, 1f, t);
				shape.length = num;
				shape.arc = 360f;
				shape.randomDirectionAmount = ((this.direction == VolumetricDustParticles.Direction.Random) ? 1f : 0f);
				ParticleSystem.EmissionModule emission = this.m_Particles.emission;
				ParticleSystem.MinMaxCurve rateOverTime = emission.rateOverTime;
				rateOverTime.constant = num2;
				emission.rateOverTime = rateOverTime;
				if (this.m_Renderer)
				{
					this.m_Renderer.sortingLayerID = this.m_Master.sortingLayerID;
					this.m_Renderer.sortingOrder = this.m_Master.sortingOrder;
				}
			}
		}

		// Token: 0x06007370 RID: 29552 RVA: 0x0028C82C File Offset: 0x0028AA2C
		private void UpdateCulling()
		{
			if (this.m_Particles)
			{
				bool flag = true;
				if (this.cullingEnabled && this.m_Master.hasGeometry)
				{
					if (this.mainCamera)
					{
						float num = this.cullingMaxDistance * this.cullingMaxDistance;
						flag = (this.m_Master.bounds.SqrDistance(this.mainCamera.transform.position) <= num);
					}
					else
					{
						this.cullingEnabled = false;
					}
				}
				if (this.m_Particles.gameObject.activeSelf != flag)
				{
					this.m_Particles.gameObject.SetActive(flag);
					this.isCulled = !flag;
				}
				if (flag && !this.m_Particles.isPlaying)
				{
					this.m_Particles.Play();
				}
			}
		}

		// Token: 0x04006D2B RID: 27947
		[Range(0f, 1f)]
		public float alpha = 0.5f;

		// Token: 0x04006D2C RID: 27948
		[Range(0.0001f, 0.1f)]
		public float size = 0.01f;

		// Token: 0x04006D2D RID: 27949
		public VolumetricDustParticles.Direction direction = VolumetricDustParticles.Direction.Random;

		// Token: 0x04006D2E RID: 27950
		public float speed = 0.03f;

		// Token: 0x04006D2F RID: 27951
		public float density = 5f;

		// Token: 0x04006D30 RID: 27952
		[Range(0f, 1f)]
		public float spawnMaxDistance = 0.7f;

		// Token: 0x04006D31 RID: 27953
		public bool cullingEnabled = true;

		// Token: 0x04006D32 RID: 27954
		public float cullingMaxDistance = 10f;

		// Token: 0x04006D34 RID: 27956
		public static bool isFeatureSupported = true;

		// Token: 0x04006D35 RID: 27957
		private ParticleSystem m_Particles;

		// Token: 0x04006D36 RID: 27958
		private ParticleSystemRenderer m_Renderer;

		// Token: 0x04006D37 RID: 27959
		private static bool ms_NoMainCameraLogged = false;

		// Token: 0x04006D38 RID: 27960
		private static Camera ms_MainCamera = null;

		// Token: 0x04006D39 RID: 27961
		private VolumetricLightBeam m_Master;

		// Token: 0x020013A2 RID: 5026
		public enum Direction
		{
			// Token: 0x04006D3B RID: 27963
			Beam,
			// Token: 0x04006D3C RID: 27964
			Random
		}
	}
}
