//RestSharp.106.11.7
using System;
using System.Linq;
using SincroForneAdiant.Entidade;

namespace SincroForneAdiant
{
    class Program
    {

        static void Main(string[] args)
        {
            if (System.Diagnostics.Process.GetProcessesByName(System.IO.Path.GetFileNameWithoutExtension(System.Reflection.Assembly.GetEntryAssembly().Location)).Count() > 1)
            {
                // Existe, entao não executa e sai do app
                Console.WriteLine("Somente um aplicativo pode estar sendo executado no momento.");
                Environment.Exit(0);
            }
            Console.WriteLine("Inicio do programa");

            //
            // irá criar um campo na tabela
            //
            /* try
             {
                 ComandosDDL.AlterarEstrutura();
             }
             catch 
             { }
            */
            ParLogin.Login login = new ParLogin.Login();
            Conexao.ExecutarLogin(ref login);

            //
            // obtendo os adiantamentos pendentes. 
            //
            PurchaseDownPayments.Root root = PurchaseDownPayments.GetPurchaseDownPaymentsPendente(ref login);

            if (root != null)
            {
                foreach (PurchaseDownPayments.Value doc in root.value)
                {
                    Console.WriteLine($"doc.DocEntry: {doc.DocEntry} ");
                    // 
                    // gerando a NF
                    //
                    if (PurchaseInvoices.InsertPurchaseInvoices(ref login, doc))
                    {
                        //
                        // alterando o flag do adiantamento e atualizando o campo.
                        //
                        if (PurchaseDownPayments.PutPurchaseDownPayments(ref login, doc))
                        {
                            Console.WriteLine("Documento alterado!");
                        }
                    }
                }
            }

            Conexao.ExecutarLogout(ref login);

            Console.Write("Fim do programa");
        }
    }
}
