using System.Data.Common;
using ApjCore.Bean;

namespace commune;

/// <summary>RESIDENCE : historique des logements, une seule résidence ouverte par personne.</summary>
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

    public override void controler(DbConnection connection)
    {
        if (string.IsNullOrWhiteSpace(idpersonne) || Personne.Get(connection, idpersonne) == null)
            throw new InvalidOperationException("La personne de cette résidence est obligatoire et doit exister.");
        if (string.IsNullOrWhiteSpace(idlogement)
            || Convert.ToInt32(Data.Db.Scalar(connection, "SELECT COUNT(*) FROM logement WHERE id = ?", idlogement) ?? 0) == 0)
            throw new InvalidOperationException("Le logement de cette résidence est obligatoire et doit exister.");
        if (!datedebut.HasValue)
            throw new InvalidOperationException("La date de début de résidence est obligatoire.");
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

    /// <summary>
    /// Effet d'un acte de naissance : la résidence du nouveau-né commence à sa
    /// date de naissance. Si une résidence initiale (« reprise de données ») a
    /// déjà été saisie à la même date, elle est rattachée à l'acte ; si elle
    /// commence après la naissance, la résidence de naissance est insérée
    /// avant elle, fermée à sa date de début.
    /// </summary>
    public static void EnregistrerNaissance(DbConnection connection, string idPersonne, string idLogement,
        DateTime datedebut, string idActe, string user)
    {
        if (string.IsNullOrWhiteSpace(idPersonne) || string.IsNullOrWhiteSpace(idLogement)) return;

        Residence existante = Data.Db.QueryFirst<Residence>(connection,
            "SELECT id, idpersonne, idlogement, datedebut, datefin, idactedebut FROM residence " +
            "WHERE idpersonne = ? AND datedebut = ?", idPersonne, datedebut);
        if (existante != null)
        {
            existante.idlogement = idLogement;
            existante.idactedebut = idActe;
            existante.setMode("modif");
            existante.updateToTableWithHisto(user, connection);
            return;
        }

        Residence actuelle = Data.Db.QueryFirst<Residence>(connection,
            "SELECT id, idpersonne, idlogement, datedebut, datefin, idactedebut FROM residence " +
            "WHERE idpersonne = ? AND datefin IS NULL ORDER BY datedebut DESC, id DESC", idPersonne);
        if (actuelle?.datedebut != null && actuelle.datedebut.Value > datedebut)
        {
            Residence naissance = new()
            {
                idpersonne = idPersonne,
                idlogement = idLogement,
                datedebut = datedebut,
                datefin = actuelle.datedebut,
                idactedebut = idActe
            };
            naissance.construirePK(connection);
            naissance.insertToTableWithHisto(user, connection);
            return;
        }

        new Residence
        {
            idpersonne = idPersonne,
            idlogement = idLogement,
            datedebut = datedebut,
            idactedebut = idActe
        }.createObject(user, connection);
    }

    public override ClassMAPTable createObject(string u, DbConnection c)
    {
        controler(c);

        Personne personne = Data.Db.QueryFirst<Personne>(c,
            "SELECT id, nom, prenom, idsexe, datenaissance, lieunaissance, idpere, idmere, datedeces " +
            "FROM personne WHERE id = ? FOR UPDATE", idpersonne);
        if (personne == null)
            throw new InvalidOperationException("La personne de cette résidence est introuvable.");

        Residence precedente = Data.Db.QueryFirst<Residence>(c,
            "SELECT id, idpersonne, idlogement, datedebut, datefin, idactedebut FROM residence " +
            "WHERE idpersonne = ? AND datefin IS NULL ORDER BY datedebut DESC, id DESC FOR UPDATE", idpersonne);
        if (precedente != null)
        {
            if (!precedente.datedebut.HasValue || datedebut.Value <= precedente.datedebut.Value)
                throw new InvalidOperationException("La nouvelle résidence doit commencer après la résidence actuelle.");

            int fermees = Data.Db.Execute(c,
                "UPDATE residence SET datefin = ? WHERE id = ? AND datefin IS NULL", datedebut.Value, precedente.id);
            if (fermees != 1)
                throw new InvalidOperationException("La résidence actuelle a changé pendant l'enregistrement. Réessayez.");
        }

        datefin = null;
        return base.createObject(u, c);
    }
}
