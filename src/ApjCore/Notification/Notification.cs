using System;
using System.Data.Common;
using ApjCore.Abstractions;
using ApjCore.Bean;
using ApjCore.Historique;

namespace ApjCore.Notification
{
    /// <summary>Portage de notification.Notification.</summary>
    public class Notification : ClassEtat
    {
        private string id;
        private string message;
        private string receiverlib;
        private string etatlib;
        private int receiver;
        private DateTime? daty;
        private string heure;
        private string ecartdate;

        public Notification()
        {
            setNomTable("notification2");
        }

        public string getEcartdate() { return ecartdate; }
        public void setEcartdate(string ecartdate) { this.ecartdate = ecartdate; }

        public string getEtatlib() { return etatlib; }
        public void setEtatlib(string etatlib) { this.etatlib = etatlib; }

        public string getReceiverlib() { return receiverlib; }
        public void setReceiverlib(string receiverlib) { this.receiverlib = receiverlib; }

        public string getId() { return id; }
        public void setId(string id) { this.id = id; }

        public string getMessage() { return message; }
        public void setMessage(string message) { this.message = message; }

        public string getHeure() { return heure; }
        public void setHeure(string heure) { this.heure = heure; }

        public int getReceiver() { return receiver; }
        public void setReceiver(int receiver) { this.receiver = receiver; }

        public DateTime? getDaty() { return daty; }
        public void setDaty(DateTime? daty) { this.daty = daty; }

        public override string getTuppleID() { return id; }
        public override string getAttributIDName() { return "id"; }

        public override void construirePK(DbConnection c)
        {
            preparePk("NT", "getseq_notification");
            setId(makePK(c));
        }

        public void vu(IUserEjb u, DbConnection c)
        {
            bool canClose = false;
            try
            {
                if (c == null)
                {
                    c = new ApjCore.Utilitaire.UtilDB().GetConn();
                    canClose = true;
                }
                u.validerObject(this);
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (c != null && canClose)
                {
                    c.Close();
                }
            }
        }

        public void vu(IUserEjb u, DbConnection c, Notification[] notifs)
        {
            bool canClose = false;
            try
            {
                if (c == null)
                {
                    c = new ApjCore.Utilitaire.UtilDB().GetConn();
                    canClose = true;
                }
                foreach (Notification notif in notifs)
                {
                    notif.vu(u, c);
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (c != null && canClose)
                {
                    c.Close();
                }
            }
        }

        public void creerNotification(string u, DbConnection c)
        {
            bool canClose = false;
            try
            {
                if (c == null)
                {
                    c = new ApjCore.Utilitaire.UtilDB().GetConn();
                    canClose = true;
                }
                setDaty(ApjCore.Utilitaire.Utilitaire.dateDuJourSql());
                setHeure(ApjCore.Utilitaire.Utilitaire.heureCouranteHMS());
                createObject(u, c);
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (c != null && canClose)
                {
                    c.Close();
                }
            }
        }

        public void creerNotificationMultiple(string u, MapUtilisateur[] receiverList, DbConnection c)
        {
            bool canClose = false;
            try
            {
                if (c == null)
                {
                    c = new ApjCore.Utilitaire.UtilDB().GetConn();
                    canClose = true;
                }
                foreach (MapUtilisateur r in receiverList)
                {
                    Notification n = new Notification();
                    n.setReceiver(r.getRefuser());
                    n.setMessage(getMessage());
                    n.creerNotification(u, c);
                }
            }
            catch (Exception e)
            {
                Console.Error.WriteLine(e.Message);
                throw;
            }
            finally
            {
                if (c != null && canClose)
                {
                    c.Close();
                }
            }
        }

        /// <summary>
        /// Portage de notifSys : la notification système java.awt (SystemTray)
        /// n'a pas d'équivalent portable ; on écrit sur la console.
        /// </summary>
        public static void notifSys(string message)
        {
            Console.WriteLine(message);
        }

        public override string ToString()
        {
            return "Notification [ message=" + message + ", receiver=" + receiver + "]";
        }
    }
}
