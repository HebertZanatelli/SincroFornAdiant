using System;
using System.Collections.Generic;
using System.Text.Json;
using SincroForneAdiant.Utilities;
using System.Net;
using RestSharp;


namespace SincroForneAdiant.Entidade
{
    class ParamServico
    {
        private static readonly string EndPoint = "/U_PRESPARAM";

        public class Root
        {
            public string OdataMetadata { get; set; }
            public List<Value> value { get; set; }
        }

        public class Value
        {
            public string Code { get; set; }
            public string Name { get; set; }
            public string U_CostingCode { get; set; }
            public string U_TaxCode { get; set; }
            public int? U_SeqCode { get; set; }

            public override string ToString()
            {
                return "Code: " + Code
                    + "\n Name: " + Name
                    + "\n U_CostingCode: " + U_CostingCode
                    + "\n U_TaxCode: " + U_TaxCode
                    + "\n U_SeqCode: " + U_SeqCode.ToString()
                    + "\n";
            }
        }

        public static Root GetParamServico(ref ParLogin.Login login)
        {
            Requester requester = new Requester();
            try
            {
                var retorno = requester.ExecutarMethod(ref login, EndPoint, string.Empty, Method.GET);

                if (retorno.statuscode == HttpStatusCode.OK)
                {
                    var root = JsonSerializer.Deserialize<Root>(retorno.retorno);
                    return root;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }


        public static Value GetValue(string pCode, List<Value> value)
        {
            Value retorno = null;

            foreach (Value v in value)
            {
                if (v.Code == pCode)
                {
                    retorno = v;
                    break;
                }

            }

            return retorno;
        }

    }
}