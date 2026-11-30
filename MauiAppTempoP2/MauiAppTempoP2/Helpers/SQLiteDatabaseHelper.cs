using MauiAppTempoP2.Models;
using SQLite;

namespace MauiAppTempoP2.Helpers
{
    // Classe que faz tudo o que envolve o banco SQLite
    public class SQLiteDatabaseHelper
    {
        readonly SQLiteAsyncConnection _conn;

        // Abre o banco e cria a tabela Tempo se ela ainda não existir
        public SQLiteDatabaseHelper(string path)
        {
            _conn = new SQLiteAsyncConnection(path);
            _conn.CreateTableAsync<Tempo>().Wait();
        }

        // Grava uma consulta no banco
        public Task<int> Insert(Tempo t)
        {
            // Não deixa gravar se algum dado veio nulo do web service
            if (TemDadosNulos(t))
                throw new Exception("O web service não enviou todos os dados. A consulta não foi gravada.");

            return _conn.InsertAsync(t);
        }

        // Traz todas as consultas, da mais nova para a mais antiga
        public Task<List<Tempo>> Select()
        {
            return _conn.Table<Tempo>().OrderByDescending(i => i.data_consulta).ToListAsync();
        }

        // Apaga uma consulta pelo Id
        public Task<int> Delete(int id)
        {
            return _conn.Table<Tempo>().DeleteAsync(i => i.Id == id);
        }

        // Procura consultas pela cidade e dentro de um período (data/hora inicial e final)
        public Task<List<Tempo>> Search(string cidade, DateTime inicio, DateTime fim)
        {
            // Os "?" são trocados pelos valores na ordem, isso deixa a busca mais segura
            string sql = "SELECT * FROM Tempo " +
                         "WHERE cidade LIKE ? AND data_consulta BETWEEN ? AND ? " +
                         "ORDER BY data_consulta DESC";

            return _conn.QueryAsync<Tempo>(sql, $"%{cidade}%", inicio, fim);
        }

        // Olha cada propriedade da consulta e avisa se alguma está nula
        bool TemDadosNulos(Tempo t)
        {
            foreach (var propriedade in typeof(Tempo).GetProperties())
            {
                if (propriedade.GetValue(t) == null)
                    return true;
            }

            return false;
        }
    }
}
