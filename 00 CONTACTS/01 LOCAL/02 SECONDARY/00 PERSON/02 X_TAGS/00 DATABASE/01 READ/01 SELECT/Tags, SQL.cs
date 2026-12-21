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
						TDF_Persons_X_Tags.st_Notes,
						TDF_Persons_X_Tags.is_Selected
					FROM
						TDF_Persons_X_Tags
						INNER JOIN TDF_Tags ON TDF_Persons_X_Tags.fk_Tag = TDF_Tags.pk_Tag
					WHERE
						(((TDF_Persons_X_Tags.fk_Person) = @fk_person));
				";

				//___________________________________________________________________________________________________________________________________
				public ByPkPerson( int pk )
				{
					COLUMNS.PK_Person pk_column = new COLUMNS.PK_Person( pk );
					person_tag_reader = new READER( sql_text, pk_column.DbParameter );
				}
				//___________________________________________________________________________________________________________________________________
				public ByPkPerson( OleDbParameter parameter )
				{
					person_tag_reader = new READER( sql_text, parameter );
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
