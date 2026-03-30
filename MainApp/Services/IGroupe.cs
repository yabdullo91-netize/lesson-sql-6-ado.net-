using System;
using System.Text.RegularExpressions;
using MainApp.Models;

namespace MainApp.Services;

public interface IGroupe
{
    void AddGroupe(Groupe groupe);
    List<Groupe> GetGroupes();
    Groupe GetGroupeById(int id);
    void Delete(int id);
    void Update(int id, int price);
}

