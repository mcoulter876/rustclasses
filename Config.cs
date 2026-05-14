using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace VLB
{
	// Token: 0x0200138F RID: 5007
	[HelpURL("http://saladgamer.com/vlb-doc/config/")]
	public class Config : ScriptableObject
	{
		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x06007321 RID: 29473 RVA: 0x0028AF14 File Offset: 0x00289114
		public Shader beamShader
		{
			get
			{
				if (!this.forceSinglePass)
				{
					return this.beamShader2Pass;
				}
				return this.beamShader1Pass;
			}
		}

		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x06007322 RID: 29474 RVA: 0x0028AF2C File Offset: 0x0028912C
		public Vector4 globalNoiseParam
		{
			get
			{
				return new Vector4(this.globalNoiseVelocity.x, this.globalNoiseVelocity.y, this.globalNoiseVelocity.z, this.globalNoiseScale);
			}
		}

		// Token: 0x06007323 RID: 29475 RVA: 0x0028AF5C File Offset: 0x0028915C
		public void Reset()
		{
			this.geometryLayerID = 1;
			this.geometryTag = "Untagged";
			this.geometryRenderQueue = 3000;
			this.beamShader1Pass = Shader.Find("Hidden/VolumetricLightBeam1Pass");
			this.beamShader2Pass = Shader.Find("Hidden/VolumetricLightBeam2Pass");
			this.sharedMeshSides = 24;
			this.sharedMeshSegments = 5;
			this.globalNoiseScale = 0.5f;
			this.globalNoiseVelocity = Consts.NoiseVelocityDefault;
			this.noise3DData = (Resources.Load("Noise3D_64x64x64") as TextAsset);
			this.noise3DSize = 64;
			this.dustParticlesPrefab = (Resources.Load("DustParticles", typeof(ParticleSystem)) as ParticleSystem);
		}

		// Token: 0x06007324 RID: 29476 RVA: 0x0028B008 File Offset: 0x00289208
		public ParticleSystem NewVolumetricDustParticles()
		{
			if (!this.dustParticlesPrefab)
			{
				if (Application.isPlaying)
				{
					Debug.LogError("Failed to instantiate VolumetricDustParticles prefab.");
				}
				return null;
			}
			ParticleSystem particleSystem = UnityEngine.Object.Instantiate<ParticleSystem>(this.dustParticlesPrefab);
			particleSystem.useAutoRandomSeed = false;
			particleSystem.name = "Dust Particles";
			particleSystem.gameObject.hideFlags = Consts.ProceduralObjectsHideFlags;
			particleSystem.gameObject.SetActive(true);
			return particleSystem;
		}

		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x06007325 RID: 29477 RVA: 0x0028B070 File Offset: 0x00289270
		public static Config Instance
		{
			get
			{
				if (Config.m_Instance == null)
				{
					Config[] array = Resources.LoadAll<Config>("Config");
					Debug.Assert(array.Length != 0, string.Format("Can't find any resource of type '{0}'. Make sure you have a ScriptableObject of this type in a 'Resources' folder.", typeof(Config)));
					Config.m_Instance = array[0];
				}
				return Config.m_Instance;
			}
		}

		// Token: 0x04006CA9 RID: 27817
		public int geometryLayerID = 1;

		// Token: 0x04006CAA RID: 27818
		public string geometryTag = "Untagged";

		// Token: 0x04006CAB RID: 27819
		public int geometryRenderQueue = 3000;

		// Token: 0x04006CAC RID: 27820
		public bool forceSinglePass;

		// Token: 0x04006CAD RID: 27821
		[SerializeField]
		[HighlightNull]
		private Shader beamShader1Pass;

		// Token: 0x04006CAE RID: 27822
		[FormerlySerializedAs("beamShader")]
		[SerializeField]
		[FormerlySerializedAs("BeamShader")]
		[HighlightNull]
		private Shader beamShader2Pass;

		// Token: 0x04006CAF RID: 27823
		public int sharedMeshSides = 24;

		// Token: 0x04006CB0 RID: 27824
		public int sharedMeshSegments = 5;

		// Token: 0x04006CB1 RID: 27825
		[Range(0.01f, 2f)]
		public float globalNoiseScale = 0.5f;

		// Token: 0x04006CB2 RID: 27826
		public Vector3 globalNoiseVelocity = Consts.NoiseVelocityDefault;

		// Token: 0x04006CB3 RID: 27827
		[HighlightNull]
		public TextAsset noise3DData;

		// Token: 0x04006CB4 RID: 27828
		public int noise3DSize = 64;

		// Token: 0x04006CB5 RID: 27829
		[HighlightNull]
		public ParticleSystem dustParticlesPrefab;

		// Token: 0x04006CB6 RID: 27830
		private static Config m_Instance;
	}
}
