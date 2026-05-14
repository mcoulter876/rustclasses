using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000D60 RID: 3424
[CreateAssetMenu(menuName = "Rust/Terrain Config")]
public class TerrainConfig : global::BaseScriptableObject
{
	// Token: 0x1700076A RID: 1898
	// (get) Token: 0x06005FC3 RID: 24515 RVA: 0x0022077C File Offset: 0x0021E97C
	public Texture AlbedoArray
	{
		get
		{
			return this.AlbedoArrays[Mathf.Clamp(QualitySettings.globalTextureMipmapLimit, 0, 2)];
		}
	}

	// Token: 0x1700076B RID: 1899
	// (get) Token: 0x06005FC4 RID: 24516 RVA: 0x00220794 File Offset: 0x0021E994
	public Texture NormalArray
	{
		get
		{
			return this.NormalArrays[Mathf.Clamp(QualitySettings.globalTextureMipmapLimit, 0, 2)];
		}
	}

	// Token: 0x06005FC5 RID: 24517 RVA: 0x002207AC File Offset: 0x0021E9AC
	public PhysicMaterial[] GetPhysicMaterials()
	{
		PhysicMaterial[] array = new PhysicMaterial[this.Splats.Length];
		for (int i = 0; i < this.Splats.Length; i++)
		{
			array[i] = this.Splats[i].Material;
		}
		return array;
	}

	// Token: 0x06005FC6 RID: 24518 RVA: 0x002207EC File Offset: 0x0021E9EC
	public Color[] GetAridColors()
	{
		Color[] array = new Color[this.Splats.Length];
		for (int i = 0; i < this.Splats.Length; i++)
		{
			array[i] = this.Splats[i].AridColor;
		}
		return array;
	}

	// Token: 0x06005FC7 RID: 24519 RVA: 0x00220830 File Offset: 0x0021EA30
	public void GetAridOverlayConstants(out Color[] color, out Vector4[] param)
	{
		color = new Color[this.Splats.Length];
		param = new Vector4[this.Splats.Length];
		for (int i = 0; i < this.Splats.Length; i++)
		{
			global::TerrainConfig.SplatOverlay aridOverlay = this.Splats[i].AridOverlay;
			color[i] = aridOverlay.Color.linear;
			param[i] = new Vector4(aridOverlay.Smoothness, aridOverlay.NormalIntensity, aridOverlay.BlendFactor, aridOverlay.BlendFalloff);
		}
	}

	// Token: 0x06005FC8 RID: 24520 RVA: 0x002208B4 File Offset: 0x0021EAB4
	public Color[] GetTemperateColors()
	{
		Color[] array = new Color[this.Splats.Length];
		for (int i = 0; i < this.Splats.Length; i++)
		{
			array[i] = this.Splats[i].TemperateColor;
		}
		return array;
	}

	// Token: 0x06005FC9 RID: 24521 RVA: 0x002208F8 File Offset: 0x0021EAF8
	public void GetTemperateOverlayConstants(out Color[] color, out Vector4[] param)
	{
		color = new Color[this.Splats.Length];
		param = new Vector4[this.Splats.Length];
		for (int i = 0; i < this.Splats.Length; i++)
		{
			global::TerrainConfig.SplatOverlay temperateOverlay = this.Splats[i].TemperateOverlay;
			color[i] = temperateOverlay.Color.linear;
			param[i] = new Vector4(temperateOverlay.Smoothness, temperateOverlay.NormalIntensity, temperateOverlay.BlendFactor, temperateOverlay.BlendFalloff);
		}
	}

	// Token: 0x06005FCA RID: 24522 RVA: 0x0022097C File Offset: 0x0021EB7C
	public Color[] GetTundraColors()
	{
		Color[] array = new Color[this.Splats.Length];
		for (int i = 0; i < this.Splats.Length; i++)
		{
			array[i] = this.Splats[i].TundraColor;
		}
		return array;
	}

	// Token: 0x06005FCB RID: 24523 RVA: 0x002209C0 File Offset: 0x0021EBC0
	public void GetTundraOverlayConstants(out Color[] color, out Vector4[] param)
	{
		color = new Color[this.Splats.Length];
		param = new Vector4[this.Splats.Length];
		for (int i = 0; i < this.Splats.Length; i++)
		{
			global::TerrainConfig.SplatOverlay tundraOverlay = this.Splats[i].TundraOverlay;
			color[i] = tundraOverlay.Color.linear;
			param[i] = new Vector4(tundraOverlay.Smoothness, tundraOverlay.NormalIntensity, tundraOverlay.BlendFactor, tundraOverlay.BlendFalloff);
		}
	}

