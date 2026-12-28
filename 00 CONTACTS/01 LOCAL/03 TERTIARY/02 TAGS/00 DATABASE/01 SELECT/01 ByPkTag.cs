//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using BASE_ROW	= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow;
//___________________________________________________________________________________________________________________________________________________
//LOCAL
using TAG_ROW	= CONTACTS.LOCAL.TERTIARY.TAG.Row;
using COLUMNS	= CONTACTS.LOCAL.TERTIARY.TAG.Column;
using READER	= CONTACTS.LOCAL.TERTIARY.TAG.Database.TagReader;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.LOCAL.TERTIARY.TAG
{
	//___________________________________________________________________________________________________________________________________________
	public partial class Database
	{
		//___________________________________________________________________________________________________________________________________________
		public partial class Select
		{
			//_______________________________________________________________________________________________________________________________
			/// <summary>
			/// Returns Tag row constrained by pk_Tag.
			/// </summary>
			public class ByPkTag
			{
				READER tag_reader;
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
						TDF_Tags 
					WHERE
						(((TDF_Persons_X_Tags.pk_Tag) = @pk_tag));
				";
				//___________________________________________________________________________________________________________________________________
				public ByPkTag( int pk_tag )
				{
					COLUMNS.PK_Tag fk_tag = new COLUMNS.PK_Tag( pk_tag );
					tag_reader = new READER( sql_text );
				}
				//___________________________________________________________________________________________________________________________
				public TAG_ROW Execute
				{
					get { return tag_reader.ReadTag(); }
				}
			}
		}
	}
}
