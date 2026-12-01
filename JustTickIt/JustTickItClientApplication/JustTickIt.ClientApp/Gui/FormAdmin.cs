using JustTickIt.ClientApp.Model;
using JustTickIt.ClientApp.Service;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using JustTickIt.ClientApp.DTO;

namespace JustTickIt.ClientApp
{
    public partial class FormAdmin : Form
    {
        //Service bruges til at sende Http requests til API'en
        private readonly PerformanceService _performanceService = new PerformanceService();


        public FormAdmin()
        {
            InitializeComponent();
        }

        //Event der kører når "administrator" klikker på "Opret ny forestilling"
        private async void btnCreate_Click(object sender, EventArgs e)
        {
            //Opretter et nyt Performance objekt ud fra brugerens input i tekstfelterne
            var performance = new Performance
            {
                Title = txtTitle.Text,
                BasisPriceText = txtPrice.Text,
                Description = txtDescription.Text,
            };

            //Sender objektet videre til CreatePerformance
            await CreatePerformance(performance);
        }

        //Validerer input og sender data videre til API'en
        private async Task CreatePerformance (Performance performance)
        {
            //Tjekker om prisen kan konverteres til decimal
            if (!decimal.TryParse(performance.BasisPriceText, out decimal price))
            {
                MessageBox.Show("Ugyldig pris");
                return;
            }

            //Opretter DTO objekt som sendes til API'en
            var dto = new PerformanceDTO
            {
                Title = performance.Title,
                BasisPrice = price,
                Description = performance.Description
            };

            //Kalder service laget som sender POST request til API'en
            await _performanceService.CreatePerformance(dto);

            MessageBox.Show("Forestilling oprettet");
        }

    }
}
