//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using BASE_ROW		= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow ;
//LOCAL
using ADDRESS_ROW	= CONTACTS.LOCAL.TERTIARY.ADDRESS.Row;
using XADDRESS_ROW	= CONTACTS.LOCAL.SECONDARY.PERSON.XADDRESS.Row;
//INTERFACE
using LVW_CONTROL	= CONTACTS.INTERFACE.CONTROLS.ListViewControl;
using PK_ADDRESS	= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.C0_PkAddress;
using STREET		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.C1_Street;
using CITY			= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.C2_City;
using METRO			= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.C3_Metro;
using POSTAL		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.C4_Postal;
using EXTENSIONS	= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.C5_Extensions;
using PK_NATION		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.C6_PkCountry;
using NATION		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.C7_Country;
using ISOCODES		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.C8_IsoCodes;
using NOTES			= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.C9_Notes;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONTROLS.ADDRESS.LISTVIEW
{
	//_______________________________________________________________________________________________________________________________________________
	public class ConsolidatedAddress : LVW_CONTROL
	{
		//___________________________________________________________________________________________________________________________________________
		public ConsolidatedAddress( ListView list_view ) : base( list_view )
		{
		}
		//___________________________________________________________________________________________________________________________________________
		public void DisplayAddresses( Dictionary<int, BASE_ROW> base_rows )
		{
			base.InitialiseControl();

			foreach ( BASE_ROW base_row in base_rows.Values )
			{
				XADDRESS_ROW xaddress_row = ( XADDRESS_ROW )base_row;
				ADDRESS_ROW address_row = xaddress_row.AttachedAddress;

				base.SetRootItem( address_row.PkAddress.AsString, address_row );

				NextSubItem = address_row.LinearText;
				base.AddListViewItem();
			}
		}
	}
}
