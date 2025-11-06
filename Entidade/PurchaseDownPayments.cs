using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using SincroForneAdiant.Utilities;
using System.Net;
using RestSharp;

namespace SincroForneAdiant.Entidade
{
    class PurchaseDownPayments
    {
        private static readonly string EndPoint = "/PurchaseDownPayments";

        public class DocumentLine
        {
            public int LineNum { get; set; }
            public string ItemCode { get; set; }
            public string ItemDescription { get; set; }
            public double Quantity { get; set; }
            public double Price { get; set; }
            public double PriceAfterVAT { get; set; }
            public string Currency { get; set; }
            public string WarehouseCode { get; set; }
            public double Factor1 { get; set; }
            public double Factor2 { get; set; }
            public double Factor3 { get; set; }
            public double Factor4 { get; set; }
            public int VolumeUnit { get; set; }
            public string MeasureUnit { get; set; }
            public double UnitsOfMeasurment { get; set; }
            public double LineTotal { get; set; }
            public double UnitPrice { get; set; }
            public string LineStatus { get; set; }
            public double PackageQuantity { get; set; }
            public string Text { get; set; }
            public double GrossBuyPrice { get; set; }
            public double GrossProfitTotalBasePrice { get; set; }
            public int UoMEntry { get; set; }
            public double InventoryQuantity { get; set; }
            public double GrossTotal { get; set; }
            public double U_B1SYS_IVAST { get; set; }
            public double U_B1SYS_QtyPerTaxUoM { get; set; }
            public object CostingCode { get; set; }
            public object WTLiable { get; set; }
            public double TotalInclTax { get; set; }
        }

        public class Root
        {
            [JsonPropertyName("odata.count")]
            public string Odatacount { get; set; }
            public string OdataMetadata { get; set; }
            [JsonPropertyName("odata.nextLink")]
            public string OdatanextLink { get; set; }
            public List<Value> value { get; set; }

            public Root()
            {
                value = new List<Value>();
            }
        }

        public class Value
        {
            public int DocEntry { get; set; }
            public int DocNum { get; set; }
            public string DocType { get; set; }
            public string HandWritten { get; set; }
            public string Printed { get; set; }
            public string DocDate { get; set; }
            public string DocDueDate { get; set; }
            public string CardCode { get; set; }
            public string CardName { get; set; }
            public string Address { get; set; }
            public double DocTotal { get; set; }
            public int PaymentGroupCode { get; set; }
            public int Series { get; set; }
            public string PaymentMethod { get; set; }
            public string PayToCode { get; set; }
            public int BPL_IDAssignedToInvoice { get; set; }
            public double DownPaymentAmount { get; set; }
            public double DownPaymentPercentage { get; set; }
            public string DownPaymentType { get; set; }
            public string ControlAccount { get; set; }
            public int ExtraMonth { get; set; }
            public int ExtraDays { get; set; }
            public string StartFrom { get; set; }
            public string ApplyCurrentVATRatesForDownPaymentsToDraw { get; set; }
            public string ClosingOption { get; set; }
            public object SpecifiedClosingDate { get; set; }
            public string DocumentDelivery { get; set; }
            public string BPLName { get; set; }
            public object DiscountPercent { get; set; }
            public double TotalDiscount { get; set; }
            public string U_tp_nfgerada { get; set; }
            public string U_cd_referencia { get; set; }
            public int U_cd_nf_cafe { get; set; }
            public string NumAtCard { get; set; }
            public string U_dt_pgtopresumido { get; set; }
            public List<DocumentLine> DocumentLines { get; set; }


            public Value()
            {
                DocumentLines = new List<DocumentLine>();
            }
        }

        public static Root GetPurchaseDownPaymentsPendente(ref ParLogin.Login login)
        {
            Console.WriteLine("GetPurchaseDownPaymentsPendente...........");
            string filtro = "?$filter=U_tp_nfgerada eq '1'&$inlinecount=allpages";
            string vRota;

            Requester requester = new Requester();
            try
            {
                Root vretorno_root = new Root();

                Int32 vqt_registroAtual = 0;
                Int32 vqt_registroTotal = 0;
                do
                {
                    if (vqt_registroAtual == 0)
                    {
                        vRota = EndPoint + filtro;
                        Console.WriteLine("Obtendo registro principal "+ DateTime.Now);
                    } else {
                        vRota = EndPoint + filtro + "&$skip=" + vqt_registroAtual.ToString();
                        Console.WriteLine(String.Format("Obtendo registro {0} de {1} ", vqt_registroAtual, vqt_registroTotal));
                    }

                    var retorno = requester.ExecutarMethod(ref login, vRota, string.Empty, Method.GET);

                    if (retorno.statuscode == HttpStatusCode.OK)
                    {
                        var root = JsonSerializer.Deserialize<Root>(retorno.retorno);
                        vqt_registroTotal = Convert.ToInt32(root.Odatacount);
                        vretorno_root.value.AddRange(root.value);
                    }
                    else
                    {
                        break;
                    }

                    vqt_registroAtual += 20;

                } while (vqt_registroAtual < vqt_registroTotal);

                return vretorno_root;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        public static bool PutPurchaseDownPayments(ref ParLogin.Login login, Value value)
        {
            string vRota = EndPoint + $"({value.DocEntry})";

            string vBody = "{ \"U_tp_nfgerada\": \"2\" }";
            Requester requester = new Requester();
            try
            {
                var retorno = requester.ExecutarMethod(ref login, vRota, vBody, Method.PATCH);
                bool vbo_retorno = (retorno.statuscode == HttpStatusCode.NoContent);

                if (!vbo_retorno)
                {
                    Console.WriteLine(retorno.retorno);
                }
                return vbo_retorno;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }
    }
}

