using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
namespace PrototypePotech.Servicos
{
    public class RelatorioPDFservico
    {
        public void GerarRelatorio(DataTable dados, string caminho, string titulo)
        {
            if (dados == null || dados.Rows.Count == 0)
                throw new Exception("Não existem dados");
            Document.Create(Document =>
            {
                Document.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(20);

                    page.Header()
                    .Text("POTECH- SISTEMA DE GESTÃO")
                    .FontSize(16)
                    .Bold();

                    page.Content().Column(coluna =>
                    {
                        coluna.Item()
                           .PaddingVertical(14)
                           .Text(titulo)
                           .FontSize(12)
                           .Bold();

                        coluna.Item().Table(tabela =>
                        {
                            tabela.ColumnsDefinition(colunas =>
                            {
                                foreach (DataColumn item in dados.Columns)
                                    colunas.RelativeColumn();
                            });
                            tabela.Header(cabecalho =>
                            {
                                foreach (DataColumn item in dados.Columns)
                                {
                                    cabecalho.Cell()
                                        .Background("#245653")
                                        .Padding(4)
                                        .Text(item.ColumnName)
                                        .FontColor("#FFFFFF")
                                        .Bold();
                                }
                            });

                            foreach (DataRow linha in dados.Rows)
                            {
                                foreach (DataColumn item in dados.Columns)
                                {
                                    string valor =
                                        linha[item] == DBNull.Value ? "" : linha[item].ToString();
                                    tabela.Cell()
                                        .BorderBottom(1)
                                        .Padding(4)
                                        .Text(valor)
                                        .FontSize(8);
                                }
                            }
                        });
                    });
                    page.Footer()
                    .AlignCenter()
                    .Text("POTECH - Relatório gerado pelo sistema");
                });
            })
                .GeneratePdf(caminho);
        }
    }
}
