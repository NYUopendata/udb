using System;
using System.Drawing;
using System.IO;
using System.Web.Mvc;
using System.Web.UI.DataVisualization.Charting;

namespace ChartsWithMVC
{
    public static class ChartHelper
    {
        public static Chart CreateStandardChart(Title title, int width, int height)
        {
            var chart = new Chart();
            chart.RenderType = RenderType.BinaryStreaming;
            chart.AntiAliasing = AntiAliasingStyles.All;
            chart.Palette = ChartColorPalette.BrightPastel;
            chart.Titles.Add(title);
            chart.Width = width;
            chart.Height = height;
            return chart;
        }

        public static Title CreateStandardTitle(string text)
        {
            return new Title(text, Docking.Top, new Font("Segoe UI", 14, FontStyle.Bold), Color.DarkRed);
        }

        public static FileContentResult GetChartResultAsImage(Chart chart)
        {
            var imageStream = new MemoryStream();
            chart.SaveImage(imageStream, ChartImageFormat.Png);
            return new FileContentResult(imageStream.ToArray(), "image/png");
        }

        public static void SetLegend(string legendPosition, Chart chart)
        {
            if (!String.IsNullOrWhiteSpace(legendPosition))
            {
                chart.Legends.Add("Legend1");

                switch (legendPosition)
                {
                    case "Bottom":
                        chart.Legends["Legend1"].Docking = Docking.Bottom;
                        break;

                    case "Left":
                        chart.Legends["Legend1"].Docking = Docking.Left;
                        break;

                    case "Right":
                        chart.Legends["Legend1"].Docking = Docking.Right;
                        break;

                    case "Top":
                        chart.Legends["Legend1"].Docking = Docking.Top;
                        break;

                    default:
                        break;
                }
            }
        }

        public static SeriesChartType GetChartType(string strChart)
        {
            SeriesChartType chartType;
            switch (strChart)
            {
                case "Bar":
                    chartType = SeriesChartType.Bar;
                    break;

                case "Column":
                    chartType = SeriesChartType.Column;
                    break;

                case "Pie":
                    chartType = SeriesChartType.Pie;
                    break;

                case "Line":
                    chartType = SeriesChartType.Line;
                    break;

                default:
                    chartType = SeriesChartType.Bar;
                    break;
            }
            return chartType;
        }

        internal class PieChartData
        {
            public string Title { get; set; }
            public string[] xValues { get; set; }
            public decimal[] yValues { get; set; }
        }
    }
}