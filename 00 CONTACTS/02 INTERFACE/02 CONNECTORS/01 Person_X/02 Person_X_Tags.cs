//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using MESSENGER		= CONTACTS.GLOBAL.TOOLS.Messenger;
using BASE_ROW		= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow;
//LOCAL:PERSON
using PERSON_ROW	= CONTACTS.LOCAL.PRIMARY.PERSON.Row;
using PERSON_SELECT = CONTACTS.LOCAL.PRIMARY.PERSON.Database.Select;
//LOCAL:TAGS
using TAG_ROW		= CONTACTS.LOCAL.TERTIARY.TAGS.Row;
using TAG_SELECT	= CONTACTS.LOCAL.TERTIARY.TAGS.Database.Select;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONNECTORS
{
	//___________________________________________________________________________________________________________________________________________________
	public partial class Person_X_Tags : Form
	{
		#region DECLARATIONS
		private static MESSENGER _Messenger;
		private Dictionary<int, TreeNode> _NodeMap;

		private PERSON_ROW _PersonRow;
		private TAG_ROW _TagRow;

		private TreeNode _RootNode;
		private TreeNode _TreeNode;
		private TreeNode _ParentNode;
		private TreeNode _SelectedNode;

		private Font _FontRootTag;
		private Font _FontAttachedTag;
		private Font _FontUnattachedTag;

		private Color _ColourAttachedTag = Color.FromArgb( 192, 0, 0 );
		private Color _ColourUnattachedTag = Color.FromArgb( 192, 0, 0 );
		#endregion

		#region CONSTRUCTORS
		//___________________________________________________________________________________________________________________________________________________
		public Person_X_Tags()
		{
			InitializeComponent();
			Person = new PERSON_SELECT.DefaultPerson().Execute;

			_FontRootTag = new Font( "Rockwell", 12F, FontStyle.Bold, GraphicsUnit.Point );
			_FontAttachedTag = new Font( "Rockwell", 12F, FontStyle.Bold, GraphicsUnit.Point );
			_FontUnattachedTag = new Font( "Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point );

			ReLoad();
		}
		//___________________________________________________________________________________________________________________________________________________
		public Person_X_Tags( PERSON_ROW person_row )
		{
			InitializeComponent();
			Person = person_row;

			_FontRootTag = new Font( "Rockwell", 12F, FontStyle.Bold, GraphicsUnit.Point );

			ReLoad();
		}
		#endregion


		#region RESPONDERS
		//___________________________________________________________________________________________________________________________________________
		private PERSON_ROW Person
		{
			get { return _PersonRow; }
			set
			{
				_PersonRow = value;
				DisplayPerson();
			}
		}
		//___________________________________________________________________________________________________________________________________________
		private TAG_ROW SelectedTag
		{
			get { return _TagRow; }
			set
			{
				_TagRow = value;
				tbx_SelectedTag.Text = _TagRow.TagText.AsIs;
			}
		}
		//___________________________________________________________________________________________________________________________________________
		private int PkPerson
		{
			get { return Person.PkPerson.Value; }
		}
		//___________________________________________________________________________________________________________________________________________
		private int PkTag
		{
			get { return _TagRow.PkTag.Value; }
		}
		//___________________________________________________________________________________________________________________________________________
		private string PkPersonAsText
		{
			get { return Person.PkPerson.AsString; }
		}
		//___________________________________________________________________________________________________________________________________________
		private MESSENGER Messenger
		{
			get { return _Messenger; }
		}
		#endregion

		//___________________________________________________________________________________________________________________________________________
		private TreeNode RootNode
		{
			get { return _RootNode; }
			set
			{
				_RootNode = value;
				_RootNode.NodeFont = _FontRootTag;
				_RootNode.ForeColor = Color.Blue;
			}
		}


		#region DISPLAY TREE/PERSON
		//___________________________________________________________________________________________________________________________________________________
		private void ReLoad()
		{
			LoadTreeView();
		}
		//___________________________________________________________________________________________________________________________________________________
		private void LoadTreeView()
		{
			tvw_Tags.BeginUpdate();
			tvw_Tags.Nodes.Clear();

			Dictionary<int, BASE_ROW> _TagRows = new TAG_SELECT.AllTags().Execute;

			_NodeMap = new Dictionary<int, TreeNode>( _TagRows.Count() );

			LoadTreeView_FirstPass( _TagRows );
			LoadTreeView_SecondPass( _TagRows );

			RootNode.Expand();

			tvw_Tags.EndUpdate();
		}
		//___________________________________________________________________________________________________________________________________________________
		private void LoadTreeView_FirstPass( Dictionary<int, BASE_ROW> tag_rows )
		{
			foreach ( BASE_ROW tag_row in tag_rows.Values )
			{
				_TagRow = ( TAG_ROW )tag_row;

				_TreeNode = new TreeNode( _TagRow.TagText.AsIs );
				_TreeNode.Name = _TagRow.PkTag.AsString;
				_TreeNode.Tag = _TagRow;

				if ( _TagRow.PkTag.Value == 1 )
					RootNode = _TreeNode;

				_NodeMap[_TagRow.PkTag.Value] = _TreeNode;
			}
		}
		//___________________________________________________________________________________________________________________________________________________
		private void LoadTreeView_SecondPass( Dictionary<int, BASE_ROW> tag_rows )
		{
			foreach ( BASE_ROW tag_row in tag_rows.Values )
			{
				_TagRow = ( TAG_ROW )tag_row;
				int primary_key = _TagRow.PkTag.Value;
				int parent_key = _TagRow.FkParentTag.Value;

				_SelectedNode = _NodeMap[primary_key];

				if ( parent_key == 0 || !_NodeMap.TryGetValue( parent_key, out _ParentNode ) )
				{
					tvw_Tags.Nodes.Add( _SelectedNode );
				}
				else
				{
					_ParentNode.Nodes.Add( _SelectedNode );
				}
			}
		}
		//___________________________________________________________________________________________________________________________________________________
		private void DisplayPerson()
		{
			tbx_PkPerson.Text = PkPersonAsText;
			tbx_PersonName.Text = Person.NaturalName.AsIs;
		}
		#endregion

		//___________________________________________________________________________________________________________________________________________
		private void btn_Close_Click( object sender, EventArgs e )
		{
			this.Close();
		}
	}
}
