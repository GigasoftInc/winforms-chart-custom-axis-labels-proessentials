using System;
using System.Drawing;
using System.Windows.Forms;
using Gigasoft.ProEssentials;
using Gigasoft.ProEssentials.Enums;

namespace CustomYAxisLabeling
{
    /// <summary>
    /// ProEssentials WinForms — Custom Y-Axis Labeling: Annotations vs Events  (.NET 8)
    ///
    /// Code-built WinForms port. Two approaches to custom Y-axis labels in one
    /// chart split into stacked multi-axis sections:
    ///   TOP — line annotation grid lines (design-time labels).
    ///   BOTTOM — PeCustomGridNumber event (runtime/zoom-safe labels).
    ///
    /// The ProEssentials chart configuration and the PeCustomGridNumber handler
    /// are IDENTICAL to the WPF version; only the two Media.Color fields became
    /// Drawing.Color and the host shell changed.
    /// </summary>
    public class MainForm : Form
    {
        private Pesgo Pesgo1;

        static readonly Color ColorTop    = Color.FromArgb(255,   0, 200, 255); // cyan
        static readonly Color ColorBottom = Color.FromArgb(255, 255, 160,   0); // orange

        public MainForm()
        {
            Pesgo1 = new Pesgo();
            Pesgo1.Dock = DockStyle.Fill;
            Pesgo1.PeCustomGridNumber += Pesgo1_PeCustomGridNumber; // was wired in XAML
            Controls.Add(Pesgo1);

            Text = "ProEssentials — Custom Y-Axis Labeling: Annotations vs Events";
            ClientSize = new Size(1000, 800);
            MinimumSize = new Size(700, 500);
            StartPosition = FormStartPosition.CenterScreen;

            this.Load += MainForm_Load;
            this.FormClosing += MainForm_FormClosing;
        }

