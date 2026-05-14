using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Rust.UI
{
	// Token: 0x0200190A RID: 6410
	public class UI_RustButtonGroup : MonoBehaviour
	{
		// Token: 0x17000E10 RID: 3600
		// (get) Token: 0x060093B2 RID: 37810 RVA: 0x00348CE0 File Offset: 0x00346EE0
		public List<RustButton> Buttons
		{
			get
			{
				return this._buttons;
			}
		}

		// Token: 0x060093B3 RID: 37811 RVA: 0x00348CE8 File Offset: 0x00346EE8
		private void Start()
		{
			this.SetupButtons();
		}

		// Token: 0x060093B4 RID: 37812 RVA: 0x00348CF0 File Offset: 0x00346EF0
		public void AddListenerToGroup(UnityAction action)
		{
			if (this._buttons.Count <= 0)
			{
				Debug.LogError("No Buttons found in group.");
				return;
			}
			foreach (RustButton rustButton in this._buttons)
			{
				if (!(rustButton == null))
				{
					rustButton.OnPressed.AddListener(action);
				}
			}
		}

		// Token: 0x060093B5 RID: 37813 RVA: 0x00348D6C File Offset: 0x00346F6C
		public void AddListenerToIndex(int index, UnityAction action)
		{
			if (this._buttons.Count <= 0)
			{
				Debug.LogError("No Buttons found in group.");
				return;
			}
			if (this._buttons.Count - 1 < index)
			{
				Debug.LogError(string.Format("No Buttons found at index {0}.", index));
				return;
			}
			if (this._buttons[index] == null)
			{
				Debug.LogError(string.Format("Button at index {0} is null.", index));
				return;
			}
			this._buttons[index].OnPressed.AddListener(action);
		}

		// Token: 0x060093B6 RID: 37814 RVA: 0x00348DFC File Offset: 0x00346FFC
		public void EnableButton(int index)
		{
			if (this._buttons.Count <= index)
			{
				Debug.LogError(string.Format("Button with index {0} doesn't exist.", index));
				return;
			}
			this._buttons[index].SetToggleTrue(true);
		}

		// Token: 0x060093B7 RID: 37815 RVA: 0x00348E34 File Offset: 0x00347034
		protected virtual void SetupButtons()
		{
			if (this._buttons.Count <= 0)
			{
				Debug.LogError("No Buttons found in group.");
				return;
			}
			using (List<RustButton>.Enumerator enumerator = this._buttons.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					RustButton button = enumerator.Current;
					if (!(button == null))
					{
						if (this._defaultButton != null && button == this._defaultButton)
						{
							button.PreventToggleOff = false;
							button.SetToggleTrue(true);
						}
						if (this._unpressSiblings)
						{
							button.OnPressed.AddListener(delegate()
							{
								if (!this._allowToggleOff)
								{
									button.PreventToggleOff = true;
								}
								this.UnpressSiblings(button);
							});
						}
					}
				}
			}
		}

		// Token: 0x060093B8 RID: 37816 RVA: 0x00348F1C File Offset: 0x0034711C
		public void UnpressSiblings(RustButton thisButton)
		{
			foreach (RustButton rustButton in this._buttons)
			{
				if (!(thisButton == rustButton) && !(rustButton == null))
				{
					rustButton.PreventToggleOff = false;
					rustButton.SetToggleFalse(true);
				}
			}
		}

		// Token: 0x04008D11 RID: 36113
		[Header("Button Group")]
		[SerializeField]
		protected List<RustButton> _buttons = new List<RustButton>();

		// Token: 0x04008D12 RID: 36114
		[SerializeField]
		protected bool _unpressSiblings;

		// Token: 0x04008D13 RID: 36115
		[Tooltip("This button will appear 'pressed' at the beginning.")]
		[SerializeField]
		private RustButton _defaultButton;

		// Token: 0x04008D14 RID: 36116
		[SerializeField]
		private bool _allowToggleOff;
	}
}
