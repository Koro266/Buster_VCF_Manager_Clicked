using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONTROLS
{
	#region COMBO_BOX
	//___________________________________________________________________________________________________________________________________________________
	public class ComboBoxControl : BaseControl<ComboBox>
	{
		//___________________________________________________________________________________________________________________________________________________
		public ComboBoxControl( ComboBox combo_box, List<string> items ) : base( combo_box )
		{
			GetControl.Items.Clear();
			GetControl.Items.AddRange( items.ToArray() );
		}
	}
	#endregion
}