        // -----------------------------------------------------------------------
        // MainForm_Load — chart initialization (WinForms Form.Load)
        // BELOW: IDENTICAL to WPF.
        // -----------------------------------------------------------------------
        private void MainForm_Load(object sender, EventArgs e)
        {
            // Step 1 — Data: 2 subsets × 200 points
            Pesgo1.PeData.Subsets = 2;
            Pesgo1.PeData.Points  = 200;

            for (int p = 0; p < 200; p++)
            {
                float x = p + 1.0f;

                Pesgo1.PeData.X[0, p] = x;
                Pesgo1.PeData.Y[0, p] = 750f
                    + (float)(Math.Sin(p * 0.05) * 480f)
                    + (float)(Math.Sin(p * 0.13) * 180f);

                Pesgo1.PeData.X[1, p] = x;
                Pesgo1.PeData.Y[1, p] = (float)(Math.Sin(p * 0.04 + 1.0) * 300f)
                    + (float)(Math.Sin(p * 0.11 + 0.5) * 100f);
            }

            // Step 2 — Multi-axis layout
            Pesgo1.PeGrid.MultiAxesSubsets[0] = 1;
            Pesgo1.PeGrid.MultiAxesSubsets[1] = 1;

            Pesgo1.PeGrid.MultiAxesProportions[0] = 0.5f;
            Pesgo1.PeGrid.MultiAxesProportions[1] = 0.5f;

            Pesgo1.PeGrid.Option.MultiAxisStyle      = MultiAxisStyle.SeparateAxes;
            Pesgo1.PeGrid.Option.MultiAxesSeparators = MultiAxesSeparators.Medium;
            Pesgo1.PeUserInterface.Allow.MultiAxesSizing = true;

            // Step 3 — Top axis (WorkingAxis = 0): annotation-based labels
            Pesgo1.PeGrid.WorkingAxis = 0;
            Pesgo1.PeGrid.Option.ShowYAxis = ShowAxis.Empty;

            Pesgo1.PeGrid.Configure.ManualScaleControlY = ManualScaleControl.MinMax;
            Pesgo1.PeGrid.Configure.ManualMinY          = 0.0;
            Pesgo1.PeGrid.Configure.ManualMaxY          = 1500.0;

            Pesgo1.PeColor.YAxis           = ColorTop;
            Pesgo1.PeColor.SubsetColors[0] = ColorTop;

            Pesgo1.PeString.YAxisLabel = "Annotation Method";

            // Step 4 — Bottom axis (WorkingAxis = 1): event-based labels
            Pesgo1.PeGrid.WorkingAxis = 1;
            Pesgo1.PeGrid.Option.CustomGridNumbersY = true;

            Pesgo1.PeColor.YAxis           = ColorBottom;
            Pesgo1.PeColor.SubsetColors[1] = ColorBottom;

            Pesgo1.PeString.YAxisLabel = "Event Method";

            Pesgo1.PeGrid.WorkingAxis = 0;

            // Step 5 — Line annotations (top axis only)
            Pesgo1.PeAnnotation.Line.YAxisAxis[0] = 0;
            Pesgo1.PeAnnotation.Line.YAxis[0]     = 200;
            Pesgo1.PeAnnotation.Line.YAxisType[0] = LineAnnotationType.GridLine;
            Pesgo1.PeAnnotation.Line.YAxisText[0] = "|LLow Value";

            Pesgo1.PeAnnotation.Line.YAxisAxis[1] = 0;
            Pesgo1.PeAnnotation.Line.YAxis[1]     = 500;
            Pesgo1.PeAnnotation.Line.YAxisType[1] = LineAnnotationType.GridLine;
            Pesgo1.PeAnnotation.Line.YAxisText[1] = "|LMedium Value";

            Pesgo1.PeAnnotation.Line.YAxisAxis[2] = 0;
            Pesgo1.PeAnnotation.Line.YAxis[2]     = 800;
            Pesgo1.PeAnnotation.Line.YAxisType[2] = LineAnnotationType.GridLine;
            Pesgo1.PeAnnotation.Line.YAxisText[2] = "|LHigh Value";

            Pesgo1.PeAnnotation.Line.YAxisAxis[3] = 0;
            Pesgo1.PeAnnotation.Line.YAxis[3]     = 350;
            Pesgo1.PeAnnotation.Line.YAxisType[3] = LineAnnotationType.GridTick;
            Pesgo1.PeAnnotation.Line.YAxisText[3] = "";

            Pesgo1.PeAnnotation.Line.YAxisAxis[4] = 0;
            Pesgo1.PeAnnotation.Line.YAxis[4]     = 650;
            Pesgo1.PeAnnotation.Line.YAxisType[4] = LineAnnotationType.GridTick;
            Pesgo1.PeAnnotation.Line.YAxisText[4] = "";

            Pesgo1.PeAnnotation.Line.LeftMargin = "Medium Value ";
            Pesgo1.PeAnnotation.Show = true;
            Pesgo1.PeFont.LineAnnotationTextSize = 100;

            // Step 6 — Plotting method and style
            Pesgo1.PePlot.Method   = SGraphPlottingMethod.PointsPlusSpline;
            Pesgo1.PeUserInterface.Allow.Zooming   = AllowZooming.HorzAndVert;
            Pesgo1.PeUserInterface.Allow.ZoomStyle  = ZoomStyle.Ro2Not;

            Pesgo1.PePlot.Option.MinimumPointSize = MinimumPointSize.Small;
            Pesgo1.PePlot.Option.MaximumPointSize = MinimumPointSize.Large;

            Pesgo1.PeColor.BitmapGradientMode = true;
            Pesgo1.PeColor.QuickStyle         = QuickStyle.DarkInset;
            Pesgo1.PeConfigure.BorderTypes    = TABorder.DropShadow;

            Pesgo1.PeGrid.InFront     = true;
            Pesgo1.PeGrid.LineControl = GridLineControl.Both;
            Pesgo1.PeGrid.Style       = GridStyle.Dot;

            // Step 7 — Titles
            Pesgo1.PeString.MainTitle = "Custom Y-Axis Labeling";
            Pesgo1.PeString.SubTitle  = "Top: Line Annotation Grid Lines   \u00b7   Bottom: PeCustomGridNumber Event";

            Pesgo1.PeFont.FontSize       = Gigasoft.ProEssentials.Enums.FontSize.Large;
            Pesgo1.PeFont.Fixed          = true;
            Pesgo1.PeFont.MainTitle.Bold = true;

            // Step 8 — Rendering quality
            Pesgo1.PeConfigure.AntiAliasGraphics = true;
            Pesgo1.PeConfigure.RenderEngine      = RenderEngine.Direct2D;
            Pesgo1.PeConfigure.ImageAdjustLeft   = 25;

            // Step 9 — ReinitializeResetImage
            Pesgo1.PeFunction.ReinitializeResetImage();
            Pesgo1.Invalidate();
        }

        // -----------------------------------------------------------------------
        // Pesgo1_PeCustomGridNumber — event-based Y-axis label formatting.
        // IDENTICAL to WPF (chart event; args type and members unchanged).
        // -----------------------------------------------------------------------
        private void Pesgo1_PeCustomGridNumber(object sender, Gigasoft.ProEssentials.EventArg.CustomGridNumberEventArgs e)
        {
            if (e.AxisIndex != 1 || e.AxisType != 0)
                return;

            int level = (int)Math.Round(Math.Abs(e.NumberValue));
            e.NumberString = e.NumberValue >= 0
                ? $"+ {level}"
                : $"\u2212 {level}";   // Unicode minus
        }

        // WPF Window.Closing -> WinForms FormClosing
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
        }
    }
}
