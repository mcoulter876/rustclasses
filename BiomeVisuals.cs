using System;
using UnityEngine;

// Token: 0x02000D8D RID: 3469
public class BiomeVisuals : MonoBehaviour
{
	// Token: 0x06006098 RID: 24728 RVA: 0x00224388 File Offset: 0x00222588
	protected void Awake()
	{
		this._supportsPooling = base.gameObject.SupportsPoolingInParent();
		if (this.Arid && this.Arid.activeSelf)
		{
			this._defaultSelection = this.Arid;
			return;
		}
		if (this.Temperate && this.Temperate.activeSelf)
		{
			this._defaultSelection = this.Temperate;
			return;
		}
		if (this.Tundra && this.Tundra.activeSelf)
		{
			this._defaultSelection = this.Tundra;
			return;
		}
		if (this.Arctic && this.Arctic.activeSelf)
		{
			this._defaultSelection = this.Arctic;
		}
	}

	// Token: 0x06006099 RID: 24729 RVA: 0x00224444 File Offset: 0x00222644
	protected void OnEnable()
	{
		int num = (global::TerrainMeta.BiomeMap != null) ? global::TerrainMeta.BiomeMap.GetBiomeMaxType(base.transform.position, -1) : 2;
		if (this.OverrideBiome)
		{
			num = (int)this.ToOverride;
		}
		else if (this.EnvironmentVolumeOverrides.Length != 0)
		{
			global::EnvironmentType environmentType = global::EnvironmentManager.Get(base.transform.position, 0.01f);
			foreach (global::BiomeVisuals.EnvironmentVolumeOverride environmentVolumeOverride in this.EnvironmentVolumeOverrides)
			{
				if ((environmentType & environmentVolumeOverride.Environment) != (global::EnvironmentType)0)
				{
					num = (int)environmentVolumeOverride.Biome;
					break;
				}
			}
		}
		switch (num)
		{
		case 1:
			this.SetChoice(this.Arid);
			return;
		case 2:
			this.SetChoice(this.Temperate);
			return;
		case 3:
			break;
		case 4:
			this.SetChoice(this.Tundra);
			return;
		default:
			if (num == 8)
			{
				this.SetChoice(this.Arctic);
				return;
			}
			break;
		}
		this.SetChoice(this._defaultSelection);
	}

	// Token: 0x0600609A RID: 24730 RVA: 0x00224538 File Offset: 0x00222738
	private void SetChoice(GameObject selection)
	{
		bool flag = !this._supportsPooling;
		this.ApplyChoice(selection, this.Arid, flag);
		this.ApplyChoice(selection, this.Temperate, flag);
		this.ApplyChoice(selection, this.Tundra, flag);
		this.ApplyChoice(selection, this.Arctic, flag);
		if (selection != null)
		{
			selection.SetActive(true);
		}
		if (flag)
		{
			global::GameManager.Destroy(this, 0f);
		}
	}

	// Token: 0x0600609B RID: 24731 RVA: 0x002245A8 File Offset: 0x002227A8
	private void ApplyChoice(GameObject selection, GameObject target, bool shouldDestroy)
	{
		if (target != null && target != selection)
		{
			if (shouldDestroy)
			{
				global::GameManager.Destroy(target, 0f);
				return;
			}
			target.SetActive(false);
		}
	}

	// Token: 0x04004FBE RID: 20414
	public GameObject Arid;

	// Token: 0x04004FBF RID: 20415
	public GameObject Temperate;

	// Token: 0x04004FC0 RID: 20416
	public GameObject Tundra;

	// Token: 0x04004FC1 RID: 20417
	public GameObject Arctic;

	// Token: 0x04004FC2 RID: 20418
	public bool OverrideBiome;

	// Token: 0x04004FC3 RID: 20419
	public TerrainBiome.Enum ToOverride;

	// Token: 0x04004FC4 RID: 20420
	[Horizontal(2, -1)]
	public global::BiomeVisuals.EnvironmentVolumeOverride[] EnvironmentVolumeOverrides;

	// Token: 0x04004FC5 RID: 20421
	private bool _supportsPooling;

	// Token: 0x04004FC6 RID: 20422
	private GameObject _defaultSelection;

	// Token: 0x02000D8E RID: 3470
	[Serializable]
	public class EnvironmentVolumeOverride
	{
		// Token: 0x04004FC7 RID: 20423
		public global::EnvironmentType Environment;

		// Token: 0x04004FC8 RID: 20424
		public TerrainBiome.Enum Biome;
	}
}
