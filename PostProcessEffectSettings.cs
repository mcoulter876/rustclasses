using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x0200157D RID: 5501
	[Serializable]
	public class PostProcessEffectSettings : ScriptableObject
	{
		// Token: 0x06007AF0 RID: 31472 RVA: 0x002B6728 File Offset: 0x002B4928
		private void OnEnable()
		{
			this.parameters = (from t in base.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public)
			where t.FieldType.IsSubclassOf(typeof(ParameterOverride))
			orderby t.MetadataToken
			select (ParameterOverride)t.GetValue(this)).ToList<ParameterOverride>().AsReadOnly();
			foreach (ParameterOverride parameterOverride in this.parameters)
			{
				parameterOverride.OnEnable();
			}
		}

		// Token: 0x06007AF1 RID: 31473 RVA: 0x002B67E8 File Offset: 0x002B49E8
		private void OnDisable()
		{
			if (this.parameters == null)
			{
				return;
			}
			foreach (ParameterOverride parameterOverride in this.parameters)
			{
				parameterOverride.OnDisable();
			}
		}

		// Token: 0x06007AF2 RID: 31474 RVA: 0x002B683C File Offset: 0x002B4A3C
		public void SetAllOverridesTo(bool state, bool excludeEnabled = true)
		{
			foreach (ParameterOverride parameterOverride in this.parameters)
			{
				if (!excludeEnabled || parameterOverride != this.enabled)
				{
					parameterOverride.overrideState = state;
				}
			}
		}

		// Token: 0x06007AF3 RID: 31475 RVA: 0x002B6898 File Offset: 0x002B4A98
		public virtual bool IsEnabledAndSupported(PostProcessRenderContext context)
		{
			return this.enabled.value;
		}

		// Token: 0x06007AF4 RID: 31476 RVA: 0x002B68A8 File Offset: 0x002B4AA8
		public int GetHash()
		{
			int num = 17;
			foreach (ParameterOverride parameterOverride in this.parameters)
			{
				num = num * 23 + parameterOverride.GetHash();
			}
			return num;
		}

		// Token: 0x0400753B RID: 30011
		public bool active = true;

		// Token: 0x0400753C RID: 30012
		public BoolParameter enabled = new BoolParameter
		{
			overrideState = true,
			value = false
		};

		// Token: 0x0400753D RID: 30013
		internal ReadOnlyCollection<ParameterOverride> parameters;
	}
}
