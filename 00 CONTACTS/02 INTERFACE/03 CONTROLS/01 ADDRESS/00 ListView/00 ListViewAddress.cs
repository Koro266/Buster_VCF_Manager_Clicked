//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using BASE_ROW		= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow ;
//LOCAL
using ADDRESS_ROW	= CONTACTS.LOCAL.TERTIARY.ADDRESS.Row;
//INTERFACE
using LVW_CONTROL	= CONTACTS.INTERFACE.CONTROLS.ListViewControl;
using PK_ADDRESS	= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col0_PkAddress;
using STREET		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col1_Street;
using CITY			= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col2_City;
using METRO			= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col3_Metro;
using POSTAL		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col4_Postal;
using EXTENSIONS	= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col5_Extensions;
using PK_NATION		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col6_PkCountry;
using NATION		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col7_Country;
using ISOCODES		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col8_IsoCodes;
using NOTES			= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col9_Notes;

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
		protected void DisplayAddresses( Dictionary<int, BASE_ROW> base_rows )
		{
			base.InitialiseControl();

			foreach ( BASE_ROW base_row in base_rows.Values )
			{
				ADDRESS_ROW address_row = ( ADDRESS_ROW )base_row;

				ConstructColumns( address_row );
				base.SetRootItem( _PkAddress.Text, address_row );

				DisplayAddressRow();
				base.AddListViewItem();
			}
		}
		//___________________________________________________________________________________________________________________________________________
		private void DisplayAddressRow()
		{
			NextSubItem = _Street.Text;
			NextSubItem = _City.Text;
			NextSubItem = _Metro.Text;
			NextSubItem = _Postal.Text;
			NextSubItem = _Extensions.Text;
			NextSubItem = _PkNation.Text;
			NextSubItem = _Country.Text;
			NextSubItem = _IsoCodes.Text;
			NextSubItem = _Notes.Text;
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
