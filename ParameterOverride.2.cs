using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x0200156A RID: 5482
	[Serializable]
	public class ParameterOverride<T> : ParameterOverride
	{
		// Token: 0x06007A9C RID: 31388 RVA: 0x002B5688 File Offset: 0x002B3888
		public ParameterOverride() : this(default(T), false)
		{
		}

		// Token: 0x06007A9D RID: 31389 RVA: 0x002B56A8 File Offset: 0x002B38A8
		public ParameterOverride(T value) : this(value, false)
		{
		}

		// Token: 0x06007A9E RID: 31390 RVA: 0x002B56B4 File Offset: 0x002B38B4
		public ParameterOverride(T value, bool overrideState)
		{
			this.value = value;
			this.overrideState = overrideState;
		}

		// Token: 0x06007A9F RID: 31391 RVA: 0x002B56CC File Offset: 0x002B38CC
		internal override void Interp(ParameterOverride from, ParameterOverride to, float t)
		{
			this.Interp(from.GetValue<T>(), to.GetValue<T>(), t);
		}

		// Token: 0x06007AA0 RID: 31392 RVA: 0x002B56E4 File Offset: 0x002B38E4
		public virtual void Interp(T from, T to, float t)
		{
			this.value = ((t > 0f) ? to : from);
		}

		// Token: 0x06007AA1 RID: 31393 RVA: 0x002B56F8 File Offset: 0x002B38F8
		public void Override(T x)
		{
			this.overrideState = true;
			this.value = x;
		}

		// Token: 0x06007AA2 RID: 31394 RVA: 0x002B5708 File Offset: 0x002B3908
		internal override void SetValue(ParameterOverride parameter)
		{
			this.value = parameter.GetValue<T>();
		}

		// Token: 0x06007AA3 RID: 31395 RVA: 0x002B5718 File Offset: 0x002B3918
		public override int GetHash()
		{
			return (17 * 23 + this.overrideState.GetHashCode()) * 23 + this.value.GetHashCode();
		}

		// Token: 0x06007AA4 RID: 31396 RVA: 0x002B5740 File Offset: 0x002B3940
		public static implicit operator T(ParameterOverride<T> prop)
		{
			return prop.value;
		}

		// Token: 0x04007505 RID: 29957
		public T value;
	}
}
