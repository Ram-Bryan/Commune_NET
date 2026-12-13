using System.Data.Common;
using ApjCore.Bean;

namespace commune;

public sealed class MenuDynamique : ClassMAPTable
{
    public MenuDynamique() { setNomTable("MENUDYNAMIQUE"); }

    public string id { get; set; }
    public string libelle { get; set; }
    public string icone { get; set; }
    public string href { get; set; }
    public int rang { get; set; }
    public int niveau { get; set; }
    public string id_pere { get; set; }
    public string description { get; set; }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";

    public override void construirePK(DbConnection connection)
    {
        setNomTable("MENUDYNAMIQUE");
        preparePk("MENU", "getSeqmenud");
        id = makePK(connection);
    }

    public string getId() => id;
    public void setId(string value) => id = value;
    public string getLibelle() => libelle;
    public void setLibelle(string value) => libelle = value;
    public string getIcone() => icone;
    public void setIcone(string value) => icone = value;
    public string getHref() => href;
    public void setHref(string value) => href = value;
    public int getRang() => rang;
    public void setRang(int value) => rang = value;
    public int getNiveau() => niveau;
    public void setNiveau(int value) => niveau = value;
    public string getId_pere() => id_pere;
    public void setId_pere(string value) => id_pere = value;
    public string getDescription() => description;
    public void setDescription(string value) => description = value;

    public bool estFeuille()
    {
        return href != null || href == string.Empty;
    }

    public static MenuDynamique[] getElementMenu(DbConnection connection)
    {
        const string query = "SELECT MENUDYNAMIQUE.* FROM MENUDYNAMIQUE "
            + "INNER JOIN USERMENU ON USERMENU.IDMENU = MENUDYNAMIQUE.ID "
            + "WHERE (USERMENU.REFUSER = '*' OR USERMENU.REFUSER IS NULL) "
            + "AND (USERMENU.INTERDIT = 0 OR USERMENU.INTERDIT IS NULL) "
            + "AND MENUDYNAMIQUE.ID LIKE 'MNDNCOMM%' "
            + "ORDER BY MENUDYNAMIQUE.NIVEAU, MENUDYNAMIQUE.RANG ASC";
        return (MenuDynamique[])CGenUtil.rechercher(new MenuDynamique(), query, connection);
    }

    public static MenuDynamique[] getElementMenu(DbConnection connection, string refuser, string idrole, string direction)
    {
        const string query = "SELECT DISTINCT M.ID, M.LIBELLE, M.ICONE, M.HREF, M.RANG, M.NIVEAU, M.ID_PERE "
            + "FROM MENUDYNAMIQUE M INNER JOIN USERMENU U ON U.IDMENU = M.ID "
            + "WHERE (U.REFUSER = '*' OR U.REFUSER = :userRef OR U.IDROLE = :userRole "
            + "OR U.CODEDIR = :userDirection OR U.CODESERVICE = '%') "
            + "AND (U.INTERDIT = 0 OR U.INTERDIT IS NULL) "
            + "AND M.ID LIKE 'MNDNCOMM%' "
            + "AND NOT EXISTS (SELECT 1 FROM USERMENU D WHERE D.IDMENU = M.ID AND D.INTERDIT = 1 "
            + "AND (D.REFUSER = '*' OR D.REFUSER = :denyRef OR D.IDROLE = :denyRole "
            + "OR D.CODEDIR = :denyDirection OR D.CODESERVICE = '%')) "
            + "ORDER BY M.NIVEAU, M.RANG ASC";

        using DbCommand command = connection.CreateCommand();
        command.CommandText = query;
        addParameter(command, "userRef", refuser ?? string.Empty);
        addParameter(command, "userRole", idrole ?? string.Empty);
        addParameter(command, "userDirection", direction ?? string.Empty);
        addParameter(command, "denyRef", refuser ?? string.Empty);
        addParameter(command, "denyRole", idrole ?? string.Empty);
        addParameter(command, "denyDirection", direction ?? string.Empty);

        List<MenuDynamique> entries = new();
        using DbDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            entries.Add(new MenuDynamique
            {
                id = Convert.ToString(reader["ID"]),
                libelle = Convert.ToString(reader["LIBELLE"]),
                icone = Convert.ToString(reader["ICONE"]),
                href = Convert.ToString(reader["HREF"]),
                rang = Convert.ToInt32(reader["RANG"] == DBNull.Value ? 0 : reader["RANG"]),
                niveau = Convert.ToInt32(reader["NIVEAU"] == DBNull.Value ? 0 : reader["NIVEAU"]),
                id_pere = Convert.ToString(reader["ID_PERE"])
            });
        }
        return entries.ToArray();
    }

    private static void addParameter(DbCommand command, string name, object value)
    {
        DbParameter parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value;
        command.Parameters.Add(parameter);
    }
}