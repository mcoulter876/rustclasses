using System;
using Facepunch.Flexbox;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x020019A0 RID: 6560
	public class UI_Window : global::BaseMonoBehaviour
	{
		// Token: 0x1400000D RID: 13
		// (add) Token: 0x0600948E RID: 38030 RVA: 0x0034AC00 File Offset: 0x00348E00
		// (remove) Token: 0x0600948F RID: 38031 RVA: 0x0034AC38 File Offset: 0x00348E38
		public event Action OnOpen;

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x06009490 RID: 38032 RVA: 0x0034AC70 File Offset: 0x00348E70
		// (remove) Token: 0x06009491 RID: 38033 RVA: 0x0034ACA8 File Offset: 0x00348EA8
		public event Action OnClose;

		// Token: 0x06009492 RID: 38034 RVA: 0x0034ACE0 File Offset: 0x00348EE0
		protected virtual void Awake()
		{
			if (!this._opened && !this._skipAutoFixState)
			{
				this.FixBrokenState();
			}
		}

		// Token: 0x06009493 RID: 38035 RVA: 0x0034ACF8 File Offset: 0x00348EF8
		private void FixBrokenState()
		{
			using (TimeWarning.New("UI_Window.FixBrokenState", 0))
			{
				if (this._group == null)
				{
					if (base.gameObject.activeSelf)
					{
						base.gameObject.SetActive(false);
					}
				}
				else
				{
					if (!base.gameObject.activeSelf)
					{
						base.gameObject.SetActive(true);
					}
					this.SetUI(false);
				}
			}
		}

		// Token: 0x06009494 RID: 38036 RVA: 0x0034AD78 File Offset: 0x00348F78
		public virtual void Open()
		{
			if (this._opened)
			{
				return;
			}
			this._opened = true;
			this.SetUI(true);
			this.OnOpened();
			if (this._firstTimeOpened)
			{
				this._firstTimeOpened = false;
			}
		}

		// Token: 0x06009495 RID: 38037 RVA: 0x0034ADA8 File Offset: 0x00348FA8
		public virtual void Close()
		{
			if (!this._opened)
			{
				return;
			}
			this._opened = false;
			this.SetUI(false);
			this.OnClosed();
		}

		// Token: 0x06009496 RID: 38038 RVA: 0x0034ADC8 File Offset: 0x00348FC8
		public bool IsOpen()
		{
			return this._opened;
		}

		// Token: 0x06009497 RID: 38039 RVA: 0x0034ADD0 File Offset: 0x00348FD0
		protected virtual void OnOpened()
		{
			Action onOpen = this.OnOpen;
			if (onOpen != null)
			{
				onOpen();
			}
			if (this._openTransition != null)
			{
				if (this._oneShotTransition)
				{
					this._openTransition.PlayOneOff();
					return;
				}
				this._openTransition.SwitchState(true, true);
			}
		}

		// Token: 0x06009498 RID: 38040 RVA: 0x0034AE20 File Offset: 0x00349020
		protected virtual void OnClosed()
		{
			Action onClose = this.OnClose;
			if (onClose != null)
			{
				onClose();
			}
			if (this._openTransition)
			{
				this._openTransition.SwitchState(false, false);
			}
		}

		// Token: 0x06009499 RID: 38041 RVA: 0x0034AE50 File Offset: 0x00349050
		public virtual void SetUI(bool state)
		{
			if (this._group == null)
			{
				base.gameObject.SetActive(state);
			}
			else
			{
				if (state && !base.gameObject.activeSelf)
				{
					base.gameObject.SetActive(true);
				}
				this._group.alpha = (float)(state ? 1 : 0);
				this._group.interactable = state;
				this._group.blocksRaycasts = state;
			}
			if (this._escape != null)
			{
				this._escape.enabled = state;
			}
			if (this._flex != null)
			{
				this._flex.enabled = state;
			}
		}

		// Token: 0x040090A7 RID: 37031
		[SerializeField]
		private bool _skipAutoFixState;

		// Token: 0x040090A8 RID: 37032
		[SerializeField]
		[Header("Window - Transitions")]
		private FlexTransition _openTransition;

		// Token: 0x040090A9 RID: 37033
		[SerializeField]
		private bool _oneShotTransition;

		// Token: 0x040090AA RID: 37034
		[SerializeField]
		[Header("Window - Canvas")]
		protected CanvasGroup _group;

		// Token: 0x040090AB RID: 37035
		[SerializeField]
		[Header("Window - Escape Capture")]
		protected global::UIEscapeCapture _escape;

		// Token: 0x040090AC RID: 37036
		[SerializeField]
		[Header("Window - Flex Element")]
		private FlexElement _flex;

		// Token: 0x040090AD RID: 37037
		protected bool _firstTimeOpened = true;

		// Token: 0x040090AE RID: 37038
		protected bool _opened;
	}
}
