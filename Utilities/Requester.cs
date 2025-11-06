using System;
using System.Net;
using RestSharp;
using SincroForneAdiant.Entidade;



namespace SincroForneAdiant.Utilities
{
    class Requester
    {
        private const string BaseUrl = "https://172.16.80.4:50000/b1s/v1";

        public class RetornoExecutarMethod
        {
            public System.Net.HttpStatusCode statuscode { get; set; }
            public string retorno { get; set; }
        }


        /// <summary>
        /// Executar Method Executa uma chamada REST.
        /// </summary>
        /// <param name="login">Pametro por referência da classe login</param>
        /// <param name="url">URL final da ROTA</param>
        /// <param name="body">JSON utilizado para POST ou PUT use string.Empty para GET or DELETE</param>
        /// <param name="method">Metodo que irá ser executado. </param>
        /// <returns>Class com o metodo retornado. </returns>
        public RetornoExecutarMethod ExecutarMethod(ref ParLogin.Login login, string url, string body, Method method)
        {
            const string Login = "/Login";
            const string Logout = "/Logout";

            if ((url != Login) && (url != Logout))
            {
                Conexao.ExecutarLogin(ref login);
                if (!login.LoginOK)
                {
                    return null;
                }
            }
         

            try
            {
                var client = new RestClient(BaseUrl + url);
                client.Timeout = -1;
                var request = new RestRequest(method);
                request.AddHeader("Content-Type", "application/json");

                if ((url != Login) && (url != Logout))
                {
                    request.AddCookie("B1SESSION", login.SessionId);
                }

                if (((method == Method.POST) || (method == Method.PUT) || (method == Method.PATCH)) && (body != string.Empty))
                {
                    request.AddParameter("application/json", body, ParameterType.RequestBody);
                }
                
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true; // For testing purposes
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;


                IRestResponse response = client.Execute(request);
                RetornoExecutarMethod rem = new RetornoExecutarMethod();

                

                rem.statuscode = response.StatusCode;
                rem.retorno = response.Content;
                return rem;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }


        }
    }
}