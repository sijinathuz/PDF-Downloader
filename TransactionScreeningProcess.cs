using Dapper;
using iText.Html2pdf;
using iText.Html2pdf.Resolver.Font;
using iText.IO.Font;
using iText.Kernel.Pdf;
using iText.Layout.Font;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using TraX.Transaction.Service.Models;

namespace TraX.Transaction.Service
{
    public class TransactionScreeningProcess : ITransactionScreening
    {

        private readonly string SQLConnect;
        private readonly IWebHostEnvironment _env;



        public TransactionScreeningProcess(
            IConfiguration configuration,
            IWebHostEnvironment env)
        {
            _env = env;

            SQLConnect =
                configuration.GetConnectionString("DefaultConnection");
        }


        public string Export(long customerId)
        {

            RiskViewModel customer =
                GetCustomerProfilePrintDetails(customerId);

            StringBuilder html =
                new StringBuilder();


            html.Append("<html>");
            html.Append("<head>");

            html.Append("<style>");

            html.Append(
            "table{width:100%;border-collapse:collapse;}");

            html.Append(
            "th,td{border:1px solid black;padding:8px;}");

            html.Append(
            "th{background:#003366;color:white;}");

            html.Append("</style>");

            html.Append("</head>");

            html.Append("<body>");



            html.Append("<h2>Risk Report</h2>");



            html.Append("<table>");

            html.Append("<tr>");

            html.Append("<th>Customer Card</th>");
            html.Append("<th>Customer Name</th>");
            html.Append("<th>Order Number</th>");
            html.Append("<th>Order Name</th>");
            html.Append("<th>Date</th>");

            html.Append("</tr>");



            html.Append("<tr>");

            html.Append(
                $"<td>{customer.CustomerCard}</td>");

            html.Append(
                $"<td>{customer.CustomerName}</td>");

            html.Append(
                $"<td>{customer.OrderNumber}</td>");

            html.Append(
                $"<td>{customer.OrderName}</td>");

            html.Append(
                $"<td>{customer.Date}</td>");

            html.Append("</tr>");


            html.Append("</table>");

            html.Append("</body>");

            html.Append("</html>");



            return ExportHtmlWithoutHeaderFooterData(
                html.ToString(),
                1);
        }

        private RiskViewModel GetCustomerProfilePrintDetails(long id)
        {

            using SqlConnection connection =
                new SqlConnection(SQLConnect);


            connection.Open();



            DynamicParameters parameters =
                new DynamicParameters();


            parameters.Add(
                "@Id",
                id,
                DbType.Int64);



            using var multi =
                connection.QueryMultiple(
                    "[Master].[GetCustomerProfilePrint]",
                    parameters,
                    commandType:
                    CommandType.StoredProcedure);



            RiskViewModel model =
                new RiskViewModel();



            var result =
                multi.Read<RiskViewModel>()
                .FirstOrDefault();



            if (result != null)
            {
                model = result;
            }



            return model;
        }

        public string ExportHtmlWithoutHeaderFooterData(
            string html,
            int operationTypeID)
        {


            string[] fonts =
            {
                Path.Combine(
                    _env.ContentRootPath,
                    "Data/fonts/arialuni.ttf"),

                Path.Combine(
                    _env.ContentRootPath,
                    "Data/fonts/NotoSans-Regular.ttf"),

                Path.Combine(
                    _env.ContentRootPath,
                    "Data/fonts/FreeSans.ttf")
            };



            ConverterProperties properties =
                new ConverterProperties();



            FontProvider fontProvider =
                new DefaultFontProvider(
                    false,
                    false,
                    false);



            foreach (string font in fonts)
            {

                if (File.Exists(font))
                {

                    FontProgram fontProgram =
                        FontProgramFactory.CreateFont(font);


                    fontProvider.AddFont(fontProgram);
                }

            }



            properties.SetFontProvider(fontProvider);



            string folder =
                Path.Combine(
                    _env.ContentRootPath,
                    "PDFExport");



            Directory.CreateDirectory(folder);



            string file =
                Path.Combine(
                    folder,
                    Guid.NewGuid()
                    + ".pdf");



            using PdfWriter writer =
                new PdfWriter(file);



            using PdfDocument pdf =
                new PdfDocument(writer);



            HtmlConverter.ConvertToPdf(
                html,
                pdf,
                properties);



            return file;
        }

    }
}