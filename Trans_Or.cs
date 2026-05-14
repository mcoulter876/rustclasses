using System;
using System.Collections.Generic;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018D1 RID: 6353
	public class Trans_Or : Trans_Composite
	{
		// Token: 0x06009261 RID: 37473 RVA: 0x003417D0 File Offset: 0x0033F9D0
		protected override bool EvaluateInternal()
		{
			bool result;
			using (TimeWarning.New("Trans_Or", 0))
			{
				using (List<FSMTransitionBase>.Enumerator enumerator = this.transitions.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.Evaluate())
						{
							return true;
						}
					}
				}
				result = false;
			}
			return result;
		}

		// Token: 0x06009262 RID: 37474 RVA: 0x00341850 File Offset: 0x0033FA50
		protected override string GetNameSeparator()
		{
			return "||";
		}
	}
}
