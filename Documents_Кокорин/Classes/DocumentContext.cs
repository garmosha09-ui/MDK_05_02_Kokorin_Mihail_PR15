using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Documents_Кокорин.Model;
using Documents_Кокорин.Interfaces;
using System.Data.OleDb;

namespace Documents_Кокорин.Classes
{
    public class DocumentContext : Document, IDocument
    {
        public List<DocumentContext> AllDocuments()
        {
            List<DocumentContext> allDocuments = new List<DocumentContext>();

            OleDbConnection connection = Common.DBConnection.Connection();
            OleDbConnection dataDocuments = Common.DBConnection.Query("SELECT * FROM [Документы]", connection);
            while (dataDocuments.Read())
            {
                DocumentContext newDocument = new DocumentContext();
                newDocument.Id = dataDocuments.GetInt32(0);
                newDocument.Src = dataDocuments.GetString(1);
                newDocument.Name = dataDocuments.GetString(2);
                newDocument.User = dataDocuments.GetString(3);
                newDocument.Id_document = dataDocuments.GetString(4);
                newDocument.Date = dataDocuments.GetDateTime(5);
                newDocument.Status = dataDocuments.GetInt32(6);
                newDocument.Vector = dataDocuments.GetString(7);

                allDocuments.Add(newDocument);
            }
            Common.DBConnection.CloseConnection(connection);

            return allDocuments;
        }

        public void Save(bool Update = false)
        {
            if (Update)
            {
                OleDbConnection connection = Common.DBConnection.Connection();
                Common.DBConnection.Query("UPDATE [Документы] " +
                                          "SET" +
                                            $"[Изображение] = '{this.Src}', " +
                                            $"[Наименование] = '{this.Name}', " +
                                            $"[Ответственный] = '{this.User}', " +
                                            $"[Код документа] = '{this.Id_document}', " +
                                            $"[Дата поступления] = '{this.Date.ToString("dd.MM.yyyy")}', " +
                                            $"[Статус] = '{this.Status}', " +
                                            $"[Направление] = '{this.Vector}' " +
                                          $"WHERE [Код] = '{this.Id}', ", connection);
                Common.DBConnection.CloseConnection(connection);
            }
            else
            {
                OleDbConnection connection = Common.DBConnection.Connection();
                Common.DBConnection.Query("INSERT INTO " +
                                            "[Документы]" +
                                                "([Изображение], " +
                                                "[Наименование], " +
                                                "[Ответственный], " +
                                                "[Код документа], " +
                                                "[Дата поступления], " +
                                                "[Статус], " +
                                                "[Направление]) " +
                                            "VALUES (" +
                                                $"'{this.Src}', " +
                                                $"'{this.Name}', " +
                                                $"'{this.User}', " +
                                                $"'{this.Id_document}', " +
                                                $"'{this.Date.ToString("dd.MM.yyyy")}', " +
                                                $"'{this.Status}', " +
                                                $"'{this.Vector}')", connection);
                Common.DBConnection.CloseConnection(connection);
            }
        }

        public void Delete()
        {
            OleDbConnection connection = Common.DBConnection.Connection();
            Common.DBConnection.Query($"DELETE FROM [Документы] WHERE [Код] = {this.Id}", connection);
            Common.DBConnection.CloseConnection(connection);
        }
    }
}
