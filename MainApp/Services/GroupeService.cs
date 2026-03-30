using System;
using MainApp.Data;
using MainApp.Models;
using Npgsql;

namespace MainApp.Services;

public class GroupeService:IGroupe
{
    private readonly ApplicationDbContext context = new();

    public void AddGroupe(Groupe groupe)
    {
        using var conn = context.Connect();
        conn.Open();
        var query = $"insert into groups(group_name, price, max_students) " +
                    $"values('{groupe.group_name}','{groupe.price}','{groupe.max_students}')";
        
        using var cmd = new NpgsqlCommand(query, conn);
        cmd.ExecuteNonQuery();
    }


    public void Delete(int id)
    {
        using var conn = context.Connect();
        conn.Open();
        var cmd = new NpgsqlCommand($"delete from groups where id = {id}", conn);
        cmd.ExecuteNonQuery();
    }

    public Groupe GetGroupeById(int id)
    {
        using var conn = context.Connect();
        conn.Open();
        var cmd = new NpgsqlCommand($"select * from groups where id = {id}", conn);
        using var data = cmd.ExecuteReader();
        
        var groupe = new Groupe();
        if (data.Read())
        {
            groupe.Id = data.GetInt32(0);
            groupe.group_name = data.GetString(1);
            groupe.price = data.GetInt32(2);
            groupe.max_students = data.GetInt32(3);
        }
        return groupe;
    }

    public List<Groupe> GetGroupes()
    {
        using var conn = context.Connect();
        conn.Open();
        var cmd = new NpgsqlCommand("select * from groups",conn);
        using var data = cmd.ExecuteReader();
        
        var groupes = new List<Groupe>();
        while (data.Read())
        {
            groupes.Add(new Groupe()
            {
                Id = data.GetInt32(0),
                group_name = data.GetString(1),
                price = data.GetInt32(2),
                max_students = data.GetInt32(3),
            });
        }
        return groupes;
    }

    public void Update(int id, int price)
    {
        using var conn = context.Connect();
        conn.Open();
        var cmd = new NpgsqlCommand($"update groups set age = {price} where id = {id}", conn);
        cmd.ExecuteNonQuery();
    }
}


