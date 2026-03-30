using System;
using Npgsql;

namespace MainApp.Data;

public class ApplicationDbContext
{
    private readonly string connectionString= "Host=localhost;Port=5432;Database=lesson1SQL;Username=postgres;Password=4004jj01";
    public NpgsqlConnection Connect()=>new NpgsqlConnection(connectionString);
}
