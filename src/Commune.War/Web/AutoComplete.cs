using System;
using System.Collections.Generic;
using ApjCore.Bean;
using user;

namespace web.servlet;

/// <summary>
/// Portage de web.servlet.AutoComplete (apj-core2/web/servlet/AutoComplete.java).
/// </summary>
public static class AutoComplete
{
    public static string getContenu(string valeurFiltre, string nomTable, string nomClasse,
        string nomColoneFiltre, string nomColvaleur, string nomColAffiche, bool useMotcle,
        string colRetour, string aWhere)
    {
        return build(valeurFiltre, nomTable, nomClasse, nomColoneFiltre, nomColvaleur,
            nomColAffiche, useMotcle, colRetour, aWhere, false, false);
    }

    public static string getContenuPrecis(string valeurFiltre, string nomTable, string nomClasse,
        string nomColoneFiltre, string nomColvaleur, string nomColAffiche, bool useMotcle,
        string colRetour, string aWhere)
    {
        return build(valeurFiltre, nomTable, nomClasse, nomColoneFiltre, nomColvaleur,
            nomColAffiche, useMotcle, colRetour, aWhere, true, false);
    }

    public static string getContenuPropre(string valeurFiltre, string nomTable, string nomClasse,
        string nomColoneFiltre, string nomColvaleur, string nomColAffiche, bool useMotcle,
        string colRetour, string aWhere)
    {
        return build(valeurFiltre, nomTable, nomClasse, nomColoneFiltre, nomColvaleur,
            nomColAffiche, useMotcle, colRetour, aWhere, false, true);
    }

    private static string build(string valeurFiltre, string nomTable, string nomClasse,
        string nomColoneFiltre, string nomColvaleur, string nomColAffiche, bool useMotcle,
        string colRetour, string aWhere, bool isPrecis, bool isPropre)
    {
        Type type = ResolveType(nomClasse);
        if (type == null)
        {
            throw new InvalidOperationException("Classe introuvable : " + nomClasse);
        }

        ClassMAPTable filtre = (ClassMAPTable)Activator.CreateInstance(type);
        filtre.setNomTable(nomTable);

        string apresWhere = (!string.IsNullOrEmpty(aWhere) && !aWhere.Equals("null", StringComparison.OrdinalIgnoreCase))
            ? " " + aWhere
            : string.Empty;

        string rekety;
        if (useMotcle)
        {
            string clause = isPropre
                ? CGenUtil.makeWhereMotsClesPropre(filtre, valeurFiltre)
                : isPrecis
                    ? CGenUtil.makeWhereMotsClesPrecis(filtre, valeurFiltre)
                    : CGenUtil.makeWhereMotsCles(filtre, valeurFiltre);
            rekety = "SELECT * FROM " + nomTable + " WHERE (" + clause + ")" + apresWhere;
        }
        else
        {
            string motCleModifie = (valeurFiltre ?? string.Empty).ToUpperInvariant();
            string like = isPrecis
                ? "'" + motCleModifie + "'"
                : isPropre
                    ? "'" + motCleModifie + "%'"
                    : "'%" + motCleModifie + "%'";
            rekety = "SELECT * FROM " + nomTable + " WHERE UPPER(" + nomColoneFiltre + ") LIKE " + like + apresWhere;
        }

        UserEJBBean u = new UserEJBBean();
        object[] listee = u.getData(filtre, rekety, null);

        List<object> valeurs = new List<object>();
        foreach (object element in listee)
        {
            ClassMAPTable to = (ClassMAPTable)element;
            object idObj = CGenUtil.getValeurFieldByMethod(to, nomColvaleur);
            string valeurId = idObj == null ? string.Empty : idObj.ToString();

            string valeurAffiche = string.Empty;
            string valeurRetour = string.Empty;
            if (useMotcle)
            {
                valeurAffiche = CGenUtil.getValeurFieldByMotCle(to);
                if (!string.IsNullOrEmpty(colRetour) && !colRetour.Equals("null", StringComparison.OrdinalIgnoreCase))
                {
                    valeurRetour = CGenUtil.getValeurFieldByMotCle(to, colRetour.Split(';'), ";");
                }
            }
            else
            {
                object val = CGenUtil.getValeurFieldByMethod(to, nomColAffiche);
                valeurAffiche = val == null ? string.Empty : val.ToString();
            }

            if (isPrecis || isPropre)
            {
                valeurAffiche = valeurAffiche.Replace("\n", " ");
                valeurRetour = (valeurRetour ?? string.Empty).Replace("\n", " ");
            }
            else
            {
                valeurAffiche = Clean(valeurAffiche);
                valeurRetour = Clean(valeurRetour);
            }

            valeurs.Add(new { id = valeurId, valeur = valeurAffiche, retour = valeurRetour });
        }

        return System.Text.Json.JsonSerializer.Serialize(new { valeure = valeurs });
    }

    private static string Clean(string value)
    {
        return (value ?? string.Empty).Replace("\n", " ").Replace("'", string.Empty).Replace("\"", string.Empty);
    }

    private static Type ResolveType(string nomClasse)
    {
        if (string.IsNullOrWhiteSpace(nomClasse))
        {
            return null;
        }
        Type direct = Type.GetType(nomClasse, false);
        if (direct != null)
        {
            return direct;
        }
        foreach (System.Reflection.Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            Type found = assembly.GetType(nomClasse, false);
            if (found != null)
            {
                return found;
            }
        }
        return null;
    }
}
