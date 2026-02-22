using System;

namespace BMICalculator
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCalculateClicked(object sender, EventArgs e)
        {
            if (double.TryParse(WeightEntry.Text, out double weight) &&
                double.TryParse(HeightEntry.Text, out double height) &&
                height > 0)
            {
                double bmi = weight / (height * height);
                ResultLabel.Text = $"Your BMI: {bmi:F2}";

                CategoryLabel.Text = GetBMICategory(bmi);
            }
            else
            {
                ResultLabel.Text = "Please enter valid values.";
                CategoryLabel.Text = "";
            }
        }

        private string GetBMICategory(double bmi)
        {
            if (bmi < 18.5)
                return "Category: Underweight";
            else if (bmi < 25)
                return "Category: Normal weight";
            else if (bmi < 30)
                return "Category: Overweight";
            else
                return "Category: Obese";
        }
    }
}