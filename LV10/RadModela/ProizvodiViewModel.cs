using CommunityToolkit.Mvvm.ComponentModel;
using LV10.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LV10.RadModela
{
    public partial class ProizvodiViewModel : ObservableObject
    {
        public ObservableCollection<Proizvodi> Proizvod { get; set; } = new();

        public ProizvodiViewModel()
        {
            Proizvod.Add(new Proizvodi
            {
                Naziv = "Jabuke",
                Kolicina = 105,
                JeKupljeno = true,
                DatumSkladistenja = new DateTime(2025, 9, 1)
            });

            Proizvod.Add(new Proizvodi
            {
                Naziv = "Kruške",
                Kolicina = 155,
                JeKupljeno = false,
                DatumSkladistenja = new DateTime(2025, 9, 5)
            });

            Proizvod.Add(new Proizvodi
            {
                Naziv = "Mandarina",
                Kolicina = 405,
                JeKupljeno = false,
                DatumSkladistenja = new DateTime(2025, 10, 10)
            });
        }
    }
}
