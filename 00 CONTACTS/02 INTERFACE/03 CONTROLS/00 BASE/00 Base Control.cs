//___________________________________________________________________________________________________________________________________________________
//SYSTEM
using LIST_ITEM = System.Windows.Forms.View;
//LOCAL
using ADDRESS_ROW = CONTACTS.LOCAL.TERTIARY.ADDRESS.Row;
//GLOBAL
using BASE_ROW = CONTACTS.GLOBAL.DATABASE.ROW.BaseRow;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONTROLS
{
	//___________________________________________________________________________________________________________________________________________________
	public class BaseControl<TControl>
		where TControl : Control
	{
		protected readonly TControl _Control;

		//___________________________________________________________________________________________________________________________________________________
		protected BaseControl( TControl control )
		{
			_Control = control;
		}
	}

	//___________________________________________________________________________________________________________________________________________________
	public class ListViewControl : BaseControl<ListView>
	{
		private ListView _Control;
		private BASE_ROW _Row;

		//___________________________________________________________________________________________________________________________________________________
		public ListViewControl( ListView list_view, BASE_ROW base_row ) : base( list_view ) 
		{
			_Row = base_row;
			SetControlProperties();
		}
		//___________________________________________________________________________________________________________________________________________________
		private void SetControlProperties()
		{
			_Control.View = View.Details;
		}
	}
	//___________________________________________________________________________________________________________________________________________________
	public class ListBoxControl : BaseControl<ListBox>
	{
		private BASE_ROW _Row;

		//___________________________________________________________________________________________________________________________________________________
		public ListBoxControl( ListBox list_box, BASE_ROW base_row ) : base( list_box )
		{
			_Row = base_row;
		}
	}
	//___________________________________________________________________________________________________________________________________________________
	public class ComboBoxControl : BaseControl<ComboBox>
	{
		private BASE_ROW _Row;

		//___________________________________________________________________________________________________________________________________________________
		public ComboBoxControl( ComboBox combo_box, BASE_ROW base_row ) : base( combo_box )
		{
			_Row = base_row;
		}
	}
	//___________________________________________________________________________________________________________________________________________________
	public class TextBoxControl : BaseControl<TextBox>
	{
		private BASE_ROW _Row;

		//___________________________________________________________________________________________________________________________________________________
		public TextBoxControl( TextBox text_box , BASE_ROW base_row ) : base( text_box )
		{
			_Row = base_row;
		}
	}
}
