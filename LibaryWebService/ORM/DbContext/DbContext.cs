using System.Data;
using System.Data.OleDb;
namespace MeatDeliveryWebService
{
    public class DbContext : IDBcontext
    {
        OleDbConnection connection; // (ליצור קשר עם מסד נתונים (צריך לדעת את סוג  מסד הנתונים ומיקום הקובץ במחשב 
        OleDbCommand command; // (לשלוח פקודות למסד הנתונים (למשל SELECT, INSERT, UPDATE, DELETE)
        OleDbDataReader reader; // (לקבל תוצאות מהמסד נתונים (למשל SELECT)
        OleDbTransaction transaction; // (לנהל עסקאות במסד נתונים (למשל להתחיל, לבצע, לבטל עסקאות)

        public DbContext()
        {
            connection = new OleDbConnection();
            connection.ConnectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=""C:\Project yud bet\Meat_delivery\LibaryWebService\AppData\DatabaseMariano.accdb""";
            command = new OleDbCommand();
            command.Connection = connection;

        }
        public void BeginTransaction()
        {
            this.transaction = this.connection.BeginTransaction();
        }

        public void CloseConnection()
        {
            this.connection.Close();
        }

        public void Commit()
        {
            this.transaction.Commit();
        }

        public int Delete(string sql)
        {
            return ChangeDb(sql);
        }

        public int Insert(string sql)
        {
            return ChangeDb(sql);
        }

        public void OpenConnection()
        {
            this.connection.Open();
        }

        public void RollBack()
        {
            this.transaction.Rollback();
        }

        public IDataReader Select(string sql)
        {
            this.command.CommandText = sql;
            IDataReader dataReader = this.command.ExecuteReader();
            this.command.Parameters.Clear();
            return dataReader;
        }



        public int ChangeDb(string sql)
        {
            this.command.CommandText = sql;
            int records = this.command.ExecuteNonQuery();
            this.command.Parameters.Clear();
            return records;
        }
        public void AddParameter(string name, object value)
        {
            this.command.Parameters.Add(new OleDbParameter(name, value));
        }
        public object GetValue(string sql)
        {
            this.command.CommandText = sql;
            object value = this.command.ExecuteScalar();
            this.command.Parameters.Clear();
            return value;
        }

        internal object ExecuteScalar(string sql)
        {
            throw new NotImplementedException();
        }
    }
}

