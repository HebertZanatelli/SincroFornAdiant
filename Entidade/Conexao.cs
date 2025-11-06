using System;
using RestSharp;
using System.Text.Json;
using SincroForneAdiant.Utilities;
using System.Net;

namespace SincroForneAdiant.Entidade
{
    class Conexao
    {
        public static void ExecutarLogin(ref ParLogin.Login login)
        {

            if (login.SessionValid())
            {
                return;
            }

            Console.WriteLine("Iniciando a class Login!");

            Requester requester = new Requester();
            try
            {
                var body = @"{""CompanyDB"": ""SBO_NKG_PRD"",""UserName"": ""manager"",""Password"": ""IntraG!19""} ";
               
                
                var retorno = requester.ExecutarMethod(ref login, "/Login", body, Method.POST);

                if (retorno.statuscode == HttpStatusCode.OK)
                {
                    login = JsonSerializer.Deserialize<ParLogin.Login>(retorno.retorno);
                    login.LoginOK = true;
                    login.UltimaSession = DateTime.Now.AddSeconds(-30);
                    //Console.WriteLine(login);
                }
                else
                {
                    login.Limpar();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                login.Limpar();
            }
        }

        public static void ExecutarLogout(ref ParLogin.Login login)
        {
            login.Limpar();

            if (!login.SessionValid())
            {
                return;
            }

            Console.WriteLine("Iniciando a class Logout!");

            Requester requester = new Requester();
            try
            {
                var retorno = requester.ExecutarMethod(ref login, "/Logout", string.Empty, Method.POST);
            }
            catch (Exception)
            {
            }
        }
    }
}


