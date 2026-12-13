//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using BASE_ROW		= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow;
//LOCAL
using CBX_CONTROL	= CONTACTS.INTERFACE.CONTROLS.ComboBoxControl;
using ADDRESS_ROW	= CONTACTS.LOCAL.TERTIARY.ADDRESS.Row;
using UNIQUE		= CONTACTS.LOCAL.TERTIARY.ADDRESS.Database.Select.Unique;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONTROLS.ADDRESS.COMBOBOX
{
	//_______________________________________________________________________________________________________________________________________________
	public partial class CbxUniqueStreetNames : CBX_CONTROL
	{
		//___________________________________________________________________________________________________________________________________________
		public CbxUniqueStreetNames( ComboBox combo_box ) : base( combo_box )
		{
		}
		//___________________________________________________________________________________________________________________________________________
		public void AddItems()
		{
			string[] names = new UNIQUE.StreetNames().Execute.ToArray();
			GetControl.Items.Clear();
			GetControl.Items.AddRange( names );
		}
	}
}
