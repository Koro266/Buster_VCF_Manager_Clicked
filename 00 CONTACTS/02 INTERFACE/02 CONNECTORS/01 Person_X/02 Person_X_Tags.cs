//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using BASE_ROW = CONTACTS.GLOBAL.DATABASE.ROW.BaseRow;
//LOCAL:DEVICE
using TAG_ROW = CONTACTS.LOCAL.TERTIARY.TAGS.Row;
using TAG_SELECT = CONTACTS.LOCAL.TERTIARY.TAGS.Database.Select;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONNECTORS
{
	//___________________________________________________________________________________________________________________________________________________
	public partial class Person_X_Tags : Form
	{
		//___________________________________________________________________________________________________________________________________________________
		public Person_X_Tags()
		{
			InitializeComponent();
			Dictionary<int, BASE_ROW> tag_rows = new TAG_SELECT.AllTags().Execute;
			LoadTreeView( tag_rows );
		}
		//___________________________________________________________________________________________________________________________________________________
		public void LoadTreeView( Dictionary<int, BASE_ROW> tag_rows )
		{
			tvw_Tags.BeginUpdate();
			tvw_Tags.Nodes.Clear();

			TAG_ROW root_row = ( TAG_ROW )tag_rows.Values.First();
			TreeNode root_Node = new TreeNode( root_row.TagText.AsIs );
			this.tvw_Tags.Nodes.Add( root_Node );

			//foreach ( var row in tag_rows.Values )
			//{
			//	TAG_ROW tag_row = ( TAG_ROW )row;
			//}

			tvw_Tags.EndUpdate();
		}
	}
}