	// Token: 0x06005FCC RID: 24524 RVA: 0x00220A44 File Offset: 0x0021EC44
	public Color[] GetArcticColors()
	{
		Color[] array = new Color[this.Splats.Length];
		for (int i = 0; i < this.Splats.Length; i++)
		{
			array[i] = this.Splats[i].ArcticColor;
		}
		return array;
	}

	// Token: 0x06005FCD RID: 24525 RVA: 0x00220A88 File Offset: 0x0021EC88
	public void GetArcticOverlayConstants(out Color[] color, out Vector4[] param)
	{
		color = new Color[this.Splats.Length];
		param = new Vector4[this.Splats.Length];
		for (int i = 0; i < this.Splats.Length; i++)
		{
			global::TerrainConfig.SplatOverlay arcticOverlay = this.Splats[i].ArcticOverlay;
			color[i] = arcticOverlay.Color.linear;
			param[i] = new Vector4(arcticOverlay.Smoothness, arcticOverlay.NormalIntensity, arcticOverlay.BlendFactor, arcticOverlay.BlendFalloff);
		}
	}

	// Token: 0x06005FCE RID: 24526 RVA: 0x00220B0C File Offset: 0x0021ED0C
	public Color[] GetJungleColors()
	{
		Color[] array = new Color[this.Splats.Length];
		for (int i = 0; i < this.Splats.Length; i++)
		{
			array[i] = this.Splats[i].JungleColor;
		}
		return array;
	}

	// Token: 0x06005FCF RID: 24527 RVA: 0x00220B50 File Offset: 0x0021ED50
	public void GetJungleOverlayConstants(out Color[] color, out Vector4[] param)
	{
		color = new Color[this.Splats.Length];
		param = new Vector4[this.Splats.Length];
		for (int i = 0; i < this.Splats.Length; i++)
		{
			global::TerrainConfig.SplatOverlay jungleOverlay = this.Splats[i].JungleOverlay;
			color[i] = jungleOverlay.Color.linear;
			param[i] = new Vector4(jungleOverlay.Smoothness, jungleOverlay.NormalIntensity, jungleOverlay.BlendFactor, jungleOverlay.BlendFalloff);
		}
	}

	// Token: 0x06005FD0 RID: 24528 RVA: 0x00220BD4 File Offset: 0x0021EDD4
	public float[] GetSplatTiling()
	{
		float[] array = new float[this.Splats.Length];
		for (int i = 0; i < this.Splats.Length; i++)
		{
			array[i] = this.Splats[i].SplatTiling;
		}
		return array;
	}

	// Token: 0x06005FD1 RID: 24529 RVA: 0x00220C14 File Offset: 0x0021EE14
	public float GetMaxSplatTiling()
	{
		float num = float.MinValue;
		for (int i = 0; i < this.Splats.Length; i++)
		{
			if (this.Splats[i].SplatTiling > num)
			{
				num = this.Splats[i].SplatTiling;
			}
		}
		return num;
	}

	// Token: 0x06005FD2 RID: 24530 RVA: 0x00220C5C File Offset: 0x0021EE5C
	public float GetMinSplatTiling()
	{
		float num = float.MaxValue;
		for (int i = 0; i < this.Splats.Length; i++)
		{
			if (this.Splats[i].SplatTiling < num)
			{
				num = this.Splats[i].SplatTiling;
			}
		}
		return num;
	}

	// Token: 0x06005FD3 RID: 24531 RVA: 0x00220CA4 File Offset: 0x0021EEA4
	public Vector3[] GetPackedUVMIX()
	{
		Vector3[] array = new Vector3[this.Splats.Length];
		for (int i = 0; i < this.Splats.Length; i++)
		{
			array[i] = new Vector3(this.Splats[i].UVMIXMult, this.Splats[i].UVMIXStart, this.Splats[i].UVMIXDist);
		}
		return array;
	}

