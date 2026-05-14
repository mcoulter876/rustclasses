using System;
using System.Collections.Generic;
using UnityEngine;

namespace FIMSpace.FProceduralAnimation
{
	// Token: 0x020016C9 RID: 5833
	public class LAM_FadeLegOnAnimator : LegsAnimatorControlModuleBase
	{
		// Token: 0x060085E4 RID: 34276 RVA: 0x002F3574 File Offset: 0x002F1774
		private bool InitLayerCheck(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			if (helper.Parent.Mecanim == null)
			{
				return false;
			}
			if (this._layerMode.GetInt() == 0)
			{
				return false;
			}
			if (this._layerMode == null || this._layerSkip == null)
			{
				return false;
			}
			this.layersToCheck = new List<int>();
			string[] array = this._layerSkip.GetString().Split(',', StringSplitOptions.None);
			for (int i = 0; i < helper.Parent.Mecanim.layerCount; i++)
			{
				this.layersToCheck.Add(i);
			}
			for (int j = 0; j < array.Length; j++)
			{
				int item;
				if (int.TryParse(array[j], out item))
				{
					this.layersToCheck.Remove(item);
				}
				else
				{
					int num = -1;
					for (int k = 0; k < helper.Parent.Mecanim.layerCount; k++)
					{
						if (helper.Parent.Mecanim.GetLayerName(k) == array[j])
						{
							num = k;
							break;
						}
					}
					if (num != -1)
					{
						this.layersToCheck.Remove(num);
					}
				}
			}
			return true;
		}

		// Token: 0x060085E5 RID: 34277 RVA: 0x002F3680 File Offset: 0x002F1880
		public override void OnInit(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			if (base.LA.Mecanim == null)
			{
				Debug.Log("[Legs Animator] Fade On Animation Module: Not found animator reference in legs animator Extra/Control!");
				helper.Enabled = false;
				return;
			}
			this._layerV = helper.RequestVariable("Animation Layer", 0);
			this._fadeSpeedV = helper.RequestVariable("Fade Speed", 0.75f);
			this._idleGlueV = helper.RequestVariable("Idle Glue During Fade", false);
			LegsAnimator.Variable variable = helper.RequestVariable("Animation State Tag", "");
			string[] array = helper.RequestVariable("Animation State Name", "").GetString().Split(',', StringSplitOptions.None);
			if (array.Length != 0)
			{
				this.stateHashes = new List<int>();
				for (int i = 0; i < array.Length; i++)
				{
					if (!string.IsNullOrWhiteSpace(array[i]))
					{
						this.stateHashes.Add(Animator.StringToHash(array[i]));
					}
				}
			}
			string[] array2 = variable.GetString().Split(',', StringSplitOptions.None);
			if (array2.Length != 0)
			{
				this.tagHashes = new List<int>();
				for (int j = 0; j < array2.Length; j++)
				{
					if (!string.IsNullOrWhiteSpace(array2[j]))
					{
						this.tagHashes.Add(Animator.StringToHash(array2[j]));
					}
				}
			}
			if (this.stateHashes.Count == 0 && this.tagHashes.Count == 0)
			{
				helper.Enabled = false;
				Debug.Log("[Legs Animator] Fade On Animation Module: No assigned animation state names/tags to control module on!");
				return;
			}
			if (helper.customStringList == null)
			{
				helper.Enabled = false;
				Debug.Log("[Legs Animator] Fade On Animation Module: No legs definition!");
				return;
			}
			List<LegsAnimator.Leg> list = new List<LegsAnimator.Leg>();
			for (int k = 0; k < helper.customStringList.Count; k++)
			{
				if (helper.customStringList[k] == "1")
				{
					list.Add(base.LA.Legs[k]);
				}
			}
			if (list.Count == 0)
			{
				helper.Enabled = false;
				Debug.Log("[Legs Animator] Fade On Animation Module: No legs definition!");
				return;
			}
			this.legs = list.ToArray();
			if (this._layerV.GetInt() < 0)
			{
				this._layerV.SetValue(0);
			}
			if (this._layerV.GetInt() > base.LA.Mecanim.layerCount - 1)
			{
				this._layerV.SetValue(base.LA.Mecanim.layerCount - 1);
			}
			this._layerMode = helper.RequestVariable("Mode", 0);
			this._layerSkip = helper.RequestVariable("Skip", "");
			if (this._layerMode.GetInt() == 1 && !this.InitLayerCheck(helper))
			{
				this._layerMode.SetValue(0);
			}
		}

