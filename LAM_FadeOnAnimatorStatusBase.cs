using System;
using System.Collections.Generic;
using UnityEngine;

namespace FIMSpace.FProceduralAnimation
{
	// Token: 0x020016BE RID: 5822
	public abstract class LAM_FadeOnAnimatorStatusBase : LegsAnimatorControlModuleBase
	{
		// Token: 0x06008592 RID: 34194 RVA: 0x002F0AAC File Offset: 0x002EECAC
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

		// Token: 0x06008593 RID: 34195 RVA: 0x002F0BB8 File Offset: 0x002EEDB8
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
			LegsAnimator.Variable variable = helper.RequestVariable("Animation State Tag", "");
			string[] array = helper.RequestVariable("Animation State Name", "").GetString().Split(',', StringSplitOptions.None);
			this.stateHashes = new List<int>();
			if (array.Length != 0)
			{
				for (int i = 0; i < array.Length; i++)
				{
					if (!string.IsNullOrWhiteSpace(array[i]))
					{
						this.stateHashes.Add(Animator.StringToHash(array[i]));
					}
				}
			}
			string[] array2 = variable.GetString().Split(',', StringSplitOptions.None);
			this.tagHashes = new List<int>();
			if (array2.Length != 0)
			{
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

		// Token: 0x06008594 RID: 34196 RVA: 0x002F0DB8 File Offset: 0x002EEFB8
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
			this.OnFadeAction(helper, this.enabledMultiplier);
		}

		// Token: 0x06008595 RID: 34197
		protected abstract void OnFadeAction(LegsAnimator.LegsAnimatorCustomModuleHelper helper, float fadeValue);

		// Token: 0x04007EAC RID: 32428
		private LegsAnimator.Variable _fadeSpeedV;

		// Token: 0x04007EAD RID: 32429
		private LegsAnimator.Variable _layerV;

		// Token: 0x04007EAE RID: 32430
		private float enabledMultiplier = 1f;

		// Token: 0x04007EAF RID: 32431
		private float sd_eneMul;

		// Token: 0x04007EB0 RID: 32432
		private List<int> stateHashes;

		// Token: 0x04007EB1 RID: 32433
		private List<int> tagHashes;

		// Token: 0x04007EB2 RID: 32434
		private LegsAnimator.Variable _layerMode;

		// Token: 0x04007EB3 RID: 32435
		private LegsAnimator.Variable _layerSkip;

		// Token: 0x04007EB4 RID: 32436
		private List<int> layersToCheck;

		// Token: 0x04007EB5 RID: 32437
		private int lastAutoWeightIndex;

		// Token: 0x020016BF RID: 5823
		private enum ELayerSelectMode
		{
			// Token: 0x04007EB7 RID: 32439
			ByIndex,
			// Token: 0x04007EB8 RID: 32440
			Auto
		}
	}
}
