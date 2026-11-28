//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using BASE_ROW		= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow;
//LOCAL
using NATION_ROW	= CONTACTS.LOCAL.TERTIARY.NATION.Row;
using ALL_NATIONS	= CONTACTS.LOCAL.TERTIARY.NATION.Database.Select.AllNations;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONTROLS.DEVICE.VERTICAL.COMBOBOX
{
	//_______________________________________________________________________________________________________________________________________________
	public partial class CbxCountryName
	{
		private ComboBox _Control;
		private Dictionary<int, BASE_ROW> _NationRows;

		//___________________________________________________________________________________________________________________________________________
		public CbxCountryName( ComboBox combo_box, Dictionary<int, BASE_ROW> base_rows )
		{
			_Control = combo_box;
			_NationRows = base_rows;
		}
		//___________________________________________________________________________________________________________________________________________
		public void ClearControl()
		{
			_Control.Items.Clear();
		}
		//___________________________________________________________________________________________________________________________________________
		public void DisplayItems()
		{
			ClearControl();

			foreach ( KeyValuePair<int, BASE_ROW> row in _NationRows )
			{
				_Control.Items.Add( ( NATION_ROW )row.Value );
			}
		}
	}
}
