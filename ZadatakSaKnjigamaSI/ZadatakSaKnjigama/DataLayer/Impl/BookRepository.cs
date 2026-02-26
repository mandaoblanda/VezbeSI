using Core.Constrant;
using DataLayer.Abstract;
using Entiteti;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace DataLayer.Impl
{
    public class BookRepository : IBookRepository
    {
        public void InsertBook(Book knjiga)
        {
            using (SqlConnection sqlConnection =
                   new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = sqlConnection.CreateCommand())
                {
                    cmd.CommandText =
                        "INSERT INTO Books (Title, Description, NumberOfPages) " +
                        "VALUES (@Title, @Description, @NumberOfPages)";

                    cmd.Parameters.AddWithValue("@Title", knjiga.Title);
                    cmd.Parameters.AddWithValue("@Description", knjiga.Description);
                    cmd.Parameters.AddWithValue("@NumberOfPages", knjiga.NumberOfPages);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Book> GetAllBooks()
        {
            List<Book> list = new List<Book>();

            using (SqlConnection sqlConnection =
                   new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = sqlConnection.CreateCommand())
                {
                    cmd.CommandText =
                        "SELECT Id, Title, Description, NumberOfPages FROM Books";

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Book item = new Book();
                            item.Id = reader.GetInt32(0);
                            item.Title = reader.GetString(1);
                            item.Description = reader.GetString(2);
                            item.NumberOfPages = reader.GetInt32(3);

                            list.Add(item);
                        }
                    }
                }
            }

            return list;
        }

        public void DeleteBook(int bookId)
        {
            using (SqlConnection sqlConnection =
                   new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();

                using (SqlCommand cmd = sqlConnection.CreateCommand())
                {
                    cmd.CommandText = "DELETE FROM Books WHERE Id = @Id";
                    cmd.Parameters.AddWithValue("@Id", bookId);

                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}