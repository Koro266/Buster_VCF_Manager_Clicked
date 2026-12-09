//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using BASE_ROW			= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow ;
//LOCAL
using ADDRESS_ROW		= CONTACTS.LOCAL.TERTIARY.ADDRESS.Row;
using ADDRESS_SELECT	= CONTACTS.LOCAL.TERTIARY.ADDRESS.Database.Select;
using REALISER			= CONTACTS.LOCAL.TERTIARY.ADDRESS.REALISER.VERTICAL.LISTBOX.ListBoxAddress;


//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONTROLS.ADDRESS.VERTICAL.LISTBOX
{
	//_______________________________________________________________________________________________________________________________________________
	public partial class ListBoxAddressEx
	{
		private ListBox _Control;

		//___________________________________________________________________________________________________________________________________________
		public ListBoxAddressEX( int pk_person, ListBox list_box )
		{
			_Control = list_box;
			ClearAddress();
		}
		//___________________________________________________________________________________________________________________________________________
		public void ClearAddress()
		{
			_Control.Items.Clear();
		}
		//___________________________________________________________________________________________________________________________________________
		public int PkAddress
		{
			set
			{
				ADDRESS_ROW address_row = new ADDRESS_SELECT.ByPkAddress( value ).Execute;
				//Dictionary<int, BASE_ROW> base_rows = new LIKE.PreFindList( value ).Execute;
				//this.DisplayDevices( base_rows );
			}
		}
		//___________________________________________________________________________________________________________________________________________
		public void DisplayAddress( ADDRESS_ROW address_row )
		{
			//REALISER realiser = new REALISER( _Control, address_row  );
//			realiser.RealiseAddressRule();
			ClearAddress();
			//_Control.Items.Add( address_row. );
		}
	}
}
