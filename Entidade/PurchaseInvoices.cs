using System;
using System.Collections.Generic;
using System.Text.Json;
using SincroForneAdiant.Utilities;
using System.Net;
using RestSharp;


namespace SincroForneAdiant.Entidade
{
    class PurchaseInvoices
    {
        private static readonly string EndPoint = "/PurchaseInvoices";

        public class DocumentInstallment
        {
            public string DueDate { get; set; }
            public double Percentage { get; set; }
            public double Total { get; set; }
            public string PaymentOrdered { get; set; }
            public double U_IV_Juros { get; set; }
        }

        public class DocumentLine
        {
            public int LineNum { get; set; }
            public string ItemCode { get; set; }
            public double Quantity { get; set; }
            public double Price { get; set; }
            public string CostingCode { get; set; }
            public string TaxCode { get; set; }
            public string WTLiable { get; set; }
            public double LineTotal { get; set; }
            public double TotalInclTax { get; set; }
            public int Usage { get; set; }
            public double UnitPrice { get; set; }
            public string TaxOnly { get; set; }
            public double Weight1 { get; set; }
        }

        public class Root
        {
            public int? DocEntry { get; set; }
            public string CardCode { get; set; }
            public string Comments { get; set; }
            public string JournalMemo { get; set; }
            public string Indicator { get; set; }
            public string DocumentStatus { get; set; }
            public double DocTotal { get; set; }
            public double DiscountPercent { get; set; }
            public double TotalDiscount { get; set; }
            public int BPL_IDAssignedToInvoice { get; set; }
            public string OpeningRemarks { get; set; }
            public string ClosingRemarks { get; set; }
            public string U_OP_NF { get; set; }
            public string U_ic_icms_presumido { get; set; }
            public int? SequenceCode { get; set; }
            public int? SequenceSerial { get; set; }
            public string NumAtCard { get; set; }
            public string U_ic_enviar_nfe { get; set; }
            public string DocDate { get; set; }
            public List<DocumentLine> DocumentLines { get; set; }
            public List<DocumentInstallment> DocumentInstallments { get; set; }
            public TaxExtension TaxExtension { get; set; }

            public Root()
            {
                DocumentLines = new List<DocumentLine>();
                DocumentInstallments = new List<DocumentInstallment>();
            }

        }

        public class TaxExtension
        {
            public string Incoterms { get; set; }
            public string PackDescription { get; set; }
        }

        public static bool InsertPurchaseInvoices(ref ParLogin.Login login, PurchaseDownPayments.Value doc)
        {
            Console.WriteLine("Criando a NF");
            ParamServico.Root paramServico = ParamServico.GetParamServico(ref login);
            ParamServico.Value parFilial = ParamServico.GetValue(doc.BPL_IDAssignedToInvoice.ToString(), paramServico.value);

            Root root = new Root();

            root.CardCode = doc.CardCode;
            try
            {
                root.SequenceCode = parFilial.U_SeqCode;
                
            }
            catch (Exception ex)
            {
                Console.WriteLine("Sem sequencia de NF para centro de custo");
                return false;
            }
            root.Comments = doc.CardCode + " NF - ?";
            root.JournalMemo = doc.CardCode + " NF - ?";
            root.Indicator = "N";
            root.DocumentStatus = "bost_Close";
            root.DocTotal = 0.00;
            root.DiscountPercent = 0.00;
            root.TotalDiscount = 0.00;
            root.BPL_IDAssignedToInvoice = doc.BPL_IDAssignedToInvoice;
            root.OpeningRemarks = "CREDITO DE ICMS RECEBIDO DE PRODUTOR RURAL EM TRANSFERÊNCIA ART. 75 XXXIII DO RICMS SEM MOVIMENTACAO FISICA CAMPO UNIDADE E QUANTIDADE COM VALORES SIMBOLICOS PARA VALIDACAO " +
                                  "NFe REFERETNE NF. " + doc.U_cd_nf_cafe.ToString() + " ICMS PRODUTOR ART 75 INC XXXIII";
            root.ClosingRemarks = doc.U_cd_referencia + " - " + doc.CardName;
            root.U_OP_NF = "2";
            root.U_ic_icms_presumido = "SIM";
            root.U_ic_enviar_nfe = "SIM";
            root.NumAtCard = doc.NumAtCard;
            root.DocDate = doc.U_dt_pgtopresumido;


            var tax = new TaxExtension();
            tax.Incoterms = "9";
            tax.PackDescription = "NENHUMA";

            root.TaxExtension = tax;

            DocumentInstallment docIns = new DocumentInstallment();
            docIns.DueDate = DateTime.Today.ToString("yyyy-MM-dd");
            docIns.Percentage = 100.0;
            docIns.Total = 0.0;
            docIns.PaymentOrdered = "tNO";
            docIns.U_IV_Juros = 0;
            root.DocumentInstallments.Add(docIns);

            //
            // não precisa fazer um foreach pois irá sempre ter 1 item.
            //
            DocumentLine item = new DocumentLine();
            item.LineNum = 0;
            item.ItemCode = doc.DocumentLines[0].ItemCode;
            item.Quantity = doc.DocumentLines[0].Quantity;
            item.Price = 0.00;
            try
            {
                item.CostingCode = parFilial.U_CostingCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Sem centro de custos");
                return false;
            }

            try
            {
                item.TaxCode = parFilial.U_TaxCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Sem Codigo de Imposto");
                return false;
            }
            item.WTLiable = "tNO";
            item.TaxOnly = "tNO";
            item.LineTotal = 0.00;
            item.TotalInclTax = 0.00;
            item.Usage = 68;
            item.UnitPrice = 0.00;
            item.Weight1 = doc.DocTotal;

            root.DocumentLines.Add(item);

            string vBody = JsonSerializer.Serialize(root);
            Requester requester = new Requester();
            try
            {
                var retorno = requester.ExecutarMethod(ref login, EndPoint, vBody, Method.POST);

                bool vbo_ok = ((retorno.statuscode == HttpStatusCode.Created) && (retorno.retorno != string.Empty));
                if (vbo_ok)
                {
                    root = JsonSerializer.Deserialize<Root>(retorno.retorno);
                    Console.WriteLine("Nota fiscal criada! " + root.DocEntry);
                    PathPurchaseInvoicesObs(ref login, root);
                }
                else
                {
                    Console.WriteLine(retorno.retorno);
                }
                return vbo_ok;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }


        public static bool PathPurchaseInvoicesObs(ref ParLogin.Login login, Root root)
        {
            Console.WriteLine("Alterando a NF");

            string vRota = EndPoint + $"({root.DocEntry})";

            string vComments = root.CardCode + " - NF - " + root.SequenceSerial.ToString();
            string vBody = "{\"Comments\": \"" + vComments + "\", \"JournalMemo\": \"" + vComments + "\", \"TaxExtension\": { \"NetWeight\": 0}   }";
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