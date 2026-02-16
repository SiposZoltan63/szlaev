using System;
using System.IO;
using System.Windows.Forms;

namespace SZLAEV
{
    public partial class Form1 : Form
    {
        private int[] tavolsagok = { 0, 1, 3, 4, 8, 11, 12, 14 };

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string[] allomasok = {
                "Miskolc-Dorottya utca",
                "Diósgyőr",
                "Majláth",
                "Papírgyár-Szeletapark",
                "Lillafüred",
                "Fazola-kohó",
                "Pisztrángtelep",
                "Garadna"
            };

            indulas.Items.AddRange(allomasok);
            erkezes.Items.AddRange(allomasok);

            numFelnott.Value = 1;
            numGyerek.Value = 0;

            MessageBox.Show("Téli menetrend: 2026.04.02-ig csak szombaton és vasárnap!", "LÁEV Információ");
        }

        private void btnVasarol_Click(object sender, EventArgs e)
        {
            if (indulas.SelectedIndex != -1 && erkezes.SelectedIndex != -1)
            {
                int km = Math.Abs(tavolsagok[indulas.SelectedIndex] - tavolsagok[erkezes.SelectedIndex]);

                int menetido = km * 5;

                double felnottVegosszeg = km * 178 * (int)numFelnott.Value;
                double gyerekVegosszeg = km * 142 * (int)numGyerek.Value;
                double osszesen = felnottVegosszeg + gyerekVegosszeg;

                try
                {
                    using (StreamWriter sw = new StreamWriter("LAEV.txt", true))
                    {
                        sw.WriteLine("==========================================");
                        sw.WriteLine($"Dátum: {DateTime.Now}");
                        sw.WriteLine($"Útvonal: {indulas.SelectedItem} -> {erkezes.SelectedItem}");
                        sw.WriteLine($"Távolság: {km} km | Becsült menetidő: {menetido} perc");
                        sw.WriteLine($"Jegyek: {numFelnott.Value} felnőtt, {numGyerek.Value} gyerek");
                        sw.WriteLine($"Fizetendő összesen: {osszesen} Ft");
                        sw.WriteLine("==========================================");
                    }

                    MessageBox.Show($"Sikeres vásárlás!\n\n" +
                                    $"Távolság: {km} km\n" +
                                    $"Várható menetidő: {menetido} perc\n" +
                                    $"Fizetendő: {osszesen} Ft\n\n" +
                                    $"Az adatok mentve a LAEV.txt fájlba.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hiba a fájlba írás során: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Kérlek, válassz ki indulási és érkezési állomást!");
            }
        }
    }
}