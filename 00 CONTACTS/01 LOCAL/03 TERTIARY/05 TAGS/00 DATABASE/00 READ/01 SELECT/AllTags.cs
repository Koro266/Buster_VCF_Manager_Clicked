//___________________________________________________________________________________________________________________________________________________
using System.Data.OleDb;
//GLOBAL
using BASE_ROW		= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow;
//LOCAL
using TAG_ROW		= CONTACTS.LOCAL.TERTIARY.TAGS.Row;
using COLUMNS		= CONTACTS.LOCAL.TERTIARY.TAGS.Column;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.LOCAL.TERTIARY.TAGS
{
	//___________________________________________________________________________________________________________________________________________
	public partial class Database
	{
		//___________________________________________________________________________________________________________________________________________
		public partial class Select
		{
			//___________________________________________________________________________________________________________________________________
			/// <summary>
			/// Returns all TDF_Tag rows currently held in TDF_Tags.
			/// </summary>
			public class AllTags
			{
				private TagReader tag_Reader;
				private const string sql_text =
				@"
					SELECT
						TDF_Tags.pk_Tag,
						TDF_Tags.fk_ParentTag,
						TDF_Tags.st_TagText,
						TDF_Tags.st_Notes,
						TDF_Tags.is_Selected,
						TDF_Tags.is_DirectAccess,
						TDF_Tags.is_RootTag,
						TDF_Tags.is_RootChild 
					FROM
						TDF_Tags;
				";
				//_______________________________________________________________________________________________________________________________
				public AllTags()
				{
					tag_Reader = new TagReader( sql_text );
				}
				//_______________________________________________________________________________________________________________________________
				public Dictionary<int, BASE_ROW> Execute
				{
					get { return tag_Reader.ReadTags(); }
				}
			}
		}
	}
}
