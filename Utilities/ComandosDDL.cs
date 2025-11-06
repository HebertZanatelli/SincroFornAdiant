using SAPbobsCOM;
using SAPbouiCOM;
using System;

namespace SincroForneAdiant.Utilities
{
    class ComandosDDL
    {
        public static Application oApplication;
        public static SAPbobsCOM.Company oCompany;

        public static void AlterarEstrutura()
        {
            Console.WriteLine("Iniciando a alteração da estrutura!");
            Iniciarlizar();
            CreateField("ODPO", "tp_nfgerada", "Tp. NF Gerada", BoFieldTypes.db_Alpha, 1, new string[,] { { "0", "Não Gerar" }, { "1", "Pendente" }, { "2", "Gerada" } });
            CreateField("ODPO", "dt_pgtopresumido", "Dt. Pgto Presumido", BoFieldTypes.db_Date, 8);
            Finalizar();
            Console.WriteLine("Finaliznado a alteração da estrutura!");
        }

        public static void Iniciarlizar()
        {
            //*******************************************************************
            // Use an SboGuiApi object to establish connection
            // with the SAP Business One application and return an
            // initialized appliction object
            //*******************************************************************
            SboGuiApi SboGuiApi;
            string sConnectionString;

            SboGuiApi = new SAPbouiCOM.SboGuiApi();

            // by following the steps specified above, the following
            // statment should be suficient for either development or run mode
            sConnectionString = "0030002C0030002C00530041005000420044005F00440061007400650076002C0050004C006F006D0056004900490056"; // Environment.GetCommandLineArgs().GetValue(1).ToString();

            // connect to a running SBO Application
            SboGuiApi.Connect(sConnectionString);

            // get an initialized application object
            oApplication = SboGuiApi.GetApplication();
            oCompany = (SAPbobsCOM.Company)oApplication.Company.GetDICompany();

        }

        public static void Finalizar()
        {
            oCompany.Disconnect();
        }


        public static void CreateTable(string table, string name, BoUTBTableType type)
        {
            SAPbobsCOM.UserTablesMD outb;
            outb = (UserTablesMD)oCompany.GetBusinessObject(BoObjectTypes.oUserTables);
            outb.TableName = table;
            outb.TableName = table;
            outb.TableDescription = name;
            outb.TableType = type;
            outb.Add();
            System.Runtime.InteropServices.Marshal.ReleaseComObject(outb);
        }

        public static void CreateField(string table, string name, string desc, BoFieldTypes Type, int editsize)
        {
            SAPbobsCOM.UserFieldsMD oufd;
            oufd = (UserFieldsMD)oCompany.GetBusinessObject(BoObjectTypes.oUserFields);

            oufd.TableName = table;
            oufd.Name = name;
            oufd.Description = desc;
            oufd.Type = Type;
            if (Type == BoFieldTypes.db_Alpha)
                oufd.EditSize = editsize;

            if (Type == BoFieldTypes.db_Float)
                oufd.SubType = BoFldSubTypes.st_Quantity;
            oufd.Add();
            System.Runtime.InteropServices.Marshal.ReleaseComObject(oufd);
        }

        public static void CreateField(string table, string name, string desc, BoFieldTypes Type, int editsize, string[,] validvalues)
        {

            SAPbobsCOM.UserFieldsMD oufd;
            oufd = (UserFieldsMD)oCompany.GetBusinessObject(BoObjectTypes.oUserFields);

            oufd.TableName = table;
            oufd.Name = name;
            oufd.Description = desc;
            oufd.Type = Type;
            if (Type == BoFieldTypes.db_Alpha)
                oufd.Size = editsize;
            if (Type == BoFieldTypes.db_Float)
                oufd.SubType = BoFldSubTypes.st_Quantity;

            for (int i = 0; i < validvalues.GetLength(0); i++)
            {
                oufd.ValidValues.Value = validvalues[i, 0];
                oufd.ValidValues.Description = validvalues[i, 1];
                oufd.ValidValues.Add();
            }

            oufd.DefaultValue = validvalues[0, 0];
            oufd.Add();

            string erro = oCompany.GetLastErrorDescription();
            System.Runtime.InteropServices.Marshal.ReleaseComObject(oufd);
        }
    }
}
