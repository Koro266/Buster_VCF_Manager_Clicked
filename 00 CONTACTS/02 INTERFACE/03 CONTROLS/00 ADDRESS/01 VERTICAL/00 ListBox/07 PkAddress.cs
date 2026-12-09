//___________________________________________________________________________________________________________________________________________________
//LOCAL
using ADDRESS_ROW	= CONTACTS.LOCAL.TERTIARY.ADDRESS.Row;
using BASE_ADDRESS	= CONTACTS.LOCAL.TERTIARY.ADDRESS.REALISER.BaseAddress;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONTROLS.ADDRESS.VERTICAL.LISTBOX
{
	//___________________________________________________________________________________________________________________________________________
	public class Index07_PkAddress : BASE_ADDRESS
	{
		private ADDRESS_ROW _Address;

		//___________________________________________________________________________________________________________________________________________
		public Index07_PkAddress( ADDRESS_ROW address_row ) : base( address_row )
		{
			AddressRow = address_row;
		}
		//___________________________________________________________________________________________________________________________________________
		public void InsertLineValue( ListBox list_box )
		{
			string s;
			
			s = "PK Address = ";
			s = s + AddressRow.PkAddress.AsString;

			list_box.Items.Add( s );
		}
		//___________________________________________________________________________________________________________________________________
		/// <summary>
		/// Gets/sets Address row.
		/// </summary>
		private ADDRESS_ROW AddressRow
		{
			get { return _Address; }
			set { _Address = value; }
		}
	}
}
