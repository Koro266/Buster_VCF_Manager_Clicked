using CONTACTS.INTERFACE.CONTROLS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONTROLS
{
	#region LIST_BOX
	//___________________________________________________________________________________________________________________________________________________
	public class ListBoxControl : BaseControl<ListBox>
	{
		//___________________________________________________________________________________________________________________________________________________
		public ListBoxControl( ListBox list_box ) : base( list_box )
		{
			InitialiseControl();
		}
		//___________________________________________________________________________________________________________________________________________________
		protected void InitialiseControl()
		{
			LbxControl.Items.Clear();
		}
		//___________________________________________________________________________________________________________________________________________
		public void AddItem( string item_value )
		{
			LbxControl.Items.Add( item_value );
		}
		//___________________________________________________________________________________________________________________________________________
		private ListBox LbxControl
		{
			get { return ( ListBox )base.GetControl; }
		}
	}
	#endregion
}
