//___________________________________________________________________________________________________________________________________________________
//LOCAL
using ADDRESS_ROW	= CONTACTS.LOCAL.TERTIARY.ADDRESS.Row;
using BASE_ADDRESS	= CONTACTS.LOCAL.TERTIARY.ADDRESS.REALISER.BaseAddress;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONTROLS.ADDRESS.VERTICAL.LISTBOX
{
	//___________________________________________________________________________________________________________________________________________
	public class Index08_PkNation : BASE_ADDRESS
	{
		private ADDRESS_ROW _Address;

		//___________________________________________________________________________________________________________________________________________
		public Index08_PkNation( ADDRESS_ROW address_row) : base( address_row )
		{
			AddressRow = address_row;
		}
		//___________________________________________________________________________________________________________________________________________
		public void InsertLineValue( ListBox list_box )
		{
			string s;

			s = "PK Country = ";
			s = s + AddressRow.FkCountry.AsString;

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
