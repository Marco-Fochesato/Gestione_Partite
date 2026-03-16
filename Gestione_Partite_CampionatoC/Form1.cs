namespace Gestione_Partite_CampionatoC
{
    public partial class Form1 : Form
    {

        struct Partita
        {
            public string SquadraCasa;
            public string SquadraOspiti;
            public int GolCasa;
            public int GolOspite;
            public Partita(string squadraCasa, string squadraOspiti, int golCasa, int golOspite)
            {
                SquadraCasa = squadraCasa;
                SquadraOspiti = squadraOspiti;
                GolCasa = golCasa;
                GolOspite = golOspite;
            }
            public string Stampa()
            {
                return $"{SquadraCasa}  |  {GolCasa}|{GolOspite}  |  {SquadraOspiti}";
            }
        }

        private List<Partita> listPartite = new List<Partita>();

        public Form1()
        {
            InitializeComponent();
            Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            //Caricamento dati dal file
            if (!File.Exists("File Partite.txt"))
                return;

            using (StreamReader reader = new StreamReader("File Partite.txt"))
            {
                string linea;

                while ((linea = reader.ReadLine()) != null)
                {
                    string[] parti = linea.Split('|');

                    string squadraCasa = parti[0].Trim();
                    int golCasa = int.Parse(parti[1]);
                    int golOspite = int.Parse(parti[2]);
                    string squadraOspiti = parti[3].Trim();

                    Partita p = new Partita(squadraCasa, squadraOspiti, golCasa, golOspite);

                    listPartite.Add(p);
                    lstPartite.Items.Add(p.Stampa());
                }
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string squadraCasa = txtSquadraCasa.Text.Trim();
            string squadraOspiti = txtSquadraOspiti.Text.Trim();
            int golCasa = (int)numGoalCasa.Value;
            int golOspite = (int)numGoalOspiti.Value;

            // controllo campi vuoti
            if (squadraCasa == "" || squadraOspiti == "")
            {
                MessageBox.Show("Inserire le squadre.");
                return;
            }

            // controllo squadre uguali
            if (squadraCasa.ToLower() == squadraOspiti.ToLower())
            {
                MessageBox.Show("La squadra di casa e ospite non possono essere uguali.");
                return;
            }

            // se tutto è corretto crea la partita
            Partita nuovo = new Partita(squadraCasa, squadraOspiti, golCasa, golOspite);

            listPartite.Add(nuovo);
            lstPartite.Items.Add(nuovo.Stampa());

        }

        private void btnStatistiche_Click(object sender, EventArgs e)
        {
            int totaleGol = 0;

            string squadraMax = "";
            int golMaxSquadra = 0;

            string partitaMax = "";
            int golMaxPartita = 0;

            for (int i = 0; i < listPartite.Count; i++)
            {
                Partita p = listPartite[i];

                // totale gol campionato
                totaleGol += p.GolCasa + p.GolOspite;

                // squadra casa
                if (p.GolCasa > golMaxSquadra)
                {
                    golMaxSquadra = p.GolCasa;
                    squadraMax = p.SquadraCasa;
                }

                // squadra ospite
                if (p.GolOspite > golMaxSquadra)
                {
                    golMaxSquadra = p.GolOspite;
                    squadraMax = p.SquadraOspiti;
                }

                // partita con più gol
                int golPartita = p.GolCasa + p.GolOspite;

                if (golPartita > golMaxPartita)
                {
                    golMaxPartita = golPartita;
                    partitaMax = p.Stampa();
                }
            }
            txtOutput.Text = $"Totale gol: {totaleGol}\r\n" + $"Squadra con più gol: {squadraMax} ({golMaxSquadra} gol)\r\n" + $"Partita con più gol: {partitaMax} ({golMaxPartita} gol)";
        }

        private void btnSalva_Click(object sender, EventArgs e)
        {
            if (listPartite.Count == 0)
            {
                MessageBox.Show("Non ci sono partite");
                return;
            }

            using (StreamWriter writer = new StreamWriter("File Partite.txt", false))
            {
                foreach (var all in listPartite)
                {
                    writer.WriteLine(all.Stampa());
                }
            }

            MessageBox.Show("File salvato correttamente!");
        }

        //cerca le partite di una squadra scritta nella txt
        private void btnCerca_Click(object sender, EventArgs e)
        {
            string squadra = txtCerca.Text.Trim();

            lstPartite.Items.Clear();

            for (int i = 0; i < listPartite.Count; i++)
            {
                Partita p = listPartite[i];

                if (p.SquadraCasa.ToLower() == squadra.ToLower() || p.SquadraOspiti.ToLower() == squadra.ToLower())
                {
                    lstPartite.Items.Add(p.Stampa());
                }
            }
        }

        // rimette tutte le partite nella lst dopo una ricerca
        private void btnMostraTutto_Click(object sender, EventArgs e)
        {
            txtCerca.Clear();
            lstPartite.Items.Clear();

            for (int i = 0; i < listPartite.Count; i++)
            {
                lstPartite.Items.Add(listPartite[i].Stampa());
            }

        }
    }
}
