//___________________________________________________________________________________________________________________________________________________
using System.Data.OleDb;
//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using BASE_ROW = CONTACTS.GLOBAL.DATABASE.ROW.BaseRow;
//___________________________________________________________________________________________________________________________________________________
//LOCAL
using COLUMNS	= CONTACTS.LOCAL.SECONDARY.PERSON.XTAG.Column;
using READER	= CONTACTS.LOCAL.SECONDARY.PERSON.XTAG.Database.PersonTagReader;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.LOCAL.SECONDARY.PERSON.XTAG
{
	//___________________________________________________________________________________________________________________________________________
	public partial class Database
	{
		//___________________________________________________________________________________________________________________________________________
		public partial class Select
		{
			//_______________________________________________________________________________________________________________________________
			/// <summary>
			/// Returns PERSON.X.Tags constrained by pk_Person.
			/// </summary>
			public class ByPkPerson
			{
				READER person_tag_reader;
				private const string sql_text =
				@"
					SELECT
						TDF_Persons_X_Tags.pk_Person_X_Tag,
						TDF_Persons_X_Tags.fk_Person,
						TDF_Persons_X_Tags.fk_Tag,
						TDF_Tags.st_TagText,
						TDF_Tags.st_Notes,
						TDF_Persons_X_Tags.st_Notes,
						TDF_Tags.is_RootTag
					FROM
						TDF_Tags
						INNER JOIN TDF_Persons_X_Tags ON TDF_Tags.pk_Tag = TDF_Persons_X_Tags.fk_Tag
					WHERE
						(((TDF_Persons_X_Tags.fk_Person) = @fk_person));
				";

				//___________________________________________________________________________________________________________________________________
				public ByPkPerson( int fk )
				{
					COLUMNS.FK_Person fk_person = new COLUMNS.FK_Person( fk );
					person_tag_reader = new READER( sql_text, fk_person.DbParameter );
				}
				//___________________________________________________________________________________________________________________________________
				public Dictionary<int, BASE_ROW> Execute
				{
					get { return person_tag_reader.ReadPersonTags(); }
				}
			}
		}
	}
}
