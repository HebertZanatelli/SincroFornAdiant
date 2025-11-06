using System;

namespace SincroForneAdiant.Entidade
{
    class ParLogin
    {
        public class Login
        {
            public string odatametadata { get; set; }
            public string SessionId { get; set; }
            public string Version { get; set; }
            public int SessionTimeout { get; set; }
            public DateTime UltimaSession { get; set; }
            public bool LoginOK { get; set; }

            public Login()
            {
                Limpar();
            }

            public override string ToString()
            {
                return "odatametadata: " + odatametadata
                     + "\n SessionId: " + SessionId
                     + "\n Version: " + Version
                     + "\n SessionTimeout: " + SessionTimeout.ToString()
                     + "\n UltimaSession: " + UltimaSession.ToString()
                     + "\n LoginOK: " + LoginOK.ToString();

            }

            public void Limpar()
            {
                this.odatametadata = string.Empty;
                SessionId = string.Empty;
                Version = string.Empty;
                SessionTimeout = 0;
                UltimaSession = DateTime.Now;
                LoginOK = false;
            }

            public bool SessionValid()
            {
                return LoginOK && (UltimaSession.AddMinutes(SessionTimeout) > DateTime.Now);
            }
        }
    }
}