		// Token: 0x060085E6 RID: 34278 RVA: 0x002F392C File Offset: 0x002F1B2C
		public override void OnAfterAnimatorCaptureUpdate(LegsAnimator.LegsAnimatorCustomModuleHelper helper)
		{
			Animator mecanim = base.LA.Mecanim;
			if (mecanim == null)
			{
				return;
			}
			int layerIndex = this._layerV.GetInt();
			if (this._layerMode.GetInt() == 1)
			{
				float num = 0f;
				int num2 = -1;
				for (int i = this.layersToCheck.Count - 1; i >= 0; i--)
				{
					int num3 = this.layersToCheck[i];
					float layerWeight = helper.Parent.Mecanim.GetLayerWeight(num3);
					if (layerWeight > 0.95f)
					{
						num2 = num3;
						break;
					}
					if (layerWeight > num)
					{
						num = layerWeight;
						num2 = num3;
					}
				}
				layerIndex = num2;
				this.lastAutoWeightIndex = layerIndex;
			}
			AnimatorStateInfo animatorStateInfo = mecanim.IsInTransition(layerIndex) ? mecanim.GetNextAnimatorStateInfo(layerIndex) : mecanim.GetCurrentAnimatorStateInfo(layerIndex);
			bool flag = false;
			for (int j = 0; j < this.stateHashes.Count; j++)
			{
				if (animatorStateInfo.shortNameHash == this.stateHashes[j])
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				for (int k = 0; k < this.tagHashes.Count; k++)
				{
					if (animatorStateInfo.tagHash == this.tagHashes[k])
					{
						flag = true;
						break;
					}
				}
			}
			float num4 = 0.3f - this._fadeSpeedV.GetFloat() * 0.299f;
			if (flag)
			{
				this.enabledMultiplier = Mathf.SmoothDamp(this.enabledMultiplier, -0.001f, ref this.sd_eneMul, num4 * 0.9f, 100000f, base.LA.DeltaTime);
			}
			else
			{
				this.enabledMultiplier = Mathf.SmoothDamp(this.enabledMultiplier, 1.01f, ref this.sd_eneMul, num4, 100000f, base.LA.DeltaTime);
			}
			this.enabledMultiplier = Mathf.Clamp01(this.enabledMultiplier);
			for (int l = 0; l < this.legs.Length; l++)
			{
				this.legs[l].InternalModuleBlendWeight = this.enabledMultiplier;
				this.legs[l].IK_UpdateParamsBase();
			}
			if (this._idleGlueV.GetBool() && this.enabledMultiplier < 0.5f)
			{
				base.LA._glueModeExecuted = LegsAnimator.EGlueMode.Idle;
			}
		}

		// Token: 0x04007F1D RID: 32541
		private LegsAnimator.Variable _fadeSpeedV;

		// Token: 0x04007F1E RID: 32542
		private LegsAnimator.Variable _layerV;

		// Token: 0x04007F1F RID: 32543
		private LegsAnimator.Variable _idleGlueV;

		// Token: 0x04007F20 RID: 32544
		private float enabledMultiplier = 1f;

		// Token: 0x04007F21 RID: 32545
		private float sd_eneMul;

		// Token: 0x04007F22 RID: 32546
		[NonSerialized]
		private LegsAnimator.Leg[] legs;

		// Token: 0x04007F23 RID: 32547
		private List<int> stateHashes;

		// Token: 0x04007F24 RID: 32548
		private List<int> tagHashes;

		// Token: 0x04007F25 RID: 32549
		private LegsAnimator.Variable _layerMode;

		// Token: 0x04007F26 RID: 32550
		private LegsAnimator.Variable _layerSkip;

		// Token: 0x04007F27 RID: 32551
		private List<int> layersToCheck;

		// Token: 0x04007F28 RID: 32552
		private int lastAutoWeightIndex;

		// Token: 0x020016CA RID: 5834
		private enum ELayerSelectMode
		{
			// Token: 0x04007F2A RID: 32554
			ByIndex,
			// Token: 0x04007F2B RID: 32555
			Auto
		}
	}
}
