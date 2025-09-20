using System;
using Microsoft.Maui.Controls;

namespace DailyWellnessScoreApp
{
    public partial class MainPage : ContentPage
    {
        enum Gender { Unset, Male, Female }
        private Gender _selectedGender = Gender.Unset;

        public MainPage()
        {
            InitializeComponent();
            UpdateGenderVisuals();
            UpdateLiveValues();
        }

        // Gender selection
        private void OnMaleTapped(object sender, EventArgs e)
        {
            _selectedGender = Gender.Male;
            UpdateGenderVisuals();
        }

        private void OnFemaleTapped(object sender, EventArgs e)
        {
            _selectedGender = Gender.Female;
            UpdateGenderVisuals();
        }

        private void UpdateGenderVisuals()
        {
            if (_selectedGender == Gender.Male)
            {
                MaleBorder.Stroke = Colors.DodgerBlue;
                MaleBorder.Scale = 1.05;
                FemaleBorder.Stroke = Colors.Transparent;
                FemaleBorder.Scale = 1.0;
            }
            else if (_selectedGender == Gender.Female)
            {
                FemaleBorder.Stroke = Colors.HotPink;
                FemaleBorder.Scale = 1.05;
                MaleBorder.Stroke = Colors.Transparent;
                MaleBorder.Scale = 1.0;
            }
            else
            {
                MaleBorder.Stroke = Colors.Transparent;
                FemaleBorder.Stroke = Colors.Transparent;
                MaleBorder.Scale = FemaleBorder.Scale = 1.0;
            }
        }

        // Slider value labels
        private void OnInputsChanged(object sender, ValueChangedEventArgs e)
        {
            UpdateLiveValues();
        }

        private void UpdateLiveValues()
        {
            SleepValue.Text = $"{Math.Round(SleepSlider.Value, 1):0.0} h";
            StressValue.Text = $"{Math.Round(StressSlider.Value, 1):0}";
            ActivityValue.Text = $"{Math.Round(ActivitySlider.Value, 0):0} min";
        }

        // Calculate button click
        private async void OnCalculateClicked(object sender, EventArgs e)
        {
            double sleep = Math.Round(SleepSlider.Value, 1);
            double stress = Math.Round(StressSlider.Value, 1);
            double activity = Math.Round(ActivitySlider.Value, 0);

            double rawScore = (sleep * 8) - (stress * 5) + (activity * 0.5);
            double clampedScore = Math.Min(100, Math.Max(0, rawScore));
            int finalScore = (int)Math.Round(clampedScore, MidpointRounding.AwayFromZero);

            string status = GetStatusForScore(finalScore);
            string recommendation = GetRecommendation(status, _selectedGender);

            await DisplayAlert(
                "Your Daily Wellness Score",
                $"Score: {finalScore}\nStatus: {status}\n\nRecommendation:\n{recommendation}",
                "OK"
            );
        }

        private string GetStatusForScore(int score)
        {
            if (score >= 80) return "Excellent";
            if (score >= 60) return "Good";
            if (score >= 40) return "Fair";
            return "Poor";
        }

        private string GetRecommendation(string status, Gender gender)
        {
            bool isMale = gender == Gender.Male;

            return status switch
            {
                "Excellent" => isMale
                    ? "Maintain routine; include resistance training 2–3× per week; ensure protein intake across meals."
                    : "Keep strong habits; add yoga/pilates for recovery; prioritize calcium + vitamin D intake.",
                "Good" => isMale
                    ? "Improve recovery with an earlier bedtime; add 15 min of light cardio or stretching; keep hydration steady."
                    : "Boost energy with a balanced breakfast; add 15 min of walking; focus on iron-rich foods if feeling low.",
                "Fair" => isMale
                    ? "Aim for +1 hour of sleep; reduce caffeine after noon; schedule light mobility or an easy walk."
                    : "Increase sleep consistency; reduce evening screen time; include calming routines like meditation or journaling.",
                "Poor" => isMale
                    ? "Rest today; avoid strenuous workouts; focus on hydration and 20–30 min of gentle walking."
                    : "Prioritize rest and self-care; consider a short nap if possible; gentle yoga/stretching only.",
            };
        }
    }
}
