using System;
using System.Collections.Generic;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018D0 RID: 6352
	public class Trans_And : Trans_Composite
	{
		// Token: 0x0600925E RID: 37470 RVA: 0x00341740 File Offset: 0x0033F940
		protected override bool EvaluateInternal()
		{
			bool result;
			using (TimeWarning.New("Trans_And", 0))
			{
				using (List<FSMTransitionBase>.Enumerator enumerator = this.transitions.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (!enumerator.Current.Evaluate())
						{
							return false;
						}
					}
				}
				result = true;
			}
			return result;
		}

		// Token: 0x0600925F RID: 37471 RVA: 0x003417C0 File Offset: 0x0033F9C0
		protected override string GetNameSeparator()
		{
			return "&&";
		}
	}
}
