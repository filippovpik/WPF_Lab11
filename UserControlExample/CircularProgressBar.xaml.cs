using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace UserControlExample
{
    /// <summary>
    /// Логика взаимодействия для CircularProgressBar.xaml
    /// </summary> 
    public partial class CircularProgressBar : UserControl
    {
        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register(
                nameof(Value),
                typeof(double),
                typeof(CircularProgressBar),
                new PropertyMetadata(0.0, OnValueChanged));

        public static readonly DependencyProperty MaximumProperty =
            DependencyProperty.Register(
                nameof(Maximum),
                typeof(double),
                typeof(CircularProgressBar),
                new PropertyMetadata(100.0, OnValueChanged));

        public static readonly DependencyProperty ArcEndPointProperty =
            DependencyProperty.Register(
                nameof(ArcEndPoint),
                typeof(Point),
                typeof(CircularProgressBar));
        //new PropertyMetadata(null, OnValueChanged));

        public static readonly DependencyProperty ArcXProperty =
            DependencyProperty.Register(
                nameof(ArcX),
                typeof(double),
                typeof(CircularProgressBar),
                new PropertyMetadata(100.0, OnValueChanged));

        public static readonly DependencyProperty ArcYProperty =
            DependencyProperty.Register(
                nameof(ArcY),
                typeof(double),
                typeof(CircularProgressBar),
                new PropertyMetadata(50.0, OnValueChanged));

        public static readonly DependencyProperty LargeArcFlagProperty =
            DependencyProperty.Register(
                nameof(LargeArcFlag),
                typeof(bool),
                typeof(CircularProgressBar),
                new PropertyMetadata(true, OnValueChanged));

        // Read-only Dependency Properties
        private static readonly DependencyPropertyKey ProgressAnglePropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(ProgressAngle),
                typeof(double),
                typeof(CircularProgressBar),
                new PropertyMetadata(0.0));

        public static readonly DependencyProperty ProgressAngleProperty = ProgressAnglePropertyKey.DependencyProperty;

        private static readonly DependencyPropertyKey PercentageTextPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(PercentageText),
                typeof(string),
                typeof(CircularProgressBar),
                new PropertyMetadata("0%"));

        public static readonly DependencyProperty PercentageTextProperty = PercentageTextPropertyKey.DependencyProperty;

        public double Value
        {
            get => (double)GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }

        public double Maximum
        {
            get => (double)GetValue(MaximumProperty);
            set => SetValue(MaximumProperty, value);
        }

        public double ArcX
        {
            get => (double)GetValue(ArcXProperty);
            set => SetValue(ArcXProperty, value);
        }

        public double ArcY
        {
            get => (double)GetValue(ArcYProperty);
            set => SetValue(ArcYProperty, value);
        }
        public bool LargeArcFlag
        {
            get => (bool)GetValue(LargeArcFlagProperty);
            set => SetValue(LargeArcFlagProperty, value);
        }

        public Point ArcEndPoint
        {
            get => (Point)GetValue(ArcEndPointProperty);
            set => SetValue(ArcEndPointProperty, value);
        }

        public double ProgressAngle
        {
            get => (double)GetValue(ProgressAngleProperty);
            private set => SetValue(ProgressAnglePropertyKey, value);
        }

        public string PercentageText
        {
            get => (string)GetValue(PercentageTextProperty);
            private set => SetValue(PercentageTextPropertyKey, value);
        }

        public CircularProgressBar()
        {
            InitializeComponent();
            UpdateProgress();
        }

        private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var progressBar = (CircularProgressBar)d;
            progressBar.UpdateProgress();
        }

        private void UpdateProgress()
        {
            // Ограничиваем значения
            if (Value < 0) Value = 0;
            if (Value > Maximum) Value = Maximum;
            if (Maximum <= 0) Maximum = 100;

            // Вычисляем прогресс
            double percentage = Maximum == 0 ? 0 : (Value / Maximum);
            ProgressAngle = 360 * percentage;
            PercentageText = $"{(percentage * 100):F0}%";

            //Присваиваем ArcX из слайдера
            ArcX = 50 * Math.Cos(Math.PI * (-Value / 100 * 360 + 270) / 180) + 50;

            //Вычисляем ArcY по формуле
            ArcY = 50 - 50 * Math.Sin(Math.PI * (-Value / 100 * 360 + 270) / 180);

            //Присваиваем точку дуги
            ArcEndPoint = new Point(ArcX, ArcY);

            //Вычисляем и присваиваем значение LargeArcFlag
            if (Value <= 50) LargeArcFlag = false;
            else
                LargeArcFlag = true;
        }
    }
}