	// Token: 0x06005FD4 RID: 24532 RVA: 0x00220D08 File Offset: 0x0021EF08
	[Obsolete("Use GetCurrentGroundTypeNoAlloc instead")]
	public global::TerrainConfig.GroundType GetCurrentGroundType(bool isGrounded, RaycastHit hit)
	{
		global::TerrainConfig.GroundType result;
		using (TimeWarning.New("TerrainConfig.GetCurrentGroundType", 0))
		{
			if (string.IsNullOrEmpty(this.grassMatName))
			{
				this.dirtMatNames = new List<string>();
				this.stoneyMatNames = new List<string>();
				global::TerrainConfig.SplatType[] splats = this.Splats;
				int i = 0;
				while (i < splats.Length)
				{
					global::TerrainConfig.SplatType splatType = splats[i];
					string text = splatType.Name.ToLower();
					string name = splatType.Material.name;
					uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
					if (num <= 2296799147U)
					{
						if (num <= 1328097888U)
						{
							if (num != 1180566432U)
							{
								if (num == 1328097888U)
								{
									if (text == "forest")
									{
										goto IL_191;
									}
								}
							}
							else if (text == "dirt")
							{
								goto IL_191;
							}
						}
						else if (num != 2223183858U)
						{
							if (num == 2296799147U)
							{
								if (text == "stones")
								{
									goto IL_1A0;
								}
							}
						}
						else if (text == "snow")
						{
							this.snowMatName = name;
						}
					}
					else if (num <= 3000956154U)
					{
						if (num != 2993663101U)
						{
							if (num == 3000956154U)
							{
								if (text == "gravel")
								{
									goto IL_1A0;
								}
							}
						}
						else if (text == "grass")
						{
							this.grassMatName = name;
						}
					}
					else if (num != 3189014883U)
					{
						if (num == 3912378421U)
						{
							if (text == "tundra")
							{
								goto IL_191;
							}
						}
					}
					else if (text == "sand")
					{
						this.sandMatName = name;
					}
					IL_1AD:
					i++;
					continue;
					IL_191:
					this.dirtMatNames.Add(name);
					goto IL_1AD;
					IL_1A0:
					this.stoneyMatNames.Add(name);
					goto IL_1AD;
				}
			}
			if (!isGrounded)
			{
				result = global::TerrainConfig.GroundType.None;
			}
			else if (hit.collider == null)
			{
				result = global::TerrainConfig.GroundType.HardSurface;
			}
			else
			{
				PhysicMaterial materialAt = hit.collider.GetMaterialAt(hit.point);
				if (materialAt == null)
				{
					result = global::TerrainConfig.GroundType.HardSurface;
				}
				else
				{
					string name2 = materialAt.name;
					if (name2 == this.grassMatName)
					{
						result = global::TerrainConfig.GroundType.Grass;
					}
					else if (name2 == this.sandMatName)
					{
						result = global::TerrainConfig.GroundType.Sand;
					}
					else if (name2 == this.snowMatName)
					{
						result = global::TerrainConfig.GroundType.Snow;
					}
					else
					{
						for (int j = 0; j < this.dirtMatNames.Count; j++)
						{
							if (this.dirtMatNames[j] == name2)
							{
								return global::TerrainConfig.GroundType.Dirt;
							}
						}
						for (int k = 0; k < this.stoneyMatNames.Count; k++)
						{
							if (this.stoneyMatNames[k] == name2)
							{
								return global::TerrainConfig.GroundType.Gravel;
							}
						}
						result = global::TerrainConfig.GroundType.HardSurface;
					}
				}
			}
		}
		return result;
	}

