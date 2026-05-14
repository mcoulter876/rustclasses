using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02001569 RID: 5481
	[Serializable]
	public abstract class ParameterOverride
	{
		// Token: 0x06007A95 RID: 31381
		internal abstract void Interp(ParameterOverride from, ParameterOverride to, float t);

		// Token: 0x06007A96 RID: 31382
		public abstract int GetHash();

		// Token: 0x06007A97 RID: 31383 RVA: 0x002B5668 File Offset: 0x002B3868
		public T GetValue<T>()
		{
			return ((ParameterOverride<T>)this).value;
		}

		// Token: 0x06007A98 RID: 31384 RVA: 0x002B5678 File Offset: 0x002B3878
		protected internal virtual void OnEnable()
		{
		}

		// Token: 0x06007A99 RID: 31385 RVA: 0x002B567C File Offset: 0x002B387C
		protected internal virtual void OnDisable()
		{
		}

		// Token: 0x06007A9A RID: 31386
		internal abstract void SetValue(ParameterOverride parameter);

		// Token: 0x04007504 RID: 29956
		public bool overrideState;
	}
}
