//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using BASE_ROW		= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow ;
//LOCAL
using ADDRESS_ROW	= CONTACTS.LOCAL.TERTIARY.ADDRESS.Row;
//INTERFACE
using LVW_CONTROL	= CONTACTS.INTERFACE.CONTROLS.ListViewControl;
using PK_ADDRESS	= CONTACTS.INTERFACE.CONTROLS.ADDRESS.LISTVIEW.Col0_PkAddress;
using STREET		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.LISTVIEW.Col1_Street;
using CITY			= CONTACTS.INTERFACE.CONTROLS.ADDRESS.LISTVIEW.Col2_City;
using METRO			= CONTACTS.INTERFACE.CONTROLS.ADDRESS.LISTVIEW.Col3_Metro;
using POSTAL		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.LISTVIEW.Col4_Postal;
using EXTENSIONS	= CONTACTS.INTERFACE.CONTROLS.ADDRESS.LISTVIEW.Col5_Extensions;
using PK_NATION		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.LISTVIEW.Col6_PkCountry;
using NATION		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.LISTVIEW.Col7_Country;
using ISOCODES		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.LISTVIEW.Col8_IsoCodes;
using NOTES			= CONTACTS.INTERFACE.CONTROLS.ADDRESS.LISTVIEW.Col9_Notes;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONTROLS.ADDRESS.LISTVIEW
{
	//_______________________________________________________________________________________________________________________________________________
	public partial class ListViewAddress : LVW_CONTROL
	{
		private PK_ADDRESS _PkAddress;
		private STREET _Street;
		private CITY _City;
		private METRO _Metro;
		private POSTAL _Postal;
		private EXTENSIONS _Extensions;
		private PK_NATION _PkNation;
		private NATION _Country;
		private ISOCODES _IsoCodes;
		private NOTES _Notes;

		//___________________________________________________________________________________________________________________________________________
		public ListViewAddress( ListView list_view ) : base( list_view )
		{
		}
		//___________________________________________________________________________________________________________________________________________
		private void DisplayAddresses( Dictionary<int, BASE_ROW> base_rows )
		{
			base.InitialiseControl();

			foreach ( BASE_ROW base_row in base_rows.Values )
			{
				ConstructColumns( ( ADDRESS_ROW )base_row );
				base.SetRootItem( _PkAddress.ItemText, base_row );
				DisplayAddressRow();
				base.IncrementIndex();
			}
		}
		//___________________________________________________________________________________________________________________________________________
		private void DisplayAddressRow()
		{
			NextSubItem = _Street.SubItemText;
			NextSubItem = _City.SubItemText;
			NextSubItem = _Metro.SubItemText;
			NextSubItem = _Postal.SubItemText;
			NextSubItem = _Extensions.SubItemText;
			NextSubItem = _PkNation.SubItemText;
			NextSubItem = _Country.SubItemText;
			NextSubItem = _IsoCodes.SubItemText;
			NextSubItem = _Notes.SubItemText;
		}
		//___________________________________________________________________________________________________________________________________________
		private void ConstructColumns( ADDRESS_ROW address_row )
		{
			_PkAddress	= new PK_ADDRESS( address_row );
			_Street		= new STREET( address_row );
			_City		= new CITY( address_row );
			_Metro		= new METRO( address_row );
			_Postal		= new POSTAL( address_row );
			_Extensions	= new EXTENSIONS( address_row );
			_PkNation	= new PK_NATION( address_row );
			_Country	= new NATION( address_row );
			_IsoCodes	= new ISOCODES( address_row );
			_Notes		= new NOTES( address_row );
		}
	}
}