	// Token: 0x06005FD5 RID: 24533 RVA: 0x00220FF4 File Offset: 0x0021F1F4
	public global::TerrainConfig.GroundType GetCurrentGroundTypeNoAlloc(bool isGrounded, RaycastHit hit)
	{
		global::TerrainConfig.GroundType result;
		using (TimeWarning.New("TerrainConfig.GetCurrentGroundTypeNoAlloc", 0))
		{
			if (this.grassMatID == 0)
			{
				this.dirtMatIds = new List<int>();
				this.stoneyMatIds = new List<int>();
				global::TerrainConfig.SplatType[] splats = this.Splats;
				int i = 0;
				while (i < splats.Length)
				{
					global::TerrainConfig.SplatType splatType = splats[i];
					int instanceID = splatType.Material.GetInstanceID();
					string text = splatType.Name.ToLower();
					uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
					if (num <= 2296799147U)
					{
						if (num <= 1328097888U)
						{
							if (num != 1180566432U)
							{
								if (num == 1328097888U)
								{
									if (text == "forest")
									{
										goto IL_18C;
									}
								}
							}
							else if (text == "dirt")
							{
								goto IL_18C;
							}
						}
						else if (num != 2223183858U)
						{
							if (num == 2296799147U)
							{
								if (text == "stones")
								{
									goto IL_19B;
								}
							}
						}
						else if (text == "snow")
						{
							this.snowMatID = instanceID;
						}
					}
					else if (num <= 3000956154U)
					{
						if (num != 2993663101U)
						{
							if (num == 3000956154U)
							{
								if (text == "gravel")
								{
									goto IL_19B;
								}
							}
						}
						else if (text == "grass")
						{
							this.grassMatID = instanceID;
						}
					}
					else if (num != 3189014883U)
					{
						if (num == 3912378421U)
						{
							if (text == "tundra")
							{
								goto IL_18C;
							}
						}
					}
					else if (text == "sand")
					{
						this.sandMatID = instanceID;
					}
					IL_1A8:
					i++;
					continue;
					IL_18C:
					this.dirtMatIds.Add(instanceID);
					goto IL_1A8;
					IL_19B:
					this.stoneyMatIds.Add(instanceID);
					goto IL_1A8;
				}
			}
			if (!isGrounded)
			{
				result = global::TerrainConfig.GroundType.None;
			}
			else if (hit.collider == null)
			{
				result = global::TerrainConfig.GroundType.HardSurface;
			}
			else
			{
				PhysicMaterial materialAt = hit.collider.GetMaterialAt(hit.point);
				if (materialAt == null)
				{
					result = global::TerrainConfig.GroundType.HardSurface;
				}
				else
				{
					int instanceID2 = materialAt.GetInstanceID();
					if (instanceID2 == this.grassMatID)
					{
						result = global::TerrainConfig.GroundType.Grass;
					}
					else if (instanceID2 == this.sandMatID)
					{
						result = global::TerrainConfig.GroundType.Sand;
					}
					else if (instanceID2 == this.snowMatID)
					{
						result = global::TerrainConfig.GroundType.Snow;
					}
					else if (this.dirtMatIds.Contains(instanceID2))
					{
						result = global::TerrainConfig.GroundType.Dirt;
					}
					else if (this.stoneyMatIds.Contains(instanceID2))
					{
						result = global::TerrainConfig.GroundType.Gravel;
					}
					else
					{
						result = global::TerrainConfig.GroundType.HardSurface;
					}
				}
			}
		}
		return result;
	}

	// Token: 0x04004ED9 RID: 20185
	public bool CastShadows = true;

	// Token: 0x04004EDA RID: 20186
	public LayerMask GroundMask = 0;

	// Token: 0x04004EDB RID: 20187
	public LayerMask WaterMask = 0;

	// Token: 0x04004EDC RID: 20188
	public PhysicMaterial GenericMaterial;

	// Token: 0x04004EDD RID: 20189
	public PhysicMaterial WaterMaterial;

	// Token: 0x04004EDE RID: 20190
	public Material Material;

	// Token: 0x04004EDF RID: 20191
	public Material MarginMaterial;

	// Token: 0x04004EE0 RID: 20192
	public Texture[] AlbedoArrays = new Texture[3];

	// Token: 0x04004EE1 RID: 20193
	public Texture[] NormalArrays = new Texture[3];

	// Token: 0x04004EE2 RID: 20194
	public float HeightMapErrorMin = 5f;

	// Token: 0x04004EE3 RID: 20195
	public float HeightMapErrorMax = 100f;

	// Token: 0x04004EE4 RID: 20196
	public float BaseMapDistanceMin = 100f;

	// Token: 0x04004EE5 RID: 20197
	public float BaseMapDistanceMax = 500f;

	// Token: 0x04004EE6 RID: 20198
	public float ShaderLodMin = 100f;

	// Token: 0x04004EE7 RID: 20199
	public float ShaderLodMax = 600f;

	// Token: 0x04004EE8 RID: 20200
	public global::TerrainConfig.SplatType[] Splats = new global::TerrainConfig.SplatType[8];

