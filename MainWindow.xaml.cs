using System;
using System.Windows;
using OxyPlot;
using OxyPlot.Series;
using MathNet.Numerics;

namespace TranscendentalSolver
{
    public partial class MainWindow : Window
    {
        private PlotModel _plotModel;

        public MainWindow()
        {
            InitializeComponent();
            InitializePlot();
        }

        private void InitializePlot()
        {
            _plotModel = new PlotModel { Title = "Transcendental Equation" };
            PlotView.Model = _plotModel;
        }

        private void SolveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string equation = EquationInput.Text;

                // Define the function using MathNet.Numerics
                Func<double, double> func = x => EvaluateEquation(equation, x);

                // Find the root using the Bisection method
                double root = FindRoot(func, -10, 10, 1e-6, 100);

                // Display the result
                RootsOutput.Text = $"Root: {root:F4}";

                // Update the plot with the function graph
                PlotFunction(func, -10, 10);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private double EvaluateEquation(string equation, double x)
        {
            // Replace "x" with the value and evaluate the equation using MathNet.Numerics
            var expr = equation.Replace("x", x.ToString());
            return MathNet.Symbolics.Infix.ParseOrThrow(expr).Evaluate().RealValue;
        }

        private double FindRoot(Func<double, double> func, double lower, double upper, double tolerance, int maxIterations)
        {
            for (int i = 0; i < maxIterations; i++)
            {
                double mid = (lower + upper) / 2.0;
                double fMid = func(mid);

                if (Math.Abs(fMid) < tolerance)
                    return mid;

                if (func(lower) * fMid < 0)
                    upper = mid;
                else
                    lower = mid;
            }

            throw new Exception("Root not found within the given interval.");
        }

        private void PlotFunction(Func<double, double> func, double minX, double maxX)
        {
            _plotModel.Series.Clear();

            var lineSeries = new LineSeries { Title = "f(x)" };
            for (double x = minX; x <= maxX; x += 0.1)
            {
                lineSeries.Points.Add(new DataPoint(x, func(x)));
            }

            _plotModel.Series.Add(lineSeries);
            _plotModel.InvalidatePlot(true);
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            EquationInput.Text = string.Empty;
            RootsOutput.Text = string.Empty;
            _plotModel.Series.Clear();
            _plotModel.InvalidatePlot(true);
        }
    }
}
