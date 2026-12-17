//___________________________________________________________________________________________________________________________________________________
using LOCAL_ENTITY = CONTACT.LOCAL.TDF.TAG.ENTITY.Tag;
using DESIGNATED_ROW = CONTACT.LOCAL.TDF.TAG.SQL.Select.Designated;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACT.LOCAL.TDF.TAG.ENTITY
{
	//_______________________________________________________________________________________________________________________________________________
	public partial class TAG
	{
		#region STATIC INTERFACE
		public static LOCAL_ENTITY DefaultRow = new DESIGNATED_ROW.DefaultRow().Execute;
		public static LOCAL_ENTITY NewRow = new DESIGNATED_ROW.NewRow().Execute;
		public static LOCAL_ENTITY NullRow = new DESIGNATED_ROW.NullRow().Execute;
		#endregion
	}
}