	// Token: 0x04004EE9 RID: 20201
	private string snowMatName;

	// Token: 0x04004EEA RID: 20202
	private string grassMatName;

	// Token: 0x04004EEB RID: 20203
	private string sandMatName;

	// Token: 0x04004EEC RID: 20204
	private List<string> dirtMatNames;

	// Token: 0x04004EED RID: 20205
	private List<string> stoneyMatNames;

	// Token: 0x04004EEE RID: 20206
	private int snowMatID;

	// Token: 0x04004EEF RID: 20207
	private int grassMatID;

	// Token: 0x04004EF0 RID: 20208
	private int sandMatID;

	// Token: 0x04004EF1 RID: 20209
	private List<int> dirtMatIds;

	// Token: 0x04004EF2 RID: 20210
	private List<int> stoneyMatIds;

	// Token: 0x02000D61 RID: 3425
	[Serializable]
	public class SplatOverlay
	{
		// Token: 0x04004EF3 RID: 20211
		public Color Color = new Color(1f, 1f, 1f, 0f);

		// Token: 0x04004EF4 RID: 20212
		[Range(0f, 1f)]
		public float Smoothness;

		// Token: 0x04004EF5 RID: 20213
		[Range(0f, 1f)]
		public float NormalIntensity = 1f;

		// Token: 0x04004EF6 RID: 20214
		[Range(0f, 8f)]
		public float BlendFactor = 0.5f;

		// Token: 0x04004EF7 RID: 20215
		[Range(0.01f, 32f)]
		public float BlendFalloff = 0.5f;
	}

	// Token: 0x02000D62 RID: 3426
	[Serializable]
	public class SplatType
	{
		// Token: 0x04004EF8 RID: 20216
		public string Name = "";

		// Token: 0x04004EF9 RID: 20217
		[FormerlySerializedAs("WarmColor")]
		public Color AridColor = Color.white;

		// Token: 0x04004EFA RID: 20218
		public global::TerrainConfig.SplatOverlay AridOverlay = new global::TerrainConfig.SplatOverlay();

		// Token: 0x04004EFB RID: 20219
		[FormerlySerializedAs("Color")]
		public Color TemperateColor = Color.white;

		// Token: 0x04004EFC RID: 20220
		public global::TerrainConfig.SplatOverlay TemperateOverlay = new global::TerrainConfig.SplatOverlay();

		// Token: 0x04004EFD RID: 20221
		[FormerlySerializedAs("ColdColor")]
		public Color TundraColor = Color.white;

		// Token: 0x04004EFE RID: 20222
		public global::TerrainConfig.SplatOverlay TundraOverlay = new global::TerrainConfig.SplatOverlay();

		// Token: 0x04004EFF RID: 20223
		[FormerlySerializedAs("ColdColor")]
		public Color ArcticColor = Color.white;

		// Token: 0x04004F00 RID: 20224
		public global::TerrainConfig.SplatOverlay ArcticOverlay = new global::TerrainConfig.SplatOverlay();

		// Token: 0x04004F01 RID: 20225
		public Color JungleColor = Color.white;

		// Token: 0x04004F02 RID: 20226
		public global::TerrainConfig.SplatOverlay JungleOverlay = new global::TerrainConfig.SplatOverlay();

		// Token: 0x04004F03 RID: 20227
		public PhysicMaterial Material;

		// Token: 0x04004F04 RID: 20228
		public float SplatTiling = 5f;

		// Token: 0x04004F05 RID: 20229
		[Range(0f, 1f)]
		public float UVMIXMult = 0.15f;

		// Token: 0x04004F06 RID: 20230
		public float UVMIXStart;

		// Token: 0x04004F07 RID: 20231
		public float UVMIXDist = 100f;
	}

	// Token: 0x02000D63 RID: 3427
	public enum GroundType
	{
		// Token: 0x04004F09 RID: 20233
		None,
		// Token: 0x04004F0A RID: 20234
		HardSurface,
		// Token: 0x04004F0B RID: 20235
		Grass,
		// Token: 0x04004F0C RID: 20236
		Sand,
		// Token: 0x04004F0D RID: 20237
		Snow,
		// Token: 0x04004F0E RID: 20238
		Dirt,
		// Token: 0x04004F0F RID: 20239
		Gravel
	}
}
