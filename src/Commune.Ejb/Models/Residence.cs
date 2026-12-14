using System.Data.Common;
using ApjCore.Bean;

namespace commune;

/// <summary>RESIDENCE : historique des logements, sans date de fin (§3).</summary>
public sealed class Residence : ClassMAPTable
{
    public string id { get; set; }
    public string idpersonne { get; set; }
    public string idlogement { get; set; }
    public DateTime? datedebut { get; set; }
    public DateTime? datefin { get; set; }
    public string idactedebut { get; set; }

    public Residence() { setNomTable("residence"); }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";

    public override void construirePK(DbConnection connection)
    {
        preparePk("RES", "getseq_residence");
        id = makePK(connection);
    }

    public string getId() => id;
    public void setId(string value) => id = value;
    public string getIdpersonne() => idpersonne;
    public void setIdpersonne(string value) => idpersonne = value;
    public string getIdlogement() => idlogement;
    public void setIdlogement(string value) => idlogement = value;
    public DateTime? getDatedebut() => datedebut;
    public void setDatedebut(DateTime? value) => datedebut = value;
    public DateTime? getDatefin() => datefin;
    public void setDatefin(DateTime? value) => datefin = value;
    public string getIdactedebut() => idactedebut;
    public void setIdactedebut(string value) => idactedebut = value;

    public override ClassMAPTable createObject(string u, DbConnection c)
    {
        Residence r = Residence.Get(c, id);
        // Personne p = Personne.Get(c, r.getIdpersonne());
        // Logement l = Logement.Get(c, r.getIdlogement);
        using DbCommand command = UtilDB.CreateCommand(c);
        command.CommandText = "UPDATE RESIDENCE SET datefin = :date WHERE id = :id";
        command.Parameters.Add(new OracleParameter("date", OracleDbType.Date) { Value = r.getDatefin()});
        command.Parameters.Add(new OracleParameter("id", OracleDbType.Varchar2) { Value = r.getId()});
        if (command.ExecuteNonQuery() == 0)
            throw new InvalidOperationException("Nope : " + r.getId());

        ClassMAPTable result = base.createObject(u, c);
        return result;
    }
}